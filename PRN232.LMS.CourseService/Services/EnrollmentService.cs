using Grpc.Core;
using Microsoft.EntityFrameworkCore;
using PRN232.LMS.CourseService.Common;
using PRN232.LMS.CourseService.Data;
using PRN232.LMS.CourseService.Entities;
using PRN232.LMS.CourseService.RequestModels;
using PRN232.LMS.CourseService.ResponseModels;
using PRN232.LMS.StudentService.Grpc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace PRN232.LMS.CourseService.Services;

public class EnrollmentService : IEnrollmentService
{
    private readonly CourseDbContext _context;
    private readonly StudentGrpcService.StudentGrpcServiceClient _studentGrpcClient;

    public EnrollmentService(
        CourseDbContext context,
        StudentGrpcService.StudentGrpcServiceClient studentGrpcClient)
    {
        _context = context;
        _studentGrpcClient = studentGrpcClient;
    }

    public async Task<ApiResponse<PagedResult<EnrollmentResponse>>> GetAllAsync(QueryParameters query)
    {
        var enrollments = _context.Enrollments.Include(x => x.Course).AsQueryable();
        var expand = query.Expand?.ToLower() ?? "";

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            enrollments = enrollments.Where(x => x.Status.Contains(query.Search));
        }

        enrollments = query.Sort switch
        {
            "enrollDate" => enrollments.OrderBy(x => x.EnrollDate),
            "-enrollDate" => enrollments.OrderByDescending(x => x.EnrollDate),
            _ => enrollments.OrderBy(x => x.EnrollmentId)
        };

        var totalItems = await enrollments.CountAsync();

        var entities = await enrollments
            .Skip((query.Page - 1) * query.Size)
            .Take(query.Size)
            .ToListAsync();

        var items = new System.Collections.Generic.List<EnrollmentResponse>();

        foreach (var x in entities)
        {
            StudentBriefResponse? studentInfo = null;
            if (expand.Contains("student"))
            {
                studentInfo = await GetStudentDetailsAsync(x.StudentId);
            }

            items.Add(new EnrollmentResponse
            {
                EnrollmentId = x.EnrollmentId,
                StudentId = x.StudentId,
                CourseId = x.CourseId,
                EnrollDate = x.EnrollDate,
                Status = x.Status,
                Student = studentInfo,
                Course = expand.Contains("course") && x.Course != null
                    ? new CourseBriefResponse { CourseId = x.Course.CourseId, CourseName = x.Course.CourseName }
                    : null
            });
        }

        var result = new PagedResult<EnrollmentResponse>
        {
            Items = items,
            Pagination = new Pagination
            {
                Page = query.Page,
                PageSize = query.Size,
                TotalItems = totalItems,
                TotalPages = (int)Math.Ceiling(totalItems / (double)query.Size)
            }
        };

        return ApiResponse<PagedResult<EnrollmentResponse>>.Ok(result);
    }

    public async Task<ApiResponse<EnrollmentResponse>> GetByIdAsync(int id)
    {
        var x = await _context.Enrollments
            .Include(e => e.Course)
            .FirstOrDefaultAsync(e => e.EnrollmentId == id);

        if (x == null)
        {
            return ApiResponse<EnrollmentResponse>.Fail("Enrollment not found");
        }

        var studentInfo = await GetStudentDetailsAsync(x.StudentId);

        var response = new EnrollmentResponse
        {
            EnrollmentId = x.EnrollmentId,
            StudentId = x.StudentId,
            CourseId = x.CourseId,
            EnrollDate = x.EnrollDate,
            Status = x.Status,
            Student = studentInfo,
            Course = x.Course != null ? new CourseBriefResponse { CourseId = x.Course.CourseId, CourseName = x.Course.CourseName } : null
        };

        return ApiResponse<EnrollmentResponse>.Ok(response);
    }

    public async Task<ApiResponse<EnrollmentResponse>> CreateAsync(EnrollmentCreateRequest request)
    {
        // 1. Validate course exists
        var course = await _context.Courses.FindAsync(request.CourseId);
        if (course == null)
        {
            return ApiResponse<EnrollmentResponse>.Fail("Course not found");
        }

        // 2. Call Student Service via gRPC
        StudentExistsResponse? existsResponse = null;
        try
        {
            existsResponse = await _studentGrpcClient.CheckStudentExistsAsync(
                new StudentExistsRequest { StudentId = request.StudentId });
        }
        catch (RpcException ex) when (ex.StatusCode == StatusCode.Unavailable || ex.StatusCode == StatusCode.DeadlineExceeded)
        {
            return ApiResponse<EnrollmentResponse>.Fail("Student Service unavailable");
        }
        catch (Exception)
        {
            return ApiResponse<EnrollmentResponse>.Fail("Student not found");
        }

        if (existsResponse == null || !existsResponse.Exists)
        {
            return ApiResponse<EnrollmentResponse>.Fail("Student not found");
        }

        if (!existsResponse.IsActive)
        {
            return ApiResponse<EnrollmentResponse>.Fail("Inactive Student");
        }

        // 3. Reject duplicate enrollment
        var duplicate = await _context.Enrollments.AnyAsync(e =>
            e.StudentId == request.StudentId && e.CourseId == request.CourseId);

        if (duplicate)
        {
            return ApiResponse<EnrollmentResponse>.Fail("Duplicate Enrollment");
        }

        var enrollment = new Enrollment
        {
            StudentId = request.StudentId,
            CourseId = request.CourseId,
            EnrollDate = request.EnrollDate,
            Status = request.Status
        };

        _context.Enrollments.Add(enrollment);
        await _context.SaveChangesAsync();

        var response = new EnrollmentResponse
        {
            EnrollmentId = enrollment.EnrollmentId,
            StudentId = enrollment.StudentId,
            CourseId = enrollment.CourseId,
            EnrollDate = enrollment.EnrollDate,
            Status = enrollment.Status
        };

        return ApiResponse<EnrollmentResponse>.Ok(response, "Enrollment created successfully");
    }

    public async Task<ApiResponse<EnrollmentResponse>> UpdateAsync(int id, EnrollmentUpdateRequest request)
    {
        var enrollment = await _context.Enrollments.FindAsync(id);
        if (enrollment == null)
        {
            return ApiResponse<EnrollmentResponse>.Fail("Enrollment not found");
        }

        var courseExists = await _context.Courses.AnyAsync(c => c.CourseId == request.CourseId);
        if (!courseExists)
        {
            return ApiResponse<EnrollmentResponse>.Fail("Course not found");
        }

        // Call Student Service via gRPC
        StudentExistsResponse? existsResponse = null;
        try
        {
            existsResponse = await _studentGrpcClient.CheckStudentExistsAsync(
                new StudentExistsRequest { StudentId = request.StudentId });
        }
        catch (RpcException ex) when (ex.StatusCode == StatusCode.Unavailable || ex.StatusCode == StatusCode.DeadlineExceeded)
        {
            return ApiResponse<EnrollmentResponse>.Fail("Student Service unavailable");
        }
        catch (Exception)
        {
            return ApiResponse<EnrollmentResponse>.Fail("Student not found");
        }

        if (existsResponse == null || !existsResponse.Exists)
        {
            return ApiResponse<EnrollmentResponse>.Fail("Student not found");
        }

        if (!existsResponse.IsActive)
        {
            return ApiResponse<EnrollmentResponse>.Fail("Inactive Student");
        }

        enrollment.StudentId = request.StudentId;
        enrollment.CourseId = request.CourseId;
        enrollment.EnrollDate = request.EnrollDate;
        enrollment.Status = request.Status;

        _context.Enrollments.Update(enrollment);
        await _context.SaveChangesAsync();

        var response = new EnrollmentResponse
        {
            EnrollmentId = enrollment.EnrollmentId,
            StudentId = enrollment.StudentId,
            CourseId = enrollment.CourseId,
            EnrollDate = enrollment.EnrollDate,
            Status = enrollment.Status
        };

        return ApiResponse<EnrollmentResponse>.Ok(response, "Enrollment updated successfully");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var enrollment = await _context.Enrollments.FindAsync(id);
        if (enrollment == null)
        {
            return ApiResponse<bool>.Fail("Enrollment not found");
        }

        _context.Enrollments.Remove(enrollment);
        await _context.SaveChangesAsync();

        return ApiResponse<bool>.Ok(true, "Enrollment deleted successfully");
    }

    public async Task<ApiResponse<object>> GetByCourseIdAsync(int courseId, string? expand)
    {
        var courseExists = await _context.Courses.AnyAsync(c => c.CourseId == courseId);
        if (!courseExists)
        {
            return ApiResponse<object>.Fail("Course not found");
        }

        var enrollments = await _context.Enrollments
            .Where(e => e.CourseId == courseId)
            .ToListAsync();

        var resultList = new System.Collections.Generic.List<object>();

        foreach (var e in enrollments)
        {
            StudentBriefResponse? studentInfo = null;
            if (expand?.ToLower() == "student")
            {
                studentInfo = await GetStudentDetailsAsync(e.StudentId);
            }

            if (expand?.ToLower() == "student")
            {
                resultList.Add(new
                {
                    e.EnrollmentId,
                    e.CourseId,
                    e.StudentId,
                    e.EnrollDate,
                    e.Status,
                    Student = studentInfo != null ? new
                    {
                        studentInfo.StudentId,
                        studentInfo.FullName,
                        studentInfo.Email
                    } : null
                });
            }
            else
            {
                resultList.Add(new
                {
                    e.EnrollmentId,
                    e.CourseId,
                    e.StudentId,
                    e.EnrollDate,
                    e.Status
                });
            }
        }

        return ApiResponse<object>.Ok(resultList, "Enrollments retrieved successfully");
    }

    private async Task<StudentBriefResponse?> GetStudentDetailsAsync(int studentId)
    {
        try
        {
            var res = await _studentGrpcClient.GetStudentByIdAsync(
                new StudentRequest { StudentId = studentId });
            return new StudentBriefResponse
            {
                StudentId = res.StudentId,
                FullName = res.FullName,
                Email = res.Email
            };
        }
        catch
        {
            return null;
        }
    }
}

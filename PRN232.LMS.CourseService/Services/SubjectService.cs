using Microsoft.EntityFrameworkCore;
using PRN232.LMS.CourseService.Common;
using PRN232.LMS.CourseService.Data;
using PRN232.LMS.CourseService.Entities;
using PRN232.LMS.CourseService.RequestModels;
using PRN232.LMS.CourseService.ResponseModels;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace PRN232.LMS.CourseService.Services;

public class SubjectService : ISubjectService
{
    private readonly CourseDbContext _context;

    public SubjectService(CourseDbContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse<PagedResult<SubjectResponse>>> GetAllAsync(QueryParameters query)
    {
        var subjects = _context.Subjects.AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            subjects = subjects.Where(x =>
                x.SubjectCode.Contains(query.Search) ||
                x.SubjectName.Contains(query.Search));
        }

        var totalItems = await subjects.CountAsync();

        var entities = await subjects
            .Skip((query.Page - 1) * query.Size)
            .Take(query.Size)
            .ToListAsync();

        var items = entities.Select(x => new SubjectResponse
        {
            SubjectId = x.SubjectId,
            SubjectCode = x.SubjectCode,
            SubjectName = x.SubjectName,
            Credit = x.Credit
        }).ToList();

        var result = new PagedResult<SubjectResponse>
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

        return ApiResponse<PagedResult<SubjectResponse>>.Ok(result);
    }

    public async Task<ApiResponse<SubjectResponse>> GetByIdAsync(int id)
    {
        var subject = await _context.Subjects.FindAsync(id);

        if (subject == null)
        {
            return ApiResponse<SubjectResponse>.Fail("Subject not found");
        }

        var response = new SubjectResponse
        {
            SubjectId = subject.SubjectId,
            SubjectCode = subject.SubjectCode,
            SubjectName = subject.SubjectName,
            Credit = subject.Credit
        };

        return ApiResponse<SubjectResponse>.Ok(response);
    }

    public async Task<ApiResponse<SubjectResponse>> CreateAsync(SubjectCreateRequest request)
    {
        var subject = new Subject
        {
            SubjectCode = request.SubjectCode,
            SubjectName = request.SubjectName,
            Credit = request.Credit
        };

        _context.Subjects.Add(subject);
        await _context.SaveChangesAsync();

        var response = new SubjectResponse
        {
            SubjectId = subject.SubjectId,
            SubjectCode = subject.SubjectCode,
            SubjectName = subject.SubjectName,
            Credit = subject.Credit
        };

        return ApiResponse<SubjectResponse>.Ok(response, "Subject created successfully");
    }

    public async Task<ApiResponse<SubjectResponse>> UpdateAsync(int id, SubjectUpdateRequest request)
    {
        var subject = await _context.Subjects.FindAsync(id);

        if (subject == null)
        {
            return ApiResponse<SubjectResponse>.Fail("Subject not found");
        }

        subject.SubjectCode = request.SubjectCode;
        subject.SubjectName = request.SubjectName;
        subject.Credit = request.Credit;

        _context.Subjects.Update(subject);
        await _context.SaveChangesAsync();

        var response = new SubjectResponse
        {
            SubjectId = subject.SubjectId,
            SubjectCode = subject.SubjectCode,
            SubjectName = subject.SubjectName,
            Credit = subject.Credit
        };

        return ApiResponse<SubjectResponse>.Ok(response, "Subject updated successfully");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var subject = await _context.Subjects.FindAsync(id);

        if (subject == null)
        {
            return ApiResponse<bool>.Fail("Subject not found");
        }

        _context.Subjects.Remove(subject);
        await _context.SaveChangesAsync();

        return ApiResponse<bool>.Ok(true, "Subject deleted successfully");
    }
}

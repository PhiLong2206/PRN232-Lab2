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

public class SemesterService : ISemesterService
{
    private readonly CourseDbContext _context;

    public SemesterService(CourseDbContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse<PagedResult<SemesterResponse>>> GetAllAsync(QueryParameters query)
    {
        var semesters = _context.Semesters.AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            semesters = semesters.Where(x => x.SemesterName.Contains(query.Search));
        }

        var totalItems = await semesters.CountAsync();

        var entities = await semesters
            .Skip((query.Page - 1) * query.Size)
            .Take(query.Size)
            .ToListAsync();

        var items = entities.Select(x => new SemesterResponse
        {
            SemesterId = x.SemesterId,
            SemesterName = x.SemesterName,
            StartDate = x.StartDate,
            EndDate = x.EndDate
        }).ToList();

        var result = new PagedResult<SemesterResponse>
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

        return ApiResponse<PagedResult<SemesterResponse>>.Ok(result);
    }

    public async Task<ApiResponse<SemesterResponse>> GetByIdAsync(int id)
    {
        var semester = await _context.Semesters.FindAsync(id);

        if (semester == null)
        {
            return ApiResponse<SemesterResponse>.Fail("Semester not found");
        }

        var response = new SemesterResponse
        {
            SemesterId = semester.SemesterId,
            SemesterName = semester.SemesterName,
            StartDate = semester.StartDate,
            EndDate = semester.EndDate
        };

        return ApiResponse<SemesterResponse>.Ok(response);
    }

    public async Task<ApiResponse<SemesterResponse>> CreateAsync(SemesterCreateRequest request)
    {
        var semester = new Semester
        {
            SemesterName = request.SemesterName,
            StartDate = request.StartDate,
            EndDate = request.EndDate
        };

        _context.Semesters.Add(semester);
        await _context.SaveChangesAsync();

        var response = new SemesterResponse
        {
            SemesterId = semester.SemesterId,
            SemesterName = semester.SemesterName,
            StartDate = semester.StartDate,
            EndDate = semester.EndDate
        };

        return ApiResponse<SemesterResponse>.Ok(response, "Semester created successfully");
    }

    public async Task<ApiResponse<SemesterResponse>> UpdateAsync(int id, SemesterUpdateRequest request)
    {
        var semester = await _context.Semesters.FindAsync(id);

        if (semester == null)
        {
            return ApiResponse<SemesterResponse>.Fail("Semester not found");
        }

        semester.SemesterName = request.SemesterName;
        semester.StartDate = request.StartDate;
        semester.EndDate = request.EndDate;

        _context.Semesters.Update(semester);
        await _context.SaveChangesAsync();

        var response = new SemesterResponse
        {
            SemesterId = semester.SemesterId,
            SemesterName = semester.SemesterName,
            StartDate = semester.StartDate,
            EndDate = semester.EndDate
        };

        return ApiResponse<SemesterResponse>.Ok(response, "Semester updated successfully");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var semester = await _context.Semesters.FindAsync(id);

        if (semester == null)
        {
            return ApiResponse<bool>.Fail("Semester not found");
        }

        _context.Semesters.Remove(semester);
        await _context.SaveChangesAsync();

        return ApiResponse<bool>.Ok(true, "Semester deleted successfully");
    }
}

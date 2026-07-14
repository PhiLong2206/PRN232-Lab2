using Microsoft.EntityFrameworkCore;
using PRN232.LMS.StudentService.Common;
using PRN232.LMS.StudentService.Data;
using PRN232.LMS.StudentService.Entities;
using PRN232.LMS.StudentService.RequestModels;
using PRN232.LMS.StudentService.ResponseModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PRN232.LMS.StudentService.Services;

public class StudentService : IStudentService
{
    private readonly StudentDbContext _context;

    public StudentService(StudentDbContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse<PagedResultObject>> GetAllAsync(QueryParameters query)
    {
        var students = _context.Students.AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            students = students.Where(x =>
                x.FullName.Contains(query.Search) ||
                x.Email.Contains(query.Search));
        }

        students = query.Sort switch
        {
            "fullName" => students.OrderBy(x => x.FullName),
            "-fullName" => students.OrderByDescending(x => x.FullName),
            "dateOfBirth" => students.OrderBy(x => x.DateOfBirth),
            "-dateOfBirth" => students.OrderByDescending(x => x.DateOfBirth),
            _ => students.OrderBy(x => x.StudentId)
        };

        var totalItems = await students.CountAsync();

        var studentEntities = await students
            .Skip((query.Page - 1) * query.Size)
            .Take(query.Size)
            .ToListAsync();

        var items = studentEntities.Select(x => new StudentResponse
        {
            StudentId = x.StudentId,
            FullName = x.FullName,
            Email = x.Email,
            DateOfBirth = x.DateOfBirth
        }).ToList();

        var result = new PagedResultObject
        {
            Items = FieldSelector.SelectFields<StudentResponse>(items, query.Fields)
                .ToList(),
            Pagination = new Pagination
            {
                Page = query.Page,
                PageSize = query.Size,
                TotalItems = totalItems,
                TotalPages = (int)Math.Ceiling(totalItems / (double)query.Size)
            }
        };

        return ApiResponse<PagedResultObject>.Ok(result);
    }

    public async Task<ApiResponse<StudentResponse>> GetByIdAsync(int id)
    {
        var student = await _context.Students
            .FirstOrDefaultAsync(x => x.StudentId == id);

        if (student == null)
        {
            return ApiResponse<StudentResponse>.Fail("Student not found");
        }

        var response = new StudentResponse
        {
            StudentId = student.StudentId,
            FullName = student.FullName,
            Email = student.Email,
            DateOfBirth = student.DateOfBirth
        };

        return ApiResponse<StudentResponse>.Ok(response);
    }

    public async Task<ApiResponse<StudentResponse>> CreateAsync(StudentCreateRequest request)
    {
        var student = new Student
        {
            FullName = request.FullName,
            Email = request.Email,
            DateOfBirth = request.DateOfBirth
        };

        _context.Students.Add(student);
        await _context.SaveChangesAsync();

        var response = new StudentResponse
        {
            StudentId = student.StudentId,
            FullName = student.FullName,
            Email = student.Email,
            DateOfBirth = student.DateOfBirth
        };

        return ApiResponse<StudentResponse>.Ok(response, "Student created successfully");
    }

    public async Task<ApiResponse<StudentResponse>> UpdateAsync(int id, StudentUpdateRequest request)
    {
        var student = await _context.Students.FindAsync(id);

        if (student == null)
        {
            return ApiResponse<StudentResponse>.Fail("Student not found");
        }

        student.FullName = request.FullName;
        student.Email = request.Email;
        student.DateOfBirth = request.DateOfBirth;

        _context.Students.Update(student);
        await _context.SaveChangesAsync();

        var response = new StudentResponse
        {
            StudentId = student.StudentId,
            FullName = student.FullName,
            Email = student.Email,
            DateOfBirth = student.DateOfBirth
        };

        return ApiResponse<StudentResponse>.Ok(response, "Student updated successfully");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var student = await _context.Students.FindAsync(id);

        if (student == null)
        {
            return ApiResponse<bool>.Fail("Student not found");
        }

        _context.Students.Remove(student);
        await _context.SaveChangesAsync();

        return ApiResponse<bool>.Ok(true, "Student deleted successfully");
    }
}

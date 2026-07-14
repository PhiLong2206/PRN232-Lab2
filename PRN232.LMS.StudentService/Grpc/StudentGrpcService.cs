using Grpc.Core;
using Microsoft.EntityFrameworkCore;
using PRN232.LMS.StudentService.Data;
using System;
using System.Threading.Tasks;

namespace PRN232.LMS.StudentService.Grpc;

public class StudentGrpcServiceImpl : StudentGrpcService.StudentGrpcServiceBase
{
    private readonly StudentDbContext _context;

    public StudentGrpcServiceImpl(StudentDbContext context)
    {
        _context = context;
    }

    public override async Task<StudentExistsResponse> CheckStudentExists(
        StudentExistsRequest request, ServerCallContext context)
    {
        var student = await _context.Students
            .FirstOrDefaultAsync(s => s.StudentId == request.StudentId);

        if (student == null)
        {
            return new StudentExistsResponse { Exists = false, IsActive = false };
        }

        // Student exists. Since there is no IsActive property in the legacy Student table, default to true.
        return new StudentExistsResponse { Exists = true, IsActive = true };
    }

    public override async Task<StudentResponse> GetStudentById(
        StudentRequest request, ServerCallContext context)
    {
        var student = await _context.Students
            .FirstOrDefaultAsync(s => s.StudentId == request.StudentId);

        if (student == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Student with ID {request.StudentId} not found."));
        }

        return new StudentResponse
        {
            StudentId = student.StudentId,
            FullName = student.FullName,
            Email = student.Email,
            DateOfBirth = student.DateOfBirth.ToString("yyyy-MM-dd")
        };
    }
}

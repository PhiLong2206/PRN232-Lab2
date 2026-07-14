extern alias StudentServ;
extern alias CourseServ;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using PRN232.LMS.IdentityService.Data;
using PRN232.LMS.IdentityService.Entities;
using PRN232.LMS.IdentityService.RequestModels;
using PRN232.LMS.IdentityService.Services;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

// Resolve aliases
using Student = StudentServ::PRN232.LMS.StudentService.Entities.Student;
using StudentDbContext = StudentServ::PRN232.LMS.StudentService.Data.StudentDbContext;
using StudentService = StudentServ::PRN232.LMS.StudentService.Services.StudentService;

using Course = CourseServ::PRN232.LMS.CourseService.Entities.Course;
using Enrollment = CourseServ::PRN232.LMS.CourseService.Entities.Enrollment;
using CourseDbContext = CourseServ::PRN232.LMS.CourseService.Data.CourseDbContext;
using EnrollmentService = CourseServ::PRN232.LMS.CourseService.Services.EnrollmentService;
using EnrollmentCreateRequest = CourseServ::PRN232.LMS.CourseService.RequestModels.EnrollmentCreateRequest;
using StudentExistsRequest = CourseServ::PRN232.LMS.StudentService.Grpc.StudentExistsRequest;
using StudentExistsResponse = CourseServ::PRN232.LMS.StudentService.Grpc.StudentExistsResponse;
using StudentGrpcService = CourseServ::PRN232.LMS.StudentService.Grpc.StudentGrpcService;

namespace PRN232.LMS.Tests;

public class UnitTest1
{
    [Fact]
    public async Task Login_ValidCredentials_ReturnsAccessToken()
    {
        var options = new DbContextOptionsBuilder<IdentityDbContext>()
            .UseInMemoryDatabase(databaseName: "IdentityDb_Test_1")
            .Options;

        using var context = new IdentityDbContext(options);

        var mockConfig = new Mock<IConfiguration>();
        mockConfig.Setup(c => c["Jwt:Key"]).Returns("PRN232_LAB2_SUPER_SECRET_KEY_123456789");
        mockConfig.Setup(c => c["Jwt:Issuer"]).Returns("PRN232");
        mockConfig.Setup(c => c["Jwt:Audience"]).Returns("PRN232");
        mockConfig.Setup(c => c["Jwt:ExpiresInMinutes"]).Returns("60");

        var authService = new AuthService(context, mockConfig.Object);

        context.Users.Add(new User
        {
            UserId = 2,
            Username = "admin",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
            Role = "Admin"
        });
        await context.SaveChangesAsync();

        var result = await authService.LoginAsync(new LoginRequest { Username = "admin", Password = "123456" });

        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.NotNull(result.Data.AccessToken);
    }

    [Fact]
    public async Task StudentLookup_ExistingId_ReturnsStudentDetails()
    {
        var options = new DbContextOptionsBuilder<StudentDbContext>()
            .UseInMemoryDatabase(databaseName: "StudentDb_Test_2")
            .Options;

        using var context = new StudentDbContext(options);
        var studentService = new StudentService(context);

        context.Students.Add(new Student
        {
            StudentId = 1,
            FullName = "Nguyen Van A",
            Email = "vana@gmail.com",
            DateOfBirth = DateTime.Parse("2000-01-01")
        });
        await context.SaveChangesAsync();

        var result = await studentService.GetByIdAsync(1);

        Assert.True(result.Success);
        Assert.Equal("Nguyen Van A", result.Data!.FullName);
    }

    [Fact]
    public async Task CreateEnrollment_ValidStudent_ReturnsCreatedEnrollment()
    {
        var options = new DbContextOptionsBuilder<CourseDbContext>()
            .UseInMemoryDatabase(databaseName: "CourseDb_Test_3")
            .Options;

        using var context = new CourseDbContext(options);
        context.Courses.Add(new Course { CourseId = 1, CourseName = "C# Programming", SemesterId = 1, SubjectId = 1 });
        await context.SaveChangesAsync();

        var mockGrpcClient = new Mock<StudentGrpcService.StudentGrpcServiceClient>();
        var response = new StudentExistsResponse { Exists = true, IsActive = true };
        
        mockGrpcClient
            .Setup(c => c.CheckStudentExistsAsync(
                It.IsAny<StudentExistsRequest>(),
                It.IsAny<Grpc.Core.Metadata>(),
                It.IsAny<DateTime?>(),
                It.IsAny<CancellationToken>()))
            .Returns(new Grpc.Core.AsyncUnaryCall<StudentExistsResponse>(
                Task.FromResult(response),
                Task.FromResult(new Grpc.Core.Metadata()),
                () => new Grpc.Core.Status(Grpc.Core.StatusCode.OK, ""),
                () => new Grpc.Core.Metadata(),
                () => { }));

        var enrollmentService = new EnrollmentService(context, mockGrpcClient.Object);

        var result = await enrollmentService.CreateAsync(new EnrollmentCreateRequest
        {
            CourseId = 1,
            StudentId = 10,
            EnrollDate = DateTime.Now,
            Status = "Active"
        });

        Assert.True(result.Success);
        Assert.Equal("Enrollment created successfully", result.Message);
    }

    [Fact]
    public async Task CreateEnrollment_InvalidStudent_ReturnsNotFound()
    {
        var options = new DbContextOptionsBuilder<CourseDbContext>()
            .UseInMemoryDatabase(databaseName: "CourseDb_Test_4")
            .Options;

        using var context = new CourseDbContext(options);
        context.Courses.Add(new Course { CourseId = 2, CourseName = "Java Programming", SemesterId = 1, SubjectId = 1 });
        await context.SaveChangesAsync();

        var mockGrpcClient = new Mock<StudentGrpcService.StudentGrpcServiceClient>();
        var response = new StudentExistsResponse { Exists = false, IsActive = false };
        
        mockGrpcClient
            .Setup(c => c.CheckStudentExistsAsync(
                It.IsAny<StudentExistsRequest>(),
                It.IsAny<Grpc.Core.Metadata>(),
                It.IsAny<DateTime?>(),
                It.IsAny<CancellationToken>()))
            .Returns(new Grpc.Core.AsyncUnaryCall<StudentExistsResponse>(
                Task.FromResult(response),
                Task.FromResult(new Grpc.Core.Metadata()),
                () => new Grpc.Core.Status(Grpc.Core.StatusCode.OK, ""),
                () => new Grpc.Core.Metadata(),
                () => { }));

        var enrollmentService = new EnrollmentService(context, mockGrpcClient.Object);

        var result = await enrollmentService.CreateAsync(new EnrollmentCreateRequest
        {
            CourseId = 2,
            StudentId = 99,
            EnrollDate = DateTime.Now,
            Status = "Active"
        });

        Assert.False(result.Success);
        Assert.Equal("Student not found", result.Message);
    }

    [Fact]
    public async Task CreateEnrollment_DuplicateEnrollment_ReturnsConflict()
    {
        var options = new DbContextOptionsBuilder<CourseDbContext>()
            .UseInMemoryDatabase(databaseName: "CourseDb_Test_5")
            .Options;

        using var context = new CourseDbContext(options);
        context.Courses.Add(new Course { CourseId = 3, CourseName = "Web Dev", SemesterId = 1, SubjectId = 1 });
        context.Enrollments.Add(new Enrollment { EnrollmentId = 1, CourseId = 3, StudentId = 5, EnrollDate = DateTime.Now, Status = "Active" });
        await context.SaveChangesAsync();

        var mockGrpcClient = new Mock<StudentGrpcService.StudentGrpcServiceClient>();
        var response = new StudentExistsResponse { Exists = true, IsActive = true };
        
        mockGrpcClient
            .Setup(c => c.CheckStudentExistsAsync(
                It.IsAny<StudentExistsRequest>(),
                It.IsAny<Grpc.Core.Metadata>(),
                It.IsAny<DateTime?>(),
                It.IsAny<CancellationToken>()))
            .Returns(new Grpc.Core.AsyncUnaryCall<StudentExistsResponse>(
                Task.FromResult(response),
                Task.FromResult(new Grpc.Core.Metadata()),
                () => new Grpc.Core.Status(Grpc.Core.StatusCode.OK, ""),
                () => new Grpc.Core.Metadata(),
                () => { }));

        var enrollmentService = new EnrollmentService(context, mockGrpcClient.Object);

        var result = await enrollmentService.CreateAsync(new EnrollmentCreateRequest
        {
            CourseId = 3,
            StudentId = 5,
            EnrollDate = DateTime.Now,
            Status = "Active"
        });

        Assert.False(result.Success);
        Assert.Equal("Duplicate Enrollment", result.Message);
    }
}

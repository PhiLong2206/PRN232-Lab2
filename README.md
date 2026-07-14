# PRN232 LMS Lab 3 Microservices

This project is a refactoring of the monolithic PRN232 Learning Management System (LMS) into a distributed microservice architecture.

## 1. Services Overview
* **API Gateway**: YARP reverse proxy running on port `8080`. Automatically validates JWT tokens on protected routes.
* **Identity Service**: Handles user login, registration, JWT generation, and Refresh Tokens on port `5000` (internal `8080`).
* **Student Service**: Manages student records. Exposes REST API on port `5010` (internal `8080`) and gRPC server on port `5011` (internal `8081`).
* **Course Service**: Manages semesters, subjects, courses, and enrollments on port `5020` (internal `8080`). Integrates a gRPC client calling Student Service to validate student status during enrollment creation.

## 2. Running Locally (with Docker Compose)
You can start the entire stack including databases and services using Docker Compose:

```bash
docker-compose up --build
```

This spins up:
- Three database containers (`identity-db`, `student-db`, `course-db`)
- Four microservices (`api-gateway`, `identity-service`, `student-service`, `course-service`)

### Port Mapping Summary
- **Public API Gateway**: `http://localhost:8080` (use this as base URL for all REST API endpoints).
- **Identity DB (SQL Server)**: `localhost,1433`
- **Student DB (SQL Server)**: `localhost,1434`
- **Course DB (SQL Server)**: `localhost,1435`

## 3. Database Schema Mappings
* **IdentityDb**: `Users`, `RefreshTokens`
* **StudentDb**: `Students`
* **CourseDb**: `Courses`, `Semesters`, `Subjects`, `Enrollments` (stores only primitive `StudentId`)

## 4. API Endpoints
* Authentication:
  * `POST /api/auth/login` (Anonymous)
  * `POST /api/auth/refresh-token` (Anonymous)
* Student Management:
  * `GET /api/v1/students`
  * `POST /api/v1/students` (Admin only)
* Course & Enrollment Management:
  * `GET /api/v1/courses`
  * `POST /api/v1/courses/{courseId}/enrollments` (Admin only)
    * Internally makes a gRPC request to Student Service to check if student is valid.
    * Returns HTTP `404` if Course/Student not found.
    * Returns HTTP `400` if Student is inactive.
    * Returns HTTP `409` if Student is already enrolled in the course.
    * Returns HTTP `503` if Student Service is down.

## 5. Postman Collection
A pre-configured Postman collection is located at:
`[LMS-Lab3.postman_collection.json](file:///postman/LMS-Lab3.postman_collection.json)`

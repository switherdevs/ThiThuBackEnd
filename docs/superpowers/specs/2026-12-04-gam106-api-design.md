# GAM106 API Design

## Intent
Build a runnable ASP.NET Core API for teacher/student class management, using the available SQL Server Express and Windows authentication. Success means seeded data, role-safe endpoints, Swagger login/testing, and clean build/run.

## Goals
- EF Core schema: Teacher, Class, Student; one-to-many ownership and class membership; PK/FK/unique constraints.
- Hash all passwords; never serialize them. Seed at least 2 teachers, 3 classes, 10 students; password `Abc@123`.
- JWT login by MSGV or MSSV; roles, profile/password/logout; teacher-owned class/student CRUD and transfer/reset; student own class/teacher/classmates.
- Swagger exposes all endpoints with Bearer auth support.

## Non-goals
Frontend, refresh tokens, external identity provider, production deployment, audit system, and revocation infrastructure.

## Constraints and calls
- Empty directory; use .NET 10, SQL Server Express `.`/`SQLEXPRESS`, Windows auth.
- EF Core migrations and startup migration/seed for local runnable setup.
- BCrypt password hashing; JWT bearer tokens; role claims and ownership checks.
- Logout is stateless: client discards token. Level 4 token hiding means Swagger UI stores token in memory only (`persistAuthorization=false`); API responses never echo tokens except login.
- Login success must return JWT to enable authenticated testing. No other API returns a token.
- Dates use `DateOnly`; IDs are database-generated. MSSV and ClassCode are unique.
- Validation errors use HTTP 400; invalid login 401; missing resource 404; ownership/role violations 403.

## Approaches
1. Minimal APIs with EF Core and small service layer: low ceremony, but large endpoint surface becomes difficult to organize.
2. Controllers + EF Core + focused auth/domain services (chosen): conventional ASP.NET Core structure, clear role attributes and Swagger surface.
3. Raw SQL/Dapper: less ORM overhead, but adds mapping and migration burden without benefit for this scope.

## Design
Use ASP.NET Core controllers, EF Core SQL Server, BCrypt.Net-Next, JWT bearer authentication, and Swashbuckle. Keep entities, DbContext, DTOs, services, and controllers separated by responsibility. Seed idempotently. Enforce teacher ownership in queries and mutations; transfer only between classes owned by caller. Student endpoints derive identity from claims. Password change verifies current password. Keep credentials out of API response DTOs.

## Verification
Build and run API against SQL Express, inspect Swagger/OpenAPI, then exercise auth, role separation, ownership, CRUD, transfer, and password flows via integration tests or HTTP requests. Confirm serialized responses contain no password/hash.

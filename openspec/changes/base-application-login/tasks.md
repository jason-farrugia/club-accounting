# Tasks

## 1. Setup Project

- [ ] 1.1 Set up .NET API project scaffold with necessary dependencies for SQL and authentication. Verify project builds.
- [ ] 1.2 Configure SQL database connection string in the project. Verify connection can be opened.

## 2. User Entity and Seeding

- [ ] 2.1 Define User entity class matching users table with properties, including username and password. Verify class compiles.
- [ ] 2.2 Add default user seeding logic to insert 'Admin' with password 'pass'. Verify user exists in database after migration/startup.

## 3. Authentication Implementation

- [ ] 3.1 Implement login API endpoint to accept username and password input.
- [ ] 3.2 Implement authentication logic to validate credentials against the database. Verify login accepts valid user and rejects invalid user.

## 4. Testing

- [ ] 4.1 Write unit and integration tests for login endpoint covering successful and failed login scenarios. Verify tests pass.

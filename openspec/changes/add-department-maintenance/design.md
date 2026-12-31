# Design

## Context

The backend has Domain, Application, Infrastructure and Api layers, the frontend `core`, `shared` and `features`. Role maintenance is the pattern for a code-and-description record, and user maintenance already saves role assignments with the user. See proposal.md for the motivation and the delta specs for the behaviour.

## Goals / Non-Goals

**Goals:**

- One access rule (policy and Application service) that #8 and #10 can reuse.
- Code-and-description checks and form fields that roles, departments and later #9 share.

**Non-Goals:**

- No generic CRUD base for handlers, repositories, API services or list pages.
- No refresh of the menu when a user *gains* a role while signed in; the pages pick it up on the next reload or sign-in. The API applies it at once.

## Structure

No new project or top-level folder. References between projects do not change.

```
backend/src/
  ClubAccounting.Domain/Entities/        Department.cs, UserDepartment.cs (new); Role.cs (DEPTACC, IsSystem)
  ClubAccounting.Application/
    Common/                              CodeDescriptionInput.cs (replaces Roles/RoleInput.cs)
    Departments/ (new)                   List/Get/Create/Update/Delete handlers, DepartmentAccess,
                                         DepartmentScope, IDepartmentRepository, result, status and outcome types
    Users/                               UserDepartmentCheck.cs (new); data, details, handlers extended
  ClubAccounting.Infrastructure/Persistence/
    Configurations/                      DepartmentConfiguration.cs, UserDepartmentConfiguration.cs
    Repositories/                        DepartmentRepository.cs (new); UserRepository.cs
    Migrations/                          AddDepartments
    AdminSeeder.cs
  ClubAccounting.Api/
    Departments/ (new)                   endpoints, problems, request and response types
    Authorization/                       requirement and handler for "admin or Department Accountant"
    Users/, Roles/                       extended
frontend/src/app/
  core/auth/                             current-user.ts, department-guard.ts (new), forbidden-interceptor.ts
  core/layout/side-menu.ts
  shared/ui/form-page/                   code-description.ts, code-description-fields.{ts,html,css} (new)
  shared/ui/list-page/                   read-only mode
  shared/ui/icons/app-icons.ts
  features/departments/ (new)            department.ts, department-api.ts, department-list, department-form,
                                         departments.routes.ts
  features/roles/, features/users/       extended
```

## Decisions

### Model

`Department` mirrors `Role` (`AuditableEntity`, normalized code and description, unique index on the normalized code). `UserDepartment` mirrors `UserRole`: unique `(UserId, DepartmentId)`, cascade from the user, restrict from the department, so the database also refuses a delete that races an assignment. `LookupEntity` is not used, as the request says.

`Role` gets `DepartmentAccountantCode`, `IsDepartmentAccountant` and `IsSystem` (either system role). Update and delete protection use `IsSystem`; the user rules keep `IsAdministrator`. The API builds the two protection titles from the role's normalized code, so an existing `deptacc` still reads `DEPTACC`; `DeleteRoleHandler` therefore returns a `RoleResult` carrying the role. A status value per system role was rejected: it grows with every system role.

`AdminSeeder` ensures both system roles through its existing `EnsureAsync`, which already tolerates a second instance. It keeps its name.

### Access

- Policy `AdministratorOrDepartmentAccountant`, with a handler that reads roles from the database like `AdministratorHandler`. The `/api/departments` group requires it; create, update and delete add the `Administrator` policy on top, so an accountant gets `403` before any handler runs.
- `DepartmentAccess.GetScopeAsync(userId)` returns a `DepartmentScope`: all departments for `ADMIN`, the assigned ids for `DEPTACC`, none otherwise. `ListDepartmentsHandler` passes it to the repository, which filters before search, count and paging; `GetDepartmentHandler` answers not found outside it.
- The scope holds ids rather than an `IQueryable` or a join in each repository, so Application stays free of EF Core and #8 and #10 can filter by `DepartmentId` with the same value. The id list of one user is small.

### Users

`departmentIds` is added to the create and update requests, to `UserData`/`UserInput` (distinct) and to `UserDetails`/`UserResponse`, including list items, because every returned user carries them. `UserDepartmentCheck` applies the three rules on field `departmentIds`: at least one with `DEPTACC` (`Choose at least one department.`), none without it (`Only users with the DEPTACC role can be assigned departments.`), all existing (`A chosen department does not exist.`).

`IUserRepository` saves departments together with roles: the existing `AddAsync` and `UpdateAsync` overloads that take role ids also take department ids, so both are stored in one transaction and the existing `UpdatedAt` touch covers a change of departments only. A separate department-assignment repository call was rejected because it would not be atomic. A department deleted during a save gives `UserSaveOutcome.UnknownDepartment`. Deactivate and reactivate are untouched.

### Shared code and fields

`RoleInput` becomes `Common/CodeDescriptionInput`, with the maximum lengths passed in. On the web, `code-description.ts` (lengths, value type, control factory) and `app-code-description-fields` (both fields, with a locked code and its hint as inputs) serve the role and department forms. They sit in `shared/ui/form-page/` because two features use them.

### Web

- `CurrentUser.load()` returns both flags (`isAdmin`, `isDepartmentAccountant`) and exposes both as signals. A new `departmentGuard` allows either; `adminGuard` also protects `departments/new` and `departments/:id`.
- The forbidden interceptor loads the roles again after forgetting them. Today the menu would otherwise drop to `Dashboard` even when the user still holds a role.
- `ListPage` gets a `readOnly` input (default false) that leaves out the `New` button, the actions column and the card actions. Making `newLink` and `editLink` optional was rejected: more combinations to handle for the same result. The header keeps its height without the button, as in the accountant design. The department list is read-only for non-administrators.
- `RoleSelect` becomes `ChipSelect` in `features/users/`, with a label input, used for both `Roles` and `Departments`. It stays in the feature because only the user form uses it.
- The user form loads all departments page by page, as it does roles; `features/` do not import each other, so `UserApi` calls `/api/departments` itself.
- The `Departments` field and its required check depend on whether `DEPTACC` is among the chosen roles. The control is revalidated when the roles change or load. A save without the role sends `[]`; while the role options are unknown, the stored ids are sent unchanged so a load failure never drops assignments.

## Risks / Trade-offs

- [An existing role coded `DEPTACC` becomes the system role] → Its holders need a department at their next save (stated in the proposal).
- [`IUserRepository` and `UserResponse` change shape] → The frontend ships from the same repository; test fakes are updated in the same tasks.
- [SQLite stands in for SQL Server] → The generated migration is reviewed by hand and checked for pending model changes; applying it to SQL Server stays unverified without credentials.

## Migration Plan

Apply `AddDepartments` with the database installer (or `dotnet ef database update`) before starting the new API; it only adds two tables. Startup then creates `DEPTACC`. To roll back, run the previous API version; the extra tables and the role are harmless to it, except that it lets `DEPTACC` be renamed or deleted.

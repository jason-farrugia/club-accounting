# Tasks

Paths: `Domain`, `Application`, `Infrastructure`, `Api` are `backend/src/ClubAccounting.*`; `app/` is `frontend/src/app/`. Run `dotnet` commands in `backend/`, `npm` commands in `frontend/`.

## 1. System role DEPTACC

- [x] 1.1 In `Domain` `Role`, add `DepartmentAccountantCode`, `IsDepartmentAccountant` and `IsSystem`; in `Application` `UpdateRoleHandler` and `DeleteRoleHandler`, protect system roles (delete returns a `RoleResult` with the role); in `Api` `RoleProblems`/`RoleEndpoints`, build the titles `The <code> role cannot be deleted.` and `The code of the <code> role cannot be changed.`. Verify with handler tests and `RoleEndpointTests`: delete, rename and case-only rename of `DEPTACC` give `409`, its description is saved, `ADMIN` behaves as before.
- [x] 1.2 In `Infrastructure` `AdminSeeder`, ensure `ADMIN` and `DEPTACC` (`Department Accountant`). Update `AdminSeedingTests` and role counts in other tests, and verify: empty and existing database get exactly one `DEPTACC` held by nobody; restart keeps an edited description; a lowercase existing `deptacc` is left as is; two competing instances both start with one of each role and one assignment.

## 2. Departments: data, access and API

- [x] 2.1 Move the checks of `Application/Roles/RoleInput.cs` to `Application/Common/CodeDescriptionInput.cs` (lengths as arguments) and use it in the role handlers; verify the existing role tests pass unchanged in their assertions.
- [x] 2.2 Add `Department` and `UserDepartment` to `Domain/Entities`, their configurations and `DbSet`s to `Infrastructure/Persistence` (unique normalized code, unique user-department pair, cascade from user, restrict from department). Verify with `SchemaTests` for both unique indexes and the restrict rule.
- [x] 2.3 Generate the migration `AddDepartments` with `dotnet tool restore` and `dotnet ef migrations add AddDepartments --project src/ClubAccounting.Infrastructure --startup-project src/ClubAccounting.Api`; verify it only creates the two tables with their indexes and foreign keys, and `dotnet ef migrations has-pending-model-changes` reports none.
- [x] 2.4 Add `Application/Departments/`: `IDepartmentRepository`, `DepartmentScope`, `DepartmentAccess`, the list, get, create, update and delete handlers with their result types; register them in `AddApplication`. Verify with `ClubAccounting.Application.Tests`: trimming and limits, empty and too long values, duplicate code in another case, missing and stale version, delete of an assigned department, scope for admin, accountant, both roles, neither and no assignments, and get outside the scope.
- [x] 2.5 Add `Infrastructure/Persistence/Repositories/DepartmentRepository.cs` (scope filter before search, count and paging; race outcomes as in `RoleRepository`) and register it; verify through the tests of 2.6.
- [x] 2.6 Add policy `AdministratorOrDepartmentAccountant` with requirement and handler in `Api/Authorization`, and `Api/Departments/` (endpoints, `DepartmentProblems`, request and response types); map them in `Program.cs`. Verify with `ClubAccounting.Api.Tests/Departments`: `201`/`200`/`204`/`404`, one-page and description-search lists with `totalCount`, `400` for bad list parameters and input, `409` titles for duplicate, stale and assigned (also to a deactivated user), a deleted code is reusable, `401` without token, `403` for neither role and for accountant writes with nothing changed, accountant list counts and `404` for other departments, admin with both roles sees all, and assignment or role changes apply to the same token.

## 3. Department assignments on users

- [x] 3.1 Add `departmentIds` through `Application/Users` (`UserData`, `UserInput`, `UserDetails`, new `UserDepartmentCheck`, create, update, get and list handlers, `UserSaveOutcome.UnknownDepartment`), with `IDepartmentRepository` lookups. Verify with handler tests: the three messages on field `departmentIds`, duplicates ignored, and removing the role with no departments clears them; update the test fakes.
- [x] 3.2 In `Infrastructure` `UserRepository`, store department assignments in the same save as roles on add and update; in `Api/Users`, add `departmentIds` to the requests and `UserResponse`. Verify with `UserEndpointTests`: assign two and read back (get and list), replace the set, a departments-only change makes the old version stale, deactivate and reactivate keep them, unknown department stores nothing, role removal frees the department for deletion.

## 4. Web: shared parts, roles and access

- [x] 4.1 Add `app/shared/ui/form-page/code-description.ts` and `code-description-fields.{ts,html,css}` with a spec; use them in `features/roles/role-form`. Verify the existing role form specs still pass and the fields keep their layout.
- [x] 4.2 Treat `DEPTACC` as a system role in `features/roles`: no delete action in `role-list`, code read-only in `role-form` with `The code of the DEPTACC role cannot be changed.`; verify with specs for `DEPTACC`, `ADMIN` and an ordinary role.
- [x] 4.3 Make `app/core/auth/current-user.ts` answer `isAdmin` and `isDepartmentAccountant`, adapt `admin-guard`, add `department-guard.ts`, and reload the roles in `forbidden-interceptor.ts` after forgetting them. Verify with their specs: each role combination, failed load means neither, and after a `403` the menu flags match the current roles.
- [x] 4.4 Add the `departments` icon (the building of the approved design) to `APP_ICON_PATHS` and the `Departments` entry after `Users` in `core/layout/side-menu.ts`; verify with layout specs for admin, accountant, both and neither, including highlighting on a sub-page.
- [x] 4.5 Add the `readOnly` input to `app/shared/ui/list-page` (no `New`, no actions column, no card actions; header height kept); verify in `list-page.spec.ts` for table and phone cards, with search, sort and paging still working.

## 5. Web: department screens

- [x] 5.1 Add `app/features/departments/` `department.ts`, `department-api.ts` and `department-list.{ts,html}` as in the approved "Departments", accountant view, confirm delete, delete refused and phone designs. Verify with specs: columns, search label `Search departments`, default sort by code, dialog texts, banner with the API title, reload after delete, and no `New` or row actions for an accountant.
- [x] 5.2 Add `department-form.{ts,html,css}` (titles `New department`/`Edit department`, not-found state) using the shared fields; verify with specs for create, edit with version, field messages including the duplicate code, the stale message and not found.
- [x] 5.3 Add `departments.routes.ts` and the lazy `departments` route in `app.routes.ts` with `departmentGuard`, and `adminGuard` on `new` and `:id`; verify in `app.routes.spec.ts` for admin, accountant and neither, including reload.

## 6. Web: departments on the user form

- [x] 6.1 Rename `features/users/role-select` to `chip-select` with a label input and an error for a client-side required message; verify the existing user form specs for roles and locked `ADMIN` pass.
- [x] 6.2 Add `departmentIds` to `features/users` `user.ts` and `user-api.ts`, with loading of all departments page by page; verify in `user-api.spec.ts` with more than 100 departments.
- [x] 6.3 Show `Departments` below `Roles` in `user-form` while `DEPTACC` is chosen, as in "User form - departments". Verify with specs: appears and disappears with the role, stored departments as chips showing the code, `Choose at least one department.` with nothing sent, server message on the field, `[]` sent after removing the role, stored ids kept when the role options fail to load.

## 7. Integration checks

- [x] 7.1 Verify `dotnet build` and `dotnet test` in `backend/` succeed without SQL Server and without warnings.
- [x] 7.2 Verify `npm run lint`, `npm test` and `npm run build` in `frontend/` succeed.
- [x] 7.3 In a browser with a stub API (see the project learnings), compare the eight approved screens, including phone width, with the built ones; leave out the `Account types` and `Accounts` entries and keep the person icon instead of initials.

# Proposal

## Why

Club Accounting has no accounting departments, and no way to give a user access to only some of them. Accounts (#8), account types (#9) and bank accounts (#10) build on departments and on that access rule.

## What Changes

- Administrators can list, search, create, edit and delete departments (code and description) through the API and new `/departments` screens. A department with assigned users cannot be deleted.
- A second system role, `DEPTACC` (Department Accountant), is created on startup when missing. Like `ADMIN` it cannot be deleted or renamed.
- On the user form and user API an administrator assigns one or more departments to a user with `DEPTACC`. Other users cannot have departments, and removing the role removes them.
- A Department Accountant sees only their assigned departments, read-only. Other non-administrators have no access. Changes apply on the next request.
- The menu gains `Departments`, and lists can be shown read-only.

Not included: account types (#9); accounts and refusing to delete a department with accounts (#8); bank accounts and the matching refusal (#10); view-only assignment for users without `DEPTACC`; departments in the users list. The `Account types` and `Accounts` menu entries in the approved drawings belong to #9 and #8 and are not built.

## Capabilities

### New Capabilities

- `department-management`: department data, rules, the maintenance API and deletion.
- `department-access`: who may see and change departments, and the scoping of a Department Accountant.
- `web-department-maintenance`: the department list and form screens, including the read-only view.

### Modified Capabilities

- `admin-account`: the `DEPTACC` role is seeded besides `ADMIN`.
- `role-management`: `DEPTACC` is protected like `ADMIN`.
- `user-management`: users carry department assignments tied to `DEPTACC`.
- `web-role-maintenance`: no delete action for `DEPTACC`, and its code is read-only.
- `web-user-maintenance`: the `Departments` field on the user form.
- `web-app-layout`: menu entries and page guards per role.
- `web-data-screens`: a list can be read-only.

## Impact

- API: new department endpoints; user create, get and update gain department ids.
- Database: a new migration adds departments and the user-department link. It is applied by the database installer, not by the API at startup.
- Frontend: new department screens; changes to the user form, role screens, menu, guards and shared list page.
- Depends on the user maintenance of #5, which is already in the code. No breaking change for existing users; anyone already holding a role coded `DEPTACC` needs a department the next time they are saved.

# Spec Delta

## ADDED Requirements

### Requirement: Read-only lists
A list SHALL be able to be read-only for a user: no `New` action and no row actions, on wide screens and on phone cards, while search, sorting and paging work as on other lists. This is an exception to the actions of the list page.

#### Scenario: Read-only user
- **WHEN** a list is shown read-only
- **THEN** records can be searched, sorted and paged, and no `New`, edit or delete action is offered

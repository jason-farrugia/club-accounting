# Spec Delta

## MODIFIED Requirements

### Requirement: List page
A list page SHALL show a title, a `New` action, a search box, a grid with sortable column headers, paging, and per row edit and delete actions as icons with accessible names. A record type SHALL be able to withhold an action for a row, offer another action depending on the row's state, and show cells that are not plain text, such as a picture or a badge.

#### Scenario: Acting on a row
- **WHEN** a list with records is shown
- **THEN** each row offers its permitted actions, each named for assistive technology

#### Scenario: Action depending on state
- **WHEN** a record type offers a different action for some rows
- **THEN** those rows show it, on wide screens and on phone cards

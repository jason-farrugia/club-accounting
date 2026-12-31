# web-data-screens Specification

## Purpose

Defines the behaviour every maintenance list and form page shares, so that each new kind of record is maintained the same way.

## Requirements

### Requirement: List page
A list page SHALL show a title, a `New` action, a search box, a grid with sortable column headers, paging, and per row edit and delete actions as icons with accessible names. A record type SHALL be able to withhold an action for a row, offer another action depending on the row's state, and show cells that are not plain text, such as a picture or a badge.

#### Scenario: Acting on a row
- **WHEN** a list with records is shown
- **THEN** each row offers its permitted actions, each named for assistive technology

#### Scenario: Action depending on state
- **WHEN** a record type offers a different action for some rows
- **THEN** those rows show it, on wide screens and on phone cards

### Requirement: Server-side search, sort and paging
Searching, sorting and paging SHALL be done by the server, the page showing only the records returned. Page sizes SHALL be 10, 25 and 50, default 10. A changed search, sort or page size SHALL return to the first page. A late answer to an earlier request MUST NOT replace a newer one.

#### Scenario: Sorting
- **WHEN** a user presses a sortable column header twice
- **THEN** the records are requested sorted by that column, ascending then descending

#### Scenario: Next page
- **WHEN** more records exist than the page size and the user moves to the next page
- **THEN** that page is requested and the range and total are shown

#### Scenario: Last record of a page deleted
- **WHEN** the only record on a later page is deleted
- **THEN** the previous page is shown

### Requirement: Empty and failed lists
When a search matches nothing, the list SHALL show a short "nothing found" message. When the records cannot be loaded, it SHALL show an error message instead of an empty result.

#### Scenario: No match
- **WHEN** a search finds no record
- **THEN** the "nothing found" message is shown

### Requirement: Form page
Creating and editing SHALL each be a separate page with its own address, with `Save` and `Cancel`. `Cancel` and a successful save SHALL return to the list; `Cancel` SHALL save nothing. While a save is running, `Save` SHALL NOT send another.

#### Scenario: Successful save
- **WHEN** a user saves a valid form
- **THEN** the list is shown and includes the saved values

#### Scenario: Cancel
- **WHEN** a user changes a field and presses `Cancel`
- **THEN** the list is shown and nothing was sent to be saved

### Requirement: Form errors
The form SHALL show a validation message at each invalid field and send nothing while any is invalid. Errors from the server SHALL be shown on the form, at the field concerned where there is one, keeping the entered values.

#### Scenario: Server refuses a save
- **WHEN** the server answers a save with a validation or conflict error
- **THEN** its message is shown, the form stays open and the entered values remain

### Requirement: Lists and forms on phones
Below 600 pixels wide, list rows SHALL be cards, sorting SHALL be done with a `Sort by` control that also sets the direction, and forms SHALL use one full-width column. Search, paging, `New`, edit and delete SHALL remain usable. Nothing SHALL scroll sideways down to 360 pixels. The page size choice MAY be left out, as in the approved design.

#### Scenario: List on a phone
- **WHEN** a list is shown 360 pixels wide
- **THEN** records appear as cards that can be searched, sorted, paged, edited and deleted without sideways scrolling

#### Scenario: Form on a phone
- **WHEN** a form is shown 360 pixels wide
- **THEN** its fields and buttons fit the width

### Requirement: Read-only lists
A list SHALL be able to be read-only for a user: no `New` action and no row actions, on wide screens and on phone cards, while search, sorting and paging work as on other lists. This is an exception to the actions of the list page.

#### Scenario: Read-only user
- **WHEN** a list is shown read-only
- **THEN** records can be searched, sorted and paged, and no `New`, edit or delete action is offered

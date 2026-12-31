# user-photo Specification

## Purpose

Defines the optional profile photo of a user: which files are accepted, how it is replaced and removed, and who may read it.

## Requirements

### Requirement: Photo is optional and stored in the database
A user SHALL have at most one photo, stored in the database. An administrator SHALL be able to upload, replace and remove it; uploading SHALL replace any earlier photo. Removing when there is none SHALL succeed. An unknown user SHALL get `404`.

#### Scenario: Upload and replace
- **WHEN** an administrator uploads a photo for a user who has one
- **THEN** reading the photo returns the new image

#### Scenario: Remove
- **WHEN** an administrator removes a user's photo
- **THEN** reading it answers `404`

### Requirement: Accepted photo files
Only a JPEG or PNG image of at most 2 MB (2,097,152 bytes) SHALL be accepted, judged by the file's content rather than its name or declared type. Anything else SHALL be refused with a `4xx` response and a readable message, keeping any stored photo.

#### Scenario: Other content with an image name
- **WHEN** a file that is not a JPEG or PNG is uploaded as `photo.png`
- **THEN** it is refused and nothing is stored

#### Scenario: Too large
- **WHEN** a JPEG larger than 2 MB is uploaded
- **THEN** it is refused and the stored photo is unchanged

### Requirement: Reading a photo
Reading a photo SHALL return the image with its image type, or `404` when the user has none. An administrator SHALL be able to read any user's photo and every signed-in user their own. Another user's photo SHALL get `403` without `ADMIN`, and a missing or invalid token `401`.

#### Scenario: Own photo without the role
- **WHEN** a user without `ADMIN` reads their own photo
- **THEN** the image is returned

#### Scenario: Someone else's photo without the role
- **WHEN** a user without `ADMIN` reads another user's photo
- **THEN** the response is `403`

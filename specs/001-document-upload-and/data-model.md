# Data Model: Document Upload and Management

## Document

- **Purpose**: Represents a work-related uploaded document and its searchable
  metadata.
- **Primary Key**: `DocumentId` (int)
- **Fields**:
  - `Title` (required)
  - `Description` (optional)
  - `Category` (required text value)
  - `OriginalFileName` (required)
  - `StoredFileName` (required generated value)
  - `FilePath` (required relative safe path)
  - `FileSizeBytes` (required)
  - `FileType` (required, max 255 characters)
  - `Tags` (optional serialized text)
  - `UploadDateUtc` (required)
  - `UploadedByUserId` (required FK to User)
  - `ProjectId` (optional FK to Project)
  - `IsDeleted` is not required for MVP because deletion is permanent
- **Relationships**:
  - Many documents can belong to one uploader
  - Many documents can optionally belong to one project
  - One document can have many shares
  - One document can have many activity records
  - One document can link to many tasks through TaskDocumentLink
- **Validation Rules**:
  - Title and category are required
  - File size must be <= 25 MB
  - File type must be in the supported allowlist
  - FilePath must be system-generated and unique

## DocumentShare

- **Purpose**: Grants explicit access to a document outside default ownership or
  project membership.
- **Primary Key**: `DocumentShareId` (int)
- **Fields**:
  - `DocumentId` (required FK)
  - `SharedWithUserId` (required FK to User)
  - `SharedByUserId` (required FK to User)
  - `SharedDateUtc` (required)
- **Relationships**:
  - Many shares can exist for one document
  - Many shares can target one recipient user
- **Validation Rules**:
  - Duplicate active shares for the same document and user should be prevented
  - Owner cannot share with a user who already has access through the same
    explicit share record

## DocumentActivity

- **Purpose**: Records auditable document actions.
- **Primary Key**: `DocumentActivityId` (int)
- **Fields**:
  - `DocumentId` (required FK)
  - `UserId` (required FK to User)
  - `ActivityType` (required text: Upload, Download, Preview, Delete, Share,
    MetadataUpdate, Replace)
  - `Details` (optional)
  - `OccurredAtUtc` (required)
- **Relationships**:
  - Many activity records can exist for one document
  - Many activity records can belong to one user

## TaskDocumentLink

- **Purpose**: Associates documents with tasks.
- **Primary Key**: `TaskDocumentLinkId` (int)
- **Fields**:
  - `TaskId` (required FK to TaskItem)
  - `DocumentId` (required FK to Document)
  - `LinkedByUserId` (required FK to User)
  - `LinkedDateUtc` (required)
- **Relationships**:
  - Many tasks can be linked to many documents through this table

## Authorization Rules Derived From Model

- Uploaders can manage documents they uploaded.
- Project managers can manage documents associated with projects they manage.
- Project members can access project documents associated with their project.
- Shared recipients can access documents explicitly shared with them.
- Administrators can access all documents for audit and support purposes.

## State Notes

- Upload flow: selected -> validated -> stored -> persisted -> visible
- Replace flow: current file validated replacement -> new content stored ->
  metadata updated -> old file removed
- Delete flow: authorization confirmed -> user confirms -> file removed ->
  metadata removed -> shared access ends -> activity logged
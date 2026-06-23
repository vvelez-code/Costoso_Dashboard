# Research: Document Upload and Management

## Decision 1: Use local filesystem storage behind an abstraction

- **Decision**: Store document content in a dedicated local folder outside
  `wwwroot` and access it through `IFileStorageService`.
- **Rationale**: This satisfies the training requirement for offline operation,
  keeps files off public static paths, and preserves a clean migration path to a
  future cloud storage provider.
- **Alternatives considered**:
  - Store files directly in `wwwroot`: rejected because it bypasses
    authorization-aware access control.
  - Store binary content in the relational database: rejected because it adds
    database bloat and complicates large-file handling for the training app.

## Decision 2: Use authorization-aware download and preview endpoints

- **Decision**: Expose dedicated server endpoints for document download and
  preview so access checks occur before file content is streamed.
- **Rationale**: Files stored outside `wwwroot` need an authorized retrieval
  path. Controller endpoints fit naturally with ASP.NET Core and allow content
  type handling for download versus inline preview.
- **Alternatives considered**:
  - Use direct file paths from the UI: rejected because it cannot enforce access
    control safely.
  - Inline all file bytes within Blazor component responses: rejected because it
    complicates large-file transfer and preview behavior.

## Decision 3: Model documents with integer keys and explicit linking entities

- **Decision**: Add `Document`, `DocumentShare`, `DocumentActivity`, and
  `TaskDocumentLink` entities using integer primary keys and text categories.
- **Rationale**: This aligns with the existing EF Core model style and supports
  ownership, project association, sharing, auditing, and future task
  integration.
- **Alternatives considered**:
  - Use GUID primary keys: rejected because stakeholder constraints require
    integer IDs for consistency.
  - Encode sharing and task links directly on `Document`: rejected because it
    would not scale cleanly to many-to-many relationships.

## Decision 4: Implement the MVP as a dedicated Documents page plus light integrations

- **Decision**: Deliver MVP through a new `Documents.razor` page, a reusable
  upload form component, and small integrations in navigation, dashboard, and
  project details.
- **Rationale**: This delivers an independently testable slice with minimal
  disruption to existing pages while still showing the feature inside the
  current dashboard experience.
- **Alternatives considered**:
  - Extend only existing pages without a dedicated documents page: rejected
    because users need a clear My Documents experience for P1.
  - Build a full API plus separate client-side document module: rejected because
    it adds unnecessary architecture for the training app.

## Decision 5: Handle file validation and persistence atomically in the service layer

- **Decision**: Validate file size and extension, generate a safe storage path,
  save the file, persist metadata, and log activity within a service-layer
  workflow that prevents incomplete visible records.
- **Rationale**: The stakeholder document explicitly calls for atomic upload
  behavior and secure path handling. The service layer already holds the
  project's authorization rules and is the right place to coordinate the
  workflow.
- **Alternatives considered**:
  - Validate only in the UI: rejected because server-side enforcement is
    required for security.
  - Save metadata before file content: rejected because it risks orphaned or
    inconsistent records on disk failures.
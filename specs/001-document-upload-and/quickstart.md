# Quickstart: Document Upload and Management

## Prerequisites

- .NET 8 SDK installed
- Project dependencies restored
- Local development database provider configured and available
- Writable local storage path for uploaded files

## Setup

1. Open the repository root.
2. Restore dependencies:

```powershell
dotnet restore
```

3. Build the solution:

```powershell
dotnet build
```

4. Run the application:

```powershell
dotnet run --project ContosoDashboard/ContosoDashboard.csproj
```

5. Open the local application URL shown in the terminal.

## MVP Validation Scenario

1. Sign in as Ni Kang.
2. Open the Documents page from the navigation menu.
3. Start an upload using a supported file under 25 MB.
4. Enter a title and choose a category.
5. Submit the upload.
6. Verify a progress indicator appears and the upload completes successfully.
7. Verify the uploaded document appears in My Documents with title, category,
   file size, upload date, and project information.
8. Open the document using preview or download and confirm the file is served.
9. Edit metadata for the same document and verify the list updates.
10. Delete the document and confirm it disappears from the list.

## Project Context Validation

1. Sign in as a project member.
2. Navigate to an existing project.
3. Verify project documents are visible only for authorized users.
4. Confirm unauthorized users cannot retrieve document files directly.

## Failure Validation

1. Attempt to upload an unsupported file type.
2. Attempt to upload a file larger than 25 MB.
3. Verify both scenarios return clear validation errors.

## Expected Outcomes

- Upload is atomic and leaves no partial visible document record on failure.
- Documents are not accessible through public static paths.
- Only authorized users can list, preview, download, edit, or delete documents.
- Dashboard and project integrations reflect current document data.
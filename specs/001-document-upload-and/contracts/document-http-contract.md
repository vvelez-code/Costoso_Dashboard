# Document HTTP Contract

## Purpose

Defines the server-side HTTP endpoints required to retrieve document content
securely from the Blazor Server application.

## Endpoints

### GET /documents/download/{documentId}

- **Authentication**: Required
- **Authorization**: User must be the uploader, an authorized project member,
  an explicit recipient, a project manager for the related project, or an
  administrator
- **Behavior**: Returns the file as an attachment download
- **Success Response**:
  - Status: `200 OK`
  - Content-Type: stored MIME type
  - Content-Disposition: attachment with original filename
- **Failure Responses**:
  - `404 Not Found` if the document does not exist or is not visible to the
    caller
  - `403 Forbidden` may be used when the application differentiates forbidden
    access from nonexistence

### GET /documents/preview/{documentId}

- **Authentication**: Required
- **Authorization**: Same rules as download
- **Behavior**: Streams previewable content inline for supported file types
  (PDF, JPEG, PNG)
- **Success Response**:
  - Status: `200 OK`
  - Content-Type: stored MIME type
  - Content-Disposition: inline
- **Failure Responses**:
  - `400 Bad Request` if preview is requested for an unsupported preview type
  - `404 Not Found` if the document does not exist or is not visible to the
    caller

## UI Contract Notes

- The primary MVP upload workflow is hosted in the Blazor `Documents.razor`
  experience rather than an external REST client.
- Upload results must return user-visible success or validation messaging inside
  the page.
- Document rows must expose preview or download actions only when the current
  user is authorized.
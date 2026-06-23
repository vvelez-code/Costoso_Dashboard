# Tasks: Document Upload and Management

**Input**: Design documents from `/specs/001-document-upload-and/`  
**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/document-http-contract.md

**Tests**: Manual validation is required through the quickstart scenarios and targeted build verification.

**Organization**: Tasks are grouped by user story to enable independent implementation and testing.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (e.g., US1, US2, US3)
- Include exact file paths in descriptions

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Prepare configuration and routing surfaces for document management.

- [ ] T001 Add document storage settings to ContosoDashboard/appsettings.json
- [ ] T002 Add document navigation entry to ContosoDashboard/Shared/NavMenu.razor
- [ ] T003 Add dashboard quick access placeholder for documents in ContosoDashboard/Pages/Index.razor

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Establish shared document storage, persistence, and dependency injection.

**⚠️ CRITICAL**: No user story work can begin until this phase is complete

- [ ] T004 Create document domain models in ContosoDashboard/Models/Document.cs, ContosoDashboard/Models/DocumentShare.cs, ContosoDashboard/Models/DocumentActivity.cs, and ContosoDashboard/Models/TaskDocumentLink.cs
- [ ] T005 Update ContosoDashboard/Data/ApplicationDbContext.cs with document DbSets, relationships, indexes, and seed-safe configuration
- [ ] T006 [P] Create storage abstraction in ContosoDashboard/Services/IFileStorageService.cs
- [ ] T007 [P] Create local file storage implementation in ContosoDashboard/Services/LocalFileStorageService.cs
- [ ] T008 Create document service contract in ContosoDashboard/Services/IDocumentService.cs
- [ ] T009 Configure document services, MVC controllers, and storage root registration in ContosoDashboard/Program.cs

**Checkpoint**: Foundation ready - user story implementation can now begin

---

## Phase 3: User Story 1 - Upload and manage my documents (Priority: P1) 🎯 MVP

**Goal**: Users can upload supported documents with metadata, view their own document list, preview or download authorized files, and delete uploaded content.

**Independent Test**: Sign in as Ni Kang, open Documents, upload a supported file under 25 MB with title and category, verify it appears in the list, preview or download it, then delete it successfully.

### Implementation for User Story 1

- [ ] T010 [P] [US1] Implement document service workflow and result models in ContosoDashboard/Services/DocumentService.cs
- [ ] T011 [US1] Register the document service implementation in ContosoDashboard/Program.cs
- [ ] T012 [P] [US1] Create reusable upload component in ContosoDashboard/Pages/Components/DocumentUploadForm.razor
- [ ] T013 [US1] Create My Documents page in ContosoDashboard/Pages/Documents.razor
- [ ] T014 [US1] Add secure file streaming endpoints in ContosoDashboard/Controllers/DocumentsController.cs
- [ ] T015 [US1] Wire document counts and recent document summary updates into ContosoDashboard/Pages/Index.razor and ContosoDashboard/Services/DashboardService.cs
- [ ] T016 [US1] Add metadata edit and delete actions to ContosoDashboard/Pages/Documents.razor
- [ ] T017 [US1] Log document upload, download, preview, update, and delete events in ContosoDashboard/Services/DocumentService.cs and ContosoDashboard/Controllers/DocumentsController.cs
- [ ] T018 [US1] Validate upload failures, unsupported types, and size-limit messaging in ContosoDashboard/Pages/Components/DocumentUploadForm.razor and ContosoDashboard/Services/DocumentService.cs
- [ ] T019 [US1] Ensure authorized preview and download links render correctly in ContosoDashboard/Pages/Documents.razor

**Checkpoint**: User Story 1 should be fully functional and testable independently

---

## Phase 4: User Story 2 - Find documents in context (Priority: P2)

**Goal**: Users can browse, filter, sort, and search their documents and view project documents in project context.

**Independent Test**: Open Documents with several uploaded files, sort and filter the list, search by metadata, then open a project and verify project documents are shown only to authorized members.

### Implementation for User Story 2

- [ ] T020 [US2] Add document query, sorting, filtering, and search support in ContosoDashboard/Services/IDocumentService.cs and ContosoDashboard/Services/DocumentService.cs
- [ ] T021 [US2] Extend ContosoDashboard/Pages/Documents.razor with sorting, filtering, and search UI
- [ ] T022 [US2] Add project document section to ContosoDashboard/Pages/ProjectDetails.razor
- [ ] T023 [US2] Enforce project-scoped visibility rules for document listings in ContosoDashboard/Services/DocumentService.cs

**Checkpoint**: User Stories 1 and 2 should work independently

---

## Phase 5: User Story 3 - Share documents and receive updates (Priority: P3)

**Goal**: Users can share documents and receive document-related notifications inside the dashboard.

**Independent Test**: Share a document with another user, verify the recipient receives a notification and can see the shared document in their shared list.

### Implementation for User Story 3

- [ ] T024 [US3] Add document sharing methods to ContosoDashboard/Services/IDocumentService.cs and ContosoDashboard/Services/DocumentService.cs
- [ ] T025 [US3] Create shared-documents view support in ContosoDashboard/Pages/Documents.razor
- [ ] T026 [US3] Generate document share and project document notifications in ContosoDashboard/Services/DocumentService.cs and ContosoDashboard/Services/NotificationService.cs
- [ ] T027 [US3] Add share actions to ContosoDashboard/Pages/Documents.razor

**Checkpoint**: All user stories should now be independently functional

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: Final hardening and end-to-end validation across document flows.

- [ ] T028 [P] Add document-specific styles and empty-state polish in ContosoDashboard/wwwroot/css/site.css
- [ ] T029 Review upload and retrieval authorization paths in ContosoDashboard/Services/DocumentService.cs and ContosoDashboard/Controllers/DocumentsController.cs
- [ ] T030 Run quickstart validation and build verification for the feature using specs/001-document-upload-and/quickstart.md

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies - can start immediately
- **Foundational (Phase 2)**: Depends on Setup completion - blocks all user stories
- **User Story 1 (Phase 3)**: Depends on Foundational completion
- **User Story 2 (Phase 4)**: Depends on Foundational completion and reuses User Story 1 document surfaces
- **User Story 3 (Phase 5)**: Depends on Foundational completion and benefits from User Story 1 document access flows
- **Polish (Phase 6)**: Depends on the desired user stories being complete

### User Story Dependencies

- **User Story 1 (P1)**: Can start immediately after Foundational completion
- **User Story 2 (P2)**: Can begin after Foundational completion but integrates best once User Story 1 list and retrieval surfaces exist
- **User Story 3 (P3)**: Can begin after Foundational completion but depends on the document model and notifications already being in place

### Parallel Opportunities

- T006 and T007 can run in parallel once the model shape is agreed
- T010 and T012 can run in parallel after the foundational contracts exist
- T020 and T022 can run in parallel during User Story 2
- T028 and T029 can run in parallel during Polish

---

## Parallel Example: User Story 1

```text
Task: T010 Implement document service workflow and result models in ContosoDashboard/Services/DocumentService.cs
Task: T012 Create reusable upload component in ContosoDashboard/Pages/Components/DocumentUploadForm.razor
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

**Phases**: Setup -> Foundational -> US1 only  
**Tasks**: T001 - T019  
**Estimated Time**: 6-8 hours for a developer familiar with ASP.NET Core and Blazor Server  
**Deliverable**: Users can upload, view, preview or download, edit metadata, and delete their own documents

### Incremental Delivery

1. Complete Phase 1 and Phase 2.
2. Complete User Story 1 and validate the core document workflow.
3. Add User Story 2 discovery and project-context capabilities.
4. Add User Story 3 sharing and notification capabilities.
5. Finish with cross-cutting polish and validation.

### Parallel Team Strategy

1. One developer completes foundational models and service registration.
2. A second developer can prepare UI components once contracts are stable.
3. After MVP, list/search and sharing work can proceed in parallel.

---

## Notes

- All tasks follow the required checklist format.
- MVP scope is explicitly limited to T001 - T019.
- Manual validation is the primary acceptance path for this training feature.
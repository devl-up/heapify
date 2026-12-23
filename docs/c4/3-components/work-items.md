# Level 3: Work items components

The work items of a project.

## Backend

```mermaid
flowchart TB
    spa["<b>Single-page app</b><br/>[Container: React]"]:::external

    subgraph backend["Backend [Container: ASP.NET Core]"]
        direction TB
        createWorkItemEndpoint["<b>Create work item endpoint</b><br/>[Component: POST<br/>/projects/:projectId/work-items]"]:::component
        getWorkItemsEndpoint["<b>Get work items endpoint</b><br/>[Component: GET<br/>/projects/:projectId/work-items]"]:::component
        permission["<b>Project permission handler</b><br/>[Component: Authorization handler]"]:::external
        createWorkItem["<b>Create work item</b><br/>[Component: Command]<br/>Adds a numbered work item<br/>in one transaction"]:::component
        getWorkItems["<b>Get work items</b><br/>[Component: Query]<br/>Pages a project's work items"]:::component
        reserveNumber["<b>Reserve next number</b><br/>[Component: Command]"]:::external
        dbContext["<b>Application DB context</b><br/>[Component: EF Core]"]:::external
    end

    spa -->|"Creates<br/>[JSON/HTTPS]"| createWorkItemEndpoint
    spa -->|"Lists<br/>[JSON/HTTPS]"| getWorkItemsEndpoint
    createWorkItemEndpoint -->|"Requires Write from"| permission
    getWorkItemsEndpoint -->|"Requires Read from"| permission
    createWorkItemEndpoint -->|"Runs"| createWorkItem
    getWorkItemsEndpoint -->|"Runs"| getWorkItems
    createWorkItem -->|"Gets a number from"| reserveNumber
    createWorkItem -->|"Saves with"| dbContext
    getWorkItems -->|"Queries"| dbContext

    classDef component fill:#85bbf0,stroke:#5d82a8,color:#000000
    classDef external fill:#6b6b6b,stroke:#4a4a4a,color:#ffffff
    classDef boundary fill:none,stroke:#808080,stroke-dasharray:5 5
    class backend boundary
```

| Component | Responsibility | Code | Specs |
| --- | --- | --- | --- |
| Create work item endpoint | Requires Write | [CreateWorkItemEndpoint.cs](../../../backend/src/Heapify.Presentation/WorkItems/Endpoints/CreateWorkItemEndpoint.cs) | [009](../../../specs/009-create-work-item/spec.md) |
| Get work items endpoint | Requires Read | [GetWorkItemsEndpoint.cs](../../../backend/src/Heapify.Presentation/WorkItems/Endpoints/GetWorkItemsEndpoint.cs) | [10](../../../specs/10-list-work-items/spec.md) |
| Create work item | Validates before reserving, and rolls back on failure, so no number is lost | [CreateWorkItem.cs](../../../backend/src/Heapify.Application/WorkItems/Commands/CreateWorkItem.cs) | [009](../../../specs/009-create-work-item/spec.md) |
| Get work items | Newest number first | [GetWorkItems.cs](../../../backend/src/Heapify.Application/WorkItems/Queries/GetWorkItems.cs) | [10](../../../specs/10-list-work-items/spec.md) |

## Single-page app

```mermaid
flowchart TB
    subgraph spa["Single-page app [Container: React]"]
        direction TB
        projectRoute["<b>Project route</b><br/>[Component: Layout route /projects/:id]"]:::external
        projectPage["<b>Project page</b><br/>[Component: Route /projects/:id]<br/>Paged table of work items<br/>and the project's actions"]:::component
        createWorkItemPage["<b>Create work item page</b><br/>[Component: Route<br/>/projects/:id/work-items/create]<br/>Title and description form"]:::component
        projectQueries["<b>Project queries</b><br/>[Component: TanStack Query]"]:::external
        workItemQueries["<b>Work item queries</b><br/>[Component: TanStack Query]<br/>Caches each page of the list"]:::component
        workItemApi["<b>Work item API module</b><br/>[Component: TypeScript]<br/>Calls the work item endpoints"]:::component
        apiClient["<b>API client</b><br/>[Component: axios]"]:::external
    end

    projectRoute -->|"Contains"| projectPage
    projectRoute -->|"Contains"| createWorkItemPage
    projectPage -->|"Checks the role in"| projectQueries
    createWorkItemPage -->|"Checks the role in"| projectQueries
    projectPage -->|"Reads the list from"| workItemQueries
    createWorkItemPage -->|"Refreshes the list in"| workItemQueries
    createWorkItemPage -->|"Creates with"| workItemApi
    workItemQueries -->|"Fetches with"| workItemApi
    workItemApi -->|"Sends requests with"| apiClient

    classDef component fill:#85bbf0,stroke:#5d82a8,color:#000000
    classDef external fill:#6b6b6b,stroke:#4a4a4a,color:#ffffff
    classDef boundary fill:none,stroke:#808080,stroke-dasharray:5 5
    class spa boundary
```

| Component | Responsibility | Code | Specs |
| --- | --- | --- | --- |
| Project page | Hides "Edit project" and "Add work item" from Viewers, and "Delete project" from everyone but Admins | [$projectId/index.tsx](../../../frontend/src/routes/_authenticated/projects/$projectId/index.tsx) | [008](../../../specs/008-view-project/spec.md), [009](../../../specs/009-create-work-item/spec.md), [10](../../../specs/10-list-work-items/spec.md), [11](../../../specs/11-edit-project/spec.md), [12](../../../specs/12-delete-project/spec.md) |
| Create work item page | Viewers see a message instead of the form | [work-items/create/index.tsx](../../../frontend/src/routes/_authenticated/projects/$projectId/work-items/create/index.tsx) | [009](../../../specs/009-create-work-item/spec.md), [10](../../../specs/10-list-work-items/spec.md) |
| Work item queries | Refetched only when invalidated | [queries.ts](../../../frontend/src/api/work-items/queries.ts) | [10](../../../specs/10-list-work-items/spec.md) |
| Work item API module | One function per work item endpoint | [api.ts](../../../frontend/src/api/work-items/api.ts) | [009](../../../specs/009-create-work-item/spec.md), [10](../../../specs/10-list-work-items/spec.md) |

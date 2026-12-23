# Level 3: Projects components

Projects, their members and their numbering.

## Backend

```mermaid
flowchart TB
    spa["<b>Single-page app</b><br/>[Container: React]"]:::external

    subgraph backend["Backend [Container: ASP.NET Core]"]
        direction TB
        createProjectEndpoint["<b>Create project endpoint</b><br/>[Component: POST /projects]"]:::component
        getProjectsEndpoint["<b>Get projects endpoint</b><br/>[Component: GET /projects]"]:::component
        getProjectEndpoint["<b>Get project endpoint</b><br/>[Component: GET /projects/:id]"]:::component
        updateProjectEndpoint["<b>Update project endpoint</b><br/>[Component: PUT /projects/:id]"]:::component
        deleteProjectEndpoint["<b>Delete project endpoint</b><br/>[Component: DELETE /projects/:id]"]:::component
        permission["<b>Project permission handler</b><br/>[Component: Authorization handler]"]:::external
        createProject["<b>Create project</b><br/>[Component: Command]<br/>Adds a project with<br/>its creator as Admin"]:::component
        getProjects["<b>Get projects</b><br/>[Component: Query]<br/>Pages the user's projects"]:::component
        getProject["<b>Get project</b><br/>[Component: Query]<br/>Returns a project<br/>and the user's role"]:::component
        updateProject["<b>Update project</b><br/>[Component: Command]<br/>Renames a project"]:::component
        deleteProject["<b>Delete project</b><br/>[Component: Command]<br/>Deletes a project; its members<br/>and work items cascade"]:::component
        createWorkItem["<b>Create work item</b><br/>[Component: Command]"]:::external
        reserveNumber["<b>Reserve next number</b><br/>[Component: Command]<br/>Takes the project's next<br/>item number"]:::component
        dbContext["<b>Application DB context</b><br/>[Component: EF Core]"]:::external
    end

    spa -->|"Creates<br/>[JSON/HTTPS]"| createProjectEndpoint
    spa -->|"Lists<br/>[JSON/HTTPS]"| getProjectsEndpoint
    spa -->|"Views<br/>[JSON/HTTPS]"| getProjectEndpoint
    spa -->|"Renames<br/>[JSON/HTTPS]"| updateProjectEndpoint
    spa -->|"Deletes<br/>[JSON/HTTPS]"| deleteProjectEndpoint
    getProjectEndpoint -->|"Requires Read from"| permission
    updateProjectEndpoint -->|"Requires Write from"| permission
    deleteProjectEndpoint -->|"Requires Manage from"| permission
    createProjectEndpoint -->|"Runs"| createProject
    getProjectsEndpoint -->|"Runs"| getProjects
    getProjectEndpoint -->|"Runs"| getProject
    updateProjectEndpoint -->|"Runs"| updateProject
    deleteProjectEndpoint -->|"Runs"| deleteProject
    createWorkItem -->|"Gets a number from"| reserveNumber
    createProject -->|"Saves with"| dbContext
    getProjects -->|"Queries"| dbContext
    getProject -->|"Queries"| dbContext
    updateProject -->|"Updates with"| dbContext
    deleteProject -->|"Deletes with"| dbContext
    reserveNumber -->|"Updates with"| dbContext

    classDef component fill:#85bbf0,stroke:#5d82a8,color:#000000
    classDef external fill:#6b6b6b,stroke:#4a4a4a,color:#ffffff
    classDef boundary fill:none,stroke:#808080,stroke-dasharray:5 5
    class backend boundary
```

| Component | Responsibility | Code | Specs |
| --- | --- | --- | --- |
| Create project endpoint | Any signed-in user | [CreateProjectEndpoint.cs](../../../backend/src/Heapify.Presentation/Projects/Endpoints/CreateProjectEndpoint.cs) | [006](../../../specs/006-create-project/spec.md) |
| Get projects endpoint | Any signed-in user; the query filters by membership | [GetProjectsEndpoint.cs](../../../backend/src/Heapify.Presentation/Projects/Endpoints/GetProjectsEndpoint.cs) | [007](../../../specs/007-list-projects/spec.md) |
| Get project endpoint | Requires Read | [GetProjectEndpoint.cs](../../../backend/src/Heapify.Presentation/Projects/Endpoints/GetProjectEndpoint.cs) | [008](../../../specs/008-view-project/spec.md) |
| Update project endpoint | Requires Write | [UpdateProjectEndpoint.cs](../../../backend/src/Heapify.Presentation/Projects/Endpoints/UpdateProjectEndpoint.cs) | [11](../../../specs/11-edit-project/spec.md) |
| Delete project endpoint | Requires Manage (Admins only); a project deleted concurrently is refused like a missing one | [DeleteProjectEndpoint.cs](../../../backend/src/Heapify.Presentation/Projects/Endpoints/DeleteProjectEndpoint.cs) | [12](../../../specs/12-delete-project/spec.md) |
| Create project | Trims and checks the name; adds the project and its Admin together | [CreateProject.cs](../../../backend/src/Heapify.Application/Projects/Commands/CreateProject.cs) | [006](../../../specs/006-create-project/spec.md), [009](../../../specs/009-create-work-item/spec.md), [11](../../../specs/11-edit-project/spec.md) |
| Get projects | Sorts by name, filtered by membership | [GetProjects.cs](../../../backend/src/Heapify.Application/Projects/Queries/GetProjects.cs) | [007](../../../specs/007-list-projects/spec.md) |
| Get project | Returns the name and the user's role | [GetProject.cs](../../../backend/src/Heapify.Application/Projects/Queries/GetProject.cs) | [008](../../../specs/008-view-project/spec.md), [009](../../../specs/009-create-work-item/spec.md) |
| Update project | A single update without a version check: the last save wins | [UpdateProject.cs](../../../backend/src/Heapify.Application/Projects/Commands/UpdateProject.cs) | [11](../../../specs/11-edit-project/spec.md), [12](../../../specs/12-delete-project/spec.md) |
| Delete project | One delete by id, returning false when nothing was deleted; the database cascades remove the members and work items | [DeleteProject.cs](../../../backend/src/Heapify.Application/Projects/Commands/DeleteProject.cs) | [12](../../../specs/12-delete-project/spec.md) |
| Reserve next number | An atomic update inside the caller's transaction, so numbers are never shared or skipped | [ReserveNextNumber.cs](../../../backend/src/Heapify.Application/Projects/Commands/ReserveNextNumber.cs) | [009](../../../specs/009-create-work-item/spec.md) |

## Single-page app

```mermaid
flowchart TB
    subgraph spa["Single-page app [Container: React]"]
        direction TB
        projectListPage["<b>Project list page</b><br/>[Component: Route /projects]<br/>Paged table of projects"]:::component
        createProjectPage["<b>Create project page</b><br/>[Component: Route /projects/create]<br/>Name form"]:::component
        projectRoute["<b>Project route</b><br/>[Component: Layout route /projects/:id]<br/>Loads the project for<br/>the pages inside it"]:::component
        editProjectPage["<b>Edit project page</b><br/>[Component: Route /projects/:id/edit]<br/>Name form"]:::component
        projectPage["<b>Project page</b><br/>[Component: Route /projects/:id]"]:::external
        deleteProjectDialog["<b>Delete project dialog</b><br/>[Component: React]<br/>Confirms, then deletes<br/>the project"]:::component
        breadcrumb["<b>Project breadcrumb</b><br/>[Component: React]<br/>Project name in the header"]:::component
        projectQueries["<b>Project queries</b><br/>[Component: TanStack Query]<br/>Caches the list<br/>and each project"]:::component
        projectApi["<b>Project API module</b><br/>[Component: TypeScript]<br/>Calls the project endpoints"]:::component
        workItemQueries["<b>Work item queries</b><br/>[Component: TanStack Query]"]:::external
        apiClient["<b>API client</b><br/>[Component: axios]"]:::external
    end

    projectListPage -->|"Reads the list from"| projectQueries
    projectRoute -->|"Loads the project from"| projectQueries
    breadcrumb -->|"Reads the project from"| projectQueries
    projectRoute -->|"Contains"| editProjectPage
    createProjectPage -->|"Refreshes the list in"| projectQueries
    editProjectPage -->|"Reads and refreshes"| projectQueries
    createProjectPage -->|"Creates with"| projectApi
    editProjectPage -->|"Renames with"| projectApi
    projectPage -->|"Shows Admins"| deleteProjectDialog
    deleteProjectDialog -->|"Refreshes the list and drops the project in"| projectQueries
    deleteProjectDialog -->|"Drops the project's work items in"| workItemQueries
    deleteProjectDialog -->|"Deletes with"| projectApi
    projectQueries -->|"Fetches with"| projectApi
    projectApi -->|"Sends requests with"| apiClient

    classDef component fill:#85bbf0,stroke:#5d82a8,color:#000000
    classDef external fill:#6b6b6b,stroke:#4a4a4a,color:#ffffff
    classDef boundary fill:none,stroke:#808080,stroke-dasharray:5 5
    class spa boundary
```

The project page itself (`/projects/:id`) lists work items, so it is described in [Work items](work-items.md).

| Component | Responsibility | Code | Specs |
| --- | --- | --- | --- |
| Project list page | Page and size are kept in the address | [projects/index.tsx](../../../frontend/src/routes/_authenticated/projects/index.tsx) | [007](../../../specs/007-list-projects/spec.md) |
| Create project page | Returns to the list after creating | [create/index.tsx](../../../frontend/src/routes/_authenticated/projects/create/index.tsx) | [006](../../../specs/006-create-project/spec.md), [11](../../../specs/11-edit-project/spec.md) |
| Project route | Shows one error for a missing project and for no access | [route.tsx](../../../frontend/src/routes/_authenticated/projects/$projectId/route.tsx) | [008](../../../specs/008-view-project/spec.md) |
| Edit project page | Viewers see a message instead of the form | [edit/index.tsx](../../../frontend/src/routes/_authenticated/projects/$projectId/edit/index.tsx) | [11](../../../specs/11-edit-project/spec.md) |
| Delete project dialog | Asks for confirmation (built on the alert-dialog UI component); on success goes to the list, on failure stays open with a message | [delete-project-dialog.tsx](../../../frontend/src/routes/_authenticated/projects/$projectId/-components/delete-project-dialog.tsx) | [12](../../../specs/12-delete-project/spec.md) |
| Project breadcrumb | Shown by the authenticated layout inside a project | [project-breadcrumb.tsx](../../../frontend/src/routes/-components/project-breadcrumb.tsx) | [008](../../../specs/008-view-project/spec.md) |
| Project queries | Refetched only when invalidated | [queries.ts](../../../frontend/src/api/projects/queries.ts) | [007](../../../specs/007-list-projects/spec.md), [008](../../../specs/008-view-project/spec.md) |
| Project API module | One function per project endpoint | [api.ts](../../../frontend/src/api/projects/api.ts) | [006](../../../specs/006-create-project/spec.md), [007](../../../specs/007-list-projects/spec.md), [008](../../../specs/008-view-project/spec.md), [11](../../../specs/11-edit-project/spec.md), [12](../../../specs/12-delete-project/spec.md) |

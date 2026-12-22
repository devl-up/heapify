export interface CreateProjectRequest {
  readonly name: string;
}

export interface UpdateProjectRequest {
  readonly name: string;
}

export interface GetProjectsRequest {
  readonly index: number;
  readonly size: number;
}

export interface GetProjectsResponse {
  readonly id: string;
  readonly name: string;
}

export type ProjectRole = "Viewer" | "Member" | "Admin";

export interface GetProjectResponse {
  readonly id: string;
  readonly name: string;
  readonly role: ProjectRole;
}

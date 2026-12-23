import apiClient from "../api-client";

import type { PaginatedResponse } from "../common/types";
import type {
  CreateProjectRequest,
  GetProjectResponse,
  GetProjectsRequest,
  GetProjectsResponse,
  UpdateProjectRequest,
} from "./types";

const url = "/api/v1/projects";

const getAll = async (params: GetProjectsRequest, signal?: AbortSignal) => {
  return await apiClient.get<PaginatedResponse<GetProjectsResponse>>(`${url}`, {
    params,
    signal,
  });
};

const get = async (projectId: string, signal?: AbortSignal) => {
  return await apiClient.get<GetProjectResponse>(`${url}/${projectId}`, { signal });
};

const create = async (request: CreateProjectRequest, signal?: AbortSignal) => {
  return await apiClient.post<void>(`${url}`, request, { signal });
};

const update = async (projectId: string, request: UpdateProjectRequest, signal?: AbortSignal) => {
  return await apiClient.put<void>(`${url}/${projectId}`, request, { signal });
};

const remove = async (projectId: string, signal?: AbortSignal) => {
  return await apiClient.delete<void>(`${url}/${projectId}`, { signal });
};

export const projectApi = {
  create,
  getAll,
  get,
  remove,
  update,
};

import apiClient from "../api-client";

import type { PaginatedResponse } from "../common/types";
import type {
  CreateWorkItemRequest,
  CreateWorkItemResponse,
  GetWorkItemsRequest,
  GetWorkItemsResponse,
} from "./types";

const url = (projectId: string) => `/api/v1/projects/${projectId}/work-items`;

const getAll = async (projectId: string, params: GetWorkItemsRequest, signal?: AbortSignal) => {
  return await apiClient.get<PaginatedResponse<GetWorkItemsResponse>>(url(projectId), {
    params,
    signal,
  });
};

const create = async (projectId: string, request: CreateWorkItemRequest, signal?: AbortSignal) => {
  return await apiClient.post<CreateWorkItemResponse>(url(projectId), request, { signal });
};

export const workItemApi = {
  create,
  getAll,
};

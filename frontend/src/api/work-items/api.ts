import apiClient from "../api-client";

import type { CreateWorkItemRequest, CreateWorkItemResponse } from "./types";

const url = (projectId: string) => `/api/v1/projects/${projectId}/work-items`;

const create = async (projectId: string, request: CreateWorkItemRequest, signal?: AbortSignal) => {
  return await apiClient.post<CreateWorkItemResponse>(url(projectId), request, { signal });
};

export const workItemApi = {
  create,
};

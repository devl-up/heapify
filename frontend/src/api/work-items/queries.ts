import { queryOptions } from "@tanstack/react-query";
import { workItemApi } from "./api";

import type { PaginatedResponse } from "../common/types";
import type { GetWorkItemsRequest, GetWorkItemsResponse } from "./types";

export const getWorkItemsKey = (projectId: string) => ["work-items", projectId] as const;

export const getWorkItemsOptions = (projectId: string, request: GetWorkItemsRequest) => {
  return queryOptions<PaginatedResponse<GetWorkItemsResponse>>({
    queryKey: [...getWorkItemsKey(projectId), request],
    queryFn: async ({ signal }) => {
      const response = await workItemApi.getAll(projectId, request, signal);
      return response.data;
    },
    refetchOnMount: false,
  });
};

export interface CreateWorkItemRequest {
  readonly title: string;
  readonly description?: string;
}

export interface CreateWorkItemResponse {
  readonly id: string;
  readonly number: number;
}

export interface GetWorkItemsRequest {
  readonly index: number;
  readonly size: number;
}

export interface GetWorkItemsResponse {
  readonly id: string;
  readonly number: number;
  readonly title: string;
}

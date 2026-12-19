export interface CreateWorkItemRequest {
  readonly title: string;
  readonly description?: string;
}

export interface CreateWorkItemResponse {
  readonly id: string;
  readonly number: number;
}

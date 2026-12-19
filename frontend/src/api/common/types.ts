export interface PaginatedResponse<T> {
  readonly items: T[];
  readonly totalCount: number;
}

export interface ValidationProblem {
  readonly title?: string;
  readonly status?: number;
  readonly errors?: Readonly<Record<string, readonly string[]>>;
}

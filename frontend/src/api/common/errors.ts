import axios from "axios";

import type { ValidationProblem } from "./types";

/** Flattens the field messages of a server validation problem; empty for any other error. */
export const getValidationMessages = (error: unknown): string[] => {
  if (!axios.isAxiosError<ValidationProblem>(error)) {
    return [];
  }

  const errors = error.response?.data?.errors;
  return errors ? Object.values(errors).flat() : [];
};

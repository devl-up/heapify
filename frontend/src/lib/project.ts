import { z } from "zod";

// Mirrors backend ProjectConstants: keep both in sync.
export const PROJECT_NAME_MAX_LENGTH = 50;

// The server trims the name before checking its length, so the client does the same.
export const projectNameSchema = z
  .string()
  .trim()
  .min(1, { message: "Name is required" })
  .max(PROJECT_NAME_MAX_LENGTH, {
    message: `Name must be at most ${PROJECT_NAME_MAX_LENGTH} characters long`,
  });

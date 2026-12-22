import { z } from "zod";

// Mirrors backend PageConstants: keep both in sync.
export const DEFAULT_PAGE_INDEX = 0;
export const DEFAULT_PAGE_SIZE = 5;
export const INDEX_MIN_VALUE = 0;
export const PAGE_MIN_VALUE = 1;
export const PAGE_MAX_VALUE = 50;
export const INDEX_MAX_VALUE = Math.floor(2_147_483_647 / PAGE_MAX_VALUE);

// Invalid values in the address fall back to the defaults instead of failing the page.
// Each list picks its own default page size; the limits are shared.
export const createPageSchema = (defaultSize: number) =>
  z.object({
    index: z
      .int()
      .gte(INDEX_MIN_VALUE)
      .lte(INDEX_MAX_VALUE)
      .default(DEFAULT_PAGE_INDEX)
      .catch(DEFAULT_PAGE_INDEX),
    size: z.int().gte(PAGE_MIN_VALUE).lte(PAGE_MAX_VALUE).default(defaultSize).catch(defaultSize),
  });

export const pageSchema = createPageSchema(DEFAULT_PAGE_SIZE);

import {
  createPaginatedRowModel,
  createTableHook,
  metaHelper,
  rowPaginationFeature,
  tableFeatures,
} from "@tanstack/react-table";
import { DataTable, TextCell } from "@/components/ui/data-table";
import { Pagination } from "@/components/ui/pagination";

interface ColumnMeta {
  readonly width?: number;
}

export const features = tableFeatures({
  rowPaginationFeature,
  paginatedRowModel: createPaginatedRowModel(),
  columnMeta: metaHelper<ColumnMeta>(),
});

export const {
  useAppTable,
  createAppColumnHelper,
  useTableContext,
  useHeaderContext,
  useCellContext,
} = createTableHook({
  features,
  tableComponents: {
    DataTable,
    Pagination,
  },
  cellComponents: {
    TextCell,
  },
});

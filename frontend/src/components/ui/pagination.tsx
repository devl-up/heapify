import { ChevronLeft, ChevronRight } from "lucide-react";
import { Button } from "./button";
import { useTableContext } from "@/hooks/table";

const Pagination = () => {
  const context = useTableContext();

  return (
    <div className="flex items-center justify-between border p-2">
      <div>Total: {context.getRowCount()}</div>
      <div className="flex items-center gap-2">
        <div>
          Page: {context.state.pagination.pageIndex + 1} of {Math.max(1, context.getPageCount())}
        </div>
        <Button
          intent="icon"
          aria-label="Previous page"
          onClick={context.previousPage}
          disabled={!context.getCanPreviousPage()}
        >
          <ChevronLeft />
        </Button>
        <Button
          intent="icon"
          aria-label="Next page"
          onClick={context.nextPage}
          disabled={!context.getCanNextPage()}
        >
          <ChevronRight />
        </Button>
      </div>
    </div>
  );
};

export { Pagination };

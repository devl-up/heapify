import { useQuery } from "@tanstack/react-query";
import { createFileRoute } from "@tanstack/react-router";
import { Eye, Plus } from "lucide-react";
import { useMemo } from "react";
import z from "zod";
import { getWorkItemsOptions } from "@/api/work-items/queries";
import { ButtonLink } from "@/components/ui/button-link";
import { NavLink } from "@/components/ui/nav-link";
import { createAppColumnHelper, useAppTable } from "@/hooks/table";
import { onPaginationChange } from "@/lib/data-table";
import { pageSchema } from "@/lib/page";

import type { WorkItemsResponse } from "@/api/work-items/types";

const defaultData: Array<WorkItemsResponse> = [];
const searchSchema = z.object({ ...pageSchema.shape });
const columnHelper = createAppColumnHelper<WorkItemsResponse>();

export const Route = createFileRoute("/_authenticated/projects/$projectId/")({
  component: RouteComponent,
  validateSearch: searchSchema,
  loaderDeps: ({ search }) => ({ index: search.index, size: search.size }),
  context: (context) => ({
    getWorkItemsOptions: getWorkItemsOptions(context.params.projectId, {
      index: context.deps.index,
      size: context.deps.size,
    }),
  }),
  loader: async ({ context }) => {
    await context.queryClient.query(context.getWorkItemsOptions);
  },
});

function RouteComponent() {
  const { index, size } = Route.useSearch();
  const navigate = Route.useNavigate();
  const params = Route.useParams();
  const { getWorkItemsOptions } = Route.useRouteContext();

  const workItemsQuery = useQuery(getWorkItemsOptions);

  const columns = useMemo(
    () =>
      columnHelper.columns([
        columnHelper.accessor("number", {
          header: "#",
          cell: ({ cell }) => <cell.TextCell />,
        }),
        columnHelper.accessor("title", {
          header: "Title",
          cell: ({ cell }) => <cell.TextCell />,
        }),
        columnHelper.display({
          id: "actions",
          cell: (info) => {
            const workItem = info.row.original;
            return (
              <NavLink
                to="/projects/$projectId/work-items/$workItemNumber"
                params={{
                  projectId: params.projectId,
                  workItemNumber: workItem.number.toString(),
                }}
                intent="icon"
              >
                <Eye aria-hidden="true" />
                <span className="sr-only">View work item {workItem.number}</span>
              </NavLink>
            );
          },
          meta: { width: 56 },
        }),
      ]),
    [params.projectId],
  );

  const table = useAppTable({
    key: "work-items-table",
    manualPagination: true,
    columns,
    data: workItemsQuery.data?.items ?? defaultData,
    rowCount: workItemsQuery.data?.totalCount ?? 0,
    state: { pagination: { pageIndex: index, pageSize: size } },
    onPaginationChange: async (updater) => await onPaginationChange(updater, index, size, navigate),
  });

  return (
    <div className="flex flex-col gap-4">
      <div className="flex items-center justify-between">
        <h1 className="text-2xl">Work Items</h1>
        <ButtonLink
          to="/projects/$projectId/work-items/create"
          params={{ projectId: params.projectId }}
        >
          <Plus />
          Create Work Item
        </ButtonLink>
      </div>
      <table.AppTable>
        <table.DataTable />
      </table.AppTable>
    </div>
  );
}

import { useQuery } from "@tanstack/react-query";
import { createFileRoute } from "@tanstack/react-router";
import { Pencil, Plus } from "lucide-react";
import { useMemo } from "react";
import { z } from "zod";
import { DeleteProjectDialog } from "./-components/delete-project-dialog";
import { getWorkItemsOptions } from "@/api/work-items/queries";
import { ButtonLink } from "@/components/ui/button-link";
import { createAppColumnHelper, useAppTable } from "@/hooks/table";
import { onPaginationChange } from "@/lib/data-table";
import { createPageSchema } from "@/lib/page";

import type { GetWorkItemsResponse } from "@/api/work-items/types";

const DEFAULT_WORK_ITEMS_PAGE_SIZE = 10;

const defaultData: Array<GetWorkItemsResponse> = [];
const searchSchema = z.object({ ...createPageSchema(DEFAULT_WORK_ITEMS_PAGE_SIZE).shape });
const columnHelper = createAppColumnHelper<GetWorkItemsResponse>();

export const Route = createFileRoute("/_authenticated/projects/$projectId/")({
  component: RouteComponent,
  validateSearch: searchSchema,
  loaderDeps: ({ search }) => ({ index: search.index, size: search.size }),
  context: ({ params, deps }) => ({
    getWorkItemsOptions: getWorkItemsOptions(params.projectId, deps),
  }),
  loader: async ({ context }) => {
    await context.queryClient.query(context.getWorkItemsOptions);
  },
});

function RouteComponent() {
  const { projectId } = Route.useParams();
  const { index, size } = Route.useSearch();
  const navigate = Route.useNavigate();
  const { getProjectOptions, getWorkItemsOptions } = Route.useRouteContext();
  const projectQuery = useQuery(getProjectOptions);
  const workItemsQuery = useQuery(getWorkItemsOptions);

  const columns = useMemo(
    () =>
      columnHelper.columns([
        columnHelper.accessor("number", {
          header: "Number",
          cell: ({ cell }) => <span>#{cell.getValue()}</span>,
          meta: { width: 96 },
        }),
        columnHelper.accessor("title", {
          header: "Title",
          // Titles are shown in full; long words break so they can't overflow the fixed table.
          cell: ({ cell }) => <span className="wrap-break-word">{cell.getValue()}</span>,
        }),
      ]),
    [],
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

  if (!projectQuery.data || !workItemsQuery.data) {
    return null;
  }

  return (
    <div className="flex flex-col gap-4">
      {/* Viewers have read-only access, so they are not offered the actions. */}
      {projectQuery.data.role !== "Viewer" && (
        <div className="flex items-center justify-end gap-2">
          <ButtonLink to="/projects/$projectId/edit" params={{ projectId }}>
            <Pencil />
            Edit project
          </ButtonLink>
          <ButtonLink to="/projects/$projectId/work-items/create" params={{ projectId }}>
            <Plus />
            Add work item
          </ButtonLink>
          {/* Deleting removes the project for everyone, so only Admins are offered it. */}
          {projectQuery.data.role === "Admin" && (
            <DeleteProjectDialog projectId={projectId} projectName={projectQuery.data.name} />
          )}
        </div>
      )}
      {workItemsQuery.data.totalCount === 0 ? (
        <p>No work items yet</p>
      ) : (
        <table.AppTable>
          <table.DataTable />
        </table.AppTable>
      )}
    </div>
  );
}

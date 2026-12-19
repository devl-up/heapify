import { useQuery } from "@tanstack/react-query";
import { createFileRoute } from "@tanstack/react-router";
import { Eye, Plus } from "lucide-react";
import { useMemo } from "react";
import { z } from "zod";
import { getProjectsOptions } from "@/api/projects/queries";
import { ButtonLink } from "@/components/ui/button-link";
import { NavLink } from "@/components/ui/nav-link";
import { createAppColumnHelper, useAppTable } from "@/hooks/table";
import { onPaginationChange } from "@/lib/data-table";
import { pageSchema } from "@/lib/page";

import type { GetProjectsResponse } from "@/api/projects/types";

const defaultData: Array<GetProjectsResponse> = [];
const searchSchema = z.object({ ...pageSchema.shape });
const columnHelper = createAppColumnHelper<GetProjectsResponse>();

export const Route = createFileRoute("/_authenticated/projects/")({
  component: RouteComponent,
  validateSearch: searchSchema,
  loaderDeps: ({ search }) => ({ index: search.index, size: search.size }),
  context: ({ deps }) => ({
    getProjectsOptions: getProjectsOptions(deps),
  }),
  loader: async ({ context }) => {
    await context.queryClient.query(context.getProjectsOptions);
  },
});

function RouteComponent() {
  const { index, size } = Route.useSearch();
  const navigate = Route.useNavigate();
  const { getProjectsOptions } = Route.useRouteContext();
  const projectsQuery = useQuery(getProjectsOptions);

  const columns = useMemo(
    () =>
      columnHelper.columns([
        columnHelper.accessor("name", {
          header: "Name",
          cell: ({ cell }) => <cell.TextCell />,
        }),
        columnHelper.display({
          id: "actions",
          cell: (info) => {
            const project = info.row.original;
            return (
              <NavLink to="/projects/$projectId" params={{ projectId: project.id }} intent="icon">
                <Eye aria-hidden="true" />
                <span className="sr-only">View project {project.name}</span>
              </NavLink>
            );
          },
          meta: { width: 56 },
        }),
      ]),
    [],
  );

  const table = useAppTable({
    key: "projects-table",
    manualPagination: true,
    columns,
    data: projectsQuery.data?.items ?? defaultData,
    rowCount: projectsQuery.data?.totalCount ?? 0,
    state: { pagination: { pageIndex: index, pageSize: size } },
    onPaginationChange: async (updater) => await onPaginationChange(updater, index, size, navigate),
  });

  return (
    <div className="flex flex-col gap-4">
      <div className="flex items-center justify-between">
        <h1 className="text-2xl">Projects</h1>
        <ButtonLink to="/projects/create">
          <Plus />
          Create Project
        </ButtonLink>
      </div>
      <table.AppTable>
        <table.DataTable />
      </table.AppTable>
    </div>
  );
}

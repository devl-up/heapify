import { useQuery } from "@tanstack/react-query";
import { createFileRoute } from "@tanstack/react-router";
import { Pencil, Plus } from "lucide-react";
import { ButtonLink } from "@/components/ui/button-link";

export const Route = createFileRoute("/_authenticated/projects/$projectId/")({
  component: RouteComponent,
});

function RouteComponent() {
  const { projectId } = Route.useParams();
  const { getProjectOptions } = Route.useRouteContext();
  const projectQuery = useQuery(getProjectOptions);

  // Viewers have read-only access, so they are not offered the actions.
  if (!projectQuery.data || projectQuery.data.role === "Viewer") {
    return null;
  }

  return (
    <div className="flex flex-col gap-4">
      <div className="flex items-center justify-end gap-2">
        <ButtonLink to="/projects/$projectId/edit" params={{ projectId }}>
          <Pencil />
          Edit project
        </ButtonLink>
        <ButtonLink to="/projects/$projectId/work-items/create" params={{ projectId }}>
          <Plus />
          Add work item
        </ButtonLink>
      </div>
    </div>
  );
}

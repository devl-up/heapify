import { useQuery } from "@tanstack/react-query";
import { createFileRoute } from "@tanstack/react-router";
import { Plus } from "lucide-react";
import { ButtonLink } from "@/components/ui/button-link";

export const Route = createFileRoute("/_authenticated/projects/$projectId/")({
  component: RouteComponent,
});

function RouteComponent() {
  const { projectId } = Route.useParams();
  const { getProjectOptions } = Route.useRouteContext();
  const projectQuery = useQuery(getProjectOptions);

  // Viewers have read-only access, so they are not offered the action.
  if (!projectQuery.data || projectQuery.data.role === "Viewer") {
    return null;
  }

  return (
    <div className="flex flex-col gap-4">
      <div className="flex items-center justify-end">
        <ButtonLink to="/projects/$projectId/work-items/create" params={{ projectId }}>
          <Plus />
          Add work item
        </ButtonLink>
      </div>
    </div>
  );
}

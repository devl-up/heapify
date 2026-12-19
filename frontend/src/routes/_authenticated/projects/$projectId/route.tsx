import { createFileRoute, Outlet } from "@tanstack/react-router";
import { ChevronLeft } from "lucide-react";
import { getProjectOptions } from "@/api/projects/queries";
import { Alert } from "@/components/ui/alert";
import { NavLink } from "@/components/ui/nav-link";

export const Route = createFileRoute("/_authenticated/projects/$projectId")({
  component: Outlet,
  context: (context) => ({
    getProjectOptions: getProjectOptions(context.params.projectId),
  }),
  loader: async ({ context }) => {
    await context.queryClient.query(context.getProjectOptions);
  },
  errorComponent: ProjectErrorComponent,
});

// The server answers the same for a missing project and one the user can't access.
function ProjectErrorComponent() {
  return (
    <div className="flex flex-col gap-4">
      <NavLink to="/projects">
        <ChevronLeft /> Back
      </NavLink>
      <Alert intent="error">Project not found or no access</Alert>
    </div>
  );
}

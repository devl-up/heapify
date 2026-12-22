import { revalidateLogic } from "@tanstack/react-form";
import { useMutation, useQuery } from "@tanstack/react-query";
import { createFileRoute } from "@tanstack/react-router";
import { ChevronLeft } from "lucide-react";
import { z } from "zod";
import { projectApi } from "@/api/projects/api";
import { getProjectKey, getProjectsKey } from "@/api/projects/queries";
import { Alert } from "@/components/ui/alert";
import { NavLink } from "@/components/ui/nav-link";
import { useAppForm } from "@/hooks/form";
import { projectNameSchema } from "@/lib/project";

import type { UpdateProjectRequest } from "@/api/projects/types";

const schema = z.object({
  name: projectNameSchema,
});

export const Route = createFileRoute("/_authenticated/projects/$projectId/edit/")({
  component: RouteComponent,
});

function RouteComponent() {
  const { projectId } = Route.useParams();
  const navigate = Route.useNavigate();
  const { getProjectOptions } = Route.useRouteContext();
  const projectQuery = useQuery(getProjectOptions);

  const updateMutation = useMutation({
    mutationKey: ["update-project"],
    mutationFn: (request: UpdateProjectRequest) => projectApi.update(projectId, request),
    onSuccess: async (_data, _variables, _result, context) => {
      // Both queries use refetchOnMount: false, so they must be invalidated to show the new name.
      await context.client.invalidateQueries({ queryKey: getProjectKey(projectId) });
      await context.client.invalidateQueries({ queryKey: getProjectsKey });
      await navigate({ to: "/projects/$projectId", params: { projectId } });
    },
  });

  const form = useAppForm({
    defaultValues: {
      // The parent route's loader has already loaded the project.
      name: projectQuery.data?.name ?? "",
    },
    validationLogic: revalidateLogic({
      mode: "submit",
      modeAfterSubmission: "change",
    }),
    validators: {
      onDynamic: schema,
    },
    onSubmit: async ({ value }) => {
      const data = schema.parse(value);
      // The failure is shown through updateMutation.isError; awaiting keeps the form submitting until it settles.
      await updateMutation.mutateAsync(data).catch(() => undefined);
    },
  });

  const backLink = (
    <NavLink to="/projects/$projectId" params={{ projectId }}>
      <ChevronLeft /> Back
    </NavLink>
  );

  if (!projectQuery.data) {
    return null;
  }

  if (projectQuery.data.role === "Viewer") {
    return (
      <div className="flex flex-col gap-4">
        {backLink}
        <Alert intent="error">You can't edit this project</Alert>
      </div>
    );
  }

  return (
    <div className="flex flex-col gap-4">
      {backLink}
      <h1 className="text-2xl">Edit Project</h1>
      <form
        className="flex w-64 flex-col gap-4"
        onSubmit={async (e) => {
          e.preventDefault();
          await form.handleSubmit();
        }}
      >
        <form.AppField name="name">
          {(field) => <field.TextField label="Name" type="text" />}
        </form.AppField>
        {updateMutation.isError && <Alert intent="error">Project update failed</Alert>}
        <div>
          <form.AppForm>
            <form.SubmitButton label="Save" />
          </form.AppForm>
        </div>
      </form>
    </div>
  );
}

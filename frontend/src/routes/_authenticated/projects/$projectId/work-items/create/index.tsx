import { revalidateLogic } from "@tanstack/react-form";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { createFileRoute } from "@tanstack/react-router";
import { ChevronLeft } from "lucide-react";
import { z } from "zod";
import { workItemApi } from "@/api/work-items/api";
import { getWorkItemsKey } from "@/api/work-items/queries";
import { Alert } from "@/components/ui/alert";
import { NavLink } from "@/components/ui/nav-link";
import { useAppForm } from "@/hooks/form";

import type { CreateWorkItemRequest } from "@/api/work-items/types";

// Mirrors the server rules: both values are trimmed before their length is checked.
const schema = z.object({
  title: z
    .string()
    .trim()
    .min(1, { message: "Title is required" })
    .max(200, { message: "Title must be at most 200 characters long" }),
  description: z
    .string()
    .trim()
    .max(10000, { message: "Description must be at most 10,000 characters long" }),
});

export const Route = createFileRoute("/_authenticated/projects/$projectId/work-items/create/")({
  component: RouteComponent,
});

function RouteComponent() {
  const { projectId } = Route.useParams();
  const navigate = Route.useNavigate();
  const { getProjectOptions } = Route.useRouteContext();
  const projectQuery = useQuery(getProjectOptions);
  const queryClient = useQueryClient();

  const createMutation = useMutation({
    mutationKey: ["create-work-item"],
    mutationFn: (request: CreateWorkItemRequest) => workItemApi.create(projectId, request),
    onSuccess: async () => {
      // Lists are not refetched on mount: refetch every cached page now, so the project page shows the new item.
      await queryClient.invalidateQueries({
        queryKey: getWorkItemsKey(projectId),
        refetchType: "all",
      });
      await navigate({ to: "/projects/$projectId", params: { projectId } });
    },
  });

  const form = useAppForm({
    defaultValues: {
      title: "",
      description: "",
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
      // The failure is shown through createMutation.isError; awaiting keeps the form submitting until it settles.
      await createMutation.mutateAsync(data).catch(() => undefined);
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
        <Alert intent="error">You can't add work items to this project</Alert>
      </div>
    );
  }

  return (
    <div className="flex flex-col gap-4">
      {backLink}
      <h1 className="text-2xl">Add Work Item</h1>
      <form
        className="flex w-96 flex-col gap-4"
        onSubmit={async (e) => {
          e.preventDefault();
          await form.handleSubmit();
        }}
      >
        <form.AppField name="title">
          {(field) => <field.TextField label="Title" type="text" />}
        </form.AppField>
        <form.AppField name="description">
          {(field) => <field.TextAreaField label="Description" />}
        </form.AppField>
        {createMutation.isError && <Alert intent="error">Work item creation failed</Alert>}
        <div>
          <form.AppForm>
            <form.SubmitButton label="Save" />
          </form.AppForm>
        </div>
      </form>
    </div>
  );
}

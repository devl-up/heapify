import { useMutation } from "@tanstack/react-query";
import { useNavigate } from "@tanstack/react-router";
import { Trash2 } from "lucide-react";
import { projectApi } from "@/api/projects/api";
import { getProjectKey, getProjectsKey } from "@/api/projects/queries";
import { getWorkItemsKey } from "@/api/work-items/queries";
import { Alert } from "@/components/ui/alert";
import {
  AlertDialog,
  AlertDialogClose,
  AlertDialogDescription,
  AlertDialogPopup,
  AlertDialogTitle,
  AlertDialogTrigger,
} from "@/components/ui/alert-dialog";
import { Button } from "@/components/ui/button";

type DeleteProjectDialogProps = {
  projectId: string;
  projectName: string;
};

const DeleteProjectDialog = ({ projectId, projectName }: DeleteProjectDialogProps) => {
  const navigate = useNavigate();

  const deleteMutation = useMutation({
    mutationKey: ["delete-project"],
    mutationFn: () => projectApi.remove(projectId),
    onSuccess: async (_data, _variables, _result, context) => {
      await context.client.invalidateQueries({ queryKey: getProjectsKey });
      await navigate({ to: "/projects" });
      // Removed only after leaving: the project page would otherwise refetch the deleted project
      // and briefly show its error page.
      context.client.removeQueries({ queryKey: getProjectKey(projectId) });
      context.client.removeQueries({ queryKey: getWorkItemsKey(projectId) });
    },
  });

  return (
    <AlertDialog
      onOpenChange={(open) => {
        // A failure from an earlier attempt isn't shown again when the dialog is reopened.
        if (open) {
          deleteMutation.reset();
        }
      }}
    >
      <AlertDialogTrigger render={<Button intent="danger" />}>
        <Trash2 />
        Delete project
      </AlertDialogTrigger>
      <AlertDialogPopup>
        <AlertDialogTitle>Delete project</AlertDialogTitle>
        <AlertDialogDescription className="wrap-break-word">
          Delete "{projectName}"? Its work items will be deleted too. This cannot be undone.
        </AlertDialogDescription>
        {deleteMutation.isError && <Alert intent="error">Project deletion failed</Alert>}
        <div className="flex justify-end gap-2">
          <AlertDialogClose render={<Button intent="ghost" />}>Cancel</AlertDialogClose>
          <Button
            intent="danger"
            disabled={deleteMutation.isPending}
            onClick={() => deleteMutation.mutate()}
          >
            Delete
          </Button>
        </div>
      </AlertDialogPopup>
    </AlertDialog>
  );
};

export { DeleteProjectDialog };

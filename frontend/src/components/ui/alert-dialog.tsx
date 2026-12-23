import { AlertDialog as BaseAlertDialog } from "@base-ui/react/alert-dialog";
import { alertDialogBackdropVariants, alertDialogPopupVariants } from "./alert-dialog.styles";
import { cn } from "@/lib/utils";

import type { ComponentProps } from "react";

type AlertDialogProps = ComponentProps<typeof BaseAlertDialog.Root>;

const AlertDialog = (props: AlertDialogProps) => {
  return <BaseAlertDialog.Root {...props} />;
};

type AlertDialogTriggerProps = ComponentProps<typeof BaseAlertDialog.Trigger>;

const AlertDialogTrigger = (props: AlertDialogTriggerProps) => {
  return <BaseAlertDialog.Trigger {...props} />;
};

type AlertDialogPopupProps = ComponentProps<typeof BaseAlertDialog.Popup>;

// Renders the portal and the backdrop with the popup, so callers only place the content.
const AlertDialogPopup = ({ className, children, ...props }: AlertDialogPopupProps) => {
  return (
    <BaseAlertDialog.Portal>
      <BaseAlertDialog.Backdrop className={alertDialogBackdropVariants()} />
      <BaseAlertDialog.Popup {...props} className={cn(alertDialogPopupVariants(), className)}>
        {children}
      </BaseAlertDialog.Popup>
    </BaseAlertDialog.Portal>
  );
};

type AlertDialogTitleProps = ComponentProps<typeof BaseAlertDialog.Title>;

const AlertDialogTitle = ({ className, ...props }: AlertDialogTitleProps) => {
  return <BaseAlertDialog.Title {...props} className={cn("text-lg font-medium", className)} />;
};

type AlertDialogDescriptionProps = ComponentProps<typeof BaseAlertDialog.Description>;

const AlertDialogDescription = ({ className, ...props }: AlertDialogDescriptionProps) => {
  return <BaseAlertDialog.Description {...props} className={cn("text-sm", className)} />;
};

type AlertDialogCloseProps = ComponentProps<typeof BaseAlertDialog.Close>;

const AlertDialogClose = (props: AlertDialogCloseProps) => {
  return <BaseAlertDialog.Close {...props} />;
};

export {
  AlertDialog,
  AlertDialogClose,
  AlertDialogDescription,
  AlertDialogPopup,
  AlertDialogTitle,
  AlertDialogTrigger,
};

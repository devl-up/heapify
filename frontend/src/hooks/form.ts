import { createFormHook } from "@tanstack/react-form";
import { SubmitButton, TextAreaField, TextField } from "@/components/ui/form";
import { fieldContext, formContext } from "@/lib/form";

const { useAppForm } = createFormHook({
  fieldContext,
  formContext,
  fieldComponents: {
    TextField,
    TextAreaField,
  },
  formComponents: {
    SubmitButton,
  },
});

export { useAppForm };

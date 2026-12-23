import { cva } from "class-variance-authority";

const alertDialogBackdropVariants = cva(
  "fixed inset-0 bg-black/40 transition-opacity data-ending-style:opacity-0 data-starting-style:opacity-0",
);

const alertDialogPopupVariants = cva(
  "fixed top-1/2 left-1/2 flex w-96 max-w-[calc(100vw-2rem)] -translate-x-1/2 -translate-y-1/2 flex-col gap-4 rounded-md border bg-background p-4 text-foreground shadow-lg transition-all data-ending-style:scale-95 data-ending-style:opacity-0 data-starting-style:scale-95 data-starting-style:opacity-0",
);

export { alertDialogBackdropVariants, alertDialogPopupVariants };

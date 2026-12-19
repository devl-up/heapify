import type { PaginationState, Updater } from "@tanstack/react-table";

const onPaginationChange = async (
  updater: Updater<PaginationState>,
  index: number,
  size: number,
  navigate: (options: { search: { index: number; size: number } }) => Promise<void>,
) => {
  const newPage =
    updater instanceof Function ? updater({ pageIndex: index, pageSize: size }) : updater;

  await navigate({
    search: {
      index: newPage.pageIndex,
      size: newPage.pageSize,
    },
  });
};

export { onPaginationChange };

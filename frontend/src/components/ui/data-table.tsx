import { useTanStackTableDevtools } from "@tanstack/react-table-devtools";
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import { useCellContext, useTableContext } from "@/hooks/table";

const TextCell = () => {
  const cell = useCellContext<string>();
  return <span>{cell.getValue()}</span>;
};

const DataTable = () => {
  const table = useTableContext();
  useTanStackTableDevtools(table);

  return (
    <div className="flex flex-col gap-4">
      <Table>
        <TableHead>
          {table.getHeaderGroups().map((headerGroup) => (
            <TableRow key={headerGroup.id}>
              {headerGroup.headers.map((h) => (
                <table.AppHeader header={h} key={h.id}>
                  {(header) => {
                    const width = header.column.columnDef.meta?.width;

                    return (
                      <TableHeader style={width !== undefined ? { width: width } : undefined}>
                        {header.isPlaceholder ? null : <table.FlexRender header={header} />}
                      </TableHeader>
                    );
                  }}
                </table.AppHeader>
              ))}
            </TableRow>
          ))}
        </TableHead>
        <TableBody>
          {table.getRowModel().rows.map((row) => (
            <TableRow key={row.id}>
              {row.getAllCells().map((c) => (
                <table.AppCell cell={c} key={c.id}>
                  {(cell) => (
                    <TableCell key={cell.id}>
                      <table.FlexRender cell={cell} />
                    </TableCell>
                  )}
                </table.AppCell>
              ))}
            </TableRow>
          ))}
        </TableBody>
      </Table>
      <table.Pagination />
    </div>
  );
};

export { DataTable, TextCell };

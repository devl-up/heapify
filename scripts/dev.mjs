// Runs this checkout's backend and frontend together, so several worktrees can run the app at once.
// The frontend listens on PORT (default 5173); the backend takes any free port, which the frontend proxies to.
import { spawn } from "node:child_process";
import { once } from "node:events";
import { createServer } from "node:net";
import path from "node:path";

const root = path.resolve(import.meta.dirname, "..");
const frontend = path.join(root, "frontend");

async function findFreePort() {
  const server = createServer().listen(0, "127.0.0.1");
  await once(server, "listening");
  const { port } = server.address();
  server.close();
  await once(server, "close");
  return port;
}

const backendPort = await findFreePort();
console.log(`Backend: https://localhost:${backendPort} (Swagger UI at /swagger)`);

const children = [
  spawn(
    "dotnet",
    [
      "run",
      "--project",
      path.join(root, "backend/src/Heapify.Presentation"),
      "--launch-profile",
      "https",
      "--",
      "--urls",
      `https://localhost:${backendPort}`,
    ],
    { cwd: root, stdio: "inherit" },
  ),
  spawn(process.execPath, [path.join(frontend, "node_modules/vite/bin/vite.js")], {
    cwd: frontend,
    stdio: "inherit",
    env: { ...process.env, BACKEND_PORT: String(backendPort) },
  }),
];

// When either one stops, stop the other too.
function stop(code) {
  for (const child of children) child.kill();
  process.exitCode ??= code;
}

for (const child of children) {
  child.on("error", (error) => {
    console.error(error);
    stop(1);
  });
  child.on("exit", (code) => stop(code ?? 1));
}

process.on("SIGINT", () => stop(0));
process.on("SIGTERM", () => stop(0));

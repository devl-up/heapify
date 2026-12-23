// Stop hook: when a feature's validation has just passed, asks Claude to run the c4-modeler agent,
// which updates docs/c4. The SDD workflow doesn't know about it: this only reads the artifacts it leaves.
// It asks once per version of validation.md, and any error lets the session stop normally.

import { execFileSync } from "node:child_process";
import { createHash } from "node:crypto";
import { existsSync, readdirSync, readFileSync, writeFileSync } from "node:fs";
import { join } from "node:path";

const git = (cwd, ...args) =>
  execFileSync("git", args, { cwd, encoding: "utf8", stdio: ["ignore", "pipe", "ignore"] });

const read = (path) => (existsSync(path) ? normalize(readFileSync(path, "utf8")) : "");
const normalize = (text) => text.replaceAll("\r\n", "\n");

// Matches the header line, e.g. "- **Status:** Pass".
const hasStatus = (text, status) =>
  new RegExp(`^[-*\\s]*Status:[*\\s]*${status}\\b`, "m").test(text);

const mergedVersion = (root, path) => {
  try {
    return normalize(git(root, "show", `origin/main:${path}`));
  } catch {
    return null; // not on origin/main yet
  }
};

const findRequest = (input) => {
  if (input.stop_hook_active || input.permission_mode === "plan") return null;

  // The hook's cwd follows the session into a worktree; CLAUDE_PROJECT_DIR doesn't.
  const root = git(input.cwd, "rev-parse", "--show-toplevel").trim();
  const number = /^feature\/(\d+)-/.exec(git(root, "branch", "--show-current").trim())?.[1];
  if (!number) return null;

  const folder = readdirSync(join(root, "specs")).find((name) => name.startsWith(`${number}-`));
  if (!folder) return null;

  const validation = read(join(root, "specs", folder, "validation.md"));
  const task = read(join(root, "specs", folder, "task.md"));
  if (!hasStatus(validation, "Pass") || !hasStatus(task, "Done")) return null;
  if (mergedVersion(root, `specs/${folder}/validation.md`) === validation) return null;

  // Each worktree has its own git directory, so the marker is per feature and never committed.
  const marker = join(git(root, "rev-parse", "--absolute-git-dir").trim(), "c4-modeler-requested");
  const hash = createHash("sha256").update(`${folder}\n${validation}`).digest("hex");
  if (read(marker) === hash) return null;
  writeFileSync(marker, hash);

  return (
    `specs/${folder} has passed validation, so the C4 model needs updating. ` +
    `Run the c4-modeler agent (Agent tool, subagent_type "c4-modeler") on specs/${folder} in ${root}, ` +
    "then tell the user in a line or two what changed in docs/c4. Don't commit. " +
    "This is separate from the SDD workflow: don't change any spec artifact for it. " +
    "If the agent can't run, say so and stop."
  );
};

try {
  const reason = findRequest(JSON.parse(readFileSync(0, "utf8")));
  if (reason) console.log(JSON.stringify({ decision: "block", reason }));
} catch {
  // Never get in the way of a session.
}

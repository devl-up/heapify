# C4 model

The architecture of Heapify as it is now, following the [C4 model](https://c4model.com): each level zooms into the one above.

| Level | Diagram | Shows |
| --- | --- | --- |
| 1 | [Context](1-context.md) | Who uses Heapify, and what it depends on |
| 2 | [Containers](2-containers.md) | The parts that run: SPA, backend, database |
| 3 | [Shared components](3-components/shared.md) | What every feature area relies on |
| 3 | [Auth](3-components/auth.md) | Accounts, sessions and request forgery protection |
| 3 | [Projects](3-components/projects.md) | Projects and their members |
| 3 | [Work items](3-components/work-items.md) | The work items of a project |

Level 4 (code) is left out: the code itself is the better source.

## How it's kept up to date

The `c4-modeler` agent (`.claude/agents/c4-modeler.md`) maintains these files. A Claude Code `Stop` hook (`.claude/hooks/c4-after-validation.mjs`) asks for it when a feature branch has a newly passed validation, so the update joins the feature's pull request. Run it by hand with "run c4-modeler on `<number>`".

The code decides what is drawn. The **Specs** column of each component table links to the specs that introduced or changed the component.

If two features change the same diagram and conflict, keep either side and run the agent again for the other one.

## Notation

```mermaid
flowchart LR
    person["<b>Person</b>"]:::person
    system["<b>Software system</b>"]:::system
    container["<b>Container</b>"]:::container
    component["<b>Component</b>"]:::component
    external["<b>Described elsewhere</b>"]:::external

    classDef person fill:#08427b,stroke:#052e56,color:#ffffff
    classDef system fill:#1168bd,stroke:#0b4884,color:#ffffff
    classDef container fill:#2f74b5,stroke:#1f5588,color:#ffffff
    classDef component fill:#85bbf0,stroke:#5d82a8,color:#000000
    classDef external fill:#6b6b6b,stroke:#4a4a4a,color:#ffffff
    classDef boundary fill:none,stroke:#808080,stroke-dasharray:5 5
```

An arrow points from the element that starts the interaction to the one it uses. Grey elements belong to another container or area and are described in its own file.

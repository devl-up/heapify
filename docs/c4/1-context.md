# Level 1: System context

```mermaid
flowchart TB
    visitor["<b>Visitor</b><br/>[Person]<br/>Has no session yet"]:::person
    user["<b>User</b><br/>[Person]<br/>Admin, Member or Viewer<br/>in each of their projects"]:::person
    heapify["<b>Heapify</b><br/>[Software System]<br/>Manages projects<br/>and their work items"]:::system

    visitor -->|"Registers and signs in<br/>[HTTPS]"| heapify
    user -->|"Manages projects and work items<br/>[HTTPS]"| heapify

    classDef person fill:#08427b,stroke:#052e56,color:#ffffff
    classDef system fill:#1168bd,stroke:#0b4884,color:#ffffff
```

Heapify depends on no external system: accounts, sessions and data are all its own.

Roles are per project, not global. Whoever creates a project becomes its Admin.

| Role | Can do in the project |
| --- | --- |
| Admin | Everything |
| Member | Read and write |
| Viewer | Read |

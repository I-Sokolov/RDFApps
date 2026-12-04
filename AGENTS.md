# Instructions for AI agents

## Behavior

- **Never edit code and never run builds, tests or other commands that modify the working tree unless the user explicitly asks for it.**
- Do not infer implicit requests. A bug report, error message, failing test, question or discussion is NOT a request to change anything. Only an explicit instruction (e.g. "fix it", "apply", "make the change") authorizes edits. When in doubt, ask.
- Before proposing any change, analyze the problem and describe the proposed fix (what, where, why, side effects).
- Ask the user for confirmation before applying changes. Read-only investigation (reading files, searching) is always fine.
- Do not commit or push unless explicitly requested.
- User can modify files, always use check state before edit


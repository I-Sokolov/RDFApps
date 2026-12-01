# ifcEngineMCP

> Status: design proposal. No implementation yet.

An [MCP](https://modelcontextprotocol.io) (Model Context Protocol) server that gives AI clients tools to read and analyze STEP-family files (IFC, AP*, CIS/2) using ifcEngine. Cross-platform by design (Windows first; Linux/macOS, Android/iOS as design targets).

## Goals and scenarios

1. **Embedded HTTP server in ifcViewer.** Copilot, Claude Desktop and other clients connect to a running viewer and work with its current model.
2. **Standalone STDIO server.** Clients work with files without starting the viewer. An optional `--attach` mode is a thin stdio-to-HTTP proxy to a running viewer, for stdio-only clients.
3. **Chat window in ifcViewer.** To be designed. Uses the same tools in-process.

Non-goals: IFC editor replacement, cloud hosting. The first version supports tools only (no resources, prompts or OAuth).

## Toolsets

- **Model**: `open_model`, `close_model`, `save_model`, `list_entity_types`, `find_instances(type, filter)`, `get_properties(id)`, `get_spatial_tree`, `get_bbox`.
- **Validation**: `run_ids_check` (based on IDSChecker), `validate_model`.
- **Viewer** (embedded only, registered only when the host provides a viewer bridge): `viewer_get_selection`, `viewer_select`, `viewer_zoom_to`, ...
- **Low-level** (later, off by default): `engine_*` wrappers generated from the ifcEngine headers by a Python script (whitelist + annotations, simple signatures only).

Results are paginated and size-limited to protect the client's context.

## Architecture

Static library `ifcEngineMCP.lib`:

| Component | Purpose |
|---|---|
| `ifcEngineMCP.h` | Public API: create/configure server, start/stop, register viewer bridge, in-process `HandleRequest(json)` |
| `Protocol` | JSON-RPC 2.0 and MCP methods (initialize, tools/list, tools/call, ping, notifications, cancel) |
| `Transport/stdio`, `Transport/http` | Streamable HTTP (localhost) and stdio; transports only exchange JSON strings |
| `Json` | Pack/unpack and tool schema builder |
| `Tool registry` | Name, description, JSON schema, handler |
| `Toolsets` | Model, Validation, Viewer implementations |
| `Model manager` | Open models, handles, paths, file access policy |
| `Executor` | Marshals calls to the host thread (UI thread in the viewer) |
| `Viewer bridge` | Interface to select/zoom/get selection/current model |
| `Errors/Logging` | Uniform errors; logs to stderr/file (stdout is reserved for stdio protocol) |

Executable `ifcEngineMCP.exe`: `--stdio`, `--http <port>`, `--attach`.
Dependencies flow: Toolsets -> ifcEngine API; Transport -> Protocol -> Registry.

## Third-party dependencies

- [nlohmann/json](https://github.com/nlohmann/json) (MIT, header-only)
- [cpp-httplib](https://github.com/yhirose/cpp-httplib) (MIT, header-only)
- ifcEngine
- Python 3 (code generator only)
- Test framework: Catch2 or doctest

Built with Visual Studio (`.vcxproj`); ifcEngine location is taken from the `RDF_ENGINE_*` environment variables as in the repository root README.

## Security considerations

- HTTP binds to `127.0.0.1` only; require a token and validate `Origin` (DNS rebinding protection).
- File access restricted to configured directories; optional read-only mode.
- Embedded server is off by default and enabled explicitly by the user.
- Tool inputs are validated; no arbitrary command or path execution.

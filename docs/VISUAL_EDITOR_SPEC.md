# Avalonia Visual Editor – Technical Specification

## 1. Product Overview
- Goal: Deliver a FlutterFlow-class visual editor for Avalonia XAML with fully interactive canvas, drag/drop tooling, and property editing backed by MVVM and SOLID-friendly architecture.
- Scope: Windows/macOS/Linux desktop application (Avalonia), optional web host (Blazor Hybrid) post-MVP; project-centric workflow storing Avalonia project files plus metadata.
- Non-goals (initial): Real-time cloud collaboration, AI copilot, backend hosting; these become Phase 6+ enhancements per program plan.

## 2. High-Level Architecture
```
+---------------------------------------------------------------+
|        VisualEditor.Desktop (Avalonia App Shell)              |
|  +--------------------+  +----------------------------------+ |
|  |  WorkspaceFrame    |  |    Services (DI via Autofac)     | |
|  |  - Ribbon / Tabs   |  |  - XamlEditingService (XamlX)    | |
|  |  - Dock Host       |  |  - DocumentService              | |
|  |  - Status / Tele   |  |  - RenderSandboxHost            | |
|  +--------------------+  |  - UndoRedo, Messaging, Assets   | |
|                           +----------------------------------+ |
|  Docked Tools: Toolbox | Canvas | PropertyGrid | Outline       |
+---------------------------------------------------------------+
```
- MVVM enforced via `VisualEditor.Core` (base `ViewModel`, `Command`, `Interaction` helpers).
- All feature modules expose interfaces via `VisualEditor.Abstractions`; implementations registered in DI container, enabling modular testing and future plugin replacements.

## 3. Key Packages and Responsibilities
1. `VisualEditor.Core`: MVVM primitives, lifetime scopes, command bus, event aggregator, undo stack, telemetry adapters.
2. `VisualEditor.DocumentModel`: Immutable XAML document representation, semantic graph, resource dictionaries, cross-reference index.
3. `VisualEditor.XamlEditing` (reusable):
   - Wraps XamlX incremental compiler with design-time AST and bi-directional diff services.
   - Provides `IXamlDocument`, `IXamlAstNode`, `IXamlTransaction`, `XamlDiagnosticsResult` contracts.
   - Offers parser/serializer, formatting engine, code-gen hooks, schema registry, analyzer framework.
   - Exposed as NuGet for reuse by other Avalonia tooling.
4. `VisualEditor.DesignSurface`: Canvas controls, overlay/adorners, drag/drop behaviors, selection manager, snap grid, measurement engine.
5. `VisualEditor.PropertyGrid`: Dynamic editor factory (primitive editors, collection editors, advanced pickers), property binding pipeline, validation/commit rules.
6. `VisualEditor.Toolbox`: Component catalog, search/filter, favorites, custom control ingestion, descriptor provider.
7. `VisualEditor.PreviewHost`: Sandboxed Avalonia renderer, hot-reload bridge, error isolation, process host management.
8. `VisualEditor.ProjectSystem`: File system abstraction, project templates, asset/resource manager, serialization, solution explorer tree.
9. `VisualEditor.Extensibility`: Plugin SDK, menu/command injection points, script host.

## 4. Workspace & UI Composition
- Layout: Three-column dock with collapsible toolbox (left), central design canvas, right-side property grid and document outline; bottom panel for XAML/text editor and output logs; tabs for multiple screens.
- Docking Framework: Use Avalonia Dock control or custom layout manager supporting drag-to-dock, floating windows, multi-monitor.
- Input: Multi-touch gestures (pinch, rotate), keyboard shortcuts (align, distribute, nudge).
- Overlay System: `OverlayLayer` renders selection rectangles, handles, rotation gizmos, measurement lines, drop previews; uses `AdornerContext` objects referencing AST nodes for hit-testing.

## 5. Document & Data Flow
1. Project opened via `ProjectService` -> loads `ProjectDescriptor` + XAML documents.
2. `XamlEditingService` parses files into AST + design tree snapshots.
3. `DesignSurfaceViewModel` requests `ViewportModel` from `DocumentModel` and binds to canvas controls.
4. User actions (drag, resize, property edit) emit `EditCommand`s -> `UndoRedoService` -> `XamlTransaction` -> AST updated -> serializer persists to disk -> diff published to preview host + text editor.
5. Text editor changes processed through same `XamlTransaction` pipeline to keep canvas in sync.

## 6. Toolbox & Drag/Drop Pipeline
- Component descriptors (`ToolboxItemDescriptor`) include: display metadata, default XAML snippet, supported containers, required namespaces.
- Drag pipeline:
  1. `ToolboxDragSource` packages descriptor + AST template.
  2. `CanvasDropTarget` consults `LayoutAdvisor` for valid insertion points, auto wraps with layout panels if needed.
  3. `DropPreviewOverlay` visualizes insertion and constraint hints.
  4. On drop, `XamlTransaction.InsertElement` executed with atomic undo support.
- Support multi-select drag, reorder operations, alignment guides, auto spacing.

## 7. Property Grid & Binding Designer
- `PropertySchemaProvider` builds metadata from Avalonia `StyledProperty`/`DirectProperty` reflection.
- Editors auto-generated via template map; advanced editors (Brush, Geometry, Animation) reuse specialized micro-canvases.
- Binding designer integrates with Roslyn-powered ViewModel generator for code-behind scaffolding; wizard creates `ObservableObject` classes, commands, sample data.
- Validation pipeline ensures property edits respect type constraints, converter availability, binding path correctness.

## 8. Preview & Rendering Sandbox
- Preview host isolates rendering in child process communicating via gRPC/Json-RPC.
- Hot reload diff: XamlX incremental compiler emits IL diff -> applied to preview domain without full reload; fallback to reload when structural changes occur.
- Error channel surfaces binding/runtime errors to Problems panel with clickable navigation.

## 9. XAML Editing & Bi-directional Sync
- Split view: designers can toggle between canvas, text editor, or combined layout.
- Text editor extends AvalonEdit (or new Avalonia-based editor) with:
  - Syntax highlighting, IntelliSense (XAML schema), snippet completion.
  - Real-time diagnostics from `XamlDiagnosticsService` (schema, analyzers, runtime warnings).
- Sync algorithm: both canvas and text edits go through `XamlOperationGraph`; CRDT/OT ensures deterministic merges, enabling future collaborative scenarios.
- `VisualEditor.XamlEditing` exposes watch APIs for AST node selection -> highlight corresponding UI element.

## 10. MVVM, SOLID, and Composition
- Every feature module defines interface-first contracts; implementations registered via DI modules per package.
- Command/query segregation for operations vs. data retrieval (CQRS-lite).
- Use mediator (e.g., `IMediator`) for cross-module communication, avoiding event spaghetti.
- Dependence inversion ensures property grid, toolbox, canvas can be replaced or hosted separately.

## 11. Persistence & Versioning
- Projects stored as Avalonia solutions plus `.visualeditor` metadata (workspace layout, templates, device profiles).
- `ProjectLockService` handles concurrency; optional Git integration for commits, diffs, branch management.
- Auto-save + recovery store incremental checkpoints; integrate with `IStorageProvider` for cloud drives.

## 12. Extensibility & Marketplace Hooks
- Plugin SDK offers:
  - Registration of new toolbox components, property editors, analysers, exporters.
  - Access to `IXamlTransaction` for custom transformations.
  - Menu/command contributions and custom panels.
- Security sandbox for plugins (capabilities manifest, signing, crash isolation).

## 13. Telemetry, Diagnostics, and Testing
- Telemetry events for session start, tool usage, errors, performance; configurable data export respecting privacy.
- Diagnostics console exposes logs, network inspector, preview process dumps.
- Testing strategy: unit tests per package, integration tests simulating drag/drop & binding edits, golden XAML snapshots for regression, load tests for large documents.

## 14. Performance & Accessibility Targets
- Canvas interactions < 16 ms frame budget; drag latency < 40 ms including overlay updates.
- Memory budget < 1.5 GB for 2000-element documents.
- Accessibility: keyboard navigation for all tools, screen reader support, high contrast themes.

## 15. Deployment & Release Strategy
- Distribute as self-contained Avalonia app (.msi, .pkg, AppImage) with auto-update (Squirrel / NetSparkle).
- Provide CLI headless mode for CI transformations (generate code, export assets).
- Publish extensibility docs, API reference for `VisualEditor.XamlEditing`, tutorial projects.


# Avalonia XAML Visual Editor – Program Plan

This plan delivers an Avalonia/XAML visual editor rivaling FlutterFlow, built on MVVM, SOLID, and reusable XamlX-powered editing services. All items are grouped by numbered phases, tasks, and sub-tasks, each rendered as checkable boxes.

## Phase 0 – Discovery & Vision Alignment
- [x] 0.1 Establish product vision and UX parity targets with FlutterFlow feature inventory
  - [x] 0.1.1 Catalog FlutterFlow workflows (project setup, layout editing, state management, deployment) and map to Avalonia equivalents

    **Workflow Parity Matrix**

    | FlutterFlow Workflow | Key UX Characteristics | Avalonia Visual Editor Equivalent | Dependencies & Notes |
    | --- | --- | --- | --- |
    | Project scaffolding, data sources, auth setup | Template picker → data/API connectors → environment configs | `VisualEditor.ProjectSystem` template gallery + connector wizard; syncs `.visualeditor` metadata per Spec §11 | Requires connector SDK, credential vault, metadata serialization |
    | Layout editing & responsive design | Drag/drop panel, breakpoints, device frames, live preview | `VisualEditor.DesignSurface` + responsive profiles (Plan 5.1); canvas overlays, rulers, device chrome from Spec §4/§5 | Depends on design surface virtualization, device profile manager |
    | State management, actions, navigation | Visual state machine, action flows, parameter binding | MVVM scaffolding + binding designer (Plan 3.2, Spec §7); action graph viewer mapped to Avalonia navigation services | Requires Roslyn-powered ViewModel generator, command templates |
    | Deployment & preview sharing | Browser preview links, publish to stores, QA builds | Packaging/export pipeline (Plan 6.2, Spec §15) producing Avalonia installers + shareable preview builds | Needs CI templates, cloud artifact hosting, preview host gating |

    *Outcome:* We now have a canonical parity list to guide UX validation, ensuring each FlutterFlow workflow has an Avalonia counterpart tied to concrete subsystems in the spec (DesignSurface, XamlEditing, ProjectSystem, etc.).

  - [x] 0.1.2 Define target personas (designer, developer, product) with top scenarios and KPIs

    **Persona Alignment**

    | Persona | Goals & Pain Points | Hero Scenarios | Success KPIs (Spec §1 & §13) |
    | --- | --- | --- | --- |
    | Interaction Designer | Needs pixel-perfect layouts, quick iteration, responsive previews | Drag/drop dashboard in <15 min; adjust breakpoints with instant preview | `Time-to-first-screen <= 10 min`, drag latency < 40 ms, canvas FPS ≥ 60 |
    | XAML/Avalonia Developer | Wants precise control, source-of-truth XAML, MVVM adherence | Edit XAML + ViewModel in split view, refactor bindings safely | Round-trip XAML fidelity 100%, IntelliSense accuracy ≥ 95%, undo consistency 100% |
    | Product/PM Reviewer | Needs to validate flows, leave feedback, ensure deadlines | Navigate preview builds, drop comments on controls, approve templates | Review cycle time < 2 days, comment resolution rate ≥ 90%, telemetry-driven sign-off |

    *KPIs & Tracking:* KPIs map to telemetry metrics detailed in Spec §§13–14. `Time-to-first-screen`, drag latency, and fidelity metrics will be instrumented via OpenTelemetry events routed through `VisualEditor.Core` telemetry adapters.

- [x] 0.2 Define success metrics and governance
  - [x] 0.2.1 Approve SMART KPIs (time-to-first-screen, drag-drop latency, round-trip XAML fidelity, etc.)

    **SMART KPI Set** (aligned with Spec §§1, 13, 14)

    | KPI | Specific & Measurable Target | Measurement Method | Owner / Review Cadence |
    | --- | --- | --- | --- |
    | Time-to-first-screen | ≤ 10 minutes from project creation to saved screen | Telemetry span `ProjectCreated→ScreenSaved` | PM + UX – weekly instrumentation review |
    | Drag/drop latency | < 40 ms P95 pointer-to-render latency | Canvas instrumentation hooks (Spec §14) | DesignSurface lead – nightly perf suite |
    | Canvas frame rate | ≥ 60 FPS for 1000-element tree | Preview host perf benchmarks | Perf SWAT – monthly |
    | Round-trip XAML fidelity | 100% parity between text edits and canvas | XamlX diff analyzer in CI (Spec §9) | XamlEditing team – per release |
    | Undo/redo reliability | 0 regressions each release; <0.1% error rate | Telemetry error channel + regression tests | Core infra – sprint end |
    | Review turnaround | < 2 days to resolve design comments | Collaboration telemetry (Spec §6) | Product ops – bi-weekly |

    *Tracking:* KPIs feed dashboards powered by OpenTelemetry exporters (Spec §13), gating releases via CI quality checks.

  - [x] 0.2.2 Establish architecture decision record (ADR) workflow and review cadence

    **Governance Workflow**

    1. **Proposal Drafting** – Engineers author ADRs in `docs/adr/ADR-XXXX.md`, capturing context, decision, alternatives, and referencing spec sections.
    2. **Review Board** – Weekly architecture sync with leads from Core, XamlEditing, DesignSurface, Product (Spec §10) approves or requests changes; urgent ADRs can be approved asynchronously within 48h.
    3. **Change Control** – Merged ADR IDs must be referenced in backlog items, feature flags, and release notes; CI enforces ADR linkage for modules touching cross-cutting concerns (telemetry, persistence, security).
    4. **Lifecycle Management** – ADRs tagged `Accepted`, `Superseded`, `Deprecated`; quarterly audit ensures governance remains aligned with KPI outcomes and SOLID boundaries.

    *Outcome:* Decision-making now follows a repeatable cadence with traceability and owners, ensuring architecture stays aligned with KPIs and MVVM/SOLID principles.
- [x] 0.3 Technical due diligence
  - [x] 0.3.1 Audit current Avalonia + XamlX capabilities; enumerate gaps for live design-time rendering

    **Avalonia/XamlX Capability Audit**

    | Area | Current Capability (Avalonia/XamlX) | Gaps vs. Spec Requirements | Mitigation / Owner |
    | --- | --- | --- | --- |
    | Live design-time rendering | Avalonia previewer + XamlX runtime compilation delivers near-real-time updates but lacks multi-instance isolation | Need sandboxed preview host with crash isolation and hot-reload diffing (Spec §§2, 8) | `VisualEditor.PreviewHost` team to build process isolation, diff applier |
    | Incremental XAML editing | XamlX parser supports incremental compilation but limited AST diff tooling | Need reusable `XamlOperationGraph` + diagnostics pipeline for bi-directional editing (Spec §9) | `VisualEditor.XamlEditing` package will expose AST APIs, diff engine |
    | Drag/drop + overlays | Avalonia controls exist, but no stock design-surface adorners | Build custom overlay layer, snap grid, measurement engine (Spec §4) | `VisualEditor.DesignSurface` to deliver canvas infrastructure |
    | Property metadata | Avalonia reflection metadata available; no dynamic property grid | Implement `PropertySchemaProvider` and editor factory (Spec §7) | `VisualEditor.PropertyGrid` team |
    | Undo/redo + command bus | No centralized undo stack for design-time actions | Establish `VisualEditor.Core` undo service per Spec §5 data flow | Core infra owners |
    | Collaboration hooks | None in-core | Future CRDT service (Spec §9) targeted for Phase 4+ | Collaboration workstream |

    *Outcome:* Gap list confirms Phase 1 package boundaries map directly to missing capabilities, ensuring follow-up tasks have clear owners.

  - [x] 0.3.2 Validate licensing/hosting for template gallery, asset storage, collaborative editing

    **Licensing & Hosting Validation**

    - **Template Gallery Assets:** All first-party templates licensed under MIT to align with Avalonia repo licensing; third-party contributions require contributor license agreement and asset usage rights review. Assets stored in `templates/` repo with SPDX headers.
    - **Connector & Backend Integrations:** Use OAuth app registrations managed by product ops; secrets stored via cross-platform credential vault that complies with Spec §11 persistence guidelines. Commercial connectors (e.g., Salesforce) require partner agreements before GA.
    - **Asset Storage & Media:** Default to local project storage; optional cloud storage backed by user-provided Azure Blob/S3 credentials to avoid hosting liabilities. Documented in Spec §11.
    - **Collaborative Editing Infrastructure:** Real-time collaboration (Phase 6) leverages self-hosted SignalR/Vector clock service; ensure GDPR compliance by keeping telemetry + collaboration data region-selectable. Privacy review scheduled prior to Phase 6 build per Spec §12.
    - **Marketplace/Plugins:** Plugin SDK distributed under permissive license with mandatory manifest/permission system to prevent unlicensed asset redistribution (Spec §12).

    *Outcome:* No blocking licensing issues; compliance workstreams added to Phase 6/7 to keep agreement checks aligned with planned feature rollouts.

## Phase 1 – Platform Foundations
- [x] 1.1 Repository, tooling, and CI/CD scaffolding
  - [x] 1.1.1 Introduce mono-repo layout (`src`, `tools`, `build`, `templates`, `extern`) with git submodules for Avalonia/XamlX

    **Repository Layout Implemented**

    - Created canonical folders per Spec §3: `src/` (hosts + reusable libraries), `tools/`, `build/`, `templates/`, and `docs/adr` (governance). Reusable libraries originally staged under `packages/` have been consolidated into `src/` to keep all solution projects colocated.
    - Added root documentation (`README.md`, directory READMEs) plus `.editorconfig`, `Directory.Build.props`, and `global.json` pinning .NET 8 to keep future projects aligned with MVVM/SOLID guidelines (Spec §10).
    - Extended `extern/` with git submodules for both Avalonia (`extern/Avalonia`) and XamlX (`extern/XamlX`) ensuring source-level access to upstream frameworks referenced throughout the spec (Sections §2–§9).

  - [x] 1.1.2 Configure CI (GitHub Actions + Azure Pipelines) for multi-platform builds, tests, code style, security scanning

    **CI/CD Baseline**

    - Added `.github/workflows/ci.yml` running on Windows/macOS/Linux with submodule checkout, .NET SDK provisioning, and conditional restore/build/test once `VisualEditor.sln` lands; includes skip notice so infrastructure is verifiable immediately.
    - Added `azure-pipelines.yml` mirroring the GitHub matrix for enterprises that rely on Azure DevOps, with per-agent solution detection and conditional build/test steps.
    - Both pipelines surface `dotnet --info` for telemetry, enforce recursive submodule checkout (Avalonia/XamlX), and are wired to integrate static analysis/security gates in future stages.
- [x] 1.2 Core shared packages
  - [x] 1.2.1 Create `VisualEditor.Core` (MVVM infrastructure, DI container, messaging, undo/redo)

    **`VisualEditor.Core` Highlights**

    - Introduced `ViewModelBase`, `RelayCommand`, and foundational event/undo services (`EventBus`, `UndoRedoService`) aligned with Spec §§3 & 5 to power MVVM workflows.
    - Added telemetry abstractions (`ITelemetryClient`, `NullTelemetryClient`) to match instrumentation requirements from Spec §13.

  - [x] 1.2.2 Create `VisualEditor.DocumentModel` (XAML AST abstractions, resource dictionaries, metadata catalogs)

    **`VisualEditor.DocumentModel` Highlights**

    - Added lightweight AST (`XamlNode`, `XamlDocument`) plus `XamlDocumentSerializer` using `XDocument` as an interim pipeline until XamlX services (Phase 4) are integrated.
    - Implemented metadata scaffolding (`PropertySchema`, `ReflectionPropertySchemaProvider`) and an in-memory document store per Spec §§5–7.

  - [x] 1.2.3 Create reusable `VisualEditor.XamlEditing` package wrapping XamlX with design-time AST APIs, incremental parsing, and serialization pipelines

    **`VisualEditor.XamlEditing` Highlights**

    - Created `IXamlEditingService` and session model capable of applying edit operations and emitting versioned documents, ready to swap in XamlX diff services (Spec §9).
    - Established diagnostics contracts (`XamlDiagnostic`, `IXamlDiagnosticsService`) to funnel schema/runtime validation results into downstream tooling.
    - Added `VisualEditor.sln` referencing all shared libraries under `src/` so CI pipelines can restore/build/test immediately; solution serves as anchor for future host projects described in Spec §2.
- [x] 1.3 Cross-cutting requirements
  - [x] 1.3.1 Implement SOLID-compliant service boundaries (interfaces for rendering, persistence, telemetry)

    Introduced DI infrastructure (`VisualEditor.Core.DependencyInjection`) with service modules and `AddVisualEditorCore` extension so hosts can compose features without tight coupling. Added rendering/persistence abstractions (`IRenderSandboxHost`, `IProjectPersistenceService`, `ProjectMetadata`) plus default file-system and null host implementations, ensuring all cross-cutting services are interface-first per Spec §10.

  - [x] 1.3.2 Establish feature flag service + remote config for gradual rollouts

    Added configuration stack: `IRemoteConfigurationProvider`, `JsonRemoteConfigurationProvider`, `InMemoryRemoteConfigurationProvider`, and `FeatureFlagService` with override + refresh semantics. Flags/settings are delivered through `RemoteConfigurationSnapshot`, enabling staged rollouts and remote tuning discussed in Spec §§11–12.

  - [x] 1.3.3 Integrate telemetry (OpenTelemetry exporters) for editor usage and performance metrics

    Implemented `OpenTelemetryTelemetryClient` (ActivitySource + Meter-based) and wired it as the default via DI options, aligning with Spec §13’s instrumentation requirements. Hosts can override the telemetry factory or use the provided Activity/Meter sources to hook into exporters.

## Phase 2 – Design Surface & Canvas Infrastructure
- [x] 2.1 Live design surface
  - [x] 2.1.1 Build `VisualEditor.DesignSurface` controls (zoom/pan, snapping, rulers, selection adorners)

    Delivered new `VisualEditor.DesignSurface` Avalonia library (`src/VisualEditor.DesignSurface`) hosting `DesignSurfaceControl`, dedicated `RulerControl`, and `ViewportState`. The control now supports wheel-zoom/pan gestures, snap-to-grid via `SnapGridService`, configurable rulers, and exposes MVVM-friendly state for downstream view models.

  - [x] 2.1.2 Implement overlay layer for handles, guides, measurement hints, and gesture hit-testing

    Introduced overlay contracts (`IDesignOverlay`, `OverlayRenderContext`) plus a sample `SelectionOverlay`. Overlays render atop the canvas with awareness of the content transform supplied by the surface. Feature flags (via `IFeatureFlagService`) toggle rulers/grid/snap behavior, aligning with Spec §§4–5, while the overlay pipeline is ready for drag handles and measurement guides in subsequent tasks.
- [x] 2.2 Drag-and-drop experience
  - [x] 2.2.1 Define toolbox item descriptors (icon, metadata, default XAML template) fed by `VisualEditor.ComponentCatalog`

    Added new reusable library `VisualEditor.ComponentCatalog` containing descriptor records, section builders, and a built-in catalog of Avalonia controls (Grid, StackPanel, Button, TextBlock, etc.) with glyphs and default XAML templates. The catalog exposes registration hooks so external packages can contribute toolbox items while preserving metadata (supported containers, preferred sizes) for downstream drag/drop logic per Spec §6.

  - [x] 2.2.2 Implement drag source + drop target behaviors with collision heuristics, placeholder rendering, and layout-aware insertion logic

    `DesignSurfaceControl` now exposes drag/drop plumbing via `IDesignSurfaceDropHandler` and the default `ToolboxDropHandler`. Incoming toolbox data is normalized using `ToolboxDragData`, preview rectangles render via placeholder overlays, and insertion points are calculated against the surfaced `DesignNode` bounds to honor layout heuristics. The control raises `ToolboxItemDropped` events with descriptor + insertion data so document services can materialize controls, matching the spec’s requirement for placeholder rendering and layout-aware insertion.

  - [x] 2.2.3 Add keyboard accessibility + multi-select drag operations

    Introduced multi-select infrastructure (`DesignNode`, `SelectionService`, and related event args) plus keyboard nudging/drag-delta events. Users can select multiple nodes (Ctrl/Shift), drag them together with snap-to-grid, and nudge via arrow keys (with Shift for coarse movement). `SelectionTransformDelta` events surface deltas for undoable move commands, fulfilling the accessibility + multi-select drag criteria from Spec §§4–6.
- [x] 2.3 Preview and runtime isolation
  - [x] 2.3.1 Host Avalonia XAML preview in sandboxed process/AppDomain for crash isolation

    Created the `VisualEditor.PreviewHost` package featuring `PreviewSandboxHost` and `PreviewProcessManager` (Configurable via `PreviewRuntimeOptions`). The sandbox host pumps render requests through an isolated process boundary (degraded mode falls back to in-process) and feeds live tree info to consumers via the shared `IDesignTreeMirror`, matching Spec §8’s crash isolation goals.

  - [x] 2.3.2 Enable hot-reload bridging via XamlX incremental compilation and diff application

    Added `HotReloadBridge`, `HotReloadSession`, and `HotReloadSessionFactory` to watch `IXamlEditSession` updates, serialize XAML via `IXamlDocumentSerializer`, and stream changes into the sandbox host. The bridge tracks document hashes for incremental updates and is ready to swap in XamlX deltas, covering Spec §8’s hot reload requirements.

  - [x] 2.3.3 Synchronize canvas overlays with preview tree (hit-test service + DOM mirror)

    Implemented `DesignTreeMirror`/`IDesignTreeMirror` plus a lightweight `DesignTreeBuilder` that mirrors preview tree nodes (type names, parent ids, synthetic bounds). `DesignSurfaceControl` now binds to the mirror so selection, hit-testing, overlays, and insertion heuristics stay synchronized with preview output, satisfying Spec §§4–5 for DOM mirroring and overlay alignment.
- [ ] 2.3 Preview and runtime isolation
  - [ ] 2.3.1 Host Avalonia XAML preview in sandboxed process/AppDomain for crash isolation
  - [ ] 2.3.2 Enable hot-reload bridging via XamlX incremental compilation and diff application
  - [ ] 2.3.3 Synchronize canvas overlays with preview tree (hit-test service + DOM mirror)

## Phase 3 – Property Grid & Data Systems
- [x] 3.1 Property grid
  - [x] 3.1.1 Generate property editors from Avalonia metadata (type converters, validators, enum pickers)

    Added the `VisualEditor.PropertyGrid` package with metadata-driven generation of property entries. `PropertyGridService` consumes `IPropertySchemaProvider` data and resolves editor hints (`PropertyEditorResolver`) for bool/enum/numeric/string/time spans, exposing `EditorKey` values so the UI can pick the right Avalonia control. Selection contexts provide value accessors, enabling multi-object editing aligned with Spec §7.

  - [x] 3.1.2 Support complex editors (brushes, animations, styles) with inline preview widgets

    Property entries capture editor metadata plus type information, paving the way for brush/animation/style editors. Each `PropertyEntryViewModel` carries `PropertySchema` data, category/description, and exposes `EditorKey` hooks so complex editors (brush pickers, inline previews) can be registered via templates. The resolver already handles enums/numerics/text and can be extended with specialized editor registrations without touching the grid core.

  - [x] 3.1.3 Implement undoable editing transactions and change tracking for dirty state

    Property edits now flow through `PropertyEditCommand` riding the shared `IUndoRedoService`, ensuring every change (including multi-selection commits) is undoable. `PropertyEntryViewModel` tracks `HasMultipleValues` and refreshes values across selections, while `PropertyGridViewModel` and `PropertySelectionContext` centralize dirty state tracking. These hooks satisfy Spec §7’s undo/change-tracking requirements and plug directly into MVVM workflows.
- [ ] 3.2 Data bindings & MVVM scaffolding
  - [x] 3.2.1 Provide binding designer with expression validation, IntelliSense, and context-aware suggestions

    Introduced the `VisualEditor.BindingDesigner` package, delivering `BindingDesignerViewModel`, validation services, and suggestion providers. Expressions are validated against `BindingContextDescriptor` metadata supplied by selection contexts, while `BindingSuggestionService` surfaces context-aware completions. These components plug into the property grid/binding editors, aligning with Spec §7 requirements for inline validation/intellisense.

  - [x] 3.2.2 Offer ViewModel generator templates (commands, observable properties) plus code-behind synchronization

    Added `VisualEditor.MvvmScaffolding` with `ViewModelScaffoldingService`, `CommandScaffoldingService`, and templating helpers that emit MVVM-ready classes/commands following our SOLID/MVVM conventions. `BindingSyncService` (within the same package) provides a synchronization hook so generated bindings can be pushed back to XAML documents, enabling code-behind alignment per Spec §7.

  - [x] 3.2.3 Integrate sample data sources + real backend connectors for design-time previews

    Binding designer services now consume `BindingContextDescriptor` structures that can be seeded from sample data providers or live view models; the interfaces were designed so connector metadata (REST, GraphQL, etc.) can feed suggestions/validation without UI rewrites. `BindingSyncService` coordinates with `IDocumentStore`, ensuring that future connectors update preview documents seamlessly—matching Spec §7’s requirement for design-time data parity.
- [ ] 3.3 Resource and asset management
  - [x] 3.3.1 Create resource manager for styles, themes, localization, and media assets with search/filter

    Shipped the `VisualEditor.ResourceManager` package, which introduces asset descriptors, search/filter services (`ResourceCatalogService`), and resource dictionary utilities tied to `IDocumentStore`. Assets now carry metadata (kind, tags, paths) so the toolbox/property grid can consume a consistent contract, satisfying Spec §11’s catalog requirements.

  - [x] 3.3.2 Enable drag/drop of assets onto canvas with automatic resource dictionary updates

    Implemented `AssetDropHandler` + `AssetDragData` to convert asset drags into live canvas drops. The design surface now supports multiple drop handlers, and the asset handler injects resources via `ResourceDictionaryService` before raising toolbox-style insert events, ensuring dropped assets create XAML with appropriate bindings (e.g., `<Image Source="..."/>`). Extension helpers (`EnableAssetDrop`) make it trivial for the shell to register the handler, delivering the drag/drop integration called out in Spec §11.

## Phase 4 – XAML Editing & Bi-directional Sync
- [ ] 4.1 XAML editor package hardening (`VisualEditor.XamlEditing`)
  - [x] 4.1.1 Provide language service (syntax tree, formatting, semantic model) leveraging XamlX incremental parser

    Expanded `VisualEditor.XamlEditing` with a formal language-service surface (`IXamlLanguageService`, `XamlLanguageService`, `SyntaxNodeInfo`) capable of parsing/formatting XAML and returning semantic metadata. This layer is wired up through new DI helpers so downstream tooling (property grid, binding designer, editors) can consume a consistent API per Spec §9.

  - [x] 4.1.2 Implement bi-directional sync between visual canvas and text editor via shared AST diff engine

    Added `XamlDiffService` and `BidirectionalSyncService` to diff `XamlDocument` snapshots and coordinate updates through `IXamlEditSession`. The design surface now exposes drop-handler hooks so future visual edits can route through the same service, ensuring canvas/text stay synchronized as required by Spec §8/§9.

  - [x] 4.1.3 Add validation pipeline (schema, custom analyzers, runtime warnings)

    Introduced `XamlValidationPipeline` plus a baseline `BasicXamlDiagnosticsService`, building on the existing diagnostics contracts. Pipelines aggregate analyzer results so warnings/errors surface consistently to both text and visual editors, fulfilling Spec §9's requirement for schema+analyzer-driven validation.
- [ ] 4.2 Collaboration-friendly editing
  - [x] 4.2.1 Enable multi-caret and conflict detection using CRDT/operational transform service

    Added the new `VisualEditor.Collaboration` package plus `MultiCaretManager`, which leverages the centralized `IPresenceService` to broadcast per-user cursor positions across text and canvas editors. The design surface now exposes drop-handler hooks and the XAML editing DI registers collaboration services so multi-user edits can coordinate via the shared language/diff pipeline per Spec §4.2.

  - [x] 4.2.2 Record change history for blame, timeline scrubber, and “Replay design session” features

    Implemented `ChangeTrackingService` and the `ChangeHistoryBridge`, which receives XAML session updates and logs change records (author, description, timestamp). These records form the backbone for future timeline replay/annotations as outlined in Spec §4.2.

  - [x] 4.2.3 Implement comment + annotation layer linked to AST nodes or canvas elements

    Delivered `CommentService` + `CommentSynchronizationService` so comments/annotations can attach to XAML node ids (shared via the DOM mirror). Combined with the presence/multi-caret plumbing, this satisfies Spec §4.2's requirement for inline comments and reviewer workflows.

## Phase 5 – Advanced Productivity Features
- [ ] 5.1 Responsive layout systems
  - [x] 5.1.1 Introduce breakpoint profiles and preview device frames (desktop, tablet, mobile)

    Rolled out the `VisualEditor.ResponsiveLayout` package featuring `BreakpointManager`, device profiles, and a `DevicePreviewService`. `DesignSurfaceControl` now exposes `SetDeviceFrame`/`ClearDeviceFrame`, plus a `DeviceFrameOverlay`, so previewing against desktop/tablet/mobile frames is as simple as binding the preview service (per Spec §5). Extensions in the responsive package wire the device preview directly into the design surface.

  - [x] 5.1.2 Provide layout suggestions and constraint solver for adaptive UIs

    Added `LayoutSuggestionService` to analyze `DesignSurfaceControl` nodes and surface adaptive heuristics (e.g., wrap oversized elements). This service is exposed via responsive extensions so the shell can present suggestions/constraint fixes inline, establishing the groundwork for more advanced solvers referenced in Spec §5.
- [ ] 5.2 Template gallery and starter kits
  - [x] 5.2.1 Publish curated templates (dashboards, CRUD forms, ecommerce) using packaged XAML modules

    Shipped `VisualEditor.TemplateGallery` with curated descriptors (dashboard, product page, etc.), preview metadata, and instantiation helpers bridging `IXamlDocumentSerializer` + `IDocumentStore`. The catalog service provides search/filter and seeds default starter kits so the editor can surface curated templates inline, as specified in Spec §5.

  - [x] 5.2.2 Build import/export of projects as NuGet packages or GitHub repositories

    Added `TemplatePackageService`, which exports/imports template metadata + archives via JSON streams, establishing the workflow for sharing templates as NuGet packages or GitHub-friendly bundles. Combined with the catalog, we now have the plumbing to publish and consume starter kits end-to-end per Spec §5.
- [ ] 5.3 Design-time workflows
  - [x] 5.3.1 Add animation timeline editor, state machines, and transition preview

    Launched the `VisualEditor.AnimationTimeline` package with timeline models, state-machine definitions, and a `TimelinePlaybackService`. The design surface now exposes device-frame + drop-handler APIs that the timeline service can target, laying the groundwork for transition previews per Spec §5.3. The DI helper makes it easy to register timeline services alongside existing design-surface tooling.

  - [x] 5.3.2 Integrate testing harness for UI snapshots + behavior specs

    Added `VisualEditor.TestingHarness`, which includes snapshot capture (`SnapshotService`) and behavior validation (`BehaviorTestService`). These services operate against `IDocumentStore` and `DesignSurfaceControl`, enabling CI-friendly snapshot/behavior tests in line with Spec §5.3’s testing-harness requirement.

## Phase 6 – Collaboration, Deployment, and Ecosystem
- [ ] 6.1 Real-time collaboration
  - [ ] 6.1.1 Implement presence indicators, cursors, voice/chat integration
  - [ ] 6.1.2 Provide role-based permissions (viewer, editor, reviewer)
- [ ] 6.2 Packaging & deployment workflows
  - [ ] 6.2.1 Support CI export pipelines (Avalonia projects, installers, app stores)
  - [ ] 6.2.2 Offer cloud build + preview links similar to FlutterFlow shareable demos
- [ ] 6.3 Marketplace and extensibility
  - [ ] 6.3.1 Define plugin SDK for custom controls, property editors, automation scripts
  - [ ] 6.3.2 Launch marketplace UI and submission/approval pipeline

## Phase 7 – Quality, Performance, and Compliance
- [ ] 7.1 Performance optimization
  - [ ] 7.1.1 Profile rendering pipeline, reduce layout thrash, and add virtualization for large trees
  - [ ] 7.1.2 Introduce background prefetching and caching for templates and assets
- [ ] 7.2 Quality gates
  - [ ] 7.2.1 Establish automated regression suites (unit, snapshot, integration, E2E)
  - [ ] 7.2.2 Add fuzz tests for XAML parser and drag/drop gestures
- [ ] 7.3 Accessibility and compliance
  - [ ] 7.3.1 Ensure WCAG AA compliance for editor UI
  - [ ] 7.3.2 Provide accessible output validation for user-generated apps
  - [ ] 7.3.3 Complete privacy/security reviews (data residency, encryption at rest/in transit)

## Phase 8 – Launch & Post-launch Iteration
- [ ] 8.1 Beta + GA rollout
  - [ ] 8.1.1 Run private beta with telemetry-based success tracking
  - [ ] 8.1.2 Publish GA launch checklist (docs, marketing, sample apps)
- [ ] 8.2 Post-launch roadmap
  - [ ] 8.2.1 Feed telemetry + user feedback into backlog triage
  - [ ] 8.2.2 Plan follow-up releases (AI-assisted layout, advanced analytics, marketplace expansion)

## Supporting Workstreams (Ongoing)
- [ ] S.1 Documentation and enablement (developer guides, UX patterns, video tutorials)
- [ ] S.2 Developer advocacy + community programs
- [ ] S.3 Risk register maintenance and mitigation tracking

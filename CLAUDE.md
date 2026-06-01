# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build

Open `InventorDrawingCopier.sln` in Visual Studio 2022 and build with configuration **Release / x64**.

The post-build step in `InventorDrawingCopier.csproj` automatically deploys the output:
- `InventorDrawingCopier.dll` → `%APPDATA%\Autodesk\Inventor Addins\`
- `InventorDrawingCopier.addin` → `%APPDATA%\Autodesk\Inventor Addins\`

There are no automated tests. Verification is done by launching Inventor 2025 after building.

## Architecture

This is an **Autodesk Inventor 2025 COM addin** written in C# targeting .NET Framework 4.8 x64. The addin adds a "Copy Drawing" ribbon button to the Drawing environment that copies a drawing and all its referenced parts/assemblies to a new folder.

### Inventor addin lifecycle

`StandardAddInServer` (implements `ApplicationAddInServer`, decorated with `[GuidAttribute]` and `[ComVisible(true)]`) is the COM entry point Inventor calls. **Critical pattern**: `CreateCommandDefinition()` must be called every `Activate()` to re-register the `ButtonDefinition` — Inventor persists the ribbon layout between sessions and expects the definition to exist. `AddToRibbon()` is only called when `firstTime == true` to avoid duplicate panels.

### Data flow

1. **Traversal** (`DocumentTraverser`) — BFS walk from `DrawingDocument.ReferencedDocuments`, then recurses into assembly `ComponentDefinition.Occurrences`. Uses a `HashSet<string>` to deduplicate shared parts. Sub-assemblies not already open are opened silently and tracked for cleanup. Content Center library files (under `%ProgramFiles%\Autodesk`) are auto-unchecked.

2. **UI** (`CopyDrawingForm`) — WinForms `DataGridView` with checkbox, type, original path (indented by depth), and editable new name columns. `LayoutBottomButtons()` recalculates all button positions from `ClientSize` and must be called after `InitializeComponent()` and on `Resize`.

3. **Copy + open** (`CopyEngine`) — `System.IO.File.Copy` for each selected node, then `_app.Documents.Open(..., true)` for each copied file ordered shallowest-first. If any files were renamed (not just relocated), a warning message instructs the user to use Inventor's **Manage → Replace Reference** — programmatic reference replacement is not exposed through the standard Inventor COM API.

### Inventor API constraints

- `Autodesk.Inventor.Interop.dll` must have `CopyLocal = false` — Inventor provides it at runtime. Deploying a copy causes version conflicts.
- All Inventor COM interfaces (`Document`, `AssemblyDocument`, `PartDocument`, etc.) do not share C# inheritance. Use `doc.DocumentType` enum to branch, then cast explicitly.
- `System.IO.File`, `System.IO.Path`, and `System.Environment` must be fully qualified — `using Inventor` imports `Inventor.File`, `Inventor.Path`, and `Inventor.Environment` which cause CS0104 ambiguity errors otherwise.
- The addin GUID (`FDE638E9-B07C-409D-8A89-57BCB9D3DDD2`) must match in three places: `StandardAddInServer.cs` `[GuidAttribute]`, `AssemblyInfo.cs` `[assembly: Guid]`, and `InventorDrawingCopier.addin` `<ClassId>`/`<ClientId>`.

### Ribbon registration

The button targets the Drawing ribbon (`"Drawing"`) → Manage tab (looked up by ID `"id_TabDrawingManage"`, then by display name, then index 1 as fallback) → custom panel `"InventorDrawingCopier_Panel"`. If the button does not appear after first install, use **Tools → Customize → Reset Ribbon** in Inventor to force `firstTime = true` on the next load.

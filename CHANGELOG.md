# Changelog

## 0.2.5 — 2026-12-03

- Use Windows event hooks for foreground and minimize transitions alongside a 1200 ms fallback scan, and wake single-instance launches immediately via a registered wait handle.
- Trigger typing avoidance immediately on keyboard input, preserve active dock state when adjusting hover delay from an open menu, and adapt tooltip placement to the active dock edge.
- Adjust footer and control spacing in Project names mode so page indicator dots stay clear of labels and buttons.
- Split window discovery and settings persistence into dedicated modules (`WindowScanner.cs` and `Settings.cs`) and add tests for menu delay changes, tooltip placement, and title parsing.

## 0.2.4 — 2026-11-17

- Rename and document the two display modes as Live preview mode and Project names mode, with side-by-side README examples.

## 0.2.3 — 2026-11-17

- Add a saved project-names mode display mode with compact horizontal labels, vertical lists, theme support and no DWM thumbnail resources.
- Hide the dock on keyboard input from any foreground application, then fade it back after the idle timeout.

## 0.2.2 — 2026-11-14

- Fix the first tray right-click being cancelled while the context menu is populated dynamically.

## 0.2.1 — 2026-11-12

- Keep hover brightness continuous when mouse movement restarts the dwell timer; fade out on exit while restoring click-through immediately.
- Organize application sources, checks, assets and tooling into dedicated directories; keep root build/package commands.
- Shorten both READMEs to quick-start guides, add bilingual usage/development docs, and include offline docs in portable archives.
- Subdue the current editor preview, project name and frame, leaving switch targets visually prominent.
- Remove the dwell progress bar; gradual brightness alone indicates hover activation, without per-frame client repainting.
- Increase the per-page preview limit to 10, with earlier pagination when screen space is insufficient.

## 0.2.0 — 2026-11-12

- Refresh the brand icon with a blue rounded tile, layered windows and a forward mark; supply native 16–256 px variants shared by the executable, tray and window.
- Default hover activation to 150 ms; add preset and custom 50–2000 ms delays with saved preferences and proportional visual debounce.
- Stabilize hover progress with a wider movement dead zone, a brief visual debounce and explicit repainting on cancellation.
- Render progress with fractional rounded endpoints and repaint only the footer during dwell animation; preserve the configured activation threshold.
- Prefer the 32-bit CLR by default to reduce private memory, while retaining optional x64 builds.
- Reuse window-enumeration buffers and callbacks; update the stable window list in place and retain unchanged workspace descriptors.
- Add a subtle vertical PeekJet wordmark and a right-side action to minimize every tracked VS Code window, including other pages.
- Balance panel padding, soften idle controls, and mark the current workspace with an accent dot and short underline.
- Reduce pointer polling while idle or hidden, and keep fast updates during hover/recovery animations.
- Skip unchanged repaints and thumbnail-property updates; reuse DWM thumbnail handles during layout changes.
- Query process images directly during window discovery and reuse scan buffers.
- Add checks for all-window minimization, thumbnail reuse and change-driven rendering.

## 0.1.1 — 2026-11-12

- Simplify the dock to previews and project names, removing the wordmark, window count and footer hints.
- Reduce panel height, use dots for page indicators, and show navigation/hide controls only while activated.
- Use antialiased Windows 11 compositor corners, with a rounded-region fallback on older Windows.
- Align card and panel border strokes inside their bounds to reduce edge artifacts across themes.
- Refresh the theme gallery using synthetic workspaces and fractional corner coverage.
- Clean up the upper-left header decoration and unify rounded window/border geometry.
- Remove the settings button from the dock; settings remain in the tray and dock context menus.
- Reorganize Chinese and English READMEs with release downloads, usage, build, privacy and contribution sections.

## 0.1.0 — 2026-11-12

First public release of **PeekJet · 闪览**.

- Live DWM previews and click-to-switch for VS Code and Insiders.
- Midnight, Paper, Ocean and Ember themes, plus system appearance following.
- Four-edge docking, drag-to-snap, cross-monitor movement and per-monitor DPI support.
- Compact preview sizes and workspace-name labels.
- 250 ms gradual hover activation and mouse click-through while idle.
- Keep visible with multiple windows; hide automatically with zero or one.
- Transparent typing avoidance that preserves the selected dock edge.
- Portable Windows executable, MIT license, bilingual documentation and Windows CI.
- Read existing VSCodePreview preferences when migrating to PeekJet.

# EV3 Lab Browser Parity Checklist

| # | Priority | Item | Status | Evidence | Notes |
|---|----------|------|--------|----------|-------|
| 1 | P1 | Palette / block icon images load (0 icon 404s) | PASS | `/tmp/test_batch1.py`, `/tmp/b1_editor.png` | All 7 green Action pictograms (and other categories) render cleanly over HTTP `/ev3res/Resources/...`; fixed final `dragdrop_none.png` 404 in Batch 2 |
| 2 | P1 | Drag block from palette onto canvas + edit params + chain | IN PROGRESS | Fixing `selected=0` same-click clear in `X3DiagramPaletteDesign`/`DesignerPalette` | Testing in Batch 2 |
| 3 | P1 | Wire two blocks (data wire drag) | PENDING | - | Will test right after #2 |
| 4 | P1 | Select / move / delete blocks | PARTIAL | Start block click-select verified | Will test move & Delete key in Batch 2 |
| 5 | P1 | Undo / redo, copy / paste, cut | PENDING | `CommandExtensions` wired to native `UIElement.CommandBindings`/`InputBindings` | Testing in Batch 2 |
| 6 | P1 | Keyboard shortcuts map correctly | PARTIAL | 67 `KeyGesture` calls converted to OpenSilver `Key.*` / `ModifierKeys.*` | Verifying Ctrl+Z/Y/C/V/X/Delete in Batch 2 |
| 7 | P1 | Save / open project | PENDING | - | Batch 3 |
| 8 | P1 | Program management (`+`, switch, close, rename, project props) | PARTIAL | `+` adds `Program 2`, Project Properties lists both | Will test close + rename in Batch 3 |
| 9 | P1 | Project Explorer tree | PENDING | - | Batch 3 |
| 10 | P1 | Localized UI strings (official English) | PASS | `/tmp/test_batch1.py`, `/tmp/b1_editor.png`, `/tmp/b1_project_props.png` | Restored all 25 official English `.resx` files + 29 English XMLs (`blocks.xml`, `LEGOCategories.xml`, etc.) from `EV3_EDU_English.msi` |
| 11 | P2 | Compile ("Download" / "Run" -> `.rxe`) | PENDING | - | Batch 4 |
| 12 | P2 | Brick / Hardware page tabs & buttons | PARTIAL | Renders "No Brick Connected", Port View / Brick Info / Download buttons | Will exercise all tabs/buttons in Batch 4 |
| 13 | P2 | Other editors (Sound, Image, Content, Data) | PENDING | - | Batch 4 |
| 14 | P2 | Zoom/pan, snapping, comment tool, toolbar buttons | PENDING | - | Batch 4 |
| 15 | P2 | Lobby ("Open project" flow, templates/recent) | PENDING | - | Batch 4 |

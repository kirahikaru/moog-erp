---
name: proui-convert
description: Create ProUI ("Pro") versions of a module's Blazor Main and CRUC pages, following the RMS/Item Pro sample UI while keeping the module's original @code sections.
argument-hint: <module folder under Components/Pages, e.g. HIM/MyStuff>
---

Create ProUI versions of the Main and CRUC pages of module `$ARGUMENTS`.

Base folder: `WebApp/MoogleERP/MoogleERP/Components/Pages/`

## Inputs
- Source pages: `$ARGUMENTS/<Name>_MainPage.razor` and `$ARGUMENTS/<Name>_CRUCPage.razor`. List the folder to find the exact names.
- UI samples to follow:
  - `RMS/Item/Item_MainPagePro.razor` (Main page layout)
  - `RMS/Item/Item_CRUCPagePro.razor` (CRUC page layout)
- Outputs: `$ARGUMENTS/<Name>_MainPagePro.razor` and `$ARGUMENTS/<Name>_CRUCPagePro.razor`

If either Pro file already exists, stop and ask before overwriting it.

## Rules
1. **Markup** follows the Pro sample:
   - An outer transparent `MudPaper` (Width 80% on Main, 90% on CRUC).
   - A `proui-mudpaper-hdr-banner` header with the title, the action buttons, a divider and a one-line subtitle describing the module.
   - On CRUC, the header banner sits **outside** the `EditForm`.
   - `proui-mudtab*` tabs. The Main tab has a 9/3 split: the form in a `proui-mudpaper proui-paper-bordered` panel with the status bar at the bottom, and images on the right.
   - Grids use `proui-muddatagrid`, `proui-muddatagrid-hdr proui-main-pg` and `proui-muddatagrid-row` inside a bordered paper.
   - Replace every `moog-*` class with its `proui-*` equivalent. Check `wwwroot/css/theme-proui/*.css` for the class names that exist.
2. **Fields, columns and features** come from the source page. Keep every field, binding, column, dialog, workflow menu, mode-specific button set and validation block. Don't add fields that only exist in the Item sample.
3. **`@code` section**: copy it verbatim from the source page. The only change allowed is the Pro route:
   - `@page` routes get a `/pro` prefix (e.g. `/him/my-stuff` becomes `/pro/him/my-stuff`).
   - `UrlPrefix` gets the same `/pro` prefix.
   Appending the code with `sed` from the original file is the safest way to keep it identical.
4. Keep the original icon of the module.

## Verify
- Build: `dotnet build WebApp/MoogleERP/MoogleERP/MoogleERP.csproj`. If the DLLs are locked by a running IIS Express or Visual Studio, build with `-p:OutDir=<scratch dir>`.
- Report any errors or warnings that come from the new files.
- Summarize:
  - layout changes
  - any markup fixes made on the way (e.g. inverted `Hidden` flags)
  - confirmation that `@code` is unchanged apart from `UrlPrefix`

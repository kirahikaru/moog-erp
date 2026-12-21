# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview




## Commands

```bash
dotnet build MoogleKhErp.sln


```


## Solution Structure

```
CoreLibrary/DataLayer/        # Shared data access layer (used by all web apps)
CoreLibrary/DataLayer/Models  # All data objects of the system
CoreLibrary/DataLayer/Models/EMS      # All data objects belonging to Event Management System (EMS) modules/features
CoreLibrary/DataLayer/Models/FIN      # All data objects belonging to Finance-related modules/features
CoreLibrary/DataLayer/Models/FNB      # All data objects belonging to Food & Beverage system modules/featrures
WebApp/MoogleERP/             # Main ERP — Blazor Server host + WebAssembly client
WebApp/MoogleERP/MoogleERP    # Moogle ERP App - Blazor Server Side
WebApp/MoogleERP/MoogleERP/Components/Pages     # Moogle ERP App - All Blazor Front-end UI Pages
WebApp/MoogleERP/MoogleERP/Components/Pages/Core    #All modules related to system core features
WebApp/MoogleERP/MoogleERP/Components/Pages/FIN    #All modules related Finance
WebApp/MoogleERP/MoogleERP/Components/Pages/HIM    #All modules related Home Inventory Management
WebApp/MoogleERP/MoogleERP/Components/Pages/HMS    #All modules related Healthcare Management System
WebApp/PruIT_CMDB_ITSM/       # IT CMDB/ITSM app — same pattern as MoogleERP
MauiApp/MoogleMAUI/           # Cross-platform mobile app (.NET MAUI)
```

## UI Conventions

- Pages come in two styles: the original `moog-*` theme (`<Name>_MainPage.razor` / `<Name>_CRUCPage.razor`) and the newer ProUI theme (`<Name>_MainPagePro.razor` / `<Name>_CRUCPagePro.razor`, routes prefixed with `/pro`, CSS in `wwwroot/css/theme-proui/`).
- The reference ProUI pages are `Components/Pages/RMS/Item/Item_MainPagePro.razor` and `Item_CRUCPagePro.razor`.
- To convert a module to ProUI, run `/proui-convert <Module path>`, e.g. `/proui-convert HIM/MyStuff`.

## Architecture



```












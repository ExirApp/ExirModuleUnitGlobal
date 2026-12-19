# ExirModuleUnitGlobal

Public starter kit for building **Exir (EasyTeb)** clinic modules (plugins).

Clone this repository, open the solution, study the sample modules, then add your own `plg*` project and test it in the minimal harness — against a real local Exir install and `EasyTeb` database.

> **Requirement:** Exir must already be installed and fully run at least once on the developer machine. This repo does **not** ship Exir binaries, connection strings, or clinic data.

**Don't have Exir?** Get it from [https://ExirMatab.com](https://ExirMatab.com) or download it directly: [https://exirmatab.com/uploads/Exir-latest.zip](https://exirmatab.com/uploads/Exir-latest.zip)

## Prerequisites

1. Windows + Visual Studio 2019/2022 (or Build Tools) with **.NET Framework 4.7.2** targeting pack  
2. **SQL Server Express** (created/used by Exir setup)  
3. A working **Exir** install (default folder: `C:\Exir`) that has been launched successfully so the **`EasyTeb`** database exists  

Optional: set `EXIR_HOME` if Exir is not installed at `C:\Exir`:

```powershell
setx EXIR_HOME "D:\Path\To\Exir"
```

## Quick start

```powershell
git clone https://github.com/ExirApp/ExirModuleUnitGlobal.git
cd ExirModuleUnitGlobal
# Open ExirModuleUnitGlobal.sln in Visual Studio, or:
msbuild ExirModuleUnitGlobal.sln /p:Configuration=Debug
```

Run the **ExirModuleUnitGlobal** host project.

On startup the harness will:

1. Locate Exir (`EXIR_HOME` → `C:\Exir` → Program Files)  
2. Resolve SQL connection string: **installed `cn.config` first**, then local `cn.config` if present  
3. Verify the **EasyTeb** database exists — otherwise show an English error and exit  

### Connection string (no secrets in git)

| Priority | Source |
|---|---|
| 1 | `{ExirInstall}\cn.config` (created by Exir) |
| 2 | Local `cn.config` next to the harness / repo root (gitignored) |

Copy the example only if you need a local override:

```powershell
copy cn.config.example cn.config
# edit password — never commit cn.config
```

## Solution layout

| Path | Role |
|---|---|
| `Host/` | Minimal WinForms harness (patient code + admission + module host panel) |
| `samples/plgLabTest` | Sample lab-orders module (pattern to copy) |
| `samples/plgEndocrineGrowthChart` | Sample endocrine growth-chart module |
| `Directory.Build.props` | Shared `ExirInstallPath` / TFM `v4.7.2` |
| `cn.config.example` | Placeholder connection string (safe to commit) |

## How sample modules talk to the harness

Plugins expect these controls on the **parent form** (same names as Exir’s main shell):

- `txtSearchCodeFile` — patient file code  
- `txtSearchAdmission` — admission id  

Enter values, choose a sample in the combo box, click **Refresh**.

Each plugin implements `PluginManager.PluginInterface` (`Specific.cs`): `Showing()`, `Testing()`, `TabName`, `DatabaseTable`, etc.

## Creating your own module

1. Copy `samples/plgLabTest` (or the growth-chart sample) to e.g. `samples/plgMyModule`  
2. Rename project / namespaces / `TabName`  
3. Add the project to the solution and a project reference from `Host`  
4. Register it in `Host/frmHarness.cs` (`CreatePlugin` + combo item)  
5. Reference Exir DLLs via `$(ExirInstallPath)\...` — **do not** commit Exir binaries  

Build output DLLs are what you later drop into Exir’s plugin folder for production use (clinic deployment is outside this kit).

## What must never be committed

- `cn.config` (real passwords)  
- Database backups (`.bak`, `.mdf`, …)  
- Exir / EasyTeb binaries (`General Lib`, `libs`, install copies)  
- Clinic patient data or license material  

## License / ownership

Sample module source is provided for Exir ecosystem developers as reference. Exir application binaries remain proprietary to ExirApp and are obtained only by installing Exir.

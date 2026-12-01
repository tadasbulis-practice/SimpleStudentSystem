# SimpleStudentSystem – šaka `dotnet-only`

OOP C# (KT-5) ir kiti .NET kursai: šioje šakoje yra **tik .NET projektai**.
Pilna sistema (PHP, Python, Node.js API, Flutter programa) – šaka `develop` / `main`.

| Projektas | Kas tai |
|---|---|
| `SimpleStudentApi` | .NET 8 Minimal API + EF Core + Swagger (SQL Server) |
| `SimpleStudent.Core` | bendra biblioteka: sugeneruotas API klientas, servisas, validacija, aplinkos |
| `SimpleStudent.ViewModels` | MVVM ViewModel'iai (WPF ir MAUI) |
| `SimpleStudentWpf` | Windows programa – XAML + MVVM |
| `SimpleStudentWinForms` | Windows programa – formų dizaineris + įvykiai |
| `SimpleStudentMaui` | Android, iOS, macOS, Windows – .NET MAUI (.NET 10) |
| `SimpleStudentFrontend` | web – Razor Pages |
| `SimpleStudentBlazorServer` | web – Blazor Interactive Server |
| `SimpleStudentBlazorWasm` | web – Blazor WebAssembly |

Solution failai: **`SimpleStudentDesktop.sln`** (.NET 8, Visual Studio 2022 – kolegijos kompiuteriai) ir
`SimpleStudentClients.sln` (+ MAUI, reikia .NET 10 SDK ir Visual Studio 2026).
Gidas: [docs/DotNet-Desktop-MAUI-klientai_LT.md](docs/DotNet-Desktop-MAUI-klientai_LT.md).

## Paleidimas

### 1. Duomenų bazė – Docker Desktop

```bash
docker compose -f docker-compose.databases.yml up -d mssqlserver
```

SQL Server: `localhost,1433`, vartotojas `sa`, slaptažodis `1Secure*Password1`.
(PostgreSQL taip pat yra – `… up -d --build postgres` – bet .NET API naudoja SQL Server.)

### 2a. API iš Visual Studio (rekomenduojama mokantis)

`SimpleStudentApi` → **Set as Startup Project** → **F5** → atsidaro http://localhost:6001/swagger.
`appsettings.Development.json` jau rodo į Docker SQL Server (`localhost,1433`); lentelė sukuriama automatiškai.

Kad kartu veiktų ir klientas: Solution → **Configure Startup Projects… → Multiple startup projects** →
`SimpleStudentApi` = Start ir `SimpleStudentWpf` (arba `SimpleStudentWinForms`) = Start.

### 2b. Arba API (ir web frontendai) Docker'yje

```bash
docker compose up -d --build simplestudentapi
docker compose up -d --build
```

Pirma komanda – tik API, antra – API ir visi web frontendai:
Razor http://localhost:6011 · Blazor Server http://localhost:6031 · Blazor WASM http://localhost:6041

### 3. Klientai

WPF / WinForms – **F5** Visual Studio. MAUI – žr. gidą. Programos viršuje galima pasirinkti aplinką:
**Dev** (šis API), **Test** / **Production** (tas pats kontraktas Supabase debesyje), **Custom**.

### Sustabdyti

```bash
docker compose down
docker compose -f docker-compose.databases.yml stop
```

---

## Dėstytojui: kaip atnaujinti šią šaką iš `develop`

Ši šaka **niekada nesujungiama į `develop`** (kitaip iš `develop` dingtų kiti projektai).
Naujus `develop` pakeitimus į ją perkeliame taip:

```bash
git checkout dotnet-only
git pull
git merge develop
```

Jei `develop` pakeitė čia ištrintus projektus, git praneš konfliktą („deleted in HEAD and modified in develop“) –
juos vėl ištriname ir užbaigiame:

```bash
git rm -r -q --ignore-unmatch SimpleStudentNodeApi SimpleStudentPhpApi SimpleStudentPhpFrontend SimpleStudentPythonApi SimpleStudentMobile
git commit -m "Merge develop into dotnet-only"
git push
```

`docker-compose.yml` šioje šakoje sutrumpintas (tik .NET servisai) – jei `develop` jį pakeitė, konflikte paliekame
šios šakos versiją: `git checkout --ours docker-compose.yml && git add docker-compose.yml`.

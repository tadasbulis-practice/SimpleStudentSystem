# SimpleStudent: WPF, WinForms ir .NET MAUI klientai

OOP C# (KT-5) · pavyzdinis projektas: programos su sisteminiu UI, naudojančios tą patį **.NET API**

Tas pats SimpleStudent API (`SimpleStudentApi`, .NET 8) dabar turi tris naujus klientus:

| Projektas | Kas tai | Platformos | .NET |
|---|---|---|---|
| `SimpleStudentWpf` | Windows programa, **XAML + MVVM** | Windows | 8 |
| `SimpleStudentWinForms` | Windows programa, **formų dizaineris + įvykiai** | Windows | 8 |
| `SimpleStudentMaui` | viena programa visoms platformoms, **XAML + MVVM** | Android, iOS, macOS, Windows | 10* |
| `SimpleStudent.Core` | bendra biblioteka: API klientas, servisas, validacija, aplinkos | visur | 8 |
| `SimpleStudent.ViewModels` | bendra biblioteka: ViewModel'iai (WPF ir MAUI) | visur | 8 |

\* .NET MAUI 8 nebepalaikomas nuo 2025-05-14 ir su dabartiniu Xcode nebesikompiliuoja, todėl MAUI projektas yra
.NET 10. Bendros bibliotekos lieka .NET 8 – .NET 10 projektas jas naudoja be pakeitimų.

Du solution failai (abiejuose yra ir `SimpleStudentApi`):

| Failas | Projektai | Reikia |
|---|---|---|
| `SimpleStudentDesktop.sln` | API, Core, ViewModels, **WPF, WinForms** | .NET 8 SDK, Visual Studio 2022 (17.8+) arba naujesnė – **kolegijos kompiuteriai** |
| `SimpleStudentClients.sln` | viskas + **MAUI** | .NET 10 SDK + MAUI darbo krūvis, Visual Studio 2026 (Windows) arba Xcode 27.2+ (macOS) |

### Kas kur veikia

| Kompiuteris | WPF / WinForms | MAUI |
|---|---|---|
| Kolegija: Windows + VS 2022 + .NET 8 | ✔ `SimpleStudentDesktop.sln` | ✖ (reikia VS 2026 ir .NET 10 SDK) |
| Windows + VS 2026 + .NET 10 SDK | ✔ abu solution failai | ✔ Windows, Android |
| macOS | tik kompiliuojasi (paleisti – ne) | ✔ macOS (Mac Catalyst), iOS, Android |
| Linux | tik kompiliuojasi | ✔ tik Android |

.NET 10 SDK kompiliuoja ir .NET 8 projektus, todėl su juo atsidaro abu solution failai.

---

## 1. Architektūra: sluoksniai

```
 ┌──────────────────────────┐ ┌───────────────────────────┐ ┌──────────────────────────┐
 │ SimpleStudentWpf         │ │ SimpleStudentMaui         │ │ SimpleStudentWinForms    │   UI (View)
 │ MainWindow.xaml          │ │ MainPage.xaml             │ │ MainForm, StudentForm    │   – tik rodymas
 │ WpfDialogService         │ │ MauiDialogService         │ │ (įvykių apdorojimas)     │
 └────────────┬─────────────┘ └─────────────┬─────────────┘ └────────────┬─────────────┘
              │      {Binding ...}          │                            │
              ▼                             ▼                            │
 ┌───────────────────────────────────────────────────────────┐          │
 │ SimpleStudent.ViewModels                                  │          │   ViewModel
 │ MainViewModel, StudentEditorViewModel, IDialogService     │          │   – UI logika be UI tipų
 └─────────────────────────────┬─────────────────────────────┘          │
                               ▼                                        ▼
 ┌────────────────────────────────────────────────────────────────────────────────────┐
 │ SimpleStudent.Core                                                                 │   Model / Services
 │ IStudentService → StudentService · StudentValidator · ApiConnection · ApiErrors    │
 │ ApiClient/StudentApiClient.g.cs (sugeneruotas NSwag iš swagger.json)               │
 └────────────────────────────────────────┬───────────────────────────────────────────┘
                                          │ HTTP + JSON
                                          ▼
          Dev: SimpleStudentApi (.NET 8, Docker, http://localhost:6001) → SQL Server
          Test / Production: Supabase Edge Function (tas pats kontraktas)
```

**Taisyklė:** kiekvienas sluoksnis žino tik apie žemesnį. UI nekviečia HTTP, ViewModel nežino, kas yra `Window`
ar `ContentPage`, `Core` nežino apie jokį UI.

---

## 2. OOP sąvokos – kur jas rasti kode

| Sąvoka | Kur | Ką pamatyti |
|---|---|---|
| **Inkapsuliacija** | `Core/Configuration/ApiConnection.cs` | `Environment`, `CustomBaseUrl` – `private set`; keičiami tik per `Select()`, kuris patikrina adresą ir sukuria naują klientą |
| **Abstrakcija (interfeisas)** | `Core/Services/IStudentService.cs` | UI priklauso nuo „ką galima daryti“, ne nuo HTTP. Kitas įgyvendinimas (failas, testinis) – be UI pakeitimų |
| **Polimorfizmas** | `IDialogService` → `WpfDialogService`, `MauiDialogService` | Tas pats `MainViewModel` kviečia `ConfirmAsync()` – WPF rodo `MessageBox`, MAUI – `DisplayAlertAsync` |
| **Priklausomybių injekcija (DI)** | `SimpleStudentWpf/App.xaml.cs`, `SimpleStudentWinForms/Program.cs`, `SimpleStudentMaui/MauiProgram.cs` | Objektai kuriami vienoje vietoje (composition root) ir perduodami per konstruktorių; MAUI – su DI konteineriu (`builder.Services.AddSingleton<...>()`) |
| **Partial klasės** | `Core/Models/Student.Partial.cs` | Sugeneruota klasė `Student` papildyta `ToString()` ir `Clone()` atskirame faile – generatorius jo neperrašys |
| **Paveldėjimas** | `MainViewModel : ObservableObject`, `MainForm : Form` | Bazinė klasė duoda `PropertyChanged` / lango elgseną |
| **Įvykiai (events)** | `ApiConnection.Changed`; WinForms `btnNew_Click`, `cmbEnvironment_SelectionChangeCommitted` | Klasikinis .NET pranešimų mechanizmas |
| **Record** | `Core/Configuration/ApiEnvironment.cs` → `EnvironmentOption` | Nekintamas duomenų objektas su `ToString()` perrašymu |
| **Enum** | `ApiEnvironment` (Dev, Test, Production, Custom) | Ribotas reikšmių rinkinys vietoj „magiškų“ eilučių |
| **Statinė klasė** | `StudentValidator`, `ApiErrors` | Funkcijos be būsenos |
| **Atributai** | sugeneruotas `Student`: `[StringLength(100)]`, `[Range(2000, 2100)]` | `StudentValidator` juos skaito per `Validator.TryValidateObject` |
| **Pattern matching** | `ApiErrors.ToMessage` – `switch` išraiška | Klaidos tipas → pranešimas |

### MVVM (WPF ir MAUI) vs. įvykiai (WinForms)

| | WPF / MAUI (MVVM) | WinForms |
|---|---|---|
| Kur logika | `MainViewModel` (bendras abiem) | `MainForm.cs` (įvykių apdorojimas) |
| Kaip UI gauna duomenis | `{Binding Students}` – automatiškai, per `INotifyPropertyChanged` | `gridStudents.DataSource = _list` + rankinis atnaujinimas |
| Mygtukai | `Command="{Binding SaveCommand}"` | `btnOk.Click += btnOk_Click` |
| Ar galima testuoti be UI | taip – ViewModel yra paprasta klasė | sunkiau – logika forma |
| Kodo `MainWindow.xaml.cs` / `MainPage.xaml.cs` | beveik tuščias | – |

**CommunityToolkit.Mvvm** sugeneruoja šabloninį kodą:

```csharp
[ObservableProperty] private string _firstName = "";   // → public string FirstName { get; set; } + PropertyChanged
[RelayCommand] private async Task LoadAsync() { ... }    // → public IAsyncRelayCommand LoadCommand
```

---

## 3. Paleidimas

### 3.1 API (Dev aplinka) – Docker

Iš repozitorijos šaknies:

```bash
docker-compose -f docker-compose.infra.yml up -d
docker-compose up -d --build simplestudentapi
```

Patikrinkite: http://localhost:6001/swagger

**Arba tik duomenų bazė Docker'yje, o API – iš Visual Studio:**

```bash
docker compose -f docker-compose.databases.yml up -d mssqlserver
```

`SimpleStudentApi` → **Set as Startup Project** → **F5** (http://localhost:6001/swagger). Kad kartu veiktų ir klientas:
Solution → **Configure Startup Projects… → Multiple startup projects** → `SimpleStudentApi` ir `SimpleStudentWpf` = Start.
Tas pats failas paleidžia ir PostgreSQL (`… up -d --build postgres`) arba abu serverius (`… up -d`).

Be Docker galima naudoti **Test** aplinką (Supabase) – pasirinkite ją programoje.

### 3.2 Windows: Visual Studio

**Kolegijos kompiuteriai (.NET 8, Visual Studio 2022):**

1. Atidarykite **`SimpleStudentDesktop.sln`** (ne `SimpleStudentClients.sln` – jame esantis MAUI projektas
   VS 2022 neužsikraus ir trukdys kompiliuoti).
2. Dešiniu pelės klavišu ant `SimpleStudentWpf` (arba `SimpleStudentWinForms`) → **Set as Startup Project** → **F5**.

**MAUI (Visual Studio 2026 + .NET 10 SDK):**

1. Atidarykite `SimpleStudentClients.sln`.
2. `SimpleStudentMaui` → **Set as Startup Project** → viršuje pasirinkite **Windows Machine**
   (arba Android emuliatorių) → **F5**.
   Reikia Visual Studio darbo krūvio **.NET Multi-platform App UI development**.

### 3.3 Komandinė eilutė (Windows, macOS, Linux)

```bash
dotnet run --project SimpleStudentWpf          # tik Windows
dotnet run --project SimpleStudentWinForms     # tik Windows
```

MAUI (vieną kartą: `dotnet workload install maui`):

```bash
dotnet build SimpleStudentMaui -f net10.0-maccatalyst                   # macOS: pirmiausia sukompiliuoti
dotnet build SimpleStudentMaui -t:Run -f net10.0-maccatalyst            # macOS: paleisti
dotnet build SimpleStudentMaui -t:Run -f net10.0-android                # paleistas Android emuliatorius
dotnet build SimpleStudentMaui -t:Run -f net10.0-windows10.0.19041.0    # Windows
```

macOS / Linux: WPF ir WinForms projektai **kompiliuojasi** (`EnableWindowsTargeting`), bet paleisti juos galima tik
Windows. Linux MAUI palaiko tik Android taikinį.

### 3.4 Aplinkos programoje

| Aplinka | API | Adresas | Rašymas |
|---|---|---|---|
| **Dev** (numatytoji) | .NET API Docker'yje | `http://localhost:6001` (Android emuliatorius – `http://10.0.2.2:6001`) | ✔ |
| **Test** | Supabase Edge Function | `https://xkkzlqedgvztdlvgerbu.supabase.co/functions/v1/simplestudent-api` | ✔ |
| **Production** | Supabase Edge Function | `https://ptkcvmldafnczhrixvcf.supabase.co/functions/v1/simplestudent-api` | tik skaityti (New / Edit / Delete išjungti) |
| **Custom** | bet kuris | pvz. `http://192.168.1.20:6001` – API kito kompiuterio Docker'yje | ✔ |

Visi klientai veikia su visomis aplinkomis, nes visi API laikosi to paties kontrakto (`swagger.json`).

---

## 4. Užduotys studentams

1. **Paieška (MVVM).** `MainViewModel` pridėkite `SearchText` ir filtruotą sąrašą (pagal vardą / pavardę).
   Prijunkite prie WPF ir MAUI. Kiek kodo reikėjo kiekviename UI? Kodėl?
2. **Tas pats WinForms.** Pridėkite paieškos laukelį `MainForm` su `TextChanged` įvykiu. Palyginkite su 1 užduotimi.
3. **Polimorfizmas: `InMemoryStudentService`.** Sukurkite klasę, kuri įgyvendina `IStudentService` ir laiko studentus
   `List<Student>` atmintyje. Composition root'e pakeiskite `StudentService` į ją – programa veikia be API.
   Kurių klasių keisti nereikėjo?
4. **Nauja funkcija per visus sluoksnius:** „Fakultetas“ – API jau turi `GET /api/faculty`
   (`IStudentApiClient.GetFacultyAsync`). Pridėkite metodą į `IStudentService`, savybę į `MainViewModel`,
   rodinį į WPF ir MAUI.
5. **Unit testai.** Sukurkite xUnit projektą ir patikrinkite `StudentValidator` (tuščias vardas, blogas el. paštas,
   1999 metai) ir `MainViewModel` su `InMemoryStudentService` (3 užduotis) – be jokio UI.

---

## 5. Problemos

| Simptomas | Priežastis / sprendimas |
|---|---|
| „Cannot reach the API“ Dev aplinkoje | Neveikia Docker: `docker ps` turi rodyti `simplestudentapi` ir `mssqlserver` |
| Android emuliatorius: Dev neveikia | Emuliatoriuje `localhost` – pats telefonas; programa jau naudoja `10.0.2.2:6001`. Tikras telefonas – **Custom** su kompiuterio IP |
| 404 su Supabase adresu kitoje programoje | Bazinis adresas su keliu turi baigtis `/` (`ApiConnection.ToBaseUri` tai daro automatiškai) |
| Production: New / Edit / Delete pilki | Taip ir turi būti – Production tik skaitymui |
| `NETSDK1147` / MAUI darbo krūvis nerastas | `dotnet workload install maui` su .NET 10 SDK (macOS / Linux – `sudo dotnet workload install maui`) |
| VS 2022: `SimpleStudentMaui` „unloaded“ / `NETSDK1045 … net10.0` | VS 2022 nepalaiko .NET 10 – atidarykite `SimpleStudentDesktop.sln` arba naudokite VS 2026 |
| macOS: programa pasileidžia ir iškart užsidaro | Paleiskite tiesiai iš terminalo `…/SimpleStudent.app/Contents/MacOS/SimpleStudentMaui` – matysite .NET išimtį |
| WPF / WinForms nepasileidžia, reikia .NET 8 | Įdiekite **.NET 8 Desktop Runtime** (Visual Studio dažniausiai jau turi) |
| macOS: „This version of .NET for MacCatalyst requires Xcode 27.x“ | MAUI darbo krūvis susietas su konkrečia Xcode versija. Atnaujinkite Xcode, arba laikinai: `dotnet build … -p:ValidateXcodeVersion=false` |
| macOS: `codesign` – „resource fork, Finder information, or similar detritus not allowed“ | Projektas iCloud Drive aplanke (pvz. `~/Documents`): iCloud prideda failams atributų. `SimpleStudentMaui/Directory.Build.props` Mac'e nukreipia `bin/` ir `obj/` į `~/Library/Caches/SimpleStudentSystem/` – ištrinkite seną `SimpleStudentMaui/bin` ir `obj` |
| `MT7199`: Info.plist neturi `UIApplicationSceneManifest` | Nuo Xcode 27 reikalingas scene gyvavimo ciklas – projekte jau yra (`Platforms/iOS` ir `Platforms/MacCatalyst`: `SceneDelegate.cs` + scene manifestas `Info.plist`) |
| macOS: MAUI programa negauna duomenų | `Platforms/MacCatalyst/Entitlements.plist` turi `com.apple.security.network.client = true` |

## 6. API klientas iš naujo

Pasikeitus API kontraktui (`swagger.json`):

```bash
cd SimpleStudent.Core/ApiClient
bash generate-client.sh          # Windows: .\generate-client.ps1
```

Sugeneruojamas `StudentApiClient.g.cs` – jo **nekeičiame ranka**; papildymai rašomi `Models/Student.Partial.cs`.

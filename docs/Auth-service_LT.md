# Autorizacijos servisas – SimpleStudentAuth (1 etapas)

> **Tikslas.** API turi aptarnauti tik **žinomas klientų programas**. Kiekviena programa (WPF, WinForms, MAUI, Swagger UI)
> iš atskiro **autorizacijos serviso** gauna *access token* (JWT) ir siunčia jį su kiekviena užklausa.
> API patikrina tokeną **pats**, be papildomo skambučio į autorizacijos servisą.
>
> 1 etapas: **OAuth 2.0 client credentials** (programos autentifikacija), veikia tik **Dev** aplinkoje (Docker).
> Debesyje (Supabase Test / Production) autentifikacija kol kas neįjungta.

---

## 1. Architektūra

```mermaid
sequenceDiagram
    autonumber
    participant C as Klientas (WPF / WinForms / MAUI / Swagger UI)
    participant A as SimpleStudentAuth :6050
    participant API as SimpleStudentApi :6001
    participant DB as AuthDb (SQL Server)

    C->>A: POST /connect/token<br/>grant_type=client_credentials, client_id, client_secret, scope
    A->>DB: rasti klientą, patikrinti slaptažodžio hash (PBKDF2)
    A-->>C: { access_token (JWT, RS256), expires_in: 3600, scope }
    Note over C: tokenas saugomas atmintyje ~1 val.
    C->>API: GET /api/students<br/>Authorization: Bearer eyJhbGciOi...
    API->>A: (tik pirmą kartą) /.well-known/openid-configuration → jwks.json
    Note over API: tikrina parašą (viešu raktu), iss, aud, exp, scope
    API-->>C: 200 OK / 401 (nėra tokeno) / 403 (trūksta scope)
```

| Konteineris | Portas | Kas tai |
|---|---|---|
| `simplestudentauth` | **6050** → 8080 | Token serveris: `/connect/token`, `/.well-known/*`, Swagger |
| `simplestudentapi` | 6001 → 8080 | Tikrina JWT (`AddJwtBearer`), politikos `students.read` / `students.write` |
| `mssqlserver` | 1433 | Dvi **atskiros** DB: `StudentDb` (API) ir `AuthDb` (auth servisas) |

**Kodėl atskiras servisas?** Kiekviena API (.NET, Node, Python, PHP) gali tikrinti tuos pačius tokenus.
Joms reikia tik žinoti išdavėjo (*issuer*) adresą ir parsisiųsti viešąjį raktą. Tai **heterogeninės sistemos** principas:
servisus jungia **standartas** (OAuth 2.0, JWT, JWKS), o ne bendras kodas.

---

## 2. Endpointai (SimpleStudentAuth)

| Metodas | Adresas | Paskirtis |
|---|---|---|
| POST | `/connect/token` | Išduoda tokeną (`application/x-www-form-urlencoded`) |
| GET | `/.well-known/openid-configuration` | *Discovery*: issuer, token_endpoint, jwks_uri, scopes |
| GET | `/.well-known/jwks.json` | **Viešasis** RSA raktas parašui tikrinti |
| GET | `/api/info` | Serviso informacija |
| GET | `/swagger` | Swagger UI |

### Registruoti klientai (Dev)

Klientai nurodyti `SimpleStudentAuth/appsettings.json` → `Auth:Clients`. Paleidimo metu jie įrašomi į `AuthDb.Clients`
(slaptažodis saugomas **tik kaip hash**).

| client_id | client_secret (Dev) | Scopes |
|---|---|---|
| `simplestudent-wpf` | `wpf-dev-secret` | students.read students.write |
| `simplestudent-winforms` | `winforms-dev-secret` | students.read students.write |
| `simplestudent-maui` | `maui-dev-secret` | students.read students.write |
| `swagger-ui` | `swagger-dev-secret` | students.read students.write |
| `simplestudent-reader` | `reader-dev-secret` | students.read (tik skaityti) |

> ⚠️ Slaptažodžiai repozitorijoje vieši **tyčia**, nes tai mokomasis projektas. Realioje sistemoje jie būtų aplinkos kintamuosiuose
> arba *secret store*, o `appsettings.json` jų nebūtų.

---

## 3. Paleidimas

```bash
docker-compose -f docker-compose.databases.yml up -d
docker-compose up -d --build simplestudentauth simplestudentapi
docker logs simplestudentauth
```

Loguose turi matytis `New signing key created` (pirmą kartą) ir `AuthDb ready, 5 clients seeded`.

Be Docker (Visual Studio / `dotnet run`): paleiskite `SimpleStudentAuth` (http://localhost:6050) ir `SimpleStudentApi` (http://localhost:6001).
Abiejų `appsettings.json` jau nukreipti į `localhost`.

---

## 4. Išbandymas su curl

Tokeno gavimas:

```bash
curl -s -X POST http://localhost:6050/connect/token -d grant_type=client_credentials -d client_id=simplestudent-wpf -d client_secret=wpf-dev-secret
```

Atsakymas:

```json
{ "access_token": "eyJhbGciOiJSUzI1NiIs...", "token_type": "Bearer", "expires_in": 3600, "scope": "students.read students.write" }
```

Įklijuokite `access_token` į https://jwt.io ir pamatysite `iss`, `aud`, `sub`, `scope`, `exp`.
**Payload nėra užšifruotas.** Jį saugo tik parašas, todėl į tokeną niekada nedėkite slaptos informacijos.

Klaidos (RFC 6749 §5.2):

```bash
curl -s -X POST http://localhost:6050/connect/token -d grant_type=client_credentials -d client_id=simplestudent-wpf -d client_secret=neteisingas
curl -s -X POST http://localhost:6050/connect/token -d grant_type=client_credentials -d client_id=simplestudent-reader -d client_secret=reader-dev-secret -d scope=students.write
```

Atsakymai: `invalid_client` (401) ir `invalid_scope` (400).

API užklausa su tokenu (macOS / Linux / Git Bash):

```bash
TOKEN=$(curl -s -X POST http://localhost:6050/connect/token -d grant_type=client_credentials -d client_id=simplestudent-wpf -d client_secret=wpf-dev-secret | sed -E 's/.*"access_token":"([^"]+)".*/\1/')
curl -i http://localhost:6001/api/students -H "Authorization: Bearer $TOKEN"
```

PowerShell (Windows):

```powershell
$t = (Invoke-RestMethod -Method Post http://localhost:6050/connect/token -Body @{grant_type="client_credentials"; client_id="simplestudent-wpf"; client_secret="wpf-dev-secret"}).access_token
Invoke-RestMethod http://localhost:6001/api/students -Headers @{Authorization="Bearer $t"}
```

---

## 5. Apsaugos įjungimas: `Auth:Required`

Pagal nutylėjimą `Auth:Required = false`: tokenas tikrinamas, jei atsiųstas, bet užklausos be tokeno irgi praleidžiamos.
Taip niekas nesugenda (Razor, Blazor, PHP frontendai tokenų dar nesiunčia).

Įjungimas Docker aplinkoje: `docker-compose.yml` → `simplestudentapi` → `Auth__Required: "true"`, tada:

```bash
docker-compose up -d simplestudentapi
curl -i http://localhost:6001/api/students
curl -i http://localhost:6001/api/info
```

| Užklausa | `Required=false` | `Required=true` |
|---|---|---|
| GET `/api/students` be tokeno | 200 | **401** |
| GET su `simplestudent-reader` tokenu | 200 | 200 |
| POST su `simplestudent-reader` tokenu | 201 | **403** (nėra `students.write`) |
| Pasibaigęs / suklastotas tokenas | 401 | 401 |
| GET `/api/info` | 200 | 200 (visada atviras) |

Swagger UI (http://localhost:6001/swagger): spauskite **Authorize**, pažymėkite scopes ir dar kartą **Authorize**.
Laukai jau užpildyti `swagger-ui` klientu. Po to visi „Try it out“ siunčia `Authorization: Bearer ...`.

---

## 6. Kodas: kur ko ieškoti (OOP)

### SimpleStudentAuth

| Klasė / interfeisas | Atsakomybė | OOP / dizaino principas |
|---|---|---|
| `TokenEndpoint` | Priima OAuth užklausą, tikrina grant_type, klientą, scope | Plonas „controller“ sluoksnis |
| `IClientStore` → `EfClientStore` | Klientų paieška ir *seed* (`AuthDb`) | **Repository**, DIP: endpointas nežino apie SQL Server |
| `ISecretHasher` → `Pbkdf2SecretHasher` | Slaptažodžio hash su druska (salt), 100 000 iteracijų | Strategija: galima pakeisti į Argon2 nekeičiant kitų klasių |
| `ISigningKeyProvider` → `RsaSigningKeyProvider` | RSA raktas: privatus pasirašyti, viešas publikuoti (JWK) | Inkapsuliacija: privatus raktas neišeina iš klasės |
| `ITokenService` → `JwtTokenService` | Sukuria ir pasirašo JWT | SRP; 3 etape bus `CreateUserToken` |
| `AuthOptions` | Konfigūracija (`Auth` sekcija) | Options pattern |
| `DiscoveryEndpoints` | `openid-configuration`, `jwks.json` | Standartas vietoje bendro kodo |

### SimpleStudentApi (`Program.cs`)

- `AddAuthentication().AddJwtBearer(...)`: `MetadataAddress` nurodo, iš kur parsisiųsti raktus.
  Tikrinami `ValidIssuer` ir `ValidAudience`, `exp` tikrinamas automatiškai.
- `AddAuthorization`: politikos `students.read` ir `students.write` tikrina `scope` claim.
- Endpointuose naudojamas `.RequireAuthorization("students.read")` (GET) arba `"students.write"` (POST, PUT, DELETE).
- `UseAuthentication()` ir `UseAuthorization()` turi būti **po** `UseCors()`, bet **prieš** endpointus.

### SimpleStudent.Core (.NET klientai)

| Klasė | Atsakomybė |
|---|---|
| `ClientCredentials` | client_id, secret, token URL (record) |
| `ITokenProvider` → `ClientCredentialsTokenProvider` | Gauna tokeną ir **kešuoja** iki galiojimo pabaigos (−1 min.); `SemaphoreSlim` užtikrina, kad lygiagrečios užklausos siųstų tik vieną tokeno užklausą |
| `BearerTokenHandler` (`DelegatingHandler`) | Prideda `Authorization: Bearer ...` prie **kiekvienos** užklausos. Sugeneruotas `StudentApiClient` apie tai nežino (**Decorator**) |
| `ApiConnection` | Dev aplinkoje `HttpClient` sukuria su `BearerTokenHandler`, Test / Production be jo |

Kompozicijos šaknys: `SimpleStudentWpf/App.xaml.cs`, `SimpleStudentWinForms/Program.cs` ir `SimpleStudentMaui/MauiProgram.cs`.
Android emuliatoriuje adresas yra `http://10.0.2.2:6050/connect/token`.

---

## 7. Svarbu suprasti: kodėl to dar nepakanka

Client credentials skirta **konfidencialiems klientams**, t. y. serveriams, kurie slaptažodį gali paslėpti.
WPF, WinForms, MAUI, Flutter ir Blazor WASM yra **vieši klientai**: slaptažodį galima ištraukti iš įdiegtų failų arba
naršyklės įrankiais. 1 etapas parodo **mechanizmą** (tokenai, parašai, scopes), bet tikros apsaugos nuo „svetimų“
programų nesuteikia.

Tikra apsauga atsiranda, kai prisijungia **vartotojas** (3 etapas): Authorization Code + PKCE, be slaptažodžio programoje.

---

## 8. Etapai

| Etapas | Kas | Būsena |
|---|---|---|
| 1 | Client credentials, JWT (RS256), JWKS, .NET API + .NET klientai, Dev (Docker) | ✅ šis branch'as |
| 2 | Web frontendai (Razor, Blazor Server) gauna tokenus serverio pusėje; tokenų tikrinimas Node / Python / PHP API | planuojama |
| 3 | Vartotojų prisijungimas: Authorization Code + PKCE, **Google** kaip išorinis IdP; rolės `reader` / `editor` | planuojama |
| 4 | Auth servisas kitomis technologijomis (Node, Python, PHP) su tuo pačiu kontraktu; diegimas į debesį | idėja |

---

## 9. Dažnos problemos

| Simptomas | Priežastis / sprendimas |
|---|---|
| API loguose `IDX10500: Signature validation failed` | Raktas pasikeitė (ištrintas `auth_keys` volume). Gaukite naują tokeną |
| `IDX20803: Unable to obtain configuration` | API nepasiekia `MetadataAddress`. Docker'yje turi būti `http://simplestudentauth:8080/...`, ne `localhost` |
| `IDX10205: Issuer validation failed` | `Auth__Issuer` skiriasi tarp auth serviso ir API |
| Klientas rodo „Cannot reach the auth service“ | Neveikia `simplestudentauth` konteineris arba blogas portas (6050) |
| Swagger „Authorize“ grąžina „Failed to fetch“ | Auth servisas neveikia arba neteisingas `Auth__PublicTokenUrl` |
| 403 su teisingu tokenu | Tokenas neturi reikiamo scope, pvz., `simplestudent-reader` daro POST |

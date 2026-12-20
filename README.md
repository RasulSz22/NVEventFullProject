# NVEventFullProject · NV Bilet

NV Bilet tədbir axtarmaq, bilet rezervasiya etmək və rezervasiyaları idarə etmək üçün hazırladığım veb tətbiqdir. İstifadəçi tədbiri seçir, bilet sayını göstərir və rezervasiyanın vəziyyətini **Biletlərim** bölməsində izləyir. Admin tədbirləri, rezervasiyaları və istifadəçi hesablarını idarə edir.

**İşləmə mühiti** — Docker Compose ilə lokal hazırlama və test. Canlı serverə yerləşdirmə aparılmayıb. Tətbiq bilet qiymətini hesablayır, ödəniş qəbul etmir.

## Layihəni necə hazırladım

| Mərhələ | Görülən iş |
| --- | --- |
| 1. REST API | Qeydləri yaddaşda saxlayan üç endpoint yazdım. Server yenidən başladıqda qeydlər silinir. |
| 2. CRUD və MSSQL | Tədbirlərin yaradılması, oxunması, redaktəsi və silinməsini EF Core ilə SQL Server-ə bağladım. Sxem dəyişikliklərini migration-larla idarə etdim. |
| 3. Giriş və qeydiyyat | Şifrələri ASP.NET Core PasswordHasher ilə heşlədim. JWT ilə giriş və qorunan profil endpoint-i əlavə etdim. |
| 4. Əlaqələr və validasiya | İstifadəçiləri tədbirlərlə Bookings cədvəli vasitəsilə əlaqələndirdim. Bilet sayını, tutumu və təkrar rezervasiyaları yoxladım. Xətaları mərkəzi handler vasitəsilə qaytardım. |
| 5. Rollar və siyahılar | Admin və User icazələrini ayırdım. Axtarış, filtrləmə, sıralama və səhifələmə əlavə etdim. API və SQL Server üçün lokal Docker mühiti qurdum. |
| Frontend | React interfeysini Fetch API və Vite proxy ilə backend-ə bağladım. Tədbirlər MSSQL-dən API vasitəsilə gəlir. |

## Texnologiyalar və alətlər

| Sahə | Alətlər |
| --- | --- |
| Backend | C#, .NET 9, ASP.NET Core Web API, Dependency Injection |
| Məlumatlar | Microsoft SQL Server, EF Core 9, Fluent API, LINQ, migrations, SSMS |
| Giriş və icazələr | JWT Bearer, PasswordHasher, rol əsaslı avtorizasiya |
| Validasiya və API sənədləri | FluentValidation, Data Annotations, ProblemDetails, OpenAPI, Swagger UI |
| Frontend | React, TypeScript, Vite, CSS, Lucide React, Manrope |
| Hazırlama və test | Visual Studio, VS Code, PowerShell, npm, Playwright, Microsoft Edge |
| Konteynerlər və versiya idarəetməsi | Docker Desktop, WSL 2, Docker Compose, Git, GitHub |

## Kodun quruluşu

| Qovluq | Vəzifəsi |
| --- | --- |
| [API](backend/NVProjectLab.API) | Controller-lər, JWT yoxlaması, Swagger və xəta cavabları |
| [Application](backend/NVProjectLab.Application) | Servislər, DTO-lar, interfeyslər, validatorlar və səhifələmə |
| [Domain](backend/NVProjectLab.Domain) | Entity-lər, istifadəçi rolları və rezervasiya statusları |
| [Infrastructure](backend/NVProjectLab.Infrastructure) | DbContext, repository-lər, migration-lar, transaction-lar və ilkin admin hesabı |
| [Frontend](frontend/nvprojectlab-client) | Azərbaycan dilində istifadəçi və admin interfeysi |

```mermaid
flowchart LR
    UI[React] -->|HTTP JSON| API[ASP.NET Core API]
    API --> Services[Application]
    Services -->|Repository interfeysləri| Data[Infrastructure]
    Data -->|EF Core| DB[(SQL Server)]
```

### Rezervasiya qaydaları

- İstifadəçi ID-si JWT-dən alınır. Backend ümumi qiyməti rezervasiya anındakı bilet qiymətinə əsasən hesablayır.
- Bir rezervasiyada 1–10 bilet seçmək olar. Pending və Confirmed rezervasiyaları tutumdan çıxılır.
- Eyni istifadəçi eyni tədbir üçün yalnız bir aktiv rezervasiya yarada bilər. Ləğv edilmiş rezervasiya tarixçədə qalır.
- Son bilet üçün paralel sorğuları Serializable transaction ilə yoxladım. SQL Server 1205 xətası baş verdikdə API 409 qaytarır.

## Lokal işə salma

Docker Desktop (Linux containers), Node.js 22.12+ və npm tələb olunur. Backend-i Visual Studio-da ayrıca build etmək üçün .NET 9 SDK lazımdır.

### 1. Layihəni götür

```powershell
git clone https://github.com/RasulSz22/NVEventFullProject.git
cd NVEventFullProject
```

### 2. Lokal parametrləri hazırla

Yeni klonda aşağıdakı əmrləri repository kökündə icra et. Mövcud .env faylını dəyişmə.

```powershell
if (!(Test-Path .env)) { Copy-Item .env.example .env }
notepad .env
```

| Dəyişən | Təyinat |
| --- | --- |
| NV_SQL_PASSWORD | SQL Server üçün güclü, unikal şifrə |
| NV_ADMIN_PASSWORD | İlkin Admin üçün ayrıca, ən azı 12 simvollu şifrə |
| NV_JWT_KEY | 64 təsadüfi baytın Base64 dəyəri |

JWT açarını PowerShell-də yaratmaq üçün aşağıdakı əmrləri icra et və nəticəni NV_JWT_KEY sahəsinə yapışdır.

```powershell
$bytes = New-Object byte[] 64
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$rng.Dispose()
[Convert]::ToBase64String($bytes) | Set-Clipboard
```

.env lokal qalmalıdır. [Compose faylı](docker-compose.yml) SQL Server Developer konteynerini test məqsədilə başladır və Microsoft SQL Server lisenziya şərtlərinin qəbulunu nəzərdə tutur.

### 3. Backend və frontend-i başlat

```powershell
docker compose up -d --build
docker compose ps
cd frontend/nvprojectlab-client
npm ci
npm run dev
```

[Sayt](http://127.0.0.1:5173/) · [Swagger](http://localhost:5080/swagger) · [OpenAPI JSON](http://localhost:5080/openapi/v1.json)

İlk açılışda migration-lar tətbiq olunur və ilkin admin hesabı yaradılır. Admin e-poçtu `admin@nvprojectlab.local`, şifrə isə ilk açılışdakı NV_ADMIN_PASSWORD dəyəridir. Yeni bazada tədbir siyahısı boş olur. Admin hesabı ilə tədbir yarat, sonra ayrıca istifadəçi hesabından rezervasiyanı yoxla.

## API xəritəsi

| Resurs | Endpoint-lər |
| --- | --- |
| Notes | GET və POST /api/Notes, GET /api/Notes/{id} |
| Auth | POST /api/Auth/register, POST /api/Auth/login, GET /api/Auth/me |
| Events | GET və POST /api/Events, GET, PUT və DELETE /api/Events/{id} |
| Bookings | GET və POST /api/Bookings, GET /api/Bookings/my-bookings, GET /api/Bookings/{id}, PATCH /api/Bookings/{id}/cancel və /status |
| Users | GET /api/Users, GET /api/Users/{id}, PATCH /api/Users/{id}/role və /status |

Swagger-də Login cavabındakı token-i **Authorize** pəncərəsinə daxil et. Tədbir axtarışı üçün nümunə sorğu aşağıdadır.

```http
GET /api/Events?Search=Jazz&MinPrice=10&SortBy=Price&PageNumber=1&PageSize=6
```

## Build və yoxlama

Repository kökündən backend-i yoxla.

```powershell
dotnet build backend/NVProjectLab.sln -c Release
```

Frontend qovluğunda `npm run build` icra et. Sayt açıq olduqda `node smoke.mjs` Microsoft Edge ilə interfeysi yoxlayır. API üzərində giriş, icazələr, rezervasiya statusları, təkrar sifariş, tutum, filtrləmə və paralel sorğular ayrıca sınaqdan keçirilib.

Frontend-i Ctrl+C ilə, konteynerləri repository kökündə `docker compose stop` ilə dayandır. SQL məlumatları Docker volume-da qalır. Repository-də lokal baza, şifrələr və tokenlər saxlanılmır.

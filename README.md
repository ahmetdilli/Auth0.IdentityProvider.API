# Auth0 Identity Provider API

Auth0 ile kayıt, giriş ve JWT doğrulama işlemlerini gösteren ASP.NET Core minimal API örneğidir.

## Özellikler

- Auth0 Database Connection üzerinden kullanıcı kaydı
- Resource Owner Password Realm grant ile kullanıcı giriş işlemi
- JWT Bearer token doğrulama
- Yetkilendirilmiş test endpoint'i
- Swagger UI, Scalar ve OpenAPI dokümantasyonu
- Tüm origin, HTTP metodu ve header'lara açık CORS politikası

## Teknolojiler

- .NET 10
- ASP.NET Core Minimal APIs
- Auth0
- JWT Bearer Authentication
- Swagger / OpenAPI
- Scalar

## Gereksinimler

- .NET 10 SDK
- Bir Auth0 tenant hesabı
- Auth0 üzerinde yapılandırılmış bir API ve uygulama

## Çalıştırma

Proje klasörüne geçin:

```powershell
cd .\Auth0.IdentityProvider.API
```

Bağımlılıkları yükleyin ve uygulamayı çalıştırın:

```powershell
dotnet restore
dotnet run --launch-profile http
```

Varsayılan adresler:

- HTTP: `http://localhost:5135`
- HTTPS: `https://localhost:7151`
- Swagger UI: `http://localhost:5135/swagger`
- Scalar: `http://localhost:5135/scalar/v1`
- OpenAPI JSON: `http://localhost:5135/openapi/v1.json`

Launch profili kullanılmadan çalıştırılmak istenirse:

```powershell
dotnet run --project .\Auth0.IdentityProvider.API\Auth0.IdentityProvider.API.csproj
```

## Endpointler

| Metot | Yol | Yetkilendirme | Açıklama |
|---|---|---|---|
| `GET` | `/register` | Gerekmiyor | Tanımlı test kullanıcıyla Auth0 üzerinde kayıt işlemi yapar |
| `GET` | `/login` | Gerekmiyor | Tanımlı test kullanıcısı için Auth0'dan token alır |
| `GET` | `/auth-test` | Bearer token gerekli | JWT doğrulamasını ve API erişimini test eder |

### Kullanıcı kaydı

```http
GET http://localhost:5135/register
```

Başarılı istek Auth0 register cevabını JSON olarak döndürür.

### Kullanıcı girişi

```http
GET http://localhost:5135/login
```

Başarılı istek aşağıdaki gibi bir erişim tokenı içeren Auth0 yanıtı döndürür:

```json
{
  "access_token": "<jwt-token>",
  "id_token": "<id-token>",
  "scope": "openid profile email",
  "expires_in": 86400,
  "token_type": "Bearer"
}
```

### Yetkilendirilmiş endpoint testi

`/login` yanıtındaki `access_token` değerini Bearer token olarak gönderin:

```http
GET http://localhost:5135/auth-test
Authorization: Bearer <access_token>
```

Başarılı yanıt:

```json
{
  "message": "Auth0 Identity Provider API is working correctly."
}
```

## Auth0 Yapılandırması

Uygulama ayarları şu anda `Program.cs` içinde doğrudan tanımlanmıştır:

- Auth0 Domain
- API Audience
- Application Client ID
- Application Client Secret
- Kullanıcı adı, e-posta ve parola
- Auth0 database connection adı

Öncelikle Auth0 Dashboard üzerinde aşağıdakileri hazırlayın:

1. Bir API (Custom API) oluşturun ve Identifier olarak örneğin `my-test-api` değerini belirleyin.
2. Password grant akışına izin verecek bir Machine to Machine veya Regular Web Application oluşturun.
3. Application'a ilgili API erişimi ve application grant tanımlayın.
4. `Username-Password-Authentication` database connection'ında kullanıcı kaydı ve giriş yöntemlerini etkinleştirin.
5. `Program.cs` içindeki domain, audience, client ve kullanıcı bilgilerini kendi tenant'ınıza göre güncelleyin.

> **Güvenlik uyarısı:** `Program.cs` içindeki gerçek veya test amaçlı client secret ve kullanıcı parolaları kaynak kodunda bulunmamalıdır. Üretim kullanımında bu değerleri User Secrets, environment variable veya bir secret manager ile dışarı taşıyın.

Geliştirme ortamında secret yönetimi örneği:

```powershell
dotnet user-secrets init --project .\Auth0.IdentityProvider.API\Auth0.IdentityProvider.API.csproj
dotnet user-secrets set "Auth0:Domain" "<auth0-domain>" --project .\Auth0.IdentityProvider.API\Auth0.IdentityProvider.API.csproj
dotnet user-secrets set "Auth0:ClientSecret" "<client-secret>" --project .\Auth0.IdentityProvider.API\Auth0.IdentityProvider.API.csproj
```

## Derleme

```powershell
dotnet build .\Auth0.IdentityProvider.API.slnx
```

Çalışma zamanı derleme kontrolü:

```powershell
dotnet build .\Auth0.IdentityProvider.API\Auth0.IdentityProvider.API.csproj
```

## Proje Yapısı

```text
Auth0.IdentityProvider.API/
├─ Auth0.IdentityProvider.API.slnx
└─ Auth0.IdentityProvider.API/
   ├─ Program.cs
   ├─ Auth0.IdentityProvider.API.csproj
   ├─ appsettings.json
   ├─ appsettings.Development.json
   └─ Properties/
	  └─ launchSettings.json
```

## Önemli Notlar

- `/register` ve `/login` endpoint'leri GET metodu kullanır, ancak gerçek uygulamalarda kayıt ve giriş işlemleri için POST kullanılmalıdır.
- `/login` endpoint'i test ve prototipleme amacıyla client secret içerir. Web tarayıcı veya mobil istemciler gibi public client'larda secret kullanmak güvenli değildir.
- CORS politikası test kolaylığı için tüm origin'lere açıktır. Üretimde sadece güvenilen domain'ler izin verilmelidir.
- Auth0 erişim tokenı belirtilen audience için üretilmezse `/auth-test` endpoint'i yetkilendirme hatası verebilir.


# Atendente WhatsApp API

.NET API for the WhatsApp attendant flow.

## Required configuration

Configure these values outside source control:

- `SUPABASE_DB_URL`
- `InternalApi__ServiceKey`

Twilio Account SID and Auth Token are stored per establishment in the agent
settings screen. Do not configure them as global App Settings.

Optional Twilio/Data Protection values:

- `Twilio__MaxSendAttempts`
- `DataProtection__KeysPath`

Optional seed values:

- `SeedCompany__CompanyName`
- `SeedCompany__CompanyPhone`
- `SeedCompany__InitialPassword`

For Azure Web App, use App Settings with the same names. For local development,
copy `.env.example` to `.env.supabase.local` and fill in the real values.

## Run locally

```powershell
dotnet run --project AtendenteWhatssApp.csproj --urls http://localhost:5253
```

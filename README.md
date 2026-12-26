# Data Kadayoo

Windows desktop app that shows **which app is using your internet data** (browsers, TikTok, WhatsApp, Minecraft, Steam, etc.) with live speed and Today / 7 days / 30 days / All-time totals.

- .NET 8 WPF GUI
- Per-process network bytes via Windows kernel ETW (TCP/UDP send + receive)
- Filter by category (Browsers, Social, Games, Media, Dev, Cloud, System) and search by name
- Close button hides to the system tray and keeps counting; right-click the tray icon to exit or toggle *Start with Windows*
- Usage history saved in `%AppData%\DataKanaEwa\usage.json`
- Installer (`setup.exe`) built and published as a GitHub Release automatically by GitHub Actions on every update
- Promo rewards: **DKada-3276** for **220 Gems** in the KyZer Gems shop
- Mobile package tracker: set a data allowance in GB and validity in days (30 by default), then monitor used/remaining data, expiry and package status

## Download

Go to **Releases** (or Actions > latest run > Artifacts) and download `DataKadayoo-Setup-x.y.z.exe`.

Windows SmartScreen may warn because the installer is not code-signed: click *More info > Run anyway*.
The app needs **administrator rights** (required for ETW network tracing).

## Mobile data package tracker

Open **Package** in the app header, enter your package allowance (GB), and keep the validity at **30 days** or change it to match your package. Click **Start Counting** to start a new package period. The tracker shows combined upload + download traffic, remaining allowance, expiry date, days left, and status (Active, Data exhausted, or Expired). Package state is stored in `%AppData%\\DataKanaEwa\\package.json` and survives app restarts.

The tracker measures traffic while Data Kadayoo is running, including when it is minimized to the system tray. It cannot count traffic while the app is fully exited or the PC is off, and its payload-byte estimate may differ from your carrier/router's official package balance. For exact remaining quota, compare it with your provider's app or USSD balance.

## Notes

- Counts app-level payload bytes, so numbers are close to (not identical to) your ISP/router numbers.
- Loopback (127.0.0.1) traffic is ignored.
- Browser traffic (YouTube, Facebook, TikTok web) is counted under the browser, because Windows only reports the process.

## Build locally

```
dotnet publish src/DataKanaEwa/DataKanaEwa.csproj -c Release -r win-x64 --self-contained true -o publish
"C:\Program Files (x86)\Inno Setup 6\ISCC.exe" installer\setup.iss
```
Output: `dist\DataKadayoo-Setup-1.0.0.exe`

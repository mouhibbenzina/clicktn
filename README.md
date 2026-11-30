# ClickTN — Native .NET MAUI E-Commerce App for Tunisia

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![.NET MAUI](https://img.shields.io/badge/.NET%20MAUI-Android-512BD4)
![Firebase](https://img.shields.io/badge/Firebase-Firestore-FFCA28?logo=firebase&logoColor=black)
![Android](https://img.shields.io/badge/Android-7.0%2B-3DDC84?logo=android&logoColor=white)

**ClickTN** is a native Android e-commerce application built with **.NET MAUI**, **C#** and **Firebase**. It was designed for the Tunisian market with prices in **DT**, French/English UI, saved Tunisian delivery addresses, private customer orders, an admin dashboard and an offline-first local fallback.

> Academic project — **validated 19/20**.

---

## Features

### Customer experience
- Native Android UI built with .NET MAUI and XAML — no WebView.
- Product catalog with categories, search, brand filters and featured products.
- Product details: photos, price in DT, stock, rating, size, color and quantity.
- Cart with add/remove/quantity controls.
- Saved delivery addresses and checkout validation.
- Promo codes and sandbox 3DS-style checkout.
- Customer order history with **per-user privacy**: a customer can only see their own orders.
- Product reviews with moderation (`En attente` until approved by an admin).
- Favorites and recently viewed products.
- Runtime **Français / English** translation.
- Firebase Authentication:
  - email/password registration and login,
  - real Google Sign-In,
  - real phone/SMS verification with `+216` support,
  - password reset.

### Admin dashboard
Available only for admin accounts:
- Conversion funnel and statistics.
- Product and category management.
- Order management and status updates.
- User overview.
- Review moderation.
- Promo management.

### Data and reliability
- **Cloud Firestore** for products and orders.
- **Local JSON fallback** when the cloud is unavailable.
- Automatic repair of corrupted or partial product data (for example, a product arriving with `price = 0`).
- Product images bundled in the APK and mapped by product ID.

---

## Tech stack

| Layer | Technology |
|---|---|
| UI | .NET MAUI, XAML, C# |
| Platform | Android 7.0+ (API 24), target API 36 |
| Backend | Firebase Firestore |
| Authentication | Firebase Auth, Google Identity Services |
| Local storage | JSON file fallback |
| Tooling | Visual Studio 2022, .NET SDK 10.0.100 |

---

## Architecture

```mermaid
flowchart LR
    UI[MAUI Pages / XAML] --> SHOP[ShopService]
    UI --> AUTH[Firebase Auth]
    UI --> GOOGLE[Google Sign-In]
    SHOP --> LOCAL[(Local JSON fallback)]
    SHOP --> FS[(Cloud Firestore)]
    AUTH --> FS
```

The app keeps a complete local catalog so it remains usable when Firestore is empty, unreachable or incomplete. When the cloud catalog is valid, it becomes the source of truth; when it is corrupted, the local catalog is kept and the valid values are pushed back.

Order privacy is enforced in the app layer with `ShopOrder.UserId` / `ShopOrder.UserEmail`: customers only load their own orders, while admin accounts keep staff-wide access.

---

## Getting started

### Prerequisites
- Visual Studio 2022 with the **.NET MAUI** workload, or the .NET CLI.
- .NET SDK **10.0.100** (see `global.json`).
- An Android device or emulator running Android 7.0+.
- A Firebase project if you want cloud sync, Google Sign-In or phone verification.

### 1. Clone the repository

```bash
git clone https://github.com/mouhibbenzina/clicktn.git
cd clicktn
```

### 2. Add your Firebase configuration

The real `google-services.json` is intentionally **not committed** to this public repository.

Copy the example file and fill in your own Firebase project values:

```text
MauiNative/Platforms/Android/google-services.example.json
  -> MauiNative/Platforms/Android/google-services.json
```

You can download the real file from:

```text
Firebase Console -> Project settings -> Your apps -> Android app
```

Use the package name `com.companyname.shopmobilemaui` and add your debug SHA-1 fingerprint if you want Google Sign-In to work.

### 3. Build

From Visual Studio, open:

```text
MauiNative/ClickTN.sln
```

Select `Release` and build the Android target.

Or from the command line:

```bash
cd MauiNative
dotnet build ShopMobileMaui.csproj -c Release -f net10.0-android36.0
```

The signed APK is generated under:

```text
MauiNative/bin/Release/net10.0-android36.0/com.companyname.shopmobilemaui-Signed.apk
```

### 4. Install on a device

```bash
adb install -r com.companyname.shopmobilemaui-Signed.apk
```

Or download the latest APK from the [Releases](https://github.com/mouhibbenzina/clicktn/releases) page.

---

## Demo accounts

| Role | Email | Password |
|---|---|---|
| Customer | `client@clicktn.tn` | `1234` |
| Admin | `admin@clicktn.tn` | `1234` |

Phone/SMS test number: `+216 98 000 000` — code `123456`.

> These accounts are for local/demo use only.

---

## Project structure

```text
.
├── MauiNative/
│   ├── Views/                 # XAML pages and code-behind
│   ├── Services/              # Shop, localization, analytics
│   ├── Platforms/Android/     # Firebase, Google Auth, phone auth
│   ├── Resources/             # Images, icons, splash, styles
│   └── ShopMobileMaui.csproj
├── global.json                # .NET SDK pin
└── README.md
```

Key files:
- `MauiNative/Services/ShopService.cs` — catalog, cart, orders, local fallback and cloud repair.
- `MauiNative/Platforms/Android/FirestoreService.cs` — Firestore products/orders.
- `MauiNative/Platforms/Android/GoogleAuth.cs` — Google Sign-In.
- `MauiNative/Platforms/Android/PhoneAuth.cs` — Firebase phone/SMS verification.
- `MauiNative/Services/LocalizationService.cs` — FR/EN runtime translation.

---

## Notes and limitations

- Checkout is a **sandbox 3DS-style simulation**; no real payment gateway is connected.
- No order confirmation emails are sent.
- Only French and English have complete translations.
- Firestore security rules should be tightened before any production use.
- The debug-signed APK is intended for demonstration and academic evaluation.

---

## Author

**Mouhib Ben Zina**
- GitHub: [@mouhibbenzina](https://github.com/mouhibbenzina)
- Portfolio: [mouhibbenzina.github.io](https://mouhibbenzina.github.io)

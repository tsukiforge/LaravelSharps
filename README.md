# LaravelSharp

> **The elegance of Laravel, powered by C#.**

LaravelSharp is a modular .NET 10 web framework. Its v0.1 foundation provides HTTP hosting, routing, middleware, a development CLI, and a customizable starter web project.

[Bahasa Indonesia](#bahasa-indonesia) | [English](#english)

## Bahasa Indonesia

### Mulai cepat

Pastikan .NET 10 SDK terpasang, lalu buat dan jalankan proyek:

```bash
dotnet sharps new MyApp
cd MyApp
dotnet run
```

Buka `http://localhost:8000`. Tekan `Ctrl+C` di terminal untuk menghentikan server. Untuk port lain: `dotnet sharps serve --port 9000`.

### File yang diubah untuk membangun aplikasi

| File/folder | Kegunaan |
|---|---|
| `Program.cs` | Startup, service, middleware, dan route aplikasi. Tambahkan endpoint di sini. |
| `Views/Welcome.html` | Struktur dan konten HTML halaman awal. |
| `wwwroot/css/app.css` | Gaya visual: warna, layout, font, dan responsive UI. |
| `Controllers/` | Class controller buatan pengguna. Belum otomatis dipetakan ke route. |
| `Models/` | Class model buatan pengguna. Belum terhubung ke ORM/database. |
| `framework/` | Snapshot framework agar app dapat dibuild mandiri; bukan tempat mengatur UI. |

Ubah HTML/CSS untuk menyesuaikan desain. Ubah `Program.cs` untuk route atau perilaku server. Jika aplikasi mendefinisikan `GET /`, route itu akan menggantikan Welcome Page fallback.

Panduan langkah demi langkah: [Panduan Proyek](src/Website/Documentation/PROJECT_GUIDE.md).

### Perintah Sharps

```bash
dotnet sharps new MyApp
dotnet sharps serve
dotnet sharps serve --host 0.0.0.0 --port 9000
dotnet sharps make:controller UserController
dotnet sharps make:model User
dotnet sharps route:list
dotnet sharps about
```

Untuk memakai command dari checkout source, gunakan `dotnet run --project tools/LaravelSharp.CLI -- <command>`. Instalasi sebagai global tool dari paket lokal:

```bash
dotnet pack tools/LaravelSharp.CLI/LaravelSharp.CLI.csproj -c Release -o artifacts
dotnet tool install --global --add-source ./artifacts LaravelSharp.CLI --version 1.0.0
```

### Login, register, reset password, dan blog

Bagian [status fitur web](src/Website/Documentation/FEATURE_STATUS.md) mendokumentasikan Login, Register, Reset Password, dan Blog beserta hal yang harus tersedia. Semua fitur tersebut **belum diimplementasikan**: belum ada autentikasi, penyimpanan akun, database/ORM, atau CRUD blog. Jangan gunakan starter ini untuk menerima kredensial nyata.

Seluruh materi website—UI, CSS, JavaScript opsional, dokumentasi, dan sample—dikumpulkan di [`src/Website/`](src/Website/README.md). Modul framework tetap terpisah di `src/LaravelSharp.*`.

File master Welcome Page ada di `src/Website/Ui/Welcome.html` dan `src/Website/style/app.css`. Generator menyalinnya ke `Views/Welcome.html` dan `wwwroot/css/app.css` pada setiap proyek baru.

### Build dan test repository

```bash
dotnet restore LaravelSharp.sln
dotnet build LaravelSharp.sln --no-restore
dotnet test LaravelSharp.sln --no-build
```

Status implementasi dan batasan lain: [DEVELOPMENT_STATUS.md](DEVELOPMENT_STATUS.md).

## English

### Quick start

Install the .NET 10 SDK, then create and run a project:

```bash
dotnet sharps new MyApp
cd MyApp
dotnet run
```

Open `http://localhost:8000`. Press `Ctrl+C` in the terminal to stop the server. To use another port: `dotnet sharps serve --port 9000`.

### Where to customize your app

| File/folder | Purpose |
|---|---|
| `Program.cs` | Startup, services, middleware, and application routes. Add endpoints here. |
| `Views/Welcome.html` | Welcome page HTML structure and content. |
| `wwwroot/css/app.css` | Visual styling: colors, layout, typography, and responsive UI. |
| `Controllers/` | User-created controller classes. They are not auto-mapped to routes yet. |
| `Models/` | User-created model classes. They are not connected to an ORM/database yet. |
| `framework/` | Portable framework source snapshot used to build independently; not for UI customization. |

Edit HTML/CSS to customize the design, and `Program.cs` to change routes or server behavior. An application-defined `GET /` takes priority over the framework Welcome Page fallback.

See the full [Project Guide](src/Website/Documentation/PROJECT_GUIDE.md).

### Sharps commands

```bash
dotnet sharps new MyApp
dotnet sharps serve
dotnet sharps serve --host 0.0.0.0 --port 9000
dotnet sharps make:controller UserController
dotnet sharps make:model User
dotnet sharps route:list
dotnet sharps about
```

To run commands from a source checkout, use `dotnet run --project tools/LaravelSharp.CLI -- <command>`. Install the global tool from a local package:

```bash
dotnet pack tools/LaravelSharp.CLI/LaravelSharp.CLI.csproj -c Release -o artifacts
dotnet tool install --global --add-source ./artifacts LaravelSharp.CLI --version 1.0.0
```

### Login, register, password reset, and blog

The [web feature status](src/Website/Documentation/FEATURE_STATUS.md) documents Login, Register, Password Reset, and Blog, including their prerequisites. These features are **not implemented yet**: authentication, account storage, database/ORM, and blog CRUD are not available. Do not use this starter to accept real credentials.

All website materials—UI, CSS, optional JavaScript, documentation, and samples—are gathered in [`src/Website/`](src/Website/README.md). Framework modules remain separate under `src/LaravelSharp.*`.

The master Welcome Page files are `src/Website/Ui/Welcome.html` and `src/Website/style/app.css`. The generator copies them to `Views/Welcome.html` and `wwwroot/css/app.css` in each new project.

### Build and test the repository

```bash
dotnet restore LaravelSharp.sln
dotnet build LaravelSharp.sln --no-restore
dotnet test LaravelSharp.sln --no-build
```

See [DEVELOPMENT_STATUS.md](DEVELOPMENT_STATUS.md) for implementation status and limitations.

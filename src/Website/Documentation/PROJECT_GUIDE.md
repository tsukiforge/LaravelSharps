# Panduan Proyek LaravelSharp

Panduan ini menjelaskan file yang perlu diubah untuk membangun aplikasi sendiri dari hasil `dotnet sharps new`.

## Materi website di repository framework

Semua sumber website framework dikumpulkan di `src/Website/`:

- `Ui/Welcome.html` adalah markup master Welcome Page.
- `style/app.css` adalah stylesheet master.
- `js/` disediakan untuk kebutuhan browser script; starter saat ini tidak memerlukan JavaScript.
- `Documentation/` berisi panduan dan status fitur web.
- `Samples/HelloWorld/` berisi sample web yang dapat dijalankan.

Saat membuat aplikasi, CLI menyalin UI ke folder project agar pengembang bebas mengubahnya tanpa mengedit source framework.

## Membuat dan menjalankan proyek

```bash
dotnet sharps new MyApp
cd MyApp
dotnet run
```

Server dev secara default memakai `http://localhost:8000`. Tekan `Ctrl+C` untuk berhenti. Atau jalankan `dotnet sharps serve --port 9000`.

## Struktur hasil generator

```text
MyApp/
├── Program.cs                 # startup aplikasi dan definisi route
├── MyApp.csproj               # konfigurasi build .NET 10
├── Views/
│   └── Welcome.html           # markup konten halaman awal
├── wwwroot/
│   └── css/
│       └── app.css            # warna, layout, tipografi, responsive UI
├── Controllers/               # tempat controller aplikasi
├── Models/                    # tempat model aplikasi
└── framework/                 # snapshot source framework untuk build mandiri
```

### Mengubah tampilan halaman

1. Edit `Views/Welcome.html` untuk mengubah teks, struktur HTML, link stylesheet, dan elemen halaman.
2. Edit `wwwroot/css/app.css` untuk mengubah warna, ukuran, layout, dan responsive breakpoint.
3. Simpan lalu refresh browser. Server menyajikan stylesheet dari `wwwroot` dan membaca HTML halaman dari folder `Views`.

File UI aplikasi bukan bagian dari `framework/`. Folder `framework/` adalah source snapshot framework yang dibawa agar proyek baru bisa dibangun tanpa project reference ke checkout lokal LaravelSharp. Jangan ubah folder itu untuk mengatur tampilan aplikasi.

### Mengubah route dan startup

`Program.cs` adalah entry point aplikasi:

- Panggilan `WebApplication.CreateBuilder(args)` menyiapkan host dan konfigurasi.
- `builder.Services...` mendaftarkan service.
- `builder.Build()` membuat aplikasi.
- `app.Use...` memasang middleware.
- `LaravelSharp.Route.Get(...)` mendeklarasikan route.
- `app.MapLaravelSharpRoutes()` memasang route LaravelSharp ke HTTP host.
- `app.Run()` menjalankan server.

Contoh menambahkan route API:

```csharp
LaravelSharp.Route.Get("/api/hello", () =>
    Response.Json(new { message = "Hello from MyApp" }));
```

Jika route `GET /` didefinisikan di `Program.cs`, route tersebut mengalahkan Welcome Page fallback. Untuk mengubah halaman utama, edit HTML yang dipakai oleh handler `/` di `Program.cs`, atau hapus route `/` agar fallback Welcome Page framework digunakan.

### Controller dan model

`dotnet sharps make:controller UserController` membuat file di `Controllers/`. `dotnet sharps make:model User` membuat file di `Models/`.

Generator saat ini membuat class awal saja. Controller belum otomatis didiscover atau dipetakan menjadi route; daftarkan route secara eksplisit di `Program.cs`. ORM belum tersedia, jadi model belum terhubung ke database.

## Login dan akun pengguna

LaravelSharp v0.1 belum menyediakan authentication, database user, penyimpanan password, session guard, CSRF, maupun email delivery. Jangan gunakan form login buatan sendiri untuk menerima password nyata sebelum fasilitas tersebut diimplementasikan.

Bagian yang direncanakan:

- [Login](FEATURE_STATUS.md#login)
- [Register](FEATURE_STATUS.md#register)
- [Reset password](FEATURE_STATUS.md#reset-password)

Status ini adalah dokumentasi roadmap, bukan halaman atau endpoint yang aktif.

## Blog

Blog belum menjadi fitur framework maupun template bawaan. Baca [status Blog](FEATURE_STATUS.md#blog) untuk komponen yang masih diperlukan sebelum CRUD blog dapat dipakai dengan data nyata.

## Batas implementasi saat ini

- Template HTML pada generator adalah file statis yang dapat diedit; Blade/template engine belum tersedia.
- Belum ada CRUD, database, ORM, migration, authentication, atau authorization.
- Gunakan `dotnet sharps route:list` untuk melihat deklarasi route yang dideteksi dari source.


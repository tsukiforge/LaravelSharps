# LaravelSharp

> "The elegance of Laravel, powered by C#."

LaravelSharp adalah framework aplikasi web modular berbasis C# yang dibangun di atas ASP.NET Core. Framework ini menyediakan routing dan respons yang terinspirasi Laravel dengan tetap mempertahankan perilaku yang eksplisit dan aman secara tipe.

[Bahasa Indonesia](#bahasa-indonesia) | [English](#english)

---

## Bahasa Indonesia

### Tentang

LaravelSharp bertujuan menghadirkan pengalaman pengembangan yang bersih dan produktif bagi pengembang C#. Repositori ini saat ini mengimplementasikan fondasi **v0.1 - Phase 1**.

Lihat [DEVELOPMENT_STATUS.md](DEVELOPMENT_STATUS.md) untuk daftar fitur yang selesai, sedang dikerjakan, dan direncanakan.

### Persyaratan

- .NET 10 SDK
- Git
- Linux, macOS, atau Windows

### Memulai

```bash
git clone <repository-url>
cd <repository-folder>
dotnet restore LaravelSharp.sln
dotnet build LaravelSharp.sln
dotnet test LaravelSharp.sln
```

### Menjalankan Contoh Hello World

```bash
dotnet run --project samples/HelloWorld
```

Setelah aplikasi berjalan, contoh route yang tersedia:

- `GET /` mengembalikan respons JSON sambutan.
- `GET /users/{id}` mengikat parameter integer dari URL lalu mengembalikan JSON.

Contoh penggunaan routing:

```csharp
using LaravelSharp;

LaravelSharp.Route.Get("/", () =>
{
    return Response.Json(new
    {
        message = "Welcome to LaravelSharp!"
    });
});

LaravelSharp.Route.Get("/users/{id}", (int id) =>
{
    return Response.Json(new { id });
});
```

### CLI

```bash
# Menampilkan informasi framework
dotnet run --project tools/LaravelSharp.CLI -- about

# Membuat proyek API baru
dotnet run --project tools/LaravelSharp.CLI -- new MyApp --template api

# Menjalankan server proyek
dotnet run --project tools/LaravelSharp.CLI -- serve --project MyApp/MyApp.csproj --urls http://127.0.0.1:5092

# Menampilkan bantuan
dotnet run --project tools/LaravelSharp.CLI -- --help
```

Template yang tersedia:

- `web`
- `api`
- `minimal`

### Struktur Repositori

```text
src/
  LaravelSharp.Core/
  LaravelSharp.Http/
  LaravelSharp.Routing/
  LaravelSharp.Middleware/
tools/
  LaravelSharp.CLI/
tests/
  LaravelSharp.Routing.Tests/
  LaravelSharp.Integration.Tests/
samples/
  HelloWorld/
docs/
templates/
```

### Kontribusi

Kontribusi sangat diterima. Sebelum mengirim perubahan, baca [CONTRIBUTING.md](CONTRIBUTING.md) lalu jalankan build dan seluruh test.

### Lisensi

Project ini dilisensikan di bawah [MIT License](LICENSE).

---

## English

### About

LaravelSharp aims to provide C# developers with a clean and productive development experience. This repository currently implements the **v0.1 - Phase 1** foundation.

See [DEVELOPMENT_STATUS.md](DEVELOPMENT_STATUS.md) for completed, in-progress, and planned features.

### Requirements

- .NET 10 SDK
- Git
- Linux, macOS, or Windows

### Getting Started

```bash
git clone <repository-url>
cd <repository-folder>
dotnet restore LaravelSharp.sln
dotnet build LaravelSharp.sln
dotnet test LaravelSharp.sln
```

### Run the Hello World Sample

```bash
dotnet run --project samples/HelloWorld
```

Available example routes:

- `GET /` returns a welcome JSON response.
- `GET /users/{id}` binds an integer route parameter and returns JSON.

Routing example:

```csharp
using LaravelSharp;

LaravelSharp.Route.Get("/", () =>
{
    return Response.Json(new
    {
        message = "Welcome to LaravelSharp!"
    });
});

LaravelSharp.Route.Get("/users/{id}", (int id) =>
{
    return Response.Json(new { id });
});
```

### CLI

```bash
# Show framework information
dotnet run --project tools/LaravelSharp.CLI -- about

# Create a new API project
dotnet run --project tools/LaravelSharp.CLI -- new MyApp --template api

# Run a project development server
dotnet run --project tools/LaravelSharp.CLI -- serve --project MyApp/MyApp.csproj --urls http://127.0.0.1:5092

# Show CLI help
dotnet run --project tools/LaravelSharp.CLI -- --help
```

Available templates:

- `web`
- `api`
- `minimal`

### Repository Structure

```text
src/
  LaravelSharp.Core/
  LaravelSharp.Http/
  LaravelSharp.Routing/
  LaravelSharp.Middleware/
tools/
  LaravelSharp.CLI/
tests/
  LaravelSharp.Routing.Tests/
  LaravelSharp.Integration.Tests/
samples/
  HelloWorld/
docs/
templates/
```

### Contributing

Contributions are welcome. Before submitting a change, read [CONTRIBUTING.md](CONTRIBUTING.md), then build and run the complete test suite.

### License

This project is licensed under the [MIT License](LICENSE).

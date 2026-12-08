# Status Fitur Web

Dokumen ini membedakan route/framework yang sudah aktif dari rancangan fitur berikutnya. Login, register, reset password, dan blog di bawah ini **belum diimplementasikan** di LaravelSharp v0.1.

## Login

**Status: belum tersedia.**

Belum ada login endpoint, validasi kredensial, password hashing/storage, session guard, atau proteksi CSRF. Jangan mengumpulkan atau menyimpan password pengguna dengan route contoh atau class generator.

Komponen yang perlu tersedia sebelum fitur ini aman: model user dan penyimpanan database, password hasher berbasis primitive yang teruji, session/authentication guard, validasi input, rate limiting, CSRF, serta cookie aman.

## Register

**Status: belum tersedia.**

Belum ada pendaftaran akun, pemeriksaan email unik, validasi password, atau mekanisme verifikasi email. UI pendaftaran saja tidak berarti pendaftaran akun telah berfungsi.

## Reset password

**Status: belum tersedia.**

Belum ada token reset, expiry/revocation token, pengiriman email, atau perubahan password yang aman. Jangan membuat token reset sendiri atau menampilkan endpoint reset seolah-olah aktif.

## Blog

**Status: belum tersedia.**

Belum ada Post model, database, CRUD, editor, pagination, slug routing, upload gambar, atau UI blog. Perintah `make:model` hanya membuat class C# biasa dan tidak menyediakan ORM.

## Cara memeriksa fitur yang sudah ada

- Jalankan `dotnet sharps serve` untuk server development.
- Buka `/` untuk halaman Welcome pada proyek baru.
- Tambahkan `GET /api/...` di `Program.cs` untuk endpoint API.
- Jalankan `dotnet sharps route:list` untuk memeriksa route yang dideklarasikan di source.

Ketika area-area ini mulai dikerjakan, status dokumen harus diperbarui hanya setelah implementasi, keamanan, dan test tersedia.

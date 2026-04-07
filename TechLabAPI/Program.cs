using Microsoft.EntityFrameworkCore;
using TechLabAPI.Models;

var builder = WebApplication.CreateBuilder(args); // Menginisialisasi aplikasi web

// 1. KONEKSI DATABASE
// Mendaftarkan AppDbContext ke dalam sistem Dependency Injection.
// Menggunakan SQL Server dengan string koneksi: 
// Server=.; (lokal), Database=TechLabDB, dan Trusted_Connection=True (Windows Authentication).
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer("Server=.;Database=TechLabDB;Trusted_Connection=True;TrustServerCertificate=True"));

// 2. AKTIFKAN CORS (Cross-Origin Resource Sharing)
// Ini adalah aturan keamanan. Di sini kita membuat policy "AllowAll" agar API bisa diakses 
// oleh aplikasi dari domain lain (misalnya aplikasi Android atau website React/Vue).
builder.Services.AddCors(options => {
    options.AddPolicy("AllowAll", b => b.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

// 3. MENAMBAHKAN LAYANAN CONTROLLER
builder.Services.AddControllers(); // Memberitahu aplikasi bahwa kita menggunakan Controller untuk API

// 4. KONFIGURASI SWAGGER
// Digunakan untuk dokumentasi API agar kita bisa mencoba API melalui browser (UI).
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build(); // Membangun aplikasi berdasarkan konfigurasi di atas

// 5. PENGATURAN MIDDLEWARE (Urutan eksekusi permintaan)

// Jika aplikasi berjalan di mode pengembangan (Development), tampilkan halaman Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Menggunakan policy CORS yang sudah dibuat di atas
app.UseCors("AllowAll");

// Memetakan rute URL ke Controller yang sudah kita buat (misalnya /api/equipments)
app.MapControllers();

// Menjalankan aplikasi
app.Run();
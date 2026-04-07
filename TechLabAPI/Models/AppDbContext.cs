using Microsoft.EntityFrameworkCore; // Mengimpor library EF Core untuk interaksi database

namespace TechLabAPI.Models
{
    /// <summary>
    /// Class DbContext bertindak sebagai jembatan antara model C# dan database.
    /// Semua konfigurasi tabel dan koneksi didefinisikan di sini.
    /// </summary>
    public class AppDbContext : DbContext
    {
        /// <summary>
        /// Constructor untuk AppDbContext.
        /// Menerima opsi konfigurasi (seperti string koneksi dan jenis database) 
        /// dari Dependency Injection (Program.cs) dan meneruskannya ke base class.
        /// </summary>
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        /// <summary>
        /// DbSet merepresentasikan tabel 'Categories' di database.
        /// Memungkinkan operasi CRUD (Create, Read, Update, Delete) pada entitas Category.
        /// </summary>
        public DbSet<Category> Categories { get; set; }

        /// <summary>
        /// DbSet merepresentasikan tabel 'Equipments' di database.
        /// EF Core akan memetakan properti di dalam class Equipment menjadi kolom di tabel ini.
        /// </summary>
        public DbSet<Equipment> Equipments { get; set; }
    }
}
using System.ComponentModel.DataAnnotations; // Library untuk validasi data dan mendefinisikan Primary Key
using System.ComponentModel.DataAnnotations.Schema; // Library untuk mengatur skema database seperti Foreign Key

namespace TechLabAPI.Models
{
    /// <summary>
    /// Model untuk tabel Category.
    /// Digunakan untuk mengelompokkan peralatan (misal: Elektronik, Alat Berat).
    /// </summary>
    public class Category
    {
        // Secara default, EF mengenali nama "Id" atau "[NamaClass]Id" sebagai Primary Key (Auto Increment)
        public int CategoryId { get; set; }

        // string.Empty memastikan properti ini tidak bernilai null secara default untuk menghindari warning
        public string CategoryName { get; set; } = string.Empty;
    }

    /// <summary>
    /// Model untuk tabel Equipment (Peralatan).
    /// Memiliki hubungan (Relasi) dengan tabel Category.
    /// </summary>
    public class Equipment
    {
        [Key] // Menegaskan secara eksplisit bahwa properti ini adalah Primary Key
        public int EquipmentId { get; set; }

        public string EquipmentCode { get; set; } = string.Empty; // Kode unik alat, misal: "MTR-001"

        public string EquipmentName { get; set; } = string.Empty; // Nama alat, misal: "Monitor Dell"

        // Ini adalah kolom penampung ID dari tabel Category (Foreign Key secara fisik)
        public int CategoryId { get; set; }

        public string Status { get; set; } = "Tersedia"; // Memberikan nilai default "Tersedia" jika tidak diisi

        public int Stock { get; set; } // Menyimpan jumlah stok yang tersedia

        /// <summary>
        /// Properti Navigasi.
        /// [ForeignKey] memberitahu EF bahwa properti 'CategoryId' adalah kunci relasinya.
        /// 'virtual' memungkinkan Lazy Loading (mengambil data Category hanya saat dibutuhkan).
        /// </summary>
        [ForeignKey("CategoryId")]
        public virtual Category? Category { get; set; }
    }
}
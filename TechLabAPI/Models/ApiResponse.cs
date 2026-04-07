namespace TechLabAPI.Models
{
    /// <summary>
    /// Class wrapper standar untuk setiap respon dari API.
    /// Penggunaan <T> (Generics) memungkinkan class ini membawa tipe data apapun.
    /// </summary>
    public class ApiResponse<T>
    {
        /// <summary>
        /// Menyimpan kode status HTTP atau kode internal aplikasi.
        /// Membantu frontend menentukan logika berdasarkan angka (misal: 200 untuk OK).
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// Pesan tekstual yang menjelaskan hasil operasi.
        /// Berguna untuk menampilkan notifikasi atau pesan error ke pengguna.
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Isi data utama yang dikirimkan kepada client.
        /// Tanda '?' (nullable) berarti data boleh bernilai null jika terjadi error.
        /// Tipe 'T' akan berubah otomatis mengikuti objek yang kita masukkan.
        /// </summary>
        public T? Data { get; set; }
    }
}
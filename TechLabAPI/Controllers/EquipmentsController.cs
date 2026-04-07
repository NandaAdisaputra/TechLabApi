using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;
using TechLabAPI.Models;

[Route("api/[controller]")]
[ApiController]
public class EquipmentsController : ControllerBase
{
    private readonly AppDbContext _db;
    public EquipmentsController(AppDbContext db) => _db = db;

    private IQueryable<Equipment> ApplyFilters(string? q, string? status, int? catId)
    {
        var query = _db.Equipments.Include(x => x.Category).AsQueryable();

        if (!string.IsNullOrEmpty(q))
            query = query.Where(x => x.EquipmentName.Contains(q) || x.EquipmentCode.Contains(q));

        if (!string.IsNullOrEmpty(status))
            query = query.Where(x => x.Status == status);

        if (catId.HasValue)
            query = query.Where(x => x.CategoryId == catId);

        return query;
    }

    // 1. GET DATA DENGAN STANDAR RESPONSE
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string? q, [FromQuery] string? status, [FromQuery] int? catId)
    {
        try
        {
            var data = await ApplyFilters(q, status, catId).ToListAsync();

            var response = new ApiResponse<List<Equipment>>
            {
                Code = 200,
                Message = data.Any() ? "Data successfully retrieved" : "No data matches the criteria",
                Data = data
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            // Jika terjadi error (misal database mati)
            return StatusCode(500, new ApiResponse<object>
            {
                Code = 500,
                Message = $"Internal Server Error: {ex.Message}",
                Data = null
            });
        }
    }

    // 2. EXPORT DATA (CSV)
    [HttpGet("export")]
    public async Task<IActionResult> Export([FromQuery] string? q, [FromQuery] string? status, [FromQuery] int? catId)
    {
        var data = await ApplyFilters(q, status, catId).ToListAsync();

        if (!data.Any())
        {
            return BadRequest("Cannot export empty data.");
        }

        var csv = new StringBuilder();
        csv.AppendLine("Kode,Nama Alat,Kategori,Status,Stok");

        foreach (var item in data)
        {
            // Gunakan kutip (") untuk mencegah koma di dalam nama alat merusak format CSV
            csv.AppendLine($"\"{item.EquipmentCode}\",\"{item.EquipmentName}\",\"{item.Category?.CategoryName}\",\"{item.Status}\",\"{item.Stock}\"");
        }

        return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", "Laporan_TechLab.csv");
    }
}
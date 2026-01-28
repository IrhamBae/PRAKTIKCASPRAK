using Microsoft.AspNetCore.Mvc;
using APIBUKU.Models;
using Newtonsoft.Json;

namespace APIBUKU.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BukuController : ControllerBase
    {
        private readonly string _filePath = "Data/Buku.json";

        public BukuController()
        {

            if (!System.IO.File.Exists(_filePath))
            {
                System.IO.File.WriteAllText(_filePath, "[]");
            }
        }

        private List<Buku> ReadData()
        {
            var json = System.IO.File.ReadAllText(_filePath);
            return JsonConvert.DeserializeObject<List<Buku>>(json) ?? new List<Buku>();
        }

        private void WriteData(List<Buku> list)
        {
            var json = JsonConvert.SerializeObject(list, Formatting.Indented);
            System.IO.File.WriteAllText(_filePath, json);
        }


        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(ReadData());
        }


        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var list = ReadData();
            var buku = list.FirstOrDefault(x => x.Id == id);
            if (buku == null) return NotFound();
            return Ok(buku);
        }


        [HttpPost]
        public IActionResult Create([FromBody] Buku buku)
        {
            var list = ReadData();

            buku.Id = list.Any() ? list.Max(x => x.Id) + 1 : 1;

            list.Add(buku);
            WriteData(list);
            return CreatedAtAction(nameof(GetById), new { id = buku.Id }, buku);
        }


        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Buku updatedBuku)
        {
            var list = ReadData();
            var buku = list.FirstOrDefault(x => x.Id == id);
            if (buku == null) return NotFound();


            buku.Judul = updatedBuku.Judul;
            buku.Penulis = updatedBuku.Penulis;
            buku.TahunTerbit = updatedBuku.TahunTerbit;
            buku.Tersedia = updatedBuku.Tersedia;

            WriteData(list);
            return NoContent();
        }


        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var list = ReadData();
            var buku = list.FirstOrDefault(x => x.Id == id);
            if (buku == null) return NotFound();

            list.Remove(buku);
            WriteData(list);
            return NoContent();
        }
    }
}

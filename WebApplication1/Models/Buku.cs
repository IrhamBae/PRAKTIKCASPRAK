namespace APIBUKU.Models
{
    public class Buku
    {
        public int Id { get; set; }
        public string Judul { get; set; }
        public string Penulis { get; set; }
        public int TahunTerbit { get; set; }
        public bool Tersedia { get; set; }

    }
}

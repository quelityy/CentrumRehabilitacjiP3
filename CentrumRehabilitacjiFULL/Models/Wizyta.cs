namespace CentrumRehabilitacjiFULL.Models
{
    public class Wizyta
    {
        public int Id { get; set; }
        public DateTime DataWizyty { get; set; }
        public string OpisZabiegu { get; set; } = "";
        public int PacjentId { get; set; }
        public int FizjoterapeutaId { get; set; }
        public decimal Cena { get; set; } = 150; // ustawiamy sobie cene startowa
        public string Status { get; set; } = "Zaplanowana"; // i tutaj rowniez sobie ustawiamy status automatycznie 
    }
}

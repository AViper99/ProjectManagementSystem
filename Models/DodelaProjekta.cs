using System.ComponentModel.DataAnnotations;

namespace SistemZaUpravljanjeProjektnimRadovimaStudenata.Models
{
    public class DodelaProjekta
    {
        public int Id { get; set; }

        public int ProjekatId { get; set; }
        public Projekat? Projekat { get; set; }

        public string StudentId { get; set; } = string.Empty;
        public AplikacioniKorisnik? Student { get; set; }

        public StatusDodele Status { get; set; } = StatusDodele.Dodeljen;

        [Range(5, 10, ErrorMessage = "Ocena mora biti u rasponu od 5 do 10.")]
        public int? Ocena { get; set; }

        public DateTime DatumDodele { get; set; } = DateTime.UtcNow;

        public ICollection<Dokument> Dokumenta { get; set; } = new List<Dokument>();
        public ICollection<PovratnaInformacija> PovratneInformacije { get; set; } = new List<PovratnaInformacija>();
    }
}

using System.ComponentModel.DataAnnotations;

namespace SistemZaUpravljanjeProjektnimRadovimaStudenata.Models
{
    public class PovratnaInformacija
    {
        public int Id { get; set; }

        public int DodelaProjektaId { get; set; }
        public DodelaProjekta? DodelaProjekta { get; set; }

        public string ProfesorId { get; set; } = string.Empty;
        public AplikacioniKorisnik? Profesor { get; set; }

        [Required]
        [MaxLength(1500)]
        public string Komentar { get; set; } = string.Empty;

        public DateTime DatumKreiranja { get; set; } = DateTime.UtcNow;
    }
}

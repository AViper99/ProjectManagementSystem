using System.ComponentModel.DataAnnotations;

namespace SistemZaUpravljanjeProjektnimRadovimaStudenata.Models
{
    public class Projekat
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Naziv { get; set; } = string.Empty;

        [Required]
        [MaxLength(2500)]
        public string Opis { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime RokPredaje { get; set; }

        public StatusProjekta Status { get; set; } = StatusProjekta.Aktivan;
        public DateTime DatumKreiranja { get; set; } = DateTime.UtcNow;

        public string MentorId { get; set; } = string.Empty;
        public AplikacioniKorisnik? Mentor { get; set; }

        public DodelaProjekta? Dodela { get; set; }
    }
}

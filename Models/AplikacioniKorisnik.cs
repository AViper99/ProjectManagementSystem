using Microsoft.AspNetCore.Identity;

namespace SistemZaUpravljanjeProjektnimRadovimaStudenata.Models
{
    public class AplikacioniKorisnik : IdentityUser
    {
        public string PunoIme { get; set; } = string.Empty;
        public bool Aktivan { get; set; } = true;

        public ICollection<Projekat> ProjektiKaoMentor { get; set; } = new List<Projekat>();
        public ICollection<DodelaProjekta> DodeleStudenta { get; set; } = new List<DodelaProjekta>();
        public ICollection<Dokument> Dokumenta { get; set; } = new List<Dokument>();
        public ICollection<PovratnaInformacija> PovratneInformacije { get; set; } = new List<PovratnaInformacija>();
    }
}

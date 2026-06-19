using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SistemZaUpravljanjeProjektnimRadovimaStudenata;
using SistemZaUpravljanjeProjektnimRadovimaStudenata.Models;

namespace SistemZaUpravljanjeProjektnimRadovimaStudenata.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):IdentityDbContext<AplikacioniKorisnik>(options)
{
    public DbSet<Projekat> Projekti => Set<Projekat>();
    public DbSet<DodelaProjekta> DodeleProjekata => Set<DodelaProjekta>();
    public DbSet<Dokument> Dokumenta => Set<Dokument>();
    public DbSet<PovratnaInformacija> PovratneInformacije => Set<PovratnaInformacija>();
}

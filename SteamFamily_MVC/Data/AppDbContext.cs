using Microsoft.EntityFrameworkCore;
using SteamFamily_MVC.Models;

namespace SteamFamily_MVC.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Miembro> Miembros { get; set; }
        public DbSet<Juego> Juegos { get; set; }
        public DbSet<Aporte> Aportes { get; set; }
        public DbSet<GrupoFamiliar> GruposFamiliares { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext>options):base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //Grupo Familiar

            modelBuilder.Entity<GrupoFamiliar>().HasKey(prop => prop.idGrupo);
            modelBuilder.Entity<GrupoFamiliar>().Property(prop => prop.Nombre);

            //Miembros
            modelBuilder.Entity<Miembro>().HasKey(prop => prop.idMiembro);
            modelBuilder.Entity<Miembro>().Property(prop => prop.Nombre)
                .HasColumnType("varchar")
                .HasMaxLength(80)
                .IsRequired();
            modelBuilder.Entity<Miembro>().Property(prop => prop.ApePat)
                .HasColumnType("varchar")
                .HasMaxLength(80)
                .IsRequired();
            modelBuilder.Entity<Miembro>().Property(prop => prop.ApeMat)
                .HasColumnType("varchar")
                .HasMaxLength(80)
                .IsRequired();
            modelBuilder.Entity<Miembro>().Property(prop => prop.Usuario)
                .HasColumnType("varchar")
                .HasMaxLength(60)
                .IsRequired();
            modelBuilder.Entity<Miembro>().Property(prop => prop.CodigoSteam)
                .HasColumnType("varchar")
                .HasMaxLength(60)
                .IsRequired();
            modelBuilder.Entity<Miembro>()
                .HasOne(miembro => miembro.GrupoFamiliar)
                .WithMany(grupo => grupo.Miembros)
                .HasForeignKey(miembro => miembro.idGrupo)
                .OnDelete(DeleteBehavior.Cascade);

            //Juegos
            modelBuilder.Entity<Juego>().HasKey(prop => prop.idJuego);
            modelBuilder.Entity<Juego>().Property(prop => prop.Nombre)
                .HasColumnType("varchar")
                .HasMaxLength (150)
                .IsRequired();
            modelBuilder.Entity<Juego>().Property(prop => prop.Editor)
                .HasColumnType("varchar")
                .HasMaxLength(100)
                .IsRequired();
            modelBuilder.Entity<Juego>().Property(prop => prop.Peso)
                .HasColumnType("Decimal(8,2)")
                .IsRequired();

            //Aporte
            modelBuilder.Entity<Aporte>().HasKey(prop => prop.idAporte);
            modelBuilder.Entity<Aporte>().Property(prop => prop.FechaDeAdquisicion)
                .HasColumnType("DateTime")
                .IsRequired();
            modelBuilder.Entity<Aporte>()
                .HasOne(aporte => aporte.Miembro)
                .WithMany(miembro => miembro.Aportes)
                .HasForeignKey(aporte => aporte.idMiembro)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Aporte>()
                .HasOne(aporte => aporte.Juego)
                .WithMany(juego => juego.Aportes)
                .HasForeignKey(aporte => aporte.idJuego)
                .OnDelete(DeleteBehavior.Cascade);
        }



    }
}

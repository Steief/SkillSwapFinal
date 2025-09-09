using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace SkillSwap.Models;

public partial class SkillSwapContext : DbContext
{
    public SkillSwapContext(DbContextOptions<SkillSwapContext> options)
        : base(options)
    {
    }

    public virtual DbSet<bedzevi> Bedzevi { get; set; }

    public virtual DbSet<kategorije_vjestina> Kategorije_vjestina { get; set; }

    public virtual DbSet<korisnici> Korisnici { get; set; }

    public virtual DbSet<korisnicke_vjestine> Korisnicke_vjestine { get; set; }

    public virtual DbSet<korisnicki_bedzevi> Korisnicki_bedzevi { get; set; }

    public virtual DbSet<recenzije> recenzijes { get; set; }

    public virtual DbSet<sesije> Sesije { get; set; }

    public virtual DbSet<vjestine> Vjestine { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<bedzevi>(entity =>
        {
            entity.ToTable("bedzevi");

            entity.HasIndex(e => e.kod, "IX_bedzevi_kod").IsUnique();
        });

        modelBuilder.Entity<kategorije_vjestina>(entity =>
        {
            entity.ToTable("kategorije_vjestina");

            entity.HasIndex(e => e.naziv, "IX_kategorije_vjestina_naziv").IsUnique();
        });

        modelBuilder.Entity<korisnici>(entity =>
        {
            entity.ToTable("korisnici");

            entity.HasIndex(e => e.email, "IX_korisnici_email").IsUnique();

            entity.HasIndex(e => e.korisnicko_ime, "IX_korisnici_korisnicko_ime").IsUnique();

            entity.Property(e => e.id).ValueGeneratedNever();
            entity.Property(e => e.datum_kreiranja).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        modelBuilder.Entity<korisnicke_vjestine>(entity =>
        {
            entity.ToTable("korisnicke_vjestine");

            entity.HasIndex(e => new { e.korisnik_id, e.vjestina_id, e.strana }, "IX_korisnicke_vjestine_korisnik_id_vjestina_id_strana").IsUnique();

            entity.HasOne(d => d.korisnik).WithMany(p => p.korisnicke_vjestines).HasForeignKey(d => d.korisnik_id);

            entity.HasOne(d => d.vjestina).WithMany(p => p.korisnicke_vjestines).HasForeignKey(d => d.vjestina_id);
        });

        modelBuilder.Entity<korisnicki_bedzevi>(entity =>
        {
            entity.ToTable("korisnicki_bedzevi");

            entity.HasIndex(e => new { e.korisnik_id, e.bedz_id }, "IX_korisnicki_bedzevi_korisnik_id_bedz_id").IsUnique();

            entity.Property(e => e.dodijeljen).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.bedz).WithMany(p => p.korisnicki_bedzevis).HasForeignKey(d => d.bedz_id);

            entity.HasOne(d => d.korisnik).WithMany(p => p.korisnicki_bedzevis).HasForeignKey(d => d.korisnik_id);
        });

        modelBuilder.Entity<recenzije>(entity =>
        {
            entity.ToTable("recenzije");

            entity.HasIndex(e => new { e.sesija_id, e.ocjenjivac_id }, "IX_recenzije_sesija_id_ocjenjivac_id").IsUnique();

            entity.Property(e => e.datum).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.ocijenjeni).WithMany(p => p.recenzijeocijenjenis)
                .HasForeignKey(d => d.ocijenjeni_id)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.ocjenjivac).WithMany(p => p.recenzijeocjenjivacs)
                .HasForeignKey(d => d.ocjenjivac_id)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.sesija).WithMany(p => p.recenzijes).HasForeignKey(d => d.sesija_id);
        });

        modelBuilder.Entity<sesije>(entity =>
        {
            entity.ToTable("sesije");

            entity.HasOne(d => d.mentor).WithMany(p => p.sesijementors)
                .HasForeignKey(d => d.mentor_id)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.polaznik).WithMany(p => p.sesijepolazniks)
                .HasForeignKey(d => d.polaznik_id)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.vjestina).WithMany(p => p.sesijes).HasForeignKey(d => d.vjestina_id);
        });

        modelBuilder.Entity<vjestine>(entity =>
        {
            entity.ToTable("vjestine");

            entity.HasIndex(e => new { e.naziv, e.kategorija_id }, "IX_vjestine_naziv_kategorija_id").IsUnique();

            entity.HasOne(d => d.kategorija).WithMany(p => p.vjestines).HasForeignKey(d => d.kategorija_id);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

using System;
using System.Collections.Generic;
using IlacTakip.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace IlacTakip.Api.Data;

public partial class IlacTakipDbContext : DbContext
{
    public IlacTakipDbContext(DbContextOptions<IlacTakipDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Alerjenler> Alerjenlers { get; set; }

    public virtual DbSet<Besinetkilesimkurallari> Besinetkilesimkurallaris { get; set; }

    public virtual DbSet<Bildirimloglari> Bildirimloglaris { get; set; }

    public virtual DbSet<Cihaztokenlari> Cihaztokenlaris { get; set; }

    public virtual DbSet<Denetimkayitlari> Denetimkayitlaris { get; set; }

    public virtual DbSet<Doktorhastum> Doktorhasta { get; set; }

    public virtual DbSet<Doktorlar> Doktorlars { get; set; }

    public virtual DbSet<Dozdurumlari> Dozdurumlaris { get; set; }

    public virtual DbSet<Dozkayitlari> Dozkayitlaris { get; set; }

    public virtual DbSet<Eczacilar> Eczacilars { get; set; }

    public virtual DbSet<Eczaneler> Eczanelers { get; set; }

    public virtual DbSet<Eczanestoklari> Eczanestoklaris { get; set; }

    public virtual DbSet<Etkenmaddeler> Etkenmaddelers { get; set; }

    public virtual DbSet<Etkilesimuyarilari> Etkilesimuyarilaris { get; set; }

    public virtual DbSet<Hastalar> Hastalars { get; set; }

    public virtual DbSet<Ilaccikisdurumlari> Ilaccikisdurumlaris { get; set; }

    public virtual DbSet<Ilaccikiskalemleri> Ilaccikiskalemleris { get; set; }

    public virtual DbSet<Ilaccikislari> Ilaccikislaris { get; set; }

    public virtual DbSet<Ilacetkilesimkurallari> Ilacetkilesimkurallaris { get; set; }

    public virtual DbSet<Ilacformlari> Ilacformlaris { get; set; }

    public virtual DbSet<Ilaclar> Ilaclars { get; set; }

    public virtual DbSet<Ilacsaatleri> Ilacsaatleris { get; set; }

    public virtual DbSet<Kullaniciilaclari> Kullaniciilaclaris { get; set; }

    public virtual DbSet<Kullanicilar> Kullanicilars { get; set; }

    public virtual DbSet<Kullanicirozetleri> Kullanicirozetleris { get; set; }

    public virtual DbSet<Odemedurumlari> Odemedurumlaris { get; set; }

    public virtual DbSet<Otomatdurumlari> Otomatdurumlaris { get; set; }

    public virtual DbSet<Otomatlar> Otomatlars { get; set; }

    public virtual DbSet<Otomatstoklari> Otomatstoklaris { get; set; }

    public virtual DbSet<Partiler> Partilers { get; set; }

    public virtual DbSet<Puanhareketleri> Puanhareketleris { get; set; }

    public virtual DbSet<Recetekalemleri> Recetekalemleris { get; set; }

    public virtual DbSet<Receteler> Recetelers { get; set; }

    public virtual DbSet<Receterenkleri> Receterenkleris { get; set; }

    public virtual DbSet<Riskseviyeleri> Riskseviyeleris { get; set; }

    public virtual DbSet<Rizakayitlari> Rizakayitlaris { get; set; }

    public virtual DbSet<Rizaturleri> Rizaturleris { get; set; }

    public virtual DbSet<Roller> Rollers { get; set; }

    public virtual DbSet<Rozetler> Rozetlers { get; set; }

    public virtual DbSet<Sicaklikkayitlari> Sicaklikkayitlaris { get; set; }

    public virtual DbSet<Stokhareketleri> Stokhareketleris { get; set; }

    public virtual DbSet<VwAktifilaclar> VwAktifilaclars { get; set; }

    public virtual DbSet<Yenilemetokenlari> Yenilemetokenlaris { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Alerjenler>(entity =>
        {
            entity.HasKey(e => e.Alerjenid).HasName("alerjenler_pkey");

            entity.ToTable("alerjenler");

            entity.HasIndex(e => e.Alerjenadi, "alerjenler_alerjenadi_key").IsUnique();

            entity.Property(e => e.Alerjenid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("alerjenid");
            entity.Property(e => e.Alerjenadi)
                .HasMaxLength(150)
                .HasColumnName("alerjenadi");

            entity.HasMany(d => d.Etkenmaddes).WithMany(p => p.Alerjens)
                .UsingEntity<Dictionary<string, object>>(
                    "Alerjenetkenmaddeler",
                    r => r.HasOne<Etkenmaddeler>().WithMany()
                        .HasForeignKey("Etkenmaddeid")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("alerjenetkenmaddeler_etkenmaddeid_fkey"),
                    l => l.HasOne<Alerjenler>().WithMany()
                        .HasForeignKey("Alerjenid")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("alerjenetkenmaddeler_alerjenid_fkey"),
                    j =>
                    {
                        j.HasKey("Alerjenid", "Etkenmaddeid").HasName("alerjenetkenmaddeler_pkey");
                        j.ToTable("alerjenetkenmaddeler");
                        j.IndexerProperty<int>("Alerjenid").HasColumnName("alerjenid");
                        j.IndexerProperty<int>("Etkenmaddeid").HasColumnName("etkenmaddeid");
                    });
        });

        modelBuilder.Entity<Besinetkilesimkurallari>(entity =>
        {
            entity.HasKey(e => e.Besinkuralid).HasName("besinetkilesimkurallari_pkey");

            entity.ToTable("besinetkilesimkurallari");

            entity.Property(e => e.Besinkuralid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("besinkuralid");
            entity.Property(e => e.Aciklama)
                .HasMaxLength(500)
                .HasColumnName("aciklama");
            entity.Property(e => e.Besinadi)
                .HasMaxLength(100)
                .HasColumnName("besinadi");
            entity.Property(e => e.Etkenmaddeid).HasColumnName("etkenmaddeid");

            entity.HasOne(d => d.Etkenmadde).WithMany(p => p.Besinetkilesimkurallaris)
                .HasForeignKey(d => d.Etkenmaddeid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("besinetkilesimkurallari_etkenmaddeid_fkey");
        });

        modelBuilder.Entity<Bildirimloglari>(entity =>
        {
            entity.HasKey(e => e.Bildirimid).HasName("bildirimloglari_pkey");

            entity.ToTable("bildirimloglari");

            entity.HasIndex(e => new { e.Kullaniciid, e.Gonderilmezamani }, "ix_bildirimloglari_kullanici");

            entity.Property(e => e.Bildirimid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("bildirimid");
            entity.Property(e => e.Baslik)
                .HasMaxLength(150)
                .HasColumnName("baslik");
            entity.Property(e => e.Bildirimturu)
                .HasMaxLength(30)
                .HasColumnName("bildirimturu");
            entity.Property(e => e.Gonderilmezamani)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("gonderilmezamani");
            entity.Property(e => e.Gonderimdurumu)
                .HasMaxLength(20)
                .HasColumnName("gonderimdurumu");
            entity.Property(e => e.Hatamesaji)
                .HasMaxLength(500)
                .HasColumnName("hatamesaji");
            entity.Property(e => e.Icerik)
                .HasMaxLength(1000)
                .HasColumnName("icerik");
            entity.Property(e => e.Kanal)
                .HasMaxLength(20)
                .HasColumnName("kanal");
            entity.Property(e => e.Kullaniciid).HasColumnName("kullaniciid");
            entity.Property(e => e.Okundumu).HasColumnName("okundumu");
            entity.Property(e => e.Tiklanmazamani)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("tiklanmazamani");

            entity.HasOne(d => d.Kullanici).WithMany(p => p.Bildirimloglaris)
                .HasForeignKey(d => d.Kullaniciid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("bildirimloglari_kullaniciid_fkey");
        });

        modelBuilder.Entity<Cihaztokenlari>(entity =>
        {
            entity.HasKey(e => e.Cihaztokenid).HasName("cihaztokenlari_pkey");

            entity.ToTable("cihaztokenlari");

            entity.HasIndex(e => e.Cihaztoken, "cihaztokenlari_cihaztoken_key").IsUnique();

            entity.Property(e => e.Cihaztokenid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("cihaztokenid");
            entity.Property(e => e.Cihaztoken)
                .HasMaxLength(512)
                .HasColumnName("cihaztoken");
            entity.Property(e => e.Cihazturu)
                .HasMaxLength(20)
                .HasColumnName("cihazturu");
            entity.Property(e => e.Kullaniciid).HasColumnName("kullaniciid");
            entity.Property(e => e.Sonaktiftarih)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("sonaktiftarih");

            entity.HasOne(d => d.Kullanici).WithMany(p => p.Cihaztokenlaris)
                .HasForeignKey(d => d.Kullaniciid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("cihaztokenlari_kullaniciid_fkey");
        });

        modelBuilder.Entity<Denetimkayitlari>(entity =>
        {
            entity.HasKey(e => e.Kayitid).HasName("denetimkayitlari_pkey");

            entity.ToTable("denetimkayitlari");

            entity.HasIndex(e => new { e.Kullaniciid, e.Zaman }, "ix_denetimkayitlari_kullanici");

            entity.Property(e => e.Kayitid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("kayitid");
            entity.Property(e => e.Ipadresi)
                .HasMaxLength(45)
                .HasColumnName("ipadresi");
            entity.Property(e => e.Islem)
                .HasMaxLength(50)
                .HasColumnName("islem");
            entity.Property(e => e.Kayithash).HasColumnName("kayithash");
            entity.Property(e => e.Kullaniciid).HasColumnName("kullaniciid");
            entity.Property(e => e.Oncekihash).HasColumnName("oncekihash");
            entity.Property(e => e.Varlikid).HasColumnName("varlikid");
            entity.Property(e => e.Varlikturu)
                .HasMaxLength(50)
                .HasColumnName("varlikturu");
            entity.Property(e => e.Zaman)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("zaman");

            entity.HasOne(d => d.Kullanici).WithMany(p => p.Denetimkayitlaris)
                .HasForeignKey(d => d.Kullaniciid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("denetimkayitlari_kullaniciid_fkey");
        });

        modelBuilder.Entity<Doktorhastum>(entity =>
        {
            entity.HasKey(e => new { e.Doktorid, e.Hastaid }).HasName("doktorhasta_pkey");

            entity.ToTable("doktorhasta");

            entity.Property(e => e.Doktorid).HasColumnName("doktorid");
            entity.Property(e => e.Hastaid).HasColumnName("hastaid");
            entity.Property(e => e.Aktifmi)
                .HasDefaultValue(true)
                .HasColumnName("aktifmi");
            entity.Property(e => e.Baslangictarihi).HasColumnName("baslangictarihi");
            entity.Property(e => e.Erisimonayi).HasColumnName("erisimonayi");

            entity.HasOne(d => d.Doktor).WithMany(p => p.Doktorhasta)
                .HasForeignKey(d => d.Doktorid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("doktorhasta_doktorid_fkey");

            entity.HasOne(d => d.Hasta).WithMany(p => p.Doktorhasta)
                .HasForeignKey(d => d.Hastaid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("doktorhasta_hastaid_fkey");
        });

        modelBuilder.Entity<Doktorlar>(entity =>
        {
            entity.HasKey(e => e.Kullaniciid).HasName("doktorlar_pkey");

            entity.ToTable("doktorlar");

            entity.HasIndex(e => e.Diplomano, "doktorlar_diplomano_key").IsUnique();

            entity.Property(e => e.Kullaniciid)
                .ValueGeneratedNever()
                .HasColumnName("kullaniciid");
            entity.Property(e => e.Diplomano)
                .HasMaxLength(30)
                .HasColumnName("diplomano");
            entity.Property(e => e.Hastaneadi)
                .HasMaxLength(150)
                .HasColumnName("hastaneadi");
            entity.Property(e => e.Uzmanlikalani)
                .HasMaxLength(100)
                .HasColumnName("uzmanlikalani");

            entity.HasOne(d => d.Kullanici).WithOne(p => p.Doktorlar)
                .HasForeignKey<Doktorlar>(d => d.Kullaniciid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("doktorlar_kullaniciid_fkey");
        });

        modelBuilder.Entity<Dozdurumlari>(entity =>
        {
            entity.HasKey(e => e.Dozdurumid).HasName("dozdurumlari_pkey");

            entity.ToTable("dozdurumlari");

            entity.HasIndex(e => e.Dozdurumadi, "dozdurumlari_dozdurumadi_key").IsUnique();

            entity.Property(e => e.Dozdurumid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("dozdurumid");
            entity.Property(e => e.Dozdurumadi)
                .HasMaxLength(30)
                .HasColumnName("dozdurumadi");
        });

        modelBuilder.Entity<Dozkayitlari>(entity =>
        {
            entity.HasKey(e => e.Dozkayitid).HasName("dozkayitlari_pkey");

            entity.ToTable("dozkayitlari");

            entity.HasIndex(e => new { e.Ilacsaatid, e.Planlananzaman }, "ux_dozkayitlari")
                .IsUnique()
                .HasFilter("(silindimi = false)");

            entity.Property(e => e.Dozkayitid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("dozkayitid");
            entity.Property(e => e.Dozdurumid).HasColumnName("dozdurumid");
            entity.Property(e => e.Guncellemezamani)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("guncellemezamani");
            entity.Property(e => e.Ilacsaatid).HasColumnName("ilacsaatid");
            entity.Property(e => e.Onayzamani)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("onayzamani");
            entity.Property(e => e.Planlananzaman)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("planlananzaman");
            entity.Property(e => e.Silindimi).HasColumnName("silindimi");

            entity.HasOne(d => d.Dozdurum).WithMany(p => p.Dozkayitlaris)
                .HasForeignKey(d => d.Dozdurumid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("dozkayitlari_dozdurumid_fkey");

            entity.HasOne(d => d.Ilacsaat).WithMany(p => p.Dozkayitlaris)
                .HasForeignKey(d => d.Ilacsaatid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("dozkayitlari_ilacsaatid_fkey");
        });

        modelBuilder.Entity<Eczacilar>(entity =>
        {
            entity.HasKey(e => e.Kullaniciid).HasName("eczacilar_pkey");

            entity.ToTable("eczacilar");

            entity.HasIndex(e => e.Eczaneodasicilno, "eczacilar_eczaneodasicilno_key").IsUnique();

            entity.Property(e => e.Kullaniciid)
                .ValueGeneratedNever()
                .HasColumnName("kullaniciid");
            entity.Property(e => e.Eczaneodasicilno)
                .HasMaxLength(30)
                .HasColumnName("eczaneodasicilno");

            entity.HasOne(d => d.Kullanici).WithOne(p => p.Eczacilar)
                .HasForeignKey<Eczacilar>(d => d.Kullaniciid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("eczacilar_kullaniciid_fkey");
        });

        modelBuilder.Entity<Eczaneler>(entity =>
        {
            entity.HasKey(e => e.Eczaneid).HasName("eczaneler_pkey");

            entity.ToTable("eczaneler");

            entity.Property(e => e.Eczaneid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("eczaneid");
            entity.Property(e => e.Eczaneadi)
                .HasMaxLength(150)
                .HasColumnName("eczaneadi");
            entity.Property(e => e.Eczaneboylam)
                .HasPrecision(9, 6)
                .HasColumnName("eczaneboylam");
            entity.Property(e => e.Eczaneenlem)
                .HasPrecision(9, 6)
                .HasColumnName("eczaneenlem");
            entity.Property(e => e.Sahipid).HasColumnName("sahipid");
            entity.Property(e => e.Telefon)
                .HasMaxLength(20)
                .HasColumnName("telefon");

            entity.HasOne(d => d.Sahip).WithMany(p => p.Eczanelers)
                .HasForeignKey(d => d.Sahipid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("eczaneler_sahipid_fkey");
        });

        modelBuilder.Entity<Eczanestoklari>(entity =>
        {
            entity.HasKey(e => new { e.Eczaneid, e.Partiid }).HasName("eczanestoklari_pkey");

            entity.ToTable("eczanestoklari");

            entity.Property(e => e.Eczaneid).HasColumnName("eczaneid");
            entity.Property(e => e.Partiid).HasColumnName("partiid");
            entity.Property(e => e.Kritikseviye).HasColumnName("kritikseviye");
            entity.Property(e => e.Miktar).HasColumnName("miktar");

            entity.HasOne(d => d.Eczane).WithMany(p => p.Eczanestoklaris)
                .HasForeignKey(d => d.Eczaneid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("eczanestoklari_eczaneid_fkey");

            entity.HasOne(d => d.Parti).WithMany(p => p.Eczanestoklaris)
                .HasForeignKey(d => d.Partiid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("eczanestoklari_partiid_fkey");
        });

        modelBuilder.Entity<Etkenmaddeler>(entity =>
        {
            entity.HasKey(e => e.Etkenmaddeid).HasName("etkenmaddeler_pkey");

            entity.ToTable("etkenmaddeler");

            entity.HasIndex(e => e.Etkenmaddeadi, "etkenmaddeler_etkenmaddeadi_key").IsUnique();

            entity.Property(e => e.Etkenmaddeid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("etkenmaddeid");
            entity.Property(e => e.Etkenmaddeadi)
                .HasMaxLength(150)
                .HasColumnName("etkenmaddeadi");
        });

        modelBuilder.Entity<Etkilesimuyarilari>(entity =>
        {
            entity.HasKey(e => e.Uyariid).HasName("etkilesimuyarilari_pkey");

            entity.ToTable("etkilesimuyarilari");

            entity.Property(e => e.Uyariid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("uyariid");
            entity.Property(e => e.Besinkuralid).HasColumnName("besinkuralid");
            entity.Property(e => e.Durum)
                .HasMaxLength(30)
                .HasColumnName("durum");
            entity.Property(e => e.Hastaid).HasColumnName("hastaid");
            entity.Property(e => e.Kullaniciilacid).HasColumnName("kullaniciilacid");
            entity.Property(e => e.Kuralid).HasColumnName("kuralid");
            entity.Property(e => e.Olusturmatarihi)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("olusturmatarihi");
            entity.Property(e => e.Riskskoru)
                .HasPrecision(5, 2)
                .HasColumnName("riskskoru");

            entity.HasOne(d => d.Besinkural).WithMany(p => p.Etkilesimuyarilaris)
                .HasForeignKey(d => d.Besinkuralid)
                .HasConstraintName("etkilesimuyarilari_besinkuralid_fkey");

            entity.HasOne(d => d.Hasta).WithMany(p => p.Etkilesimuyarilaris)
                .HasForeignKey(d => d.Hastaid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("etkilesimuyarilari_hastaid_fkey");

            entity.HasOne(d => d.Kullaniciilac).WithMany(p => p.Etkilesimuyarilaris)
                .HasForeignKey(d => d.Kullaniciilacid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("etkilesimuyarilari_kullaniciilacid_fkey");

            entity.HasOne(d => d.Kural).WithMany(p => p.Etkilesimuyarilaris)
                .HasForeignKey(d => d.Kuralid)
                .HasConstraintName("etkilesimuyarilari_kuralid_fkey");
        });

        modelBuilder.Entity<Hastalar>(entity =>
        {
            entity.HasKey(e => e.Kullaniciid).HasName("hastalar_pkey");

            entity.ToTable("hastalar");

            entity.Property(e => e.Kullaniciid)
                .ValueGeneratedNever()
                .HasColumnName("kullaniciid");
            entity.Property(e => e.Acildurumkisisi)
                .HasMaxLength(150)
                .HasColumnName("acildurumkisisi");
            entity.Property(e => e.Enuzunseri).HasColumnName("enuzunseri");
            entity.Property(e => e.Guncelseri).HasColumnName("guncelseri");
            entity.Property(e => e.Kangrubu)
                .HasMaxLength(5)
                .HasColumnName("kangrubu");
            entity.Property(e => e.Puan).HasColumnName("puan");

            entity.HasOne(d => d.Kullanici).WithOne(p => p.Hastalar)
                .HasForeignKey<Hastalar>(d => d.Kullaniciid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("hastalar_kullaniciid_fkey");

            entity.HasMany(d => d.Alerjens).WithMany(p => p.Hasta)
                .UsingEntity<Dictionary<string, object>>(
                    "Hastaalerjileri",
                    r => r.HasOne<Alerjenler>().WithMany()
                        .HasForeignKey("Alerjenid")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("hastaalerjileri_alerjenid_fkey"),
                    l => l.HasOne<Hastalar>().WithMany()
                        .HasForeignKey("Hastaid")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("hastaalerjileri_hastaid_fkey"),
                    j =>
                    {
                        j.HasKey("Hastaid", "Alerjenid").HasName("hastaalerjileri_pkey");
                        j.ToTable("hastaalerjileri");
                        j.IndexerProperty<int>("Hastaid").HasColumnName("hastaid");
                        j.IndexerProperty<int>("Alerjenid").HasColumnName("alerjenid");
                    });
        });

        modelBuilder.Entity<Ilaccikisdurumlari>(entity =>
        {
            entity.HasKey(e => e.Ilaccikisdurumid).HasName("ilaccikisdurumlari_pkey");

            entity.ToTable("ilaccikisdurumlari");

            entity.HasIndex(e => e.Durumkodu, "ilaccikisdurumlari_durumkodu_key").IsUnique();

            entity.Property(e => e.Ilaccikisdurumid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("ilaccikisdurumid");
            entity.Property(e => e.Durumkodu)
                .HasMaxLength(30)
                .HasColumnName("durumkodu");
            entity.Property(e => e.Islemdurumadi)
                .HasMaxLength(50)
                .HasColumnName("islemdurumadi");
        });

        modelBuilder.Entity<Ilaccikiskalemleri>(entity =>
        {
            entity.HasKey(e => e.Ilaccikiskalemid).HasName("ilaccikiskalemleri_pkey");

            entity.ToTable("ilaccikiskalemleri");

            entity.Property(e => e.Ilaccikiskalemid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("ilaccikiskalemid");
            entity.Property(e => e.Adet).HasColumnName("adet");
            entity.Property(e => e.Birimfiyat)
                .HasPrecision(10, 2)
                .HasColumnName("birimfiyat");
            entity.Property(e => e.Ilaccikisid).HasColumnName("ilaccikisid");
            entity.Property(e => e.Partiid).HasColumnName("partiid");

            entity.HasOne(d => d.Ilaccikis).WithMany(p => p.Ilaccikiskalemleris)
                .HasForeignKey(d => d.Ilaccikisid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ilaccikiskalemleri_ilaccikisid_fkey");

            entity.HasOne(d => d.Parti).WithMany(p => p.Ilaccikiskalemleris)
                .HasForeignKey(d => d.Partiid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ilaccikiskalemleri_partiid_fkey");
        });

        modelBuilder.Entity<Ilaccikislari>(entity =>
        {
            entity.HasKey(e => e.Ilaccikisid).HasName("ilaccikislari_pkey");

            entity.ToTable("ilaccikislari");

            entity.Property(e => e.Ilaccikisid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("ilaccikisid");
            entity.Property(e => e.Eczaneid).HasColumnName("eczaneid");
            entity.Property(e => e.Hastaid).HasColumnName("hastaid");
            entity.Property(e => e.Ilaccikisdurumid).HasColumnName("ilaccikisdurumid");
            entity.Property(e => e.Odemedurumid).HasColumnName("odemedurumid");
            entity.Property(e => e.Olusturulmatarihi)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("olusturulmatarihi");
            entity.Property(e => e.Otomatid).HasColumnName("otomatid");
            entity.Property(e => e.Receteid).HasColumnName("receteid");
            entity.Property(e => e.Tutar)
                .HasPrecision(10, 2)
                .HasColumnName("tutar");

            entity.HasOne(d => d.Eczane).WithMany(p => p.Ilaccikislaris)
                .HasForeignKey(d => d.Eczaneid)
                .HasConstraintName("ilaccikislari_eczaneid_fkey");

            entity.HasOne(d => d.Hasta).WithMany(p => p.Ilaccikislaris)
                .HasForeignKey(d => d.Hastaid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ilaccikislari_hastaid_fkey");

            entity.HasOne(d => d.Ilaccikisdurum).WithMany(p => p.Ilaccikislaris)
                .HasForeignKey(d => d.Ilaccikisdurumid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ilaccikislari_ilaccikisdurumid_fkey");

            entity.HasOne(d => d.Odemedurum).WithMany(p => p.Ilaccikislaris)
                .HasForeignKey(d => d.Odemedurumid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ilaccikislari_odemedurumid_fkey");

            entity.HasOne(d => d.Otomat).WithMany(p => p.Ilaccikislaris)
                .HasForeignKey(d => d.Otomatid)
                .HasConstraintName("ilaccikislari_otomatid_fkey");

            entity.HasOne(d => d.Recete).WithMany(p => p.Ilaccikislaris)
                .HasForeignKey(d => d.Receteid)
                .HasConstraintName("ilaccikislari_receteid_fkey");
        });

        modelBuilder.Entity<Ilacetkilesimkurallari>(entity =>
        {
            entity.HasKey(e => e.Kuralid).HasName("ilacetkilesimkurallari_pkey");

            entity.ToTable("ilacetkilesimkurallari");

            entity.HasIndex(e => new { e.EtkenmaddeaId, e.EtkenmaddebId }, "ilacetkilesimkurallari_etkenmaddea_id_etkenmaddeb_id_key").IsUnique();

            entity.Property(e => e.Kuralid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("kuralid");
            entity.Property(e => e.Aciklama)
                .HasMaxLength(500)
                .HasColumnName("aciklama");
            entity.Property(e => e.EtkenmaddeaId).HasColumnName("etkenmaddea_id");
            entity.Property(e => e.EtkenmaddebId).HasColumnName("etkenmaddeb_id");
            entity.Property(e => e.Riskseviyeid).HasColumnName("riskseviyeid");

            entity.HasOne(d => d.Etkenmaddea).WithMany(p => p.IlacetkilesimkurallariEtkenmaddeas)
                .HasForeignKey(d => d.EtkenmaddeaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ilacetkilesimkurallari_etkenmaddea_id_fkey");

            entity.HasOne(d => d.Etkenmaddeb).WithMany(p => p.IlacetkilesimkurallariEtkenmaddebs)
                .HasForeignKey(d => d.EtkenmaddebId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ilacetkilesimkurallari_etkenmaddeb_id_fkey");

            entity.HasOne(d => d.Riskseviye).WithMany(p => p.Ilacetkilesimkurallaris)
                .HasForeignKey(d => d.Riskseviyeid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ilacetkilesimkurallari_riskseviyeid_fkey");
        });

        modelBuilder.Entity<Ilacformlari>(entity =>
        {
            entity.HasKey(e => e.Formid).HasName("ilacformlari_pkey");

            entity.ToTable("ilacformlari");

            entity.HasIndex(e => e.Formadi, "ilacformlari_formadi_key").IsUnique();

            entity.Property(e => e.Formid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("formid");
            entity.Property(e => e.Formadi)
                .HasMaxLength(50)
                .HasColumnName("formadi");
        });

        modelBuilder.Entity<Ilaclar>(entity =>
        {
            entity.HasKey(e => e.Ilacid).HasName("ilaclar_pkey");

            entity.ToTable("ilaclar");

            entity.Property(e => e.Ilacid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("ilacid");
            entity.Property(e => e.Formid).HasColumnName("formid");
            entity.Property(e => e.Maxsicaklik)
                .HasPrecision(5, 2)
                .HasColumnName("maxsicaklik");
            entity.Property(e => e.Minsicaklik)
                .HasPrecision(5, 2)
                .HasColumnName("minsicaklik");
            entity.Property(e => e.Renkid).HasColumnName("renkid");
            entity.Property(e => e.Ticariad)
                .HasMaxLength(150)
                .HasColumnName("ticariad");

            entity.HasOne(d => d.Form).WithMany(p => p.Ilaclars)
                .HasForeignKey(d => d.Formid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ilaclar_formid_fkey");

            entity.HasOne(d => d.Renk).WithMany(p => p.Ilaclars)
                .HasForeignKey(d => d.Renkid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ilaclar_renkid_fkey");

            entity.HasMany(d => d.Etkenmaddes).WithMany(p => p.Ilacs)
                .UsingEntity<Dictionary<string, object>>(
                    "Ilacetkenmaddeleri",
                    r => r.HasOne<Etkenmaddeler>().WithMany()
                        .HasForeignKey("Etkenmaddeid")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("ilacetkenmaddeleri_etkenmaddeid_fkey"),
                    l => l.HasOne<Ilaclar>().WithMany()
                        .HasForeignKey("Ilacid")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("ilacetkenmaddeleri_ilacid_fkey"),
                    j =>
                    {
                        j.HasKey("Ilacid", "Etkenmaddeid").HasName("ilacetkenmaddeleri_pkey");
                        j.ToTable("ilacetkenmaddeleri");
                        j.IndexerProperty<int>("Ilacid").HasColumnName("ilacid");
                        j.IndexerProperty<int>("Etkenmaddeid").HasColumnName("etkenmaddeid");
                    });
        });

        modelBuilder.Entity<Ilacsaatleri>(entity =>
        {
            entity.HasKey(e => e.Ilacsaatid).HasName("ilacsaatleri_pkey");

            entity.ToTable("ilacsaatleri");

            entity.HasIndex(e => new { e.Kullaniciilacid, e.Saat }, "ux_ilacsaatleri")
                .IsUnique()
                .HasFilter("(silindimi = false)");

            entity.Property(e => e.Ilacsaatid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("ilacsaatid");
            entity.Property(e => e.Guncellemezamani)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("guncellemezamani");
            entity.Property(e => e.Kullaniciilacid).HasColumnName("kullaniciilacid");
            entity.Property(e => e.Saat)
                .HasPrecision(0)
                .HasColumnName("saat");
            entity.Property(e => e.Silindimi).HasColumnName("silindimi");

            entity.HasOne(d => d.Kullaniciilac).WithMany(p => p.Ilacsaatleris)
                .HasForeignKey(d => d.Kullaniciilacid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ilacsaatleri_kullaniciilacid_fkey");
        });

        modelBuilder.Entity<Kullaniciilaclari>(entity =>
        {
            entity.HasKey(e => e.Kullaniciilacid).HasName("kullaniciilaclari_pkey");

            entity.ToTable("kullaniciilaclari");

            entity.HasIndex(e => e.Hastaid, "ix_kullaniciilaclari_hasta");

            entity.Property(e => e.Kullaniciilacid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("kullaniciilacid");
            entity.Property(e => e.Baslangictarihi).HasColumnName("baslangictarihi");
            entity.Property(e => e.Bitistarihi).HasColumnName("bitistarihi");
            entity.Property(e => e.Doz)
                .HasMaxLength(50)
                .HasColumnName("doz");
            entity.Property(e => e.Guncellemezamani)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("guncellemezamani");
            entity.Property(e => e.Hastaid).HasColumnName("hastaid");
            entity.Property(e => e.Ilacid).HasColumnName("ilacid");
            entity.Property(e => e.Kalanadet).HasColumnName("kalanadet");
            entity.Property(e => e.Recetekalemid).HasColumnName("recetekalemid");
            entity.Property(e => e.Siklik)
                .HasMaxLength(50)
                .HasColumnName("siklik");
            entity.Property(e => e.Silindimi).HasColumnName("silindimi");

            entity.HasOne(d => d.Hasta).WithMany(p => p.Kullaniciilaclaris)
                .HasForeignKey(d => d.Hastaid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("kullaniciilaclari_hastaid_fkey");

            entity.HasOne(d => d.Ilac).WithMany(p => p.Kullaniciilaclaris)
                .HasForeignKey(d => d.Ilacid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("kullaniciilaclari_ilacid_fkey");

            entity.HasOne(d => d.Recetekalem).WithMany(p => p.Kullaniciilaclaris)
                .HasForeignKey(d => d.Recetekalemid)
                .HasConstraintName("kullaniciilaclari_recetekalemid_fkey");
        });

        modelBuilder.Entity<Kullanicilar>(entity =>
        {
            entity.HasKey(e => e.Kullaniciid).HasName("kullanicilar_pkey");

            entity.ToTable("kullanicilar");

            entity.HasIndex(e => e.Eposta, "kullanicilar_eposta_key").IsUnique();

            entity.HasIndex(e => e.Tcnohash, "kullanicilar_tcnohash_key").IsUnique();

            entity.Property(e => e.Kullaniciid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("kullaniciid");
            entity.Property(e => e.Ad)
                .HasMaxLength(50)
                .HasColumnName("ad");
            entity.Property(e => e.Cinsiyet)
                .HasMaxLength(10)
                .HasColumnName("cinsiyet");
            entity.Property(e => e.Dogumtarihi).HasColumnName("dogumtarihi");
            entity.Property(e => e.Eposta)
                .HasMaxLength(254)
                .HasColumnName("eposta");
            entity.Property(e => e.Olusturulmatarihi)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("olusturulmatarihi");
            entity.Property(e => e.Rolid).HasColumnName("rolid");
            entity.Property(e => e.Sifrehash)
                .HasMaxLength(100)
                .HasColumnName("sifrehash");
            entity.Property(e => e.Soyad)
                .HasMaxLength(50)
                .HasColumnName("soyad");
            entity.Property(e => e.Tcnohash).HasColumnName("tcnohash");
            entity.Property(e => e.Tcnosifreli).HasColumnName("tcnosifreli");
            entity.Property(e => e.Telefon)
                .HasMaxLength(20)
                .HasColumnName("telefon");

            entity.HasOne(d => d.Rol).WithMany(p => p.Kullanicilars)
                .HasForeignKey(d => d.Rolid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("kullanicilar_rolid_fkey");
        });

        modelBuilder.Entity<Kullanicirozetleri>(entity =>
        {
            entity.HasKey(e => new { e.Hastaid, e.Rozetid }).HasName("kullanicirozetleri_pkey");

            entity.ToTable("kullanicirozetleri");

            entity.Property(e => e.Hastaid).HasColumnName("hastaid");
            entity.Property(e => e.Rozetid).HasColumnName("rozetid");
            entity.Property(e => e.Kazanmatarihi)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("kazanmatarihi");

            entity.HasOne(d => d.Hasta).WithMany(p => p.Kullanicirozetleris)
                .HasForeignKey(d => d.Hastaid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("kullanicirozetleri_hastaid_fkey");

            entity.HasOne(d => d.Rozet).WithMany(p => p.Kullanicirozetleris)
                .HasForeignKey(d => d.Rozetid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("kullanicirozetleri_rozetid_fkey");
        });

        modelBuilder.Entity<Odemedurumlari>(entity =>
        {
            entity.HasKey(e => e.Odemedurumid).HasName("odemedurumlari_pkey");

            entity.ToTable("odemedurumlari");

            entity.HasIndex(e => e.Durumadi, "odemedurumlari_durumadi_key").IsUnique();

            entity.Property(e => e.Odemedurumid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("odemedurumid");
            entity.Property(e => e.Durumadi)
                .HasMaxLength(30)
                .HasColumnName("durumadi");
        });

        modelBuilder.Entity<Otomatdurumlari>(entity =>
        {
            entity.HasKey(e => e.Otomatdurumid).HasName("otomatdurumlari_pkey");

            entity.ToTable("otomatdurumlari");

            entity.HasIndex(e => e.Otomatdurumadi, "otomatdurumlari_otomatdurumadi_key").IsUnique();

            entity.Property(e => e.Otomatdurumid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("otomatdurumid");
            entity.Property(e => e.Otomatdurumadi)
                .HasMaxLength(30)
                .HasColumnName("otomatdurumadi");
        });

        modelBuilder.Entity<Otomatlar>(entity =>
        {
            entity.HasKey(e => e.Otomatid).HasName("otomatlar_pkey");

            entity.ToTable("otomatlar");

            entity.Property(e => e.Otomatid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("otomatid");
            entity.Property(e => e.Eczaneid).HasColumnName("eczaneid");
            entity.Property(e => e.Otomatboylam)
                .HasPrecision(9, 6)
                .HasColumnName("otomatboylam");
            entity.Property(e => e.Otomatdurumid).HasColumnName("otomatdurumid");
            entity.Property(e => e.Otomatenlem)
                .HasPrecision(9, 6)
                .HasColumnName("otomatenlem");

            entity.HasOne(d => d.Eczane).WithMany(p => p.Otomatlars)
                .HasForeignKey(d => d.Eczaneid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("otomatlar_eczaneid_fkey");

            entity.HasOne(d => d.Otomatdurum).WithMany(p => p.Otomatlars)
                .HasForeignKey(d => d.Otomatdurumid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("otomatlar_otomatdurumid_fkey");
        });

        modelBuilder.Entity<Otomatstoklari>(entity =>
        {
            entity.HasKey(e => new { e.Otomatid, e.Partiid }).HasName("otomatstoklari_pkey");

            entity.ToTable("otomatstoklari");

            entity.Property(e => e.Otomatid).HasColumnName("otomatid");
            entity.Property(e => e.Partiid).HasColumnName("partiid");
            entity.Property(e => e.Kritikseviye).HasColumnName("kritikseviye");
            entity.Property(e => e.Miktar).HasColumnName("miktar");
            entity.Property(e => e.Rezervemiktar).HasColumnName("rezervemiktar");

            entity.HasOne(d => d.Otomat).WithMany(p => p.Otomatstoklaris)
                .HasForeignKey(d => d.Otomatid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("otomatstoklari_otomatid_fkey");

            entity.HasOne(d => d.Parti).WithMany(p => p.Otomatstoklaris)
                .HasForeignKey(d => d.Partiid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("otomatstoklari_partiid_fkey");
        });

        modelBuilder.Entity<Partiler>(entity =>
        {
            entity.HasKey(e => e.Partiid).HasName("partiler_pkey");

            entity.ToTable("partiler");

            entity.HasIndex(e => new { e.Ilacid, e.Partino }, "partiler_ilacid_partino_key").IsUnique();

            entity.Property(e => e.Partiid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("partiid");
            entity.Property(e => e.Ilacid).HasColumnName("ilacid");
            entity.Property(e => e.Partino)
                .HasMaxLength(50)
                .HasColumnName("partino");
            entity.Property(e => e.Sonkullanmatarihi).HasColumnName("sonkullanmatarihi");

            entity.HasOne(d => d.Ilac).WithMany(p => p.Partilers)
                .HasForeignKey(d => d.Ilacid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("partiler_ilacid_fkey");
        });

        modelBuilder.Entity<Puanhareketleri>(entity =>
        {
            entity.HasKey(e => e.Puanhareketleriid).HasName("puanhareketleri_pkey");

            entity.ToTable("puanhareketleri");

            entity.Property(e => e.Puanhareketleriid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("puanhareketleriid");
            entity.Property(e => e.Aciklama)
                .HasMaxLength(250)
                .HasColumnName("aciklama");
            entity.Property(e => e.Dozkayitid).HasColumnName("dozkayitid");
            entity.Property(e => e.Hareketturu)
                .HasMaxLength(30)
                .HasColumnName("hareketturu");
            entity.Property(e => e.Hastaid).HasColumnName("hastaid");
            entity.Property(e => e.Puanmiktari).HasColumnName("puanmiktari");
            entity.Property(e => e.Tarih)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("tarih");

            entity.HasOne(d => d.Dozkayit).WithMany(p => p.Puanhareketleris)
                .HasForeignKey(d => d.Dozkayitid)
                .HasConstraintName("puanhareketleri_dozkayitid_fkey");

            entity.HasOne(d => d.Hasta).WithMany(p => p.Puanhareketleris)
                .HasForeignKey(d => d.Hastaid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("puanhareketleri_hastaid_fkey");
        });

        modelBuilder.Entity<Recetekalemleri>(entity =>
        {
            entity.HasKey(e => e.Recetekalemid).HasName("recetekalemleri_pkey");

            entity.ToTable("recetekalemleri");

            entity.Property(e => e.Recetekalemid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("recetekalemid");
            entity.Property(e => e.Adet).HasColumnName("adet");
            entity.Property(e => e.Doz)
                .HasMaxLength(50)
                .HasColumnName("doz");
            entity.Property(e => e.Ilacid).HasColumnName("ilacid");
            entity.Property(e => e.Receteid).HasColumnName("receteid");
            entity.Property(e => e.Siklik)
                .HasMaxLength(50)
                .HasColumnName("siklik");

            entity.HasOne(d => d.Ilac).WithMany(p => p.Recetekalemleris)
                .HasForeignKey(d => d.Ilacid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("recetekalemleri_ilacid_fkey");

            entity.HasOne(d => d.Recete).WithMany(p => p.Recetekalemleris)
                .HasForeignKey(d => d.Receteid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("recetekalemleri_receteid_fkey");
        });

        modelBuilder.Entity<Receteler>(entity =>
        {
            entity.HasKey(e => e.Receteid).HasName("receteler_pkey");

            entity.ToTable("receteler");

            entity.HasIndex(e => e.Hastaid, "ix_receteler_hasta");

            entity.HasIndex(e => e.Ereceteno, "receteler_ereceteno_key").IsUnique();

            entity.Property(e => e.Receteid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("receteid");
            entity.Property(e => e.Doktorid).HasColumnName("doktorid");
            entity.Property(e => e.Ereceteno)
                .HasMaxLength(30)
                .HasColumnName("ereceteno");
            entity.Property(e => e.Gecerliliktarihi).HasColumnName("gecerliliktarihi");
            entity.Property(e => e.Hastaid).HasColumnName("hastaid");
            entity.Property(e => e.Olusturmatarihi)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("olusturmatarihi");

            entity.HasOne(d => d.Doktorhastum).WithMany(p => p.Recetelers)
                .HasForeignKey(d => new { d.Doktorid, d.Hastaid })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("receteler_doktorid_hastaid_fkey");
        });

        modelBuilder.Entity<Receterenkleri>(entity =>
        {
            entity.HasKey(e => e.Renkid).HasName("receterenkleri_pkey");

            entity.ToTable("receterenkleri");

            entity.HasIndex(e => e.Renkadi, "receterenkleri_renkadi_key").IsUnique();

            entity.Property(e => e.Renkid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("renkid");
            entity.Property(e => e.Otomattanverilebilir).HasColumnName("otomattanverilebilir");
            entity.Property(e => e.Renkadi)
                .HasMaxLength(30)
                .HasColumnName("renkadi");
        });

        modelBuilder.Entity<Riskseviyeleri>(entity =>
        {
            entity.HasKey(e => e.Riskseviyeid).HasName("riskseviyeleri_pkey");

            entity.ToTable("riskseviyeleri");

            entity.HasIndex(e => e.Riskseviyeadi, "riskseviyeleri_riskseviyeadi_key").IsUnique();

            entity.Property(e => e.Riskseviyeid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("riskseviyeid");
            entity.Property(e => e.Riskseviyeadi)
                .HasMaxLength(30)
                .HasColumnName("riskseviyeadi");
        });

        modelBuilder.Entity<Rizakayitlari>(entity =>
        {
            entity.HasKey(e => e.Rizaid).HasName("rizakayitlari_pkey");

            entity.ToTable("rizakayitlari");

            entity.Property(e => e.Rizaid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("rizaid");
            entity.Property(e => e.Kullaniciid).HasColumnName("kullaniciid");
            entity.Property(e => e.Rizaturuid).HasColumnName("rizaturuid");
            entity.Property(e => e.Verildimi).HasColumnName("verildimi");
            entity.Property(e => e.Zaman)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("zaman");

            entity.HasOne(d => d.Kullanici).WithMany(p => p.Rizakayitlaris)
                .HasForeignKey(d => d.Kullaniciid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("rizakayitlari_kullaniciid_fkey");

            entity.HasOne(d => d.Rizaturu).WithMany(p => p.Rizakayitlaris)
                .HasForeignKey(d => d.Rizaturuid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("rizakayitlari_rizaturuid_fkey");
        });

        modelBuilder.Entity<Rizaturleri>(entity =>
        {
            entity.HasKey(e => e.Rizaturuid).HasName("rizaturleri_pkey");

            entity.ToTable("rizaturleri");

            entity.HasIndex(e => e.Rizaadi, "rizaturleri_rizaadi_key").IsUnique();

            entity.Property(e => e.Rizaturuid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("rizaturuid");
            entity.Property(e => e.Rizaadi)
                .HasMaxLength(100)
                .HasColumnName("rizaadi");
        });

        modelBuilder.Entity<Roller>(entity =>
        {
            entity.HasKey(e => e.Rolid).HasName("roller_pkey");

            entity.ToTable("roller");

            entity.HasIndex(e => e.Roladi, "roller_roladi_key").IsUnique();

            entity.Property(e => e.Rolid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("rolid");
            entity.Property(e => e.Roladi)
                .HasMaxLength(50)
                .HasColumnName("roladi");
        });

        modelBuilder.Entity<Rozetler>(entity =>
        {
            entity.HasKey(e => e.Rozetid).HasName("rozetler_pkey");

            entity.ToTable("rozetler");

            entity.HasIndex(e => e.Rozetadi, "rozetler_rozetadi_key").IsUnique();

            entity.Property(e => e.Rozetid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("rozetid");
            entity.Property(e => e.Gerekliseri).HasColumnName("gerekliseri");
            entity.Property(e => e.Rozetadi)
                .HasMaxLength(100)
                .HasColumnName("rozetadi");
        });

        modelBuilder.Entity<Sicaklikkayitlari>(entity =>
        {
            entity.HasKey(e => e.Sicaklikid).HasName("sicaklikkayitlari_pkey");

            entity.ToTable("sicaklikkayitlari");

            entity.HasIndex(e => new { e.Otomatid, e.Kayitzamani }, "ix_sicaklikkayitlari_otomat");

            entity.Property(e => e.Sicaklikid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("sicaklikid");
            entity.Property(e => e.Kayitzamani)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("kayitzamani");
            entity.Property(e => e.Otomatid).HasColumnName("otomatid");
            entity.Property(e => e.Sicaklik)
                .HasPrecision(5, 2)
                .HasColumnName("sicaklik");

            entity.HasOne(d => d.Otomat).WithMany(p => p.Sicaklikkayitlaris)
                .HasForeignKey(d => d.Otomatid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sicaklikkayitlari_otomatid_fkey");
        });

        modelBuilder.Entity<Stokhareketleri>(entity =>
        {
            entity.HasKey(e => e.Stokhareketleriid).HasName("stokhareketleri_pkey");

            entity.ToTable("stokhareketleri");

            entity.Property(e => e.Stokhareketleriid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("stokhareketleriid");
            entity.Property(e => e.Eczaneid).HasColumnName("eczaneid");
            entity.Property(e => e.Hareketturu)
                .HasMaxLength(30)
                .HasColumnName("hareketturu");
            entity.Property(e => e.Ilaccikisid).HasColumnName("ilaccikisid");
            entity.Property(e => e.Miktar).HasColumnName("miktar");
            entity.Property(e => e.Otomatid).HasColumnName("otomatid");
            entity.Property(e => e.Partiid).HasColumnName("partiid");
            entity.Property(e => e.Tarih)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("tarih");

            entity.HasOne(d => d.Eczane).WithMany(p => p.Stokhareketleris)
                .HasForeignKey(d => d.Eczaneid)
                .HasConstraintName("stokhareketleri_eczaneid_fkey");

            entity.HasOne(d => d.Ilaccikis).WithMany(p => p.Stokhareketleris)
                .HasForeignKey(d => d.Ilaccikisid)
                .HasConstraintName("stokhareketleri_ilaccikisid_fkey");

            entity.HasOne(d => d.Otomat).WithMany(p => p.Stokhareketleris)
                .HasForeignKey(d => d.Otomatid)
                .HasConstraintName("stokhareketleri_otomatid_fkey");

            entity.HasOne(d => d.Parti).WithMany(p => p.Stokhareketleris)
                .HasForeignKey(d => d.Partiid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("stokhareketleri_partiid_fkey");
        });

        modelBuilder.Entity<VwAktifilaclar>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_aktifilaclar");

            entity.Property(e => e.Ad)
                .HasMaxLength(50)
                .HasColumnName("ad");
            entity.Property(e => e.Doz)
                .HasMaxLength(50)
                .HasColumnName("doz");
            entity.Property(e => e.Hastaid).HasColumnName("hastaid");
            entity.Property(e => e.Kalanadet).HasColumnName("kalanadet");
            entity.Property(e => e.Kullaniciilacid).HasColumnName("kullaniciilacid");
            entity.Property(e => e.Saat)
                .HasPrecision(0)
                .HasColumnName("saat");
            entity.Property(e => e.Soyad)
                .HasMaxLength(50)
                .HasColumnName("soyad");
            entity.Property(e => e.Ticariad)
                .HasMaxLength(150)
                .HasColumnName("ticariad");
        });

        modelBuilder.Entity<Yenilemetokenlari>(entity =>
        {
            entity.HasKey(e => e.Tokenid).HasName("yenilemetokenlari_pkey");

            entity.ToTable("yenilemetokenlari");

            entity.HasIndex(e => e.Tokenhash, "yenilemetokenlari_tokenhash_key").IsUnique();

            entity.Property(e => e.Tokenid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("tokenid");
            entity.Property(e => e.Bitiszamani)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("bitiszamani");
            entity.Property(e => e.Iptaledildimi).HasColumnName("iptaledildimi");
            entity.Property(e => e.Kullaniciid).HasColumnName("kullaniciid");
            entity.Property(e => e.Tokenhash).HasColumnName("tokenhash");

            entity.HasOne(d => d.Kullanici).WithMany(p => p.Yenilemetokenlaris)
                .HasForeignKey(d => d.Kullaniciid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("yenilemetokenlari_kullaniciid_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

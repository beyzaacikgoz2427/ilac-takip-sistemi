using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Kullaniciilaclari
{
    public int Kullaniciilacid { get; set; }

    public int Hastaid { get; set; }

    public int Ilacid { get; set; }

    public int? Recetekalemid { get; set; }

    public string Doz { get; set; } = null!;

    public string Siklik { get; set; } = null!;

    public DateOnly Baslangictarihi { get; set; }

    public DateOnly? Bitistarihi { get; set; }

    public int? Kalanadet { get; set; }

    public DateTime Guncellemezamani { get; set; }

    public bool Silindimi { get; set; }

    public virtual ICollection<Etkilesimuyarilari> Etkilesimuyarilaris { get; set; } = new List<Etkilesimuyarilari>();

    public virtual Hastalar Hasta { get; set; } = null!;

    public virtual Ilaclar Ilac { get; set; } = null!;

    public virtual ICollection<Ilacsaatleri> Ilacsaatleris { get; set; } = new List<Ilacsaatleri>();

    public virtual Recetekalemleri? Recetekalem { get; set; }
}

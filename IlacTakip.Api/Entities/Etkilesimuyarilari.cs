using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Etkilesimuyarilari
{
    public long Uyariid { get; set; }

    public int Hastaid { get; set; }

    public int? Kuralid { get; set; }

    public int? Besinkuralid { get; set; }

    public int Kullaniciilacid { get; set; }

    public decimal? Riskskoru { get; set; }

    public string Durum { get; set; } = null!;

    public DateTime Olusturmatarihi { get; set; }

    public virtual Besinetkilesimkurallari? Besinkural { get; set; }

    public virtual Hastalar Hasta { get; set; } = null!;

    public virtual Kullaniciilaclari Kullaniciilac { get; set; } = null!;

    public virtual Ilacetkilesimkurallari? Kural { get; set; }
}

using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Ilacsaatleri
{
    public int Ilacsaatid { get; set; }

    public int Kullaniciilacid { get; set; }

    public TimeOnly Saat { get; set; }

    public DateTime Guncellemezamani { get; set; }

    public bool Silindimi { get; set; }

    public virtual ICollection<Dozkayitlari> Dozkayitlaris { get; set; } = new List<Dozkayitlari>();

    public virtual Kullaniciilaclari Kullaniciilac { get; set; } = null!;
}

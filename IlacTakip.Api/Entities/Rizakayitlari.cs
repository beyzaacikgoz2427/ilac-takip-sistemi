using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Rizakayitlari
{
    public long Rizaid { get; set; }

    public int Kullaniciid { get; set; }

    public int Rizaturuid { get; set; }

    public bool Verildimi { get; set; }

    public DateTime Zaman { get; set; }

    public virtual Kullanicilar Kullanici { get; set; } = null!;

    public virtual Rizaturleri Rizaturu { get; set; } = null!;
}

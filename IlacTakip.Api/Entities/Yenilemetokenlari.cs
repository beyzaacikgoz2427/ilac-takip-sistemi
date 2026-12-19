using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Yenilemetokenlari
{
    public long Tokenid { get; set; }

    public int Kullaniciid { get; set; }

    public byte[] Tokenhash { get; set; } = null!;

    public DateTime Bitiszamani { get; set; }

    public bool Iptaledildimi { get; set; }

    public virtual Kullanicilar Kullanici { get; set; } = null!;
}

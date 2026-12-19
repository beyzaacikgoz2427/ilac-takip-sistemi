using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Cihaztokenlari
{
    public int Cihaztokenid { get; set; }

    public int Kullaniciid { get; set; }

    public string Cihaztoken { get; set; } = null!;

    public string Cihazturu { get; set; } = null!;

    public DateTime? Sonaktiftarih { get; set; }

    public virtual Kullanicilar Kullanici { get; set; } = null!;
}

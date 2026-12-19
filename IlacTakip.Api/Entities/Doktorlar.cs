using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Doktorlar
{
    public int Kullaniciid { get; set; }

    public string Diplomano { get; set; } = null!;

    public string? Uzmanlikalani { get; set; }

    public string? Hastaneadi { get; set; }

    public virtual ICollection<Doktorhastum> Doktorhasta { get; set; } = new List<Doktorhastum>();

    public virtual Kullanicilar Kullanici { get; set; } = null!;
}

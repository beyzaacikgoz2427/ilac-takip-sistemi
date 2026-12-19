using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Rizaturleri
{
    public int Rizaturuid { get; set; }

    public string Rizaadi { get; set; } = null!;

    public virtual ICollection<Rizakayitlari> Rizakayitlaris { get; set; } = new List<Rizakayitlari>();
}

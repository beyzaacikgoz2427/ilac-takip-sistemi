using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Roller
{
    public int Rolid { get; set; }

    public string Roladi { get; set; } = null!;

    public virtual ICollection<Kullanicilar> Kullanicilars { get; set; } = new List<Kullanicilar>();
}

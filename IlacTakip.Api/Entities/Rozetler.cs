using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Rozetler
{
    public int Rozetid { get; set; }

    public string Rozetadi { get; set; } = null!;

    public int Gerekliseri { get; set; }

    public virtual ICollection<Kullanicirozetleri> Kullanicirozetleris { get; set; } = new List<Kullanicirozetleri>();
}

using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Kullanicirozetleri
{
    public int Hastaid { get; set; }

    public int Rozetid { get; set; }

    public DateTime Kazanmatarihi { get; set; }

    public virtual Hastalar Hasta { get; set; } = null!;

    public virtual Rozetler Rozet { get; set; } = null!;
}

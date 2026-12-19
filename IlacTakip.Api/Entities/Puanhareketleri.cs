using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Puanhareketleri
{
    public long Puanhareketleriid { get; set; }

    public int Hastaid { get; set; }

    public long? Dozkayitid { get; set; }

    public int Puanmiktari { get; set; }

    public string Hareketturu { get; set; } = null!;

    public string? Aciklama { get; set; }

    public DateTime Tarih { get; set; }

    public virtual Dozkayitlari? Dozkayit { get; set; }

    public virtual Hastalar Hasta { get; set; } = null!;
}

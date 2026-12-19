using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Bildirimloglari
{
    public long Bildirimid { get; set; }

    public int Kullaniciid { get; set; }

    public string Bildirimturu { get; set; } = null!;

    public string Kanal { get; set; } = null!;

    public string? Baslik { get; set; }

    public string? Icerik { get; set; }

    public DateTime? Gonderilmezamani { get; set; }

    public string Gonderimdurumu { get; set; } = null!;

    public string? Hatamesaji { get; set; }

    public bool Okundumu { get; set; }

    public DateTime? Tiklanmazamani { get; set; }

    public virtual Kullanicilar Kullanici { get; set; } = null!;
}

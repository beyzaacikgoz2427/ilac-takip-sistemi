using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class VwAktifilaclar
{
    public int? Hastaid { get; set; }

    public string? Ad { get; set; }

    public string? Soyad { get; set; }

    public int? Kullaniciilacid { get; set; }

    public string? Ticariad { get; set; }

    public string? Doz { get; set; }

    public TimeOnly? Saat { get; set; }

    public int? Kalanadet { get; set; }
}

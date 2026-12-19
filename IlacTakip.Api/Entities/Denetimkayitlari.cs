using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Denetimkayitlari
{
    public long Kayitid { get; set; }

    public int Kullaniciid { get; set; }

    public string Islem { get; set; } = null!;

    public string Varlikturu { get; set; } = null!;

    public long? Varlikid { get; set; }

    public DateTime Zaman { get; set; }

    public byte[]? Oncekihash { get; set; }

    public byte[] Kayithash { get; set; } = null!;

    public string? Ipadresi { get; set; }

    public virtual Kullanicilar Kullanici { get; set; } = null!;
}

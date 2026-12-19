using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Sicaklikkayitlari
{
    public long Sicaklikid { get; set; }

    public int Otomatid { get; set; }

    public decimal Sicaklik { get; set; }

    public DateTime Kayitzamani { get; set; }

    public virtual Otomatlar Otomat { get; set; } = null!;
}

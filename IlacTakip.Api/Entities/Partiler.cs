using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Partiler
{
    public int Partiid { get; set; }

    public int Ilacid { get; set; }

    public string Partino { get; set; } = null!;

    public DateOnly Sonkullanmatarihi { get; set; }

    public virtual ICollection<Eczanestoklari> Eczanestoklaris { get; set; } = new List<Eczanestoklari>();

    public virtual Ilaclar Ilac { get; set; } = null!;

    public virtual ICollection<Ilaccikiskalemleri> Ilaccikiskalemleris { get; set; } = new List<Ilaccikiskalemleri>();

    public virtual ICollection<Otomatstoklari> Otomatstoklaris { get; set; } = new List<Otomatstoklari>();

    public virtual ICollection<Stokhareketleri> Stokhareketleris { get; set; } = new List<Stokhareketleri>();
}

using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Otomatlar
{
    public int Otomatid { get; set; }

    public int Eczaneid { get; set; }

    public int Otomatdurumid { get; set; }

    public decimal Otomatenlem { get; set; }

    public decimal Otomatboylam { get; set; }

    public virtual Eczaneler Eczane { get; set; } = null!;

    public virtual ICollection<Ilaccikislari> Ilaccikislaris { get; set; } = new List<Ilaccikislari>();

    public virtual Otomatdurumlari Otomatdurum { get; set; } = null!;

    public virtual ICollection<Otomatstoklari> Otomatstoklaris { get; set; } = new List<Otomatstoklari>();

    public virtual ICollection<Sicaklikkayitlari> Sicaklikkayitlaris { get; set; } = new List<Sicaklikkayitlari>();

    public virtual ICollection<Stokhareketleri> Stokhareketleris { get; set; } = new List<Stokhareketleri>();
}

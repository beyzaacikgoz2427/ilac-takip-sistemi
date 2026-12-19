using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Eczaneler
{
    public int Eczaneid { get; set; }

    public int Sahipid { get; set; }

    public string Eczaneadi { get; set; } = null!;

    public decimal Eczaneenlem { get; set; }

    public decimal Eczaneboylam { get; set; }

    public string? Telefon { get; set; }

    public virtual ICollection<Eczanestoklari> Eczanestoklaris { get; set; } = new List<Eczanestoklari>();

    public virtual ICollection<Ilaccikislari> Ilaccikislaris { get; set; } = new List<Ilaccikislari>();

    public virtual ICollection<Otomatlar> Otomatlars { get; set; } = new List<Otomatlar>();

    public virtual Eczacilar Sahip { get; set; } = null!;

    public virtual ICollection<Stokhareketleri> Stokhareketleris { get; set; } = new List<Stokhareketleri>();
}

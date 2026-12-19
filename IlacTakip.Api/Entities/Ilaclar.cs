using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Ilaclar
{
    public int Ilacid { get; set; }

    public string Ticariad { get; set; } = null!;

    public int Formid { get; set; }

    public int Renkid { get; set; }

    public decimal? Minsicaklik { get; set; }

    public decimal? Maxsicaklik { get; set; }

    public virtual Ilacformlari Form { get; set; } = null!;

    public virtual ICollection<Kullaniciilaclari> Kullaniciilaclaris { get; set; } = new List<Kullaniciilaclari>();

    public virtual ICollection<Partiler> Partilers { get; set; } = new List<Partiler>();

    public virtual ICollection<Recetekalemleri> Recetekalemleris { get; set; } = new List<Recetekalemleri>();

    public virtual Receterenkleri Renk { get; set; } = null!;

    public virtual ICollection<Etkenmaddeler> Etkenmaddes { get; set; } = new List<Etkenmaddeler>();
}

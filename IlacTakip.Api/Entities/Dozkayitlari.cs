using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Dozkayitlari
{
    public long Dozkayitid { get; set; }

    public int Ilacsaatid { get; set; }

    public DateTime Planlananzaman { get; set; }

    public int Dozdurumid { get; set; }

    public DateTime? Onayzamani { get; set; }

    public DateTime Guncellemezamani { get; set; }

    public bool Silindimi { get; set; }

    public virtual Dozdurumlari Dozdurum { get; set; } = null!;

    public virtual Ilacsaatleri Ilacsaat { get; set; } = null!;

    public virtual ICollection<Puanhareketleri> Puanhareketleris { get; set; } = new List<Puanhareketleri>();
}

using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Ilacetkilesimkurallari
{
    public int Kuralid { get; set; }

    public int EtkenmaddeaId { get; set; }

    public int EtkenmaddebId { get; set; }

    public int Riskseviyeid { get; set; }

    public string? Aciklama { get; set; }

    public virtual Etkenmaddeler Etkenmaddea { get; set; } = null!;

    public virtual Etkenmaddeler Etkenmaddeb { get; set; } = null!;

    public virtual ICollection<Etkilesimuyarilari> Etkilesimuyarilaris { get; set; } = new List<Etkilesimuyarilari>();

    public virtual Riskseviyeleri Riskseviye { get; set; } = null!;
}

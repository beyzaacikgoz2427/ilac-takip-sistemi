using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Riskseviyeleri
{
    public int Riskseviyeid { get; set; }

    public string Riskseviyeadi { get; set; } = null!;

    public virtual ICollection<Ilacetkilesimkurallari> Ilacetkilesimkurallaris { get; set; } = new List<Ilacetkilesimkurallari>();
}

using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Etkenmaddeler
{
    public int Etkenmaddeid { get; set; }

    public string Etkenmaddeadi { get; set; } = null!;

    public virtual ICollection<Besinetkilesimkurallari> Besinetkilesimkurallaris { get; set; } = new List<Besinetkilesimkurallari>();

    public virtual ICollection<Ilacetkilesimkurallari> IlacetkilesimkurallariEtkenmaddeas { get; set; } = new List<Ilacetkilesimkurallari>();

    public virtual ICollection<Ilacetkilesimkurallari> IlacetkilesimkurallariEtkenmaddebs { get; set; } = new List<Ilacetkilesimkurallari>();

    public virtual ICollection<Alerjenler> Alerjens { get; set; } = new List<Alerjenler>();

    public virtual ICollection<Ilaclar> Ilacs { get; set; } = new List<Ilaclar>();
}

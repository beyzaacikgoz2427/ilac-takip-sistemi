using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Eczanestoklari
{
    public int Eczaneid { get; set; }

    public int Partiid { get; set; }

    public int Miktar { get; set; }

    public int Kritikseviye { get; set; }

    public virtual Eczaneler Eczane { get; set; } = null!;

    public virtual Partiler Parti { get; set; } = null!;
}

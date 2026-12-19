using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Hastalar
{
    public int Kullaniciid { get; set; }

    public string? Kangrubu { get; set; }

    public string? Acildurumkisisi { get; set; }

    public int Puan { get; set; }

    public int Guncelseri { get; set; }

    public int Enuzunseri { get; set; }

    public virtual ICollection<Doktorhastum> Doktorhasta { get; set; } = new List<Doktorhastum>();

    public virtual ICollection<Etkilesimuyarilari> Etkilesimuyarilaris { get; set; } = new List<Etkilesimuyarilari>();

    public virtual ICollection<Ilaccikislari> Ilaccikislaris { get; set; } = new List<Ilaccikislari>();

    public virtual Kullanicilar Kullanici { get; set; } = null!;

    public virtual ICollection<Kullaniciilaclari> Kullaniciilaclaris { get; set; } = new List<Kullaniciilaclari>();

    public virtual ICollection<Kullanicirozetleri> Kullanicirozetleris { get; set; } = new List<Kullanicirozetleri>();

    public virtual ICollection<Puanhareketleri> Puanhareketleris { get; set; } = new List<Puanhareketleri>();

    public virtual ICollection<Alerjenler> Alerjens { get; set; } = new List<Alerjenler>();
}

using System;
using System.Collections.Generic;

namespace IlacTakip.Api.Entities;

public partial class Kullanicilar
{
    public int Kullaniciid { get; set; }

    public int Rolid { get; set; }

    public byte[] Tcnohash { get; set; } = null!;

    public byte[] Tcnosifreli { get; set; } = null!;

    public string Ad { get; set; } = null!;

    public string Soyad { get; set; } = null!;

    public string Sifrehash { get; set; } = null!;

    public DateOnly Dogumtarihi { get; set; }

    public string? Cinsiyet { get; set; }

    public string? Telefon { get; set; }

    public string Eposta { get; set; } = null!;

    public DateTime Olusturulmatarihi { get; set; }

    public virtual ICollection<Bildirimloglari> Bildirimloglaris { get; set; } = new List<Bildirimloglari>();

    public virtual ICollection<Cihaztokenlari> Cihaztokenlaris { get; set; } = new List<Cihaztokenlari>();

    public virtual ICollection<Denetimkayitlari> Denetimkayitlaris { get; set; } = new List<Denetimkayitlari>();

    public virtual Doktorlar? Doktorlar { get; set; }

    public virtual Eczacilar? Eczacilar { get; set; }

    public virtual Hastalar? Hastalar { get; set; }

    public virtual ICollection<Rizakayitlari> Rizakayitlaris { get; set; } = new List<Rizakayitlari>();

    public virtual Roller Rol { get; set; } = null!;

    public virtual ICollection<Yenilemetokenlari> Yenilemetokenlaris { get; set; } = new List<Yenilemetokenlari>();
}

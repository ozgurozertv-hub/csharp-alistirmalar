using System;
using System.Linq;
string kursAdi = ".NET 7 ile C# Programlama Dili";
string ogrenciAdi = "Ahmet";
int[] notlar = { 60, 70, 80 };
bool devamsizlik = false;
string username = "ahmet";
string password = "12345";
int toplam = notlar[0] + notlar[1] + notlar[2];
int ortalama = toplam / notlar.Length;
bool girisBasarili = username == "ahmet" && password == "12345";
string sonuc = (ortalama >= 70 && !devamsizlik) ? "Başarılı" : "Başarısız";
Console.WriteLine(ogrenciAdi);
Console.WriteLine(kursAdi);
Console.WriteLine(ortalama);
Console.WriteLine(sonuc);
Console.WriteLine(girisBasarili);

// soru
using System;
using System.Linq;
string kursAdi = ".NET 7 ile C# Programlama Dili";
string ogrenciAdi = "Ahmet";
int[] notlar = { 60, 70, 80, 50 };
bool devamsizlik = false;
string username = "ahmet";
string password = "12345";
int toplam = notlar[0] + notlar[1] + notlar[2] + notlar[3];
int ortalama = toplam / notlar.Length;
bool girisBasarili = username == "ahmet" && password == "12345";
string sonuc = (ortalama >= 70 && !devamsizlik) ? "Başarılı" : "Başarısız";
Console.WriteLine(ogrenciAdi);
Console.WriteLine(kursAdi);
Console.WriteLine(ortalama);
Console.WriteLine(sonuc);
Console.WriteLine(girisBasarili);

// 1. soru
using System;
using System.Linq;
string kursAdi = ".NET 7 ile C# Programlama Dili";
string ogrenciAdi = "Ahmet";
int[] notlar = { 60, 70, 80 };
bool devamsizlik = false;
string username = "ahmet"; 
string password = "12345";
int toplam = notlar[0] + notlar[1] + notlar[2];
int ortalama = toplam / notlar.Length;
bool girisBasarili = username == "ahmet" && password == "12345";
string sonuc = (ortalama >= 70 && !devamsizlik) ? "Başarılı" : "Başarısız";
Console.WriteLine(ogrenciAdi);
Console.WriteLine(kursAdi.ToLower());
Console.WriteLine(ortalama);
Console.WriteLine(sonuc);
Console.WriteLine(girisBasarili);

// 2. soru 
using System;
using System.Linq;
string kursAdi = ".NET 7 ile C# Programlama Dili";
string ogrenciAdi = "Ahmet";
int[] notlar = { 60, 70, 80 };
bool devamsizlik = false;
string username = "ahmet"; 
string password = "12345";
int toplam = notlar[0] + notlar[1] + notlar[2];
int ortalama = toplam / notlar.Length;
bool girisBasarili = username == "ahmet" && password == "12345";
string sonuc = (ortalama >= 70 && !devamsizlik) ? "Başarılı" : "Başarısız";
bool result = kursAdi.Contains("C#");
Console.WriteLine(ogrenciAdi);
Console.WriteLine(kursAdi.ToLower());
Console.WriteLine(ortalama);
Console.WriteLine(sonuc);
Console.WriteLine(girisBasarili);
Console.WriteLine(result);

// 3. soru 
using System;
using System.Linq;
string kursAdi = ".NET 7 ile C# Programlama Dili";
string ogrenciAdi = "Ahmet";
int[] notlar = { 60, 70, 80 };
bool devamsizlik = false;
string username = "ahmet"; 
string password = "12345";
int toplam = notlar[0] + notlar[1] + notlar[2];
int ortalama = toplam / notlar.Length;
bool girisBasarili = username == "ahmet" && password == "12345";
string sonuc = (ortalama >= 70 && !devamsizlik) ? "Başarılı" : "Başarısız";
bool result = kursAdi.Contains("C#");
Console.WriteLine(ogrenciAdi);
Console.WriteLine(kursAdi.ToLower());
Console.WriteLine(ortalama);
Console.WriteLine(sonuc);
Console.WriteLine(girisBasarili);
Console.WriteLine(result);

// 4. soru
using System;
using System.Linq;
string kursAdi = ".NET 7 ile C# Programlama Dili";
string ogrenciAdi = "Ahmet";
int[] notlar = { 60, 90, 80 };
bool devamsizlik = false;
string username = "ahmet"; 
string password = "12345";
int toplam = notlar[0] + notlar[1] + notlar[2];
int ortalama = toplam / notlar.Length;
bool girisBasarili = username == "ahmet" && password == "12345";
string sonuc = (ortalama >= 70 && !devamsizlik) ? "Başarılı" : "Başarısız";
bool result = kursAdi.Contains("C#");
Console.WriteLine(ogrenciAdi);
Console.WriteLine(kursAdi.ToLower());
Console.WriteLine(ortalama);
Console.WriteLine(sonuc);
Console.WriteLine(girisBasarili);
Console.WriteLine(result);
Console.WriteLine(kursAdi.IndexOf("C#"));

// 5. soru
using System;
using System.Linq;
string kursAdi = ".NET 7 ile C# Programlama Dili";
string ogrenciAdi = "Ahmet";
int[] notlar = { 60, 90, 80 };
bool devamsizlik = false;
string username = "ahmet"; 
string password = "12345";
int toplam = notlar.Sum();
int ortalama = toplam / notlar.Length;
bool girisBasarili = username == "ahmet" && password == "12345";
string sonuc = (ortalama >= 70 && !devamsizlik) ? "Başarılı" : "Başarısız";
bool result = kursAdi.Contains("C#");
Console.WriteLine(ogrenciAdi);
Console.WriteLine(kursAdi.ToLower());
Console.WriteLine(ortalama);
Console.WriteLine(sonuc);
Console.WriteLine(girisBasarili);
Console.WriteLine(result);
Console.WriteLine(kursAdi.IndexOf("C#"));

// 6. soru
using System;
using System.Linq;
string kursAdi = ".NET 7 ile C# Programlama Dili";
string ogrenciAdi = "Ahmet";
int[] notlar = { 60, 90, 80 };
bool devamsizlik = false;
string username = "ahmet"; 
string password = "12345";
int toplam = notlar.Sum();
int ortalama = toplam / notlar.Length;
bool girisBasarili = username == "ahmet" && password == "12345";
string sonuc = (ortalama >= 80 && !devamsizlik) ? "Başarılı" : "Başarısız";
bool result = kursAdi.Contains("C#");
Console.WriteLine(ogrenciAdi);
Console.WriteLine(kursAdi.ToLower());
Console.WriteLine(ortalama);
Console.WriteLine(sonuc);
Console.WriteLine(girisBasarili);
Console.WriteLine(result);
Console.WriteLine(kursAdi.IndexOf("C#"));

// 7. soru
using System;
using System.Linq;
string kursAdi = ".NET 7 ile C# Programlama Dili";
string ogrenciAdi = "Ahmet";
int[] notlar = { 60, 90, 80 };
bool devamsizlik = true;
string username = "ahmet"; 
string password = "12345";
int toplam = notlar.Sum();
int ortalama = toplam / notlar.Length;
bool girisBasarili = username == "ahmet" && password == "12345";
string sonuc = (ortalama >= 70 && !devamsizlik) ? "Başarılı" : "Başarısız";
bool result = kursAdi.Contains("C#");
Console.WriteLine(ogrenciAdi);
Console.WriteLine(kursAdi.ToLower());
Console.WriteLine(ortalama);
Console.WriteLine(sonuc);
Console.WriteLine(girisBasarili);
Console.WriteLine(result);
Console.WriteLine(kursAdi.IndexOf("C#"));

// 8. soru
using System;
using System.Linq;
string kursAdi = ".NET 7 ile C# Programlama Dili";
string ogrenciAdi = "Ahmet";
int[] notlar = { 60, 90, 80 };
bool devamsizlik = false;
string username = "ahmet"; 
string password = "12345";
int toplam = notlar.Sum();
int ortalama = toplam / notlar.Length;
bool girisBasarili = username == "ahmet" && password == "12345";
string sonuc = (ortalama >= 70 && !devamsizlik) ? 
    ortalama >= 80 ? 
        "Çok Başarılı" 
        : "Başarılı"  
    : "Başarısız";
bool result = kursAdi.Contains("C#");
Console.WriteLine(ogrenciAdi);
Console.WriteLine(kursAdi.ToLower());
Console.WriteLine(ortalama);
Console.WriteLine(sonuc);
Console.WriteLine(girisBasarili);
Console.WriteLine(result);
Console.WriteLine(kursAdi.IndexOf("C#"));

// 9. soru
using System;
using System.Linq;
string kursAdi = ".NET 7 ile C# Programlama Dili";
string ogrenciAdi = "Ahmet";
int[] notlar = { 60, 90, 80 };
bool devamsizlik = false;
string username = "ahmet"; 
string password = "12345";
int toplam = notlar.Sum();
int ortalama = toplam / notlar.Length;
bool girisBasarili = username == "ahmet" && password == "12345";
string sonuc = (ortalama >= 70 && !devamsizlik) ? 
    ortalama >= 80 ? 
        "Çok Başarılı" 
        : "Başarılı"  
    : "Başarısız";
bool result = kursAdi.Contains("C#");
Console.WriteLine(ogrenciAdi);
Console.WriteLine(kursAdi.ToLower());
Console.WriteLine(ortalama);
Console.WriteLine(sonuc);
Console.WriteLine(girisBasarili);
Console.WriteLine(result);
Console.WriteLine(kursAdi.IndexOf("C#"));
foreach i in notlar
    Console.WriteLine(i);

// 10. soru
using System;
using System.Linq;
string kursAdi = ".NET 7 ile C# Programlama Dili";
string ogrenciAdi = "Ahmet";
int[] notlar = { 60, 90, 80 };
bool devamsizlik = false;
string username = "ahmet"; 
string password = "12345";
int toplam = notlar.Sum();
int ortalama = toplam / notlar.Length;
bool girisBasarili = username == "ahmet" && password == "12345";
string sonuc = (ortalama >= 70 && !devamsizlik) ? 
    ortalama >= 80 ? 
        "Çok Başarılı" 
        : "Başarılı"  
    : "Başarısız";
bool result = kursAdi.Contains("C#");
Console.WriteLine(ogrenciAdi);
Console.WriteLine(kursAdi.ToLower());
Console.WriteLine(ortalama);
Console.WriteLine(sonuc);
girisBasarili == True ?  
    Console.WriteLine("Giriş Başarılı"):
    Console.WriteLine("Giriş Başarısız"):
Console.WriteLine(result);
Console.WriteLine(kursAdi.IndexOf("C#"));
foreach i in notlar
    Console.WriteLine(i);
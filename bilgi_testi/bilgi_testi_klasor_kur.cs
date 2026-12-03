// System.IO kullanarak bilgi testi için klasör ve C# kaynak dosyası oluşturmak.
using System.IO;

string yol = @"C:\Users\GESAR\Alistirmalar\csharp-alistirmalar\bilgi_testi";

Directory.CreateDirectory(yol);

Console.WriteLine("Klasör oluşturuldu.");

// Bilgi testi klasöründe boş bir C# kaynak dosyası oluşturmak.
string dosyaYolu = Path.Combine(yol, "bilgi_testi.cs");

using (File.Create(dosyaYolu))
{
}

Console.WriteLine("Boş C# dosyası oluşturuldu.");
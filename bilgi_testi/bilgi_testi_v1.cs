// Çoktan seçmeli test: sor, değerlendir, sonucu göster.

class Program
{
    static void Main(string[] args)
    {
        // Sayaç ve soru sayısı; ilk sorudan önce tanımlanır.
        int dogruSayisi = 0;
        int soruSayisi = 4;

        Console.WriteLine("Soru 1: Bir kod bloğunun, bir koşul sağlandığı sürece tekrar tekrar çalıştırılmasını sağlayan yapı nedir?");
        Console.WriteLine("A- Koşul");
        Console.WriteLine("B- Döngü");
        Console.WriteLine("C- Dizi");

        Console.Write("Cevabınız: ");
        string? cevap = Console.ReadLine();

        // CS0019 çözümü: girdi metin olduğu için doğru cevap da metin olarak yazılır.
        if (cevap == "Döngü")
        {
            Console.WriteLine("Doğru!");
            dogruSayisi++;
        }
        else
        {
            Console.WriteLine("Yanlış. Doğru cevap: Döngü");
        }

        Console.WriteLine();
        Console.WriteLine("Soru 2: Bir metoda dışarıdan değer aktarmak için kullanılan yapı nedir?");
        Console.WriteLine("A- Parametre");
        Console.WriteLine("B- Özellik");
        Console.WriteLine("C- Nesne");

        // Aynı değişken yeniden kullanılır; tür tekrar yazılmaz.
        Console.Write("Cevabınız: ");
        cevap = Console.ReadLine();

        if (cevap == "Parametre")
        {
            Console.WriteLine("Doğru!");
            dogruSayisi++;
        }
        else
        {
            Console.WriteLine("Yanlış. Doğru cevap: Parametre");
        }

        Console.WriteLine();
        Console.WriteLine("Soru 3: Kod bloklarını belirtmek için hangi işaretler kullanılır?");
        Console.WriteLine("A- Köşeli parantez");
        Console.WriteLine("B- Süslü parantez");
        Console.WriteLine("C- Yuvarlak parantez");

        Console.Write("Cevabınız: ");
        cevap = Console.ReadLine();

        if (cevap == "Süslü parantez")
        {
            Console.WriteLine("Doğru!");
            dogruSayisi++;
        }
        else
        {
            Console.WriteLine("Yanlış. Doğru cevap: Süslü parantez");
        }

        Console.WriteLine();
        Console.WriteLine("Soru 4: Aşağıdaki snippet'in çıktısının sayi1 ve sayi2'nin çarpımı olması için karartılmış yere ne gelmelidir?");
        Console.WriteLine();
        Console.WriteLine("namespace MatematikUygulamasi");
        Console.WriteLine("{");
        Console.WriteLine("    class Program");
        Console.WriteLine("    {");
        Console.WriteLine("        static void Main(string[] args)");
        Console.WriteLine("        {");
        Console.WriteLine("            int sayi1 = 5;");
        Console.WriteLine("            int sayi2 = 3;");
        Console.WriteLine("            Console.WriteLine(XXX);");
        Console.WriteLine("        }");
        Console.WriteLine("    }");
        Console.WriteLine("}");
        Console.WriteLine();
        Console.WriteLine("A- sayi1 x sayi2");
        Console.WriteLine("B- sayi1 * sayi2");
        Console.WriteLine("C- sayi1 ** sayi2");

        Console.Write("Cevabınız: ");
        cevap = Console.ReadLine();

        if (cevap == "sayi1 * sayi2")
        {
            Console.WriteLine("Doğru!");
            dogruSayisi++;
        }
        else
        {
            Console.WriteLine("Yanlış. Doğru cevap: sayi1 * sayi2");
        }

        // Tam sayı bölmesi kesri atar (2 / 3 = 0); double'a çevirip ondalıklı bölme yapılır.
        double yuzde = (double)dogruSayisi / soruSayisi * 100;

        Console.WriteLine();
        Console.WriteLine($"Test bitti. {soruSayisi} sorudan {dogruSayisi} doğru.");
        Console.WriteLine($"Başarı yüzdesi: %{yuzde:F0}");
    }
}
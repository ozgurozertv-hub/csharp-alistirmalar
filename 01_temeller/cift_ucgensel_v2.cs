// kullanıcıdan bir doğal sayı alıp Succ üzerine kurulu Triangular metoduyla üçgensel sayısını yazar
using static System.Console;

class Program
{
    static void Main()
    {
        // girdi
        Write("Bir doğal sayı giriniz: ");
        int n = int.Parse(ReadLine());

        // çıktı
        WriteLine(n >= 0
            ? $"T({n}) = {Triangular(n)}"
            : "Hata: Negatif sayı girdiniz.");
    }

    // n-inci üçgensel sayıyı T(n) = n · s(n) / 2 ile hesaplar; n · s(n) hep çift, bölme kesirsiz
    static long Triangular(int n)
    {
        return (n * Succ(n)) / 2;
    }

    // n sayısının halefini hesaplar; int.MaxValue'nun halefi de sığsın diye long döndürür
    static long Succ(long n)
    {
        long s = n + 1;

        return s;
    }
}
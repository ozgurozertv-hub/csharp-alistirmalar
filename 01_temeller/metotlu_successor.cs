// kullanıcıdan bir doğal sayı alıp Succ metoduyla halefini ekrana yazar
using static System.Console;

class Program
{
    static void Main()
    {
        // girdi 
        Write("Bir doğal sayı giriniz: ");
        int n = int.Parse(ReadLine());        
        
        // çıktı
        WriteLine($"s({n}) = {Succ(n)}");
    }
        
    // n sayısının halefini hesaplar; int.MaxValue'nun halefi de sığsın diye long döndürür
    static long Succ(long n)
    {
        long s = n + 1;

        return s;
    }
}
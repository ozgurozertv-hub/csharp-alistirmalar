
// kullanıcıdan bir doğal sayı alıp Triangular metoduyla üçgensel sayısını ekrana yazar
using static System.Console;

class Program
{
    static void Main()
    {
        // girdi 
        Write("Bir doğal sayı giriniz: ");
        int n = int.Parse(ReadLine());        
        
        // çıktı
        WriteLine($"T({n}) = {Triangular(n)}");
    }
    
    // n-inci üçgensel sayıyı hesaplar
    static long Triangular(int n)
    {
        long T = 0;
        for (long i = 0; i <= n; i++)
        {
            T += i;
        } 
        
        return T;
    }
}
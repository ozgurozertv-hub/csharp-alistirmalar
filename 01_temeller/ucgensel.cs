
// kullanıcıdan bir doğal sayı alıp ekrana üçgensel sayı yazar
using static System.Console;

class Program
{
    static void Main()
    {
        // girdi 
        Write("Bir doğal sayı giriniz: ");
        int n = int.Parse(ReadLine());
        
        // hesap
        long T = 0;
        for (long i = 0; i <= n; i++)
        {
            T += i;
        }
        
        // çıktı
        WriteLine($"T({n}) = {T}");
    }
}
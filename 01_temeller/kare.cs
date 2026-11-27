
// kullanıcıdan bir doğal sayı alıp karesini ekrana yazar
using static System.Console;

class Program
{
    static void Main()
    {
        Write("Bir doğal sayı giriniz: ");
        int n = int.Parse(ReadLine());

        WriteLine($"kare({n}) = {n * n}");
    }
}
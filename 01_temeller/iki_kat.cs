
// kullanıcıdan bir doğal sayı alıp iki katını ekrana yazar
using static System.Console;

class Program
{
    static void Main()
    {
        Write("Bir doğal sayı giriniz: ");
        int n = int.Parse(ReadLine());

        WriteLine($"f({n}) = {n * 2}");
    }
}
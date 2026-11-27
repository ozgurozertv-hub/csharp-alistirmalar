
// kullanıcıdan bir doğal sayı alıp halefini ekrana yazar
using static System.Console;

class Program
{
    static void Main()
    {
        Write("Bir doğal sayı giriniz: ");
        int n = int.Parse(ReadLine());
        
        WriteLine($"s({n}) = {n + 1}");
    }
}
// kullanıcıdan KDV hariç tutar alıp KDV'sini ekrana yazar
using static System.Console;

class Program
{
    // KDV oranı: değişirse yalnız burası güncellenir
    const decimal KdvOrani = 0.20m;

    static void Main()
    {
        Write("KDV hariç tutarı giriniz: ");
        decimal tutar = decimal.Parse(ReadLine());

        decimal kdv = tutar * KdvOrani;
        WriteLine($"KDV({tutar:N2}) = {kdv:N2}");
    }
}
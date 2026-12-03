using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== Hesap Makinesi ===");

while (true)
{
    Console.Write("\nİşlem seç (+ - * / % ^) ya da çıkmak için q: ");
    string islem = (Console.ReadLine() ?? "").Trim();

    if (islem == "q")
    {
        Console.WriteLine("Görüşürüz!");
        break;
    }

    if (islem != "+" && islem != "-" && islem != "*" && islem != "/" && islem != "%"&& islem !="^")
    {
        Console.WriteLine("Bilinmeyen işlem. Sadece + - * / % ^ kullan.");
        continue;
    }

    double a = SayiAl("Birinci sayı: ");
    double b = SayiAl("İkinci sayı: ");

    string sonuc = islem switch
    {
        "+" => $"{a} + {b} = {a + b}",
        "-" => $"{a} - {b} = {a - b}",
        "*" => $"{a} * {b} = {a * b}",
        "/" when b == 0 => "Sıfıra bölünemez!",
        "/" => $"{a} / {b} = {a / b}",
        "%" when b == 0 => "Sıfıra bölünemez!",
        "%"=> $"{a} % {b} = {a % b}",
        "^"=>$"/{a}^{b}={a^b}"
    };

    Console.WriteLine(sonuc);
}

// Kullanıcı geçerli bir sayı girene kadar tekrar sorar
double SayiAl(string soru)
{
    while (true)
    {
        Console.Write(soru);
        string giris = (Console.ReadLine() ?? "").Trim().Replace(',', '.');

        if (double.TryParse(giris, NumberStyles.Float, CultureInfo.InvariantCulture, out double sayi))
            return sayi;

        Console.WriteLine("Bu bir sayı değil, tekrar dene.");
    }
}

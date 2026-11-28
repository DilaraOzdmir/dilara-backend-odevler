# 1. hafta ödevi

Derste terminali, Git'i ve `dotnet` komutlarını gördük, hesap makinesini de birlikte yazdık. Bu hafta o hesap makinesini gerçek bir programa dönüştüreceksin, sonra sıfırdan küçük bir oyun yazacaksın.

Derste `saat-selamlama` diye bir ödevden bahsetmiştim. Onu boş ver, bunları yap.

**Teslim:** Bir sonraki dersimizden bir gün önce, akşama kadar.
**Ne kadar sürer:** Her şeyiyle 8-10 saat civarı. Bir oturumda bitirmeye çalışma, haftaya yay.

---

## Önce şunu oku: yapay zekâyı nasıl kullanacaksın

ChatGPT, Claude, Copilot... Bunları kullanabilirsin, hatta kullanmanı istiyorum. İşe girdiğinde herkes kullanıyor olacak ve onu iyi kullananla kötü kullanan arasında çok fark var. Ama bir şartım var: yapay zekâ senin **hocan** olacak, **ödevini yapan kişi** olmayacak.

Yani şunlar serbest:

- Anlamadığın bir kavramı sormak: "C#'ta `List` ile dizi arasındaki fark ne, basit bir örnekle anlat."
- Hata mesajını yapıştırıp ne demek olduğunu sormak: "Bu hata ne anlama geliyor? Çözümü söyleme, nereye bakmam gerektiğini söyle."
- Kendi yazdığın kodu inceletmek: "Bu kodu bir junior geliştirici yazdı. Kötü olan yerleri söyle ama düzeltilmiş halini yazma."
- Takıldığında ipucu istemek: "Geçmişi numaralı yazdırmak istiyorum, hangi döngüyü kullanmalıyım? Kodu yazma."

Şunlar yasak:

- Ödev metnini olduğu gibi yapıştırıp "bunu yaz" demek.
- Anlamadığın kodu kopyalayıp yapıştırmak.

Bunu nasıl anlayacağım? Derste kodunun herhangi bir satırını göstereceğim, sen de bana o satırın ne yaptığını anlatacaksın. Anlatamadığın satır yapay zekâdan gelmiş demektir :)

**Her pull request'te yapay zekâyı nasıl kullandığını yazacaksın.** Pull request açınca açıklama kısmına bir şablon kendiliğinden gelecek. "Yapay zekâ kullanımı" bölümünü doldur:

- Hangi aracı kullandın?
- Ona sorduğun soruları **aynen** kopyala.
- Sana ne önerdi? Neyi aldın, neyi almadın, neden?
- Bu sayede ne öğrendin?

Hiç kullanmadıysan "kullanmadım" yaz, o da olur. Bu bölümden not kırmayacağım. Amacım hangi soruları sorduğunu görüp sana daha iyi soru sormayı öğretmek. İyi soru sormak bu meslekte kod yazmak kadar önemli.

---

## Kodunu açıkla

Bu hafta yazdığın her programda, kodun her bölümünün üstüne **kendi cümlelerinle** ne işe yaradığını anlatan bir yorum satırı yaz. Mesela:

```csharp
// İşlem geçmişini tutan liste. Döngünün dışında tanımladım,
// içinde tanımlasaydım her turda sıfırlanırdı.
var gecmis = new List<string>();
```

Her satıra yorum yazmana gerek yok. `Console.WriteLine("Merhaba")` zaten ne yaptığını söylüyor. Ama bir döngünün, bir `if`'in, bir metodun başına neden orada olduğunu yaz. Kod "ne yapıldığını", yorum "neden yapıldığını" anlatır.

Yapay zekâdan yorum yazdırmak yok. Yorumlar senin anlayıp anlamadığını gördüğüm yer.

---

## Görev 1: Hesap makinesini büyüt

Derste yazdığımız hesap makinesi `HesapMakinesi` klasöründe duruyor. Önce olduğu gibi bir çalıştır:

```powershell
cd hafta-01\HesapMakinesi
dotnet run
```

Çalıştığını gördüysen başla. Dalın adı `hafta-01-hesap-makinesi` olsun. Her maddeyi bitirince commit at, yani en az altı commit görmek istiyorum.

**1. Menü.** Program açılınca bütün komutları gösteren bir menü yazdırsın. Kullanıcı `m` yazınca menü tekrar gösterilsin. Menüyü yazdırma işini `MenuGoster()` adında ayrı bir metoda koy.

```
=== Hesap Makinesi ===
+  toplama        -  çıkarma
*  çarpma         /  bölme
%  kalan          ^  üs alma
k  karekök
g  geçmişi göster t  geçmişi temizle
m  menüyü göster  q  çıkış
```

**2. Yeni işlemler.**
- `^` ile üs alma: `2 ^ 10 = 1024`.
- `k` ile karekök. Bu işlem **tek sayı** ister, ikinci sayıyı sormasın. Negatif bir sayının karekökü istenirse "Negatif sayının karekökü alınamaz" desin.

**3. İşlem geçmişi.** Yapılan her işlem bir listeye kaydedilsin. `g` yazılınca numaralı liste gösterilsin:

```
1) 2 + 3 = 5
2) 10 / 4 = 2,5
3) √16 = 4
```

Geçmiş boşsa "Henüz işlem yapmadın." yazsın. `t` yazılınca geçmiş temizlensin.

**4. Önceki sonucu kullanma.** Sayı sorulduğunda kullanıcı `s` yazarsa, bir önceki işlemin sonucu sayı olarak kullanılsın. Yani `2 + 3` yaptıktan sonra `*` seçip birinci sayıya `s`, ikinciye `4` yazınca sonuç `20` olsun. Henüz hiç işlem yapılmadıysa "Henüz bir sonuç yok" deyip tekrar sorsun.

**5. Hesaplamayı metoda taşı.** Şu an hesaplama `switch` ile döngünün içinde duruyor. Onu `Hesapla(double a, double b, string islem)` adında bir metoda taşı. Metot sonucu `double` olarak döndürsün, ekrana yazma işini döngüde yap.

**6. Sonuçları düzgün göster.** `10 / 3` işleminin sonucu `3,3333333333333335` değil `3,3333` görünsün, yani en fazla dört basamak olsun. Tam sayılar ise `5,0000` değil `5` görünsün.

**Bonus (zorunlu değil):**
- `1e308 * 10` gibi çok büyük bir sonuç `∞` çıkıyor. Bunu yakala ve "Sonuç çok büyük" yazdır.
- Geçmişi `gecmis.txt` dosyasına kaydet. Program tekrar açıldığında eski geçmiş yüklensin.

<details>
<summary>Takılırsan ipuçları (önce kendin dene, sonra yapay zekâya ipucu sor, en son buraya bak)</summary>

- Üs almak için `Math.Pow(a, b)`, karekök için `Math.Sqrt(a)` var.
- Listeyi döngünün dışında, en üstte oluştur: `var gecmis = new List<string>();`.
- Önceki sonucu tutmak için de döngünün dışında bir değişken lazım. Başlangıçta "henüz sonuç yok" durumunu nasıl ifade edeceğini düşün. `double?` tipine bak.
- `SayiAl` metodu `s` girildiğini anlayabilmeli. Önceki sonucu ona nasıl ulaştıracağını düşün.
- En fazla dört basamak için `Math.Round(sonuc, 4)` işini görür.
- `g`, `t`, `m` ve `q`'yu, geçersiz işlem kontrolünden **önce** yakalaman gerekiyor. Neden olduğunu bul.
- Bonus için: `double.IsInfinity(sonuc)` ve `File.AppendAllText`, `File.ReadAllLines`, `File.Exists`.

</details>

---

## Görev 2: Sayı tahmin oyunu

Bunu sıfırdan yazacaksın. Yeni bir dal aç: `hafta-01-sayi-tahmin`. Projeyi `hafta-01` klasörünün içinde oluştur:

```powershell
cd hafta-01
dotnet new console -n SayiTahmin
```

**Oyun şöyle çalışsın:**

1. Program 1 ile 100 arasında rastgele bir sayı tutar.
2. Kullanıcının **7 hakkı** var. Her tahminden sonra "Daha büyük" ya da "Daha küçük" der, kaç hakkı kaldığını da söyler.
3. Kullanıcı sayı yerine harf girerse program çökmesin. Uyarsın ve **hakkını yemesin**.
4. Bilirse kaçıncı denemede bildiğini yazsın. Hakkı biterse tutulan sayıyı açıklasın.
5. Oyun bitince "Tekrar oynamak ister misin? (e/h)" diye sorsun. `e` derse yeni bir sayıyla baştan başlasın.

**Bonus:** Oyunun başında zorluk seçtir. Kolay 1-50 arası ve 10 hak, zor 1-1000 arası ve 10 hak olsun.

Derste sorduğum soruyu hatırla: her seferinde aralığın tam ortasını söylersen en fazla kaç tahminde bulursun? Oyunu yazınca bunu kendin dene. Zor modda 1000 sayı için 10 hakkın neden yettiğini pull request açıklamasına bir iki cümleyle yaz.

<details>
<summary>Takılırsan ipuçları</summary>

- Rastgele sayı: `Random.Shared.Next(1, 101)`. İkinci sayı dahil değil, o yüzden 101.
- Harf girilince hakkın gitmemesi için `int.TryParse` ve `continue` kullan, hak sayısını azaltmadan başa dön.
- "Tekrar oyna" için oyunun tamamını bir döngünün içine alman gerekecek. Yani iç içe iki döngün olacak.

</details>

---

## Görev 3: Öğrenme günlüğü

Derste ayrı bir repo aç demiştim. Vazgeçtim, burada tutmak daha kolay. Reponun ana klasöründe `gunluk.md` adında bir dosya oluştur. Çalıştığın her günün sonunda 3-5 satır yaz: bugün ne öğrendin, nerede takıldın, neyi hâlâ anlamadın. Yapay zekâya sorduğun en işe yarar soruyu da yazabilirsin.

Süslü olmasına gerek yok, şu kadarı yeter:

```markdown
## 30 Kasım
- dotnet new console ile proje oluşturmayı öğrendim
- TryParse ile Parse arasındaki farkı anladım
- Takıldığım yer: List'i neden döngünün dışında tanımlamam gerektiğini ilk başta anlamadım
- Yapay zekâya sorduğum en iyi soru: "double? ne demek, ne zaman kullanılır?"
```

## Görev 4: Okuma

[Pro Git kitabının Türkçe çevirisinin](https://git-scm.com/book/tr/v2) ilk üç bölümünü oku. Özellikle 3. bölüm (dallanma) bu haftaki ödevde işine yarayacak. Anlamadığın bir şey olursa günlüğüne yaz, derste konuşuruz.

---

## Pull request açmadan önce kendine sor

- [ ] Program `dotnet run` ile hatasız çalışıyor mu?
- [ ] Saçma girdiler denedim mi? Harf, boş satır, eksi sayı, sıfır, çok büyük sayı...
- [ ] Kodun her bölümünün başında ne işe yaradığını anlatan bir yorum var mı?
- [ ] Değişken isimleri ne işe yaradığını anlatıyor mu? `x`, `a1` gibi isimlerden kaçındım mı?
- [ ] Commit mesajlarım ne yaptığımı söylüyor mu? "düzeltme", "asdf" yok değil mi?
- [ ] Pull request açıklamasındaki "Yapay zekâ kullanımı" bölümünü doldurdum mu?
- [ ] Kodumun her satırını derste anlatabilir miyim?

Değerlendirirken en çok baktığım şey programın çalışıp çalışmadığı değil, yanlış bir girdi gelince ne yaptığı. Backend'de kullanıcının ne yazacağını asla bilemezsin. O yüzden programını bozmaya çalış, ben de çalışacağım :)

Kolay gelsin. Takılırsan yaz.

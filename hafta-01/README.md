# 1. hafta ödevi

Derste terminali, Git'i ve `dotnet` komutlarını gördük, hesap makinesini de birlikte yazdık. Bu hafta o hesap makinesini biraz büyüteceksin, sonra sıfırdan küçük bir oyun yazacaksın.

Derste `saat-selamlama` diye bir ödevden bahsetmiştim. Onu boş ver, bunları yap.

**Teslim:** Bir sonraki dersimizden bir gün önce, akşama kadar.
**Ne kadar sürer:** Her şeyiyle 6-8 saat civarı. Bir oturumda bitirmeye çalışma, haftaya yay.

---

## Görev 1: Hesap makinesini geliştir

Derste yazdığımız hesap makinesi `HesapMakinesi` klasöründe duruyor. Önce olduğu gibi bir çalıştır:

```powershell
cd hafta-01\HesapMakinesi
dotnet run
```

Çalıştığını gördüysen başla. Dalın adı `hafta-01-hesap-makinesi` olsun.

**Yapman gerekenler:**

1. **Üs alma ekle.** İşlem olarak `^` girilince birinci sayının ikinci sayı kadar kuvvetini alsın. `2 ^ 10 = 1024` gibi.
2. **İşlem geçmişi tut.** Yapılan her işlemin sonucu bir listeye kaydedilsin. İşlem sorusunda `g` yazılınca program o ana kadarki bütün işlemleri numaralı şekilde göstersin:

```
1) 2 + 3 = 5
2) 10 / 4 = 2,5
3) 2 ^ 10 = 1024
```

   Henüz hiç işlem yapılmadıysa "Henüz işlem yapmadın." yazsın.

3. **Ekrandaki mesajı güncelle.** "İşlem seç" sorusunda `^` ve `g` seçenekleri de görünsün ki kullanıcı bilsin.

**Bonus (zorunlu değil):** `t` yazılınca geçmiş temizlensin ve "Geçmiş temizlendi." yazsın.

<details>
<summary>Takılırsan ipuçları (önce kendin dene)</summary>

- Üs almak için `Math.Pow(a, b)` var.
- Listeyi döngünün dışında, en üstte oluştur: `var gecmis = new List<string>();`. Döngünün içinde oluşturursan her turda sıfırlanır.
- Yeni işlemi eklemek: `gecmis.Add(sonuc);`
- Numaralı yazdırmak için `for` döngüsü kullanabilirsin. Liste 0'dan başlar ama ekranda 1'den başlamasını istiyoruz, bunu nasıl çözeceğini düşün.
- `g` ile `q`'yu, geçersiz işlem kontrolünden **önce** yakalaman gerekiyor. Neden olduğunu bul.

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

Derste sorduğum soruyu hatırla: her seferinde aralığın tam ortasını söylersen en fazla kaç tahminde bulursun? Oyunu yazınca bunu kendin dene. Zor modda 1000 sayı için 10 hakkın neden yettiğini README'ye bir cümleyle yaz.

<details>
<summary>Takılırsan ipuçları</summary>

- Rastgele sayı: `Random.Shared.Next(1, 101)`. İkinci sayı dahil değil, o yüzden 101.
- Harf girilince hakkın gitmemesi için `int.TryParse` ve `continue` kullan, hak sayısını azaltmadan başa dön.
- "Tekrar oyna" için oyunun tamamını bir döngünün içine alman gerekecek. Yani iç içe iki döngün olacak.

</details>

---

## Görev 3: Öğrenme günlüğü

Derste ayrı bir repo aç demiştim. Vazgeçtim, burada tutmak daha kolay. Reponun ana klasöründe `gunluk.md` adında bir dosya oluştur. Çalıştığın her günün sonunda 3-5 satır yaz: bugün ne öğrendin, nerede takıldın, neyi hâlâ anlamadın.

Süslü olmasına gerek yok, şu kadarı yeter:

```markdown
## 30 Kasım
- dotnet new console ile proje oluşturmayı öğrendim
- TryParse ile Parse arasındaki farkı anladım
- Takıldığım yer: List'i neden döngünün dışında tanımlamam gerektiğini ilk başta anlamadım
```

Günlüğü hangi dalda yazdığın fark etmez, ama her gün commit'le.

## Görev 4: Okuma

[Pro Git kitabının Türkçe çevirisinin](https://git-scm.com/book/tr/v2) ilk üç bölümünü oku. Özellikle 3. bölüm (dallanma) bu haftaki ödevde işine yarayacak. Okurken anlamadığın bir şey olursa günlüğüne yaz, derste konuşuruz.

---

## Pull request açmadan önce kendine sor

- [ ] Program `dotnet run` ile hatasız çalışıyor mu?
- [ ] Saçma girdiler denedim mi? Harf, boş satır, eksi sayı, sıfır...
- [ ] Değişken isimleri ne işe yaradığını anlatıyor mu? `x`, `a1` gibi isimlerden kaçındım mı?
- [ ] Commit mesajlarım ne yaptığımı söylüyor mu? "düzeltme", "asdf" yok değil mi?
- [ ] Pull request açıklamasına ne yaptığımı ve nerede zorlandığımı yazdım mı?

Ödevi değerlendirirken en çok baktığım şey programın çalışıp çalışmadığı değil, yanlış bir girdi gelince ne yaptığı. Backend'de kullanıcının ne yazacağını asla bilemezsin. O yüzden programını bozmaya çalış, ben de çalışacağım :)

Kolay gelsin. Takılırsan yaz.

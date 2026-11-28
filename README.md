# Dilara'nın backend ödevleri

Selam Dilara,

Bundan sonra her haftanın ödevi bu repoda olacak. Her hafta için bir klasör var (`hafta-01`, `hafta-02`...). Ödevin ne olduğu o klasördeki README dosyasında yazıyor, bazı haftalarda yanında başlangıç kodu da olacak.

Bu repoda sadece ödevleri okumayacaksın, ödevlerini de buraya yükleyeceksin. Ben kodunu pull request üzerinden okuyup yorum yazacağım. Yani her ödev aynı zamanda gerçek bir ekipte nasıl çalışıldığının küçük bir provası.

## Bir kez yapman gerekenler

1. E-postana GitHub'dan bir davet gelecek, onu kabul et. Böylece bu repoya kod gönderebileceksin.
2. Repoyu bilgisayarına indir:

```powershell
cd ~
git clone https://github.com/ramazanengcmpr/dilara-backend-odevler.git
cd dilara-backend-odevler
code .
```

## Her ödevde izleyeceğin yol

1. Önce `main` dalının güncel olduğundan emin ol:

```powershell
git switch main
git pull
```

2. Ödev için kendine yeni bir dal aç. Adı hafta numarasıyla başlasın:

```powershell
git switch -c hafta-01-hesap-makinesi
```

3. Ödevi yap. Arada bir commit at, en sona bırakma. Küçük ve anlamlı commit'ler istiyorum:

```powershell
git add .
git commit -m "Hesap makinesine üs alma eklendi"
```

4. Bitince dalını GitHub'a gönder:

```powershell
git push -u origin hafta-01-hesap-makinesi
```

5. GitHub'da repoya girince sarı bir "Compare & pull request" kutusu göreceksin. Ona tıkla. Açıklama kutusuna hazır bir şablon gelecek: ne yaptığını, nerede zorlandığını ve yapay zekâyı nasıl kullandığını orada doldur, sonra pull request'i aç. Linkini bana WhatsApp'tan at.

`main` dalına doğrudan kod gönderme. Ben inceleyip onayladıktan sonra birleştireceğiz.

## Yapay zekâ

Kullanabilirsin, hatta kullanmanı istiyorum. Ama ödevini yaptırmak için değil, sana öğretmesi için. Kuralları [1. hafta ödevinin başında](hafta-01/README.md#önce-şunu-oku-yapay-zekâyı-nasıl-kullanacaksın) yazdım, bütün haftalar için geçerli. Kısaca: kavram sor, hata mesajı sor, kodunu inceletip eleştirisini iste, ama kodu ona yazdırma. Derste her satırını bana anlatabilmelisin.

## Takılırsan

Önce hata mesajını sesli oku, gerçekten. Çoğu zaman ne olduğunu söylüyor. Sonra Microsoft'un dokümanına ya da Gençay Yıldız'ın videolarına bak. Yapay zekâya da sorabilirsin, ama çözümü değil ipucunu iste. Yarım saat uğraşıp hâlâ çözemediysen bana yaz, hata mesajının ekran görüntüsünü de ekle. Tek başına saatlerce uğraşmanı istemiyorum.

| Hafta | Konu | Ödev |
| --- | --- | --- |
| 1 | Terminal, Git, C# ile ilk adımlar | [hafta-01](hafta-01/README.md) |

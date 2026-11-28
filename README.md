\# YMH219-FlappyBird



Windows Forms ile yazılmış, Flappy Bird benzeri basit bir masaüstü oyunu.

Kuşu zıplatarak boruların arasından geçmeye çalışırsın, her geçişte skor artar.



\## Ekran Görüntüleri



!\[Oyun ekranı](screenshots/oyun.png)

!\[Game Over ekranı](screenshots/gameover.png)



\## Kullanılan Teknolojiler



\- C# / .NET 8

\- Windows Forms (GDI+ ile çizim, `Timer` ile oyun döngüsü)

\- Harici NuGet paketi kullanılmadı



\## Kurulum ve Çalıştırma



1\. Visual Studio 2022 kurulu olmalı (".NET masaüstü geliştirme" iş yükü ile).

2\. Depoyu klonla:

&#x20;  `git clone https://github.com/silaakdemiir/YMH219-FlappyBird.git`

3\. `YMH219-FlappyBird.slnx` dosyasını Visual Studio ile aç.

4\. `F5` ile çalıştır.



\## Nasıl Oynanır



\- \*\*Space\*\* veya \*\*↑\*\*: kuşu zıplatır

\- \*\*R\*\* veya \*\*Yeni Oyun\*\* butonu: oyunu yeniden başlatır



\## Özellikler



\- Kuş yer çekimi ile düşer, tuşla zıplar

\- Borular sağdan sola hareket eder, ekrandan çıkınca yeniden konumlanır

\- Boruya, zemine veya tavana çarpınca Game Over olur

\- Boru geçildikçe skor artar, her 5 skorda oyun hızlanır

\- En yüksek skor dosyada saklanır



\## Proje Yapısı



\- `Bird.cs`: kuşun konumu, hızı, zıplaması ve çizimi

\- `Pipe.cs`: üst/alt boru, boşluk ve çarpışma alanları

\- `GameForm.cs`: oyun döngüsü, klavye olayları, skor ve çizim



\## Bilinen Sınırlamalar



\- Ses efekti yok

\- Zorluk seviyesi seçimi yok



\## Geliştirici



Sıla Akdemir - Öğrenci No: 260541319


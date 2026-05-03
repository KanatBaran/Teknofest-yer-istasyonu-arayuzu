# Bozdoğan Roket Takımı — Teknofest Yer İstasyonu Arayüzü

Bu depoda yer alan “**Teknofest-Arayüz**” projesi, tarafımca geliştirilen bir yer istasyonu Windows masaüstü uygulamasıdır. Uygulamanın tüm arayüz tasarımı ve yazılım geliştirme süreci bireysel olarak tarafımdan gerçekleştirilmiştir. Proje, Teknofest 2024 Roket Yarışması Orta İrtifa kategorisinde finalist olan takımımızın yer istasyonu çözümü olarak kullanılmıştır.

<br>

## Videolar

Aşağıdaki videolarda yer alan yer istasyonu ekranı, bu proje kapsamında tarafımca geliştirilen arayüze aittir.

#### 1. Video
[![Video 1](https://img.youtube.com/vi/PI5lLfbPFAI/0.jpg)](https://www.youtube.com/watch?v=PI5lLfbPFAI)

#### 2. Video
[![Video 2](https://img.youtube.com/vi/NCRdWG3aAzc/0.jpg)](https://www.youtube.com/watch?v=NCRdWG3aAzc)

#### 3. Video
[![Video 3](https://img.youtube.com/vi/HVOEqVEbMrY/0.jpg)](https://www.youtube.com/watch?v=HVOEqVEbMrY)

#### 4. Video
[![Video 4](https://img.youtube.com/vi/fOBzuF96-ak/0.jpg)](https://www.youtube.com/watch?v=fOBzuF96-ak)


<br>

## Proje yapısı

```
Teknofest-Arayuz/
├── Teknofest-Arayuz.sln
├── Örnek Arduino Kod.txt
└── Teknofest-Arayuz/
    ├── Teknofest-Arayuz.csproj
    ├── Program.cs
    ├── Form1.cs / Form1.Designer.cs    ← Ana pencere, seri port, sekme geçişi
    ├── frmPanel.cs                     ← Harita + telemetri etiketleri
    ├── frmLog.cs                       ← Ham log
    ├── serialportFuncsitons.cs         ← Port ve telemetri durumu
    └── Properties/Resources.*
```
<br>

## Kurulum ve Çalıştırma

1. Depoyu klonlayın veya indirin.  
2. Çözümü açın:  
   `Teknofest-Arayuz/Teknofest-Arayuz.sln`  
3. Projeyi derleyin ve çalıştırın (`Teknofest-Arayuz` başlangıç projesi).

Komut satırından örnek:

```bash
cd Teknofest-Arayuz
dotnet build Teknofest-Arayuz.sln -c Release
dotnet run --project Teknofest-Arayuz/Teknofest-Arayuz.csproj -c Release
```

Çıktı yürütülebilir dosyası genelde `Teknofest-Arayuz/Teknofest-Arayuz/bin/Release/net8.0-windows/Teknofest-Arayuz.exe` konumunda oluşur.

<br>

## Proje hakkında

**Teknofest-Arayuz**, roket veya uçuş bilgisayarından **seri port** üzerinden alınan telemetri verilerini gerçek zamanlı olarak çözümleyip kullanıcıya görselleştiren, **.NET 8 Windows Forms** ile geliştirilmiş bir yer istasyonu (Ground Station) yazılımıdır. 

Projenin temel amacı, Teknofest Roket Yarışması gereksinimlerine uygun olarak sensör verilerinin (GPS, İvmeölçer, Barometre, vb.) anlık ve kesintisiz şekilde takip edilmesidir.

Uygulamanın sahip olduğu temel özellikler ve teknik detayları şu şekildedir:

### 1. Seri Port ve İletişim Yönetimi
- Sistemdeki aktif **COM portları** otomatik olarak listelenir ve yenilenebilir (`Form1`).
- Kullanıcı tarafından seçilen Baud Rate ve Port üzerinden seri haberleşme başlatılır.
- Gelen ham veri dizgesi (string), özel bir formata göre parçalanıp ilgili nesnelere atanır.
- `System.IO.Ports` altyapısı kullanılarak asenkron veri alımı (Event tabanlı okuma) gerçekleştirilir.

### 2. Telemetri ve Gösterge Paneli
Uçuş sırasında hayati önem taşıyan verilerin anlık takibi için özelleştirilmiş gösterge ekranı (`frmPanel`) kullanılır. Ekranda sunulan veriler:
- **Paket Numarası:** Haberleşme sürekliliğini ve veri kayıplarını gözlemlemek için.
- **İrtifa, Sıcaklık ve Nem:** Barometrik sensörlerden gelen çevresel telemetri verileri.
- **İvme:** Roketin ivmelenme (G) büyüklüğü.
- **Enlem ve Boylam:** GPS modülünden alınan mutlak konum.

### 3. Canlı Harita Takibi (GMap.NET Entegrasyonu)
- **GMap.NET** kütüphanesi kullanılarak Google Haritalar altyapısı projeye entegre edilmiştir.
- Roketin anlık GPS koordinatları harita üzerinde özel bir ikon (`rocket3.png`) ile işaretlenir.
- Telemetri verisi güncellendikçe işaretçinin konumu harita üzerinde dinamik olarak yer değiştirir ve hedefin yörüngesi anlık olarak izlenir.

### 4. Ham Veri Loglama
- Haberleşmenin bütünlüğünü denetlemek ve modüllerden gelen raw (ham) veriyi şeffaf bir şekilde incelemek için loglama paneli (`frmLog`) oluşturulmuştur.
- Uçuş bilgisayarından gelen parçalanmamış tüm seri paketler bu ekranda (RichTextBox üzerinden) listelenir.

<br>

## Sistem Gereksinimleri

Projeyi derlemek ve çalıştırmak için aşağıdaki gereksinimlerin karşılandığından emin olun:

- **İşletim Sistemi:** Windows (Uygulama `WinExe` formatında derlenmektedir)
- **Çalışma Ortamı:** [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- **Geliştirme Ortamı:** Visual Studio 2022 (Windows Forms iş yükü dahil) veya VS Code + .NET CLI

<br>

## Seri Port Telemetri Formatı

Yer istasyonu ile uçuş bilgisayarı (veya roket) arasındaki veri alışverişi belirli bir protokole dayanmaktadır.

Gelen her bir veri paketi içerisindeki değişkenler **yıldız (`*`)** karakteri ile birbirlerinden ayrılır ve tüm paket **boru/pipe (`|`)** karakteri ile sonlandırılır. 

**Örnek Veri Paketi Dizilimi:**
`PaketNo * İrtifa * Enlem * Boylam * Sıcaklık * Nem * Gate * İvmeX * İvmeY * İvmeZ * JiroX * JiroY * JiroZ |`

### Veri İndeks Haritası
Telemetri paketini oluşturan veriler sırasıyla aşağıdaki indekslere karşılık gelir:

| İndeks | Parametre | Açıklama |
| :---: | :--- | :--- |
| **0** | `Paket Numarası` | Her döngüde artan paket takip numarası. |
| **1** | `İrtifa` | Barometrik sensörden veya GPS üzerinden hesaplanan yükseklik. |
| **2** | `Enlem` | GPS modülünden alınan enlem verisi. |
| **3** | `Boylam` | GPS modülünden alınan boylam verisi. |
| **4** | `Sıcaklık` | Çevresel sıcaklık sensöründen alınan değer. |
| **5** | `Nem` | Çevresel nem sensöründen alınan değer. |
| **6** | `Gate` | Durum, tetiklenme veya sistem bilgilerini içeren bayrak (flag) değişkeni. |
| **7, 8, 9** | `İvme (X, Y, Z)` | İvmeölçer sensörlerinden alınan eksenel ivmelenme verileri. |
| **10, 11, 12** | `Jiro / Konum (X, Y, Z)` | Jiroskop veya 3 eksenli konum verileri (Kodda `mainlocaitoinX/Y/Z` olarak geçer). |


> **Örnek Kod & Baud Rate:** Sistemin haberleşme hızını test etmek için arayüzde **115200 baud rate** seçilmelidir. Ayrıca örnek veri üretimi yapan test senaryosu için [`Teknofest-Arayuz/Örnek Arduino Kod.txt`](Teknofest-Arayuz/%C3%96rnek%20Arduino%20Kod.txt) dosyasına göz atabilirsiniz.
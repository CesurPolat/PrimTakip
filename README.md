# PrimTakip – Mini Vardiya Prim Takip Sistemi

PrimTakip, fabrika personelinin vardiya üretimini kaydeden ve aylık primini hesaplayan bir ASP.NET Core MVC uygulamasıdır. Proje .NET 8, EF Core 8 ve SQL Server kullanır.

## Kurulum

- .NET 8 çalışma ortamı ve `.slnx` desteği olan bir .NET SDK gerekir. Çözüm dosyası için .NET SDK 9.0.200 veya üzerini kullanın. [.NET SDK çözüm biçimi desteği](https://learn.microsoft.com/dotnet/core/compatibility/sdk/10.0/dotnet-new-sln-slnx-default)
- Varsayılan bağlantı, yerel `.\SQLEXPRESS` örneğindeki `PrimTakip` veritabanını Windows kimlik doğrulamasıyla kullanır. Farklı bir SQL Server örneği için `PrimTakip.Presentation/appsettings.json` içindeki `ConnectionStrings:PrimTakip` değerini güncelleyin.

Komutları repo kökünden çalıştırın. `dotnet-ef` zaten kuruluysa kurulum satırını atlayabilirsiniz.

```powershell
dotnet restore PrimTakip.Presentation.slnx
dotnet tool install --global dotnet-ef --version 8.0.34
dotnet ef database update --project PrimTakip.Infrastructure --startup-project PrimTakip.Presentation
dotnet run --project PrimTakip.Presentation --launch-profile http
```

Uygulama [http://localhost:5120](http://localhost:5120) adresinde açılır. Migration’lar tabloları ve varsayılan prim politikalarını oluşturur.

### Örnek veri

Personel ve üretim kayıtlarını yüklemek için migration’lardan sonra aşağıdaki komutu çalıştırın. Seedi tekrar çalıştırmak mevcut demo kayıtlarını çoğaltmaz.

```powershell
dotnet run --project PrimTakip.Presentation -- --seed-demo
```

Demoyu incelemek için **Aylık Prim Raporu** ekranında **Ekim 2026** veya **Kasım 2026** ayını seçin. Rapordaki **Excel’e Aktar** düğmesi, seçili ay ve bölümdeki tüm personel satırlarını ve toplam ödenecek primi indirir.

Sayfalamayı daha fazla örnekle denemek için ayrıca `dotnet run --project PrimTakip.Presentation -- --seed-pagination-demo` komutunu çalıştırabilir ve listede `PG-` ile arama yapabilirsiniz.

## Öne çıkan özellikler

- **Canlı dashboard.** Bugünkü net üretim, bu ay ödenecek prim, son yedi günün bölüm dağılımı ve günlük üretim grafiği SQL Server verilerinden beslenir. Son eklenen vardiyalar ana sayfadan görülebilir.
- **Geçmiş primlerin izlenebilirliği.** Prim ayarlarının önceki sürümleri saklanır. Prim detayında vardiyanın çalışılan bölümü, adaptasyon hedefi, prim çıkmama nedeni ve varsa aylık yuvarlama farkı görülebilir.
- **Mükerrer kayıt koruması.** Sicil numarası form gönderilmeden önce kontrol edilir. Sicil ve personel–tarih–vardiya benzersizliği SQL Server indeksleriyle de korunur. Eşzamanlı yazmalarda SQL deadlock hatası alınırsa işlem yeniden denenir.
- **Geri alınabilir silme.** Personel ve üretim kayıtları çöp kutusundan geri yüklenebilir. Aynı personel, tarih ve vardiya için aktif kayıt varsa üretim kaydı geri yüklenemez.
- **Filtreleri koruyan sayfalama.** Personel, üretim ve aylık rapor listelerinde sayfa başına 10, 20, 50 veya 100 kayıt seçilebilir. Sayfa değiştirildiğinde arama ve filtreler korunur.

## Ekranlar

| Ekran | İşlemler |
| --- | --- |
| **Genel Bakış** | Üretim ve prim göstergeleri, grafikler ve son vardiyalar |
| **Personeller** | Listeleme, arama, bölüm filtresi, ekleme, düzenleme, çöp kutusu ve prim detayına geçiş |
| **Üretim Kayıtları** | Gündüz ve gece vardiyası girişi, filtreleme, düzenleme, çöp kutusu ve geri yükleme |
| **Aylık Prim Raporu** | Ay ve bölüm seçimi, personel bazında net üretim ve prim, Excel aktarımı |
| **Personel Prim Detayı** | Günlük vardiya dökümü, prim tutarı ve prim çıkmayan kayıtların gerekçesi |
| **Prim Politikaları** | Genel prim kuralları ile bölüm hedeflerini ve birim primlerini düzenleme |

## Prim hesabı ve varsayımlar

- Aynı günün gündüz ve gece vardiyaları bağımsız hesaplanır. Aynı personel, tarih ve vardiya için tek aktif üretim kaydı tutulur.
- Hata oranı **%5’i aşınca** prim ödenmez. Tam %5 oranı kabul edilir. Üretim adedi sıfır olan kayıt ile üretim kaydı olmayan gün, detayda ayrı gerekçelerle gösterilir.
- İşe giriş günü 0. gün kabul edilir. İlk 30 gün için hedefin %70’i uygulanır. İşe girişten 30 gün sonra normal hedef geçerlidir.
- İşe giriş tarihi, personelin en eski aktif üretim kaydından sonraya alınamaz. Aynı tarihe alınabilir. Silinmiş üretim kayıtları bu kontrolde ve prim raporunda dikkate alınmaz.
- Gece vardiyası ek primi en fazla %1000, bölümün birim primi en fazla 1.000.000 TL olabilir.
- Günlük vardiya primi iki ondalığa yuvarlanır. Tam orta değerlerde sıfırdan uzağa yuvarlama uygulanır. Her personelin aylık toplamına önce prim limiti uygulanır, ardından tutar aşağı doğru tam TL’ye yuvarlanır.
- Prim politikası kaydedildiğinde ertesi gün yürürlüğe giren yeni bir sürüm oluşur. Aynı gün kaydedilen birden fazla sürümde son kaydedilen ayar geçerlidir. Mevcut ayarlar, sürüm geçmişi öncesindeki kayıtlar için başlangıç kabul edilir.
- Her vardiyanın primi, üretim tarihinde yürürlükteki genel ve bölüm politikalarıyla yeniden hesaplanır. Çalışılan bölüm, üretim formunda personelin bölümüyle doldurulur ve vardiyaya özel değiştirilebilir. Çalışılan bölüm ve işe giriş tarihi vardiya kaydında saklanır. Mevcut kayıtlar için migration, personelin o anki bilgilerini başlangıç olarak kullanır. Sonradan girilen eski tarihli bir vardiyada kayıt anındaki personel bilgileri kullanılır. Aylık rapor, personelin priminin tamamını son aktif vardiyasının bölümünde gösterir. Aylık limit için personelin o aydaki son aktif üretim tarihinde yürürlükte olan genel politika kullanılır.

## Proje yapısı

| Proje | Sorumluluk |
| --- | --- |
| `PrimTakip.Domain` | Varlıklar, hesaplama kuralları ve `BonusCalculator` |
| `PrimTakip.Application` | Uygulama servisleri, DTO’lar ve repository sözleşmeleri |
| `PrimTakip.Infrastructure` | EF Core, SQL Server, repository uygulamaları, migration ve seed |
| `PrimTakip.Presentation` | MVC controller’ları, Razor ekranları ve Excel çıktısı |
| `PrimTakip.Domain.Tests` | Prim hesaplama kuralları için xUnit testleri |
| `PrimTakip.Application.Tests` | Vardiya kaydı ve bölüm seçimi için xUnit testleri |

## Birim testleri

Domain ve Application testleri SQL Server bağlantısı gerekmeden çalışır.

```powershell
dotnet test PrimTakip.Presentation.slnx
```

Testler bölüm ve vardiya tarifelerini, %5 fire sınırını, hedef eşiğini, işe girişte 29/30 gün ayrımını, sıfır üretimi, günlük yuvarlamayı ve aylık prim limitini kapsar. Application testleri varsayılan bölümle kayıt, vardiyaya özel bölüm değişikliği ve prim sonucu, geçersiz bölüm ve mükerrer vardiya kontrollerini kapsar.

## Yapay zekâ kullanımı

Projenin katmanlı mimarisini ve ekran akışlarını ben tasarladım. Codex’i hazırladığım ilk kod örneklerinden yola çıkarak kalan benzer akışları tamamlamak için kullandım. Tabler ile arayüz stillerinin uygulanmasında, Chart.js ile grafiklerin hazırlanmasında ve Excel aktarımının entegrasyonunda da Codex’ten destek aldım.

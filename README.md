# YMH219-ImageClassifier — ML.NET ile Görüntü Sınıflandırma

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi. **ML.NET** kullanılarak kodla eğitilen bir model, seçilen bir çiçek fotoğrafının **hangi kategoriye** (papatya, ayçiçeği, gül) ait olduğunu tahmin eder. Seçilen görsel PictureBox'ta gösterilir; tahmin edilen kategori, **güven skoru** ve **tüm kategorilerin olasılıkları** arayüzde listelenir.

## Kullanılan Teknolojiler / NuGet Paketleri

- C# / .NET 10 (`net10.0-windows`), Windows Forms
- [`Microsoft.ML`](https://www.nuget.org/packages/Microsoft.ML) 6.0.0 — ML.NET'in ana kütüphanesi (`MLContext`, veri yükleme, model kaydetme/yükleme, `PredictionEngine`)
- [`Microsoft.ML.ImageAnalytics`](https://www.nuget.org/packages/Microsoft.ML.ImageAnalytics) 6.0.0 — görsel dosyalarını okuma (`LoadRawImageBytes`)
- [`Microsoft.ML.Vision`](https://www.nuget.org/packages/Microsoft.ML.Vision) 6.0.0 — `ImageClassificationTrainer` (derin öğrenme ile transfer learning)
- [`SciSharp.TensorFlow.Redist`](https://www.nuget.org/packages/SciSharp.TensorFlow.Redist) 2.16.0 — ML.NET'in arka planda kullandığı TensorFlow (CPU) kütüphanesi

## Model ve Veri Seti

| Bilgi | Değer |
|---|---|
| Eğitim yöntemi | **Kodla** (Model Builder yerine), `ImageClassificationTrainer` ile transfer learning |
| Önceden eğitilmiş ağ | ResNet-50 v2 (ImageNet). Son katman bizim kategorilerimize göre yeniden eğitilir |
| Kategori sayısı | **3**: `papatya`, `aycicegi`, `gul` |
| Veri seti | TensorFlow *flower_photos* veri setinden her kategori için 40 görsel (toplam 120) — lisans: CC BY 2.0, fotoğrafçılar `VERI-SETI-LISANS.txt` dosyasında |
| Eğitim / test ayrımı | %80 eğitim, %20 test (`TrainTestSplit`, sabit seed) |
| Eğitim ortamı | CPU (GPU gerekmez), Windows 11 x64. Ağ dosyası indirildikten sonra eğitim yaklaşık 45 saniye sürdü |
| Sonuç | **Test doğruluğu %85,7** (28 test görseli). `TestGorselleri` klasöründeki 9 görselden 8'i doğru tahmin edildi |

Veri seti proje içinde `YMH219-ImageClassifier/VeriSeti/<kategori>/*.jpg` klasöründedir; her alt klasörün adı bir kategori kabul edilir. Arayüzden **Veri Seti Klasörü Seç** ile aynı düzende başka bir klasör seçilerek farklı kategorilerle de model eğitilebilir. `TestGorselleri/` klasöründeki 9 görsel eğitimde **hiç kullanılmamıştır**, denemek içindir.

## Proje Yapısı

| Sınıf | Görevi |
|---|---|
| `MainForm` | Arayüz; butonları servis sınıflarına bağlar, uzun işleri `async/await` + `Task.Run` ile arka planda yapar |
| `VeriSeti` | Klasör yapısından etiketli görselleri okur; en az 2 kategori ve kategori başına en az 5 görsel kuralını kontrol eder |
| `ModelEgitici` | ML.NET pipeline'ını kurar, modeli eğitir, test doğruluğunu ölçer, `.zip` olarak kaydeder |
| `GoruntuSiniflandirici` | Kayıtlı modeli yükler, tek görsel ve klasör için tahmin yapar (`PredictionEngine`) |
| `GorselHazirlayici` | Dosyanın var olduğunu ve görsel olduğunu kontrol eder; PNG/BMP'yi JPEG'e çevirir |
| `GoruntuGirdisi` / `GoruntuCiktisi` | Modelin giriş (dosya yolu, etiket) ve çıkış (tahmin, skorlar) sınıfları |
| `TahminSonucu` / `KategoriSkoru` | Bir tahminin arayüze hazır hali: etiket, güven skoru, sıralı tüm olasılıklar |
| `EgitimSonucu` | Eğitim özeti: kategori/görsel sayısı, test doğruluğu, süre |
| `SonucKaydedici` | Tahmin sonuçlarını Excel'de açılabilen CSV dosyasına yazar |

## Kurulum ve Çalıştırma

1. Depoyu klonlayın veya ZIP olarak indirin.
2. `YMH219-ImageClassifier.slnx` dosyasını **Visual Studio 2026** ile açın (.NET 10 SDK gerekir; Visual Studio 2026 ile birlikte gelir).
3. Visual Studio NuGet paketlerini otomatik indirir (TensorFlow paketi ~190 MB olduğu için ilk açılış biraz sürebilir). İndirmezse *Solution Explorer'da çözüme sağ tık > Restore NuGet Packages*.
4. **F5** ile çalıştırın. Uygulama 64 bit (x64) çalışır.
5. İlk açılışta model yoktur: **Modeli Eğit**'e basın. İlk eğitimde ResNet-50 ağ dosyası (~100 MB) internetten bir kez indirilir. Eğitim bitince model `%AppData%\YMH219-ImageClassifier\model.zip` olarak kaydedilir ve sonraki açılışlarda otomatik yüklenir.

## Kullanım

1. **Görsel Seç ve Tahmin Et** — bir görsel seçin (ör. `TestGorselleri/gul_1.jpg`). Görsel solda gösterilir, sağda tahmin edilen kategori, güven skoru ve tüm kategorilerin olasılıkları çıkar.
2. **Klasördeki Tümünü Tahmin Et** — bir klasör seçin (ör. `TestGorselleri`). Klasördeki tüm görseller sırayla tahmin edilip **Tahmin Sonuçları** listesine eklenir. Listeden bir satıra tıklayınca o görsel ve skorları tekrar gösterilir.
3. **Sonuçları Kaydet (CSV)** — listedeki tüm sonuçları dosya adı, tahmin, güven ve her kategorinin olasılığıyla birlikte `.csv` olarak kaydeder.
4. **Model Dosyası Yükle** — başka bir yerde eğitilmiş `.zip` modeli yükler.

## Temel Özellikler

- ML.NET ile **kodla model eğitimi** (transfer learning) ve eğitim sırasında epoch epoch doğruluk bilgisinin günlükte gösterilmesi
- Eğitim sonunda modelin hiç görmediği **test verisiyle doğruluk ölçümü**
- Seçilen görselin **PictureBox**'ta gösterilmesi
- Tahmin edilen etiket + **güven skoru** (renkli: yeşil ≥ %70, turuncu ≥ %40, kırmızı altı) + güven çubuğu
- **Tüm kategorilerin olasılıkları** büyükten küçüğe tablo halinde (isteğe bağlı geliştirme)
- **3 kategori** (isteğe bağlı geliştirme)
- **Klasördeki tüm görselleri toplu tahmin** (isteğe bağlı geliştirme)
- **Tahmin sonuçlarını CSV dosyasına kaydetme** (isteğe bağlı geliştirme)
- **F12** ile pencerenin ekran görüntüsü `%AppData%\YMH219-ImageClassifier\EkranGoruntuleri` klasörüne PNG olarak kaydedilir
- Üstteki renkli şerit uygulamanın durumunu gösterir (gri: Hazır, mavi: İşlem sürüyor, yeşil: Başarılı, turuncu: Uyarı, kırmızı: Hata)
- **Hata yönetimi:** dosya bulunamazsa, görsel bozuksa / görsel değilse, model dosyası yoksa / bozuksa / başka bir modelse, veri seti eksikse, eğitim sırasında internet yoksa uygulama kapanmaz, kullanıcıya anlaşılır mesaj gösterilir

## Ekran Görüntüleri

### Tahmin: seçilen görsel, tahmin edilen kategori, güven skoru ve tüm kategorilerin olasılıkları
![Tahmin](screenshots/tahmin.png)

### Toplu tahmin: TestGorselleri klasöründeki 9 görselin sonuçları (papatya_3 yanlışlıkla ayçiçeği tahmin edildi)
![Eğitim ve toplu tahmin](screenshots/toplu-tahmin.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Model yalnızca eğitildiği 3 kategoriyi bilir. Örneğin bir kedi fotoğrafı verilirse yine bu 3 çiçekten birini söyler; bu durumda güven skoru genellikle düşük çıkar.
- Veri seti küçüktür (kategori başına 40 görsel). Benzer görünen çiçeklerde yanılabilir: örneğin `papatya_3.jpg` (sarı göbeği büyük bir papatya) %66 güvenle ayçiçeği tahmin edildi.
- "Güven skoru" modelin softmax çıktısıdır; kategorilerin olasılıklarının toplamı %100'dür.
- İlk eğitim internet bağlantısı ister (ResNet-50 ağ dosyası, ~97 MB, indirilir). Sonraki eğitimler indirilmiş dosyayı kullanır.
- ML.NET'in kendi indirme kodu arka plan iş parçacığından çağrılınca kilit (Mutex) hatası verdiği için ağ dosyası `ModelEgitici` içinde `HttpClient` ile indirilir.
- TensorFlow kütüphanesi 64 bit olduğu için uygulama x64 derlenir.
- Eğitilen `model.zip` yaklaşık 90 MB olduğu için depoya yüklenmez (`.gitignore`); her bilgisayarda **Modeli Eğit** ile birkaç dakikada yeniden oluşturulur.

## Öğrenci Bilgileri

- **Ad Soyad:** Ezgi Efsa Güleç
- **Öğrenci No:** 250541023
- **Ders:** Nesne Tabanlı Programlama (YMH 219)

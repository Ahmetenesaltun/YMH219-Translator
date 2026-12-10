# YMH219-Translator — Çok Dilli Sözlük ve Çeviri Uygulaması

Kullanıcının yazdığı metni seçtiği dilden başka bir dile çeviren **Windows Forms** uygulaması.
Uygulama, ücretsiz ve anahtarsız **MyMemory Translation API**'ye `HttpClient` ile **asenkron** istek gönderir,
servisten dönen **JSON** cevabını `System.Text.Json` ile çözümler ve çeviriyi arayüzde gösterir.
İstek sürerken arayüz donmaz; ağ veya servis hatasında uygulama kapanmadan anlaşılır bir mesaj verir.

> Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi.

## Kullanılan teknolojiler / NuGet paketleri

| Teknoloji | Kullanım |
|---|---|
| C# / .NET 10 (`net10.0-windows10.0.19041.0`), Windows Forms | Arayüz: `TextBox`, `ComboBox`, `Button`, `ListView`, `StatusStrip` |
| `System.Net.Http.HttpClient` | Web API'ye GET isteği, 15 sn zaman aşımı, `CancellationToken` ile iptal |
| `async` / `await` | İstek sırasında arayüzün donmaması |
| `System.Text.Json` (`JsonDocument`, `JsonSerializer`) | API cevabını çözümleme, çeviri geçmişini JSON olarak saklama |
| `Windows.Media.SpeechSynthesis` (WinRT) | Çevrilen metni sesli okutma |

**Ek NuGet paketi kullanılmadı** — yukarıdakilerin hepsi .NET ve Windows SDK ile birlikte gelir.

### Tercih edilen API: MyMemory (anahtarsız)

| Bilgi | Değer |
|---|---|
| Servis | MyMemory Translation API — <https://mymemory.translated.net/doc/spec.php> |
| İstek | `GET https://api.mymemory.translated.net/get?q=<metin>&langpair=<kaynak>|<hedef>` |
| Cevaptan kullanılan alanlar | `responseData.translatedText`, `responseData.match`, `responseStatus`, `responseDetails`, `quotaFinished` |
| API anahtarı | **Gerekmez.** Bu yüzden depoda gizli bilgi yoktur. Anahtarlı bir servise geçilirse anahtar `ayarlar.local.json` gibi yerel bir dosyada tutulmalıdır; bu dosya `.gitignore` ile hariç tutulmuştur. |
| Sınırlar | Tek istekte en fazla 500 bayt (UTF-8) metin; anahtarsız kullanımda günlük ücretsiz kota vardır |

## Kurulum ve çalıştırma

1. `git clone https://github.com/Ahmetenesaltun/YMH219-Translator.git`
2. `Translator.sln` dosyasını **Visual Studio 2022 (17.12+) / 2026** ile açın (.NET 10 SDK gerekir).
3. **F5** ile çalıştırın. (Komut satırından: `dotnet run --project Translator`)
4. Kaynak ve hedef dili seçin, metni yazın ve **Çevir**'e (veya **Ctrl+Enter**) basın.

Uygulama **internet bağlantısı gerektirir**.

## Uygulamanın temel özellikleri

- **Kaynak ve hedef dil seçimi** — 15 dillik hazır liste (`ComboBox`); **⇄** butonu dilleri ve metinleri yer değiştirir (kısayol: **Ctrl+D**)
- **Asenkron çeviri** — `await servis.CevirAsync(...)`; istek sürerken durum çubuğunda ilerleme göstergesi döner, form donmaz ve **İptal** butonu çalışır
- **Kullanıcı geri bildirimi** — durum çubuğu mesajları, metin boyutu sayacı (`73 / 500 bayt`), servisin eşleşme oranı, işlem sürerken Çevir butonunun pasifleşmesi (çift istek engellenir)
- **Hata yönetimi** (uygulama hiçbir durumda kapanmaz):
  - boş metin, aynı kaynak/hedef dil, 500 bayttan uzun metin → istek gönderilmeden uyarı
  - internet yok / sunucuya ulaşılamıyor (`HttpRequestException`) → *Bağlantı hatası*
  - 15 saniyede cevap gelmedi → *Zaman aşımı*
  - HTTP hata kodu, `responseStatus` ≠ 200, günlük kota doldu → *Servis hatası / Kota doldu*
  - beklenmeyen JSON (`JsonException`) → *Geçersiz servis cevabı*
- **İsteğe bağlı geliştirmeler (hepsi yapıldı):**
  - **Çeviri geçmişi** listelenir; çift tıklanan kayıt yeniden yüklenir
  - Geçmiş `%APPDATA%\YMH219-Translator\gecmis.json` dosyasında saklanır (uygulama kapanıp açılınca kaybolmaz) ve **.txt / .csv / .json olarak dosyaya kaydedilebilir**
  - **Hazır dil listesi** (menü) ile kolay seçim; son seçilen diller `dil-tercihi.json` dosyasında saklanır ve uygulama bir sonraki açılışta aynı dillerle başlar
  - Çevrilen metni **sesli okutma** (hedef dile uygun yüklü Windows sesiyle, ör. Türkçe için *Microsoft Tolga*)
  - Çeviriyi panoya kopyalama

### Sınıf tasarımı

| Sınıf | Görevi |
|---|---|
| `Ceviri/ICeviriServisi` | Çeviri servislerinin ortak arayüzü: `Task<CeviriSonucu> CevirAsync(metin, kaynak, hedef, iptal)` |
| `Ceviri/CeviriServisi` | **Çeviri işinin kapsüllendiği sınıf**: girdi doğrulama, `HttpClient` isteği, JSON çözümleme, ağ/servis hatalarını `CeviriHatasi`'na çevirme |
| `Ceviri/CeviriHatasi` + `HataTuru` | Servisin fırlattığı tek istisna türü; form hatanın türüne göre başlık seçer |
| `Ceviri/CeviriSonucu` | Bir çeviri: metin, çeviri, diller, eşleşme oranı, tarih |
| `Ceviri/Dil` | Dil kodu ve adı; hazır dil listesi |
| `Ceviri/CeviriGecmisi` | Geçmiş listesi; JSON kaydet/yükle, .txt/.csv/.json dışa aktarma |
| `Ceviri/DilTercihi` | Son seçilen kaynak/hedef dili JSON olarak saklar ve geri yükler |
| `Ceviri/SesliOkuyucu` | Çevrilen metni Windows konuşma sentezi ile okur |
| `AnaForm` | Arayüz; ağ, JSON ve dosya işlerini yukarıdaki sınıflara devreder |

Form, servisi `ICeviriServisi` arayüzü üzerinden kullanır; anahtar gerektiren başka bir API'ye geçmek için
yalnızca bu arayüzü uygulayan yeni bir sınıf yazmak yeterlidir.

## Ekran görüntüleri

**Çeviri ve çeviri geçmişi** (İngilizce, Almanca, Fransızca ve Türkçe çeviriler):

![Çeviri ve geçmiş](docs/screenshots/1-ceviri-ve-gecmis.png)

**Çevrimdışı durum** — internete ulaşılamayınca uygulama kapanmaz, anlaşılır bir hata mesajı ve
durum çubuğunda kırmızı uyarı gösterir:

![Bağlantı hatası](docs/screenshots/2-baglanti-hatasi.png)

> Not: Bu görüntüde çevrimdışı durum, uygulamanın bağlantısı çalışmayan bir vekil sunucuya (`127.0.0.1:9`)
> yönlendirilerek oluşturuldu; uygulama açısından internetin kesik olmasıyla aynı `HttpRequestException` hatası oluşur.

## Bilinen sınırlamalar / geliştirme notları

- İnternet bağlantısı olmadan çeviri yapılamaz (yalnızca geçmiş görüntülenebilir).
- MyMemory anahtarsız kullanımda tek istekte 500 bayt ile sınırlıdır; uzun metinler parça parça çevrilmelidir. Günlük ücretsiz kota dolarsa servis bir sonraki güne kadar çeviri yapmaz.
- MyMemory bir *çeviri belleği* servisidir; çeviri kalitesi dil çiftine göre değişebilir. Otomatik dil algılama yoktur, kaynak dil elle seçilmelidir.
- Sesli okuma yalnızca bilgisayarda o dil için yüklü bir Windows sesi varsa çalışır (yoksa kullanıcıya bilgi verilir). Geliştirme bilgisayarında yalnızca Türkçe ses (*Microsoft Tolga*) yüklüdür; diğer diller için Windows Ayarlar > Zaman ve dil > Konuşma bölümünden ses eklenebilir.
- Geçmiş en fazla 200 kayıt tutar; en eski kayıtlar silinir.

## Öğrenci

**Ahmet Enes Altun** — Öğrenci No: **250542020**

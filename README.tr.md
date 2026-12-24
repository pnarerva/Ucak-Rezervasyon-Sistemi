# Uçak Bileti Rezervasyon Sistemi

[English README](README.md)

## Açıklama
Uçak Bileti Rezervasyon Sistemi, Windows Forms ve Entity Framework Core kullanarak geliştirilmiş bir masaüstü uygulamasıdır. Sistem, müşterilerin uçak bileti rezervasyonu yapmasını ve yöneticilerin uçak, uçuş ve kupon bilgilerini yönetmesini sağlar.

## Geliştirenler

[Pınar Erva Gündağ](https://github.com/pnarerva) ve [Beyza Nur Ulukuş](https://github.com/beyzanurulukus1)

## Gereksinimler
- .NET 8 SDK
- Visual Studio 2022 (isteğe bağlı)
- Windows işletim sistemi
- SQLite (veritabanı için)

## Kurulum
1. Projeyi klonlayın veya indirin
2. Visual Studio'da `UçakRezervasyonSistemi.sln` dosyasını açın
3. Çözümü derleyin (Build → Build Solution)
4. Veritabanı migration'ları otomatik olarak uygulanacaktır

## Başlatma
Uygulamayı çalıştırmak için F5 tuşuna basın veya aşağıdaki komutu kullanın:
```
cd WinFormsApp1
dotnet run
```

## Özellikler

### Müşteri Özellikleri
- **Kullanıcı Hesabı**: Kayıt olma ve giriş yapma
- **Uçuş Arama**: Kalkış/varış noktası ve tarihine göre uçuş arama
- **Rezervasyon Yapma**: Seçilen uçuş için koltuk seçerek rezervasyon
- **Kupon Uygulanması**: İndirim kuponlarını rezervasyona ekleyebilme
- **Rezervasyon Görüntüleme**: Aktif ve geçmiş rezervasyonları görüntüleme
- **Rezervasyon İptali**: Aktif rezervasyonları iptal etme

### Yönetici Özellikleri
- **Yönetici Kontrol Paneli**: Sistemin tamamını yönetebilme
- **Uçak Yönetimi**: 
  - Uçak ekleme/güncelleme/silme
  - Ekonomi ve Business sınıfı kapasite tanımlama
  - Uçak listesini görüntüleme
- **Uçuş Yönetimi**: 
  - Uçuş ekleme/güncelleme/silme
  - Uçuş listesini görüntüleme
  - Dinamik fiyatlandırma (hafta sonu, mevsim vb.)
- **Kupon Yönetimi**: 
  - İndirim kuponları oluşturma
  - Yüzde ve tutar indirim desteği
  - Son kullanma tarihi belirleme
- **Müşteri Yönetimi**: Kayıtlı müşterileri görüntüleme
- **Rezervasyon Görüntüleme**: Tüm rezervasyonları yönetme

## Teknoloji Stack
- **Framework**: Windows Forms (.NET)
- **ORM**: Entity Framework Core
- **Veritabanı**: SQLite
- **Dil**: C#

## Veritabanı Yapısı
Sistem aşağıdaki ana tablolara sahiptir:
- **Adminler**: Yönetici hesapları
- **Musteriler**: Müşteri hesapları ve bilgileri
- **Ucaklar**: Uçak bilgileri ve kapasiteleri
- **Ucuslar**: Uçuş bilgileri (kalkış/varış, saati, fiyat vb.)
- **Rezervasyonlar**: Müşteri rezervasyonları
- **Kuponlar**: İndirim kuponları

## Dinamik Fiyatlandırma
Sistem otomatik olarak fiyatları şu faktörlere göre ayarlar:
- **Hafta Sonu Zammı**: Cumartesi ve Pazar günleri %15 zamla
- **Mevsimsel Fiyatlandırma**: Yaz sezonu (Haziran-Ağustos) %20 zamla
- **İndirim Kuponları**: Yüzde ve tutar bazlı indirimler

## Güvenlik
- Kullanıcı giriş doğrulaması
- TC Kimlik Numarası ve telefon numarası validasyonu
- Kupon son kullanma tarihi kontrolü
- Kapasite yönetimi ve negatif değer engelleme

## Ana Ekranlar
1. **Ana Sayfa**: Müşteri/Yönetici seçimi
2. **Müşteri Giriş/Kayıt**: Hesap yönetimi
3. **Uçuş Arama**: Uçuş arama ve filtreleme
4. **Koltuk Seçimi**: İnteraktif koltuk seçim ekranı
5. **Rezervasyon Yönetimi**: Müşteri rezervasyonlarını görüntüleme
6. **Yönetici Kontrol Paneli**: Tüm yönetim işlemleri

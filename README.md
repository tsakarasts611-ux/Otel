# 🏨 Modern Otel Kiralama Otomasyonu

Otel rezervasyon sisteminin tam özellikleriyle yönetilmesini sağlayan modern bir masaüstü uygulaması.

## ✨ Özellikler

### 👥 Müşteri Yönetimi
- ✅ Müşteri Ekle, Güncelle, Sil
- ✅ Tüm müşterileri listeleme
- ✅ Form alanları: Ad, Soyadı, Email, Telefon, Adres
- ✅ Arama ve filtreleme

### 🏨 Oda Yönetimi
- ✅ Oda Ekle, Güncelle, Sil
- ✅ Oda Türleri: Tek Kişi, Çift Kişi, Aile Odası, Lüks
- ✅ Kapasite ve Fiyat/Gece
- ✅ Durum Takibi: Available, Maintenance, Occupied
- ✅ Oda listesi görüntüleme

### 📅 Rezervasyon Yönetimi
- ✅ Giriş-Çıkış Tarihi Seçimi
- ✅ Otomatik Ücret Hesaplama
- ✅ Uygun Odaları Filtreleme
- ✅ Çakışan Tarihleri Kontrol Etme
- ✅ Rezervasyon İptal Etme
- ✅ Tüm Rezervasyonları Listeleme

### 🎨 Arayüz & Tasarım
- ✅ Modern Koyu Tema (#1E1E1E Arka Plan)
- ✅ Mavi Butonlar Hover Efekti ile
- ✅ DataGridView Stillendirilmesi
- ✅ Kullanıcı Dostu Arayüz

### 💾 Veritabanı
- ✅ MySQL Bağlantısı
- ✅ Otomatik Tablo Oluşturma
- ✅ CRUD İşlemleri
- ✅ Veri Doğrulaması

## 🛠️ Teknolojiler

- **Dil:** C# (.NET Framework)
- **Veritabanı:** MySQL
- **GUI Framework:** Windows Forms
- **IDE:** Visual Studio

## 📦 Proje Yapısı

```
Otel/
├── Models/
│   ├── Customer.cs
│   ├── Room.cs
│   └── Reservation.cs
├── Services/
│   ├── CustomerService.cs
│   ├── RoomService.cs
│   ├── ReservationService.cs
│   └── DatabaseConnection.cs
├── Forms/
│   ├── MainForm.cs
│   ├── CustomerForm.cs
│   ├── RoomForm.cs
│   └── ReservationForm.cs
└── README.md
```

## 🚀 Kurulum

### Gereksinimler
- Visual Studio 2019 veya üstü
- .NET Framework 4.7.2+
- MySQL Server 8.0+
- MySQL Connector/NET

### Adımlar

1. **Repository'yi klonlayın:**
```bash
git clone https://github.com/tsakarasts611-ux/Otel.git
cd Otel
```

2. **Visual Studio'da açın:**
```bash
start Otel.sln
```

3. **MySQL Veritabanını Kurun:**
```sql
CREATE DATABASE otel_db;
USE otel_db;
```

4. **Bağlantı Dizesini Güncelleyin:**
`DatabaseConnection.cs` dosyasında MySQL sunucusu bilgilerini düzenleyin:
```csharp
string connectionString = "Server=localhost;Database=otel_db;Uid=root;Pwd=password;";
```

5. **Projeyi Derleyin ve Çalıştırın:**
```
Build → Build Solution
Debug → Start Debugging (F5)
```

## 💡 Kullanım

### Müşteri Ekleme
1. Ana forma gidin
2. "Müşteriler" sekmesini seçin
3. "Yeni Müşteri" butonuna tıklayın
4. Müşteri bilgilerini doldurun
5. "Kaydet" butonuna tıklayın

### Oda Ekleme
1. "Odalar" sekmesine geçin
2. "Yeni Oda" butonuna tıklayın
3. Oda detaylarını girin (Tür, Kapasite, Fiyat)
4. "Kaydet" butonuna tıklayın

### Rezervasyon Oluşturma
1. "Rezervasyonlar" sekmesini açın
2. Müşteri ve tarih aralığı seçin
3. Sistem uygun odaları gösterecektir
4. İstenen odayı seçin
5. "Rezervasyon Oluştur" butonuna tıklayın

## 🔐 Veritabanı Şeması

### Customers Tablosu
```sql
CREATE TABLE Customers (
    CustomerID INT PRIMARY KEY AUTO_INCREMENT,
    FirstName VARCHAR(50),
    LastName VARCHAR(50),
    Email VARCHAR(100),
    Phone VARCHAR(20),
    Address VARCHAR(200)
);
```

### Rooms Tablosu
```sql
CREATE TABLE Rooms (
    RoomID INT PRIMARY KEY AUTO_INCREMENT,
    RoomNumber VARCHAR(10),
    RoomType VARCHAR(50),
    Capacity INT,
    PricePerNight DECIMAL(10, 2),
    Status VARCHAR(20)
);
```

### Reservations Tablosu
```sql
CREATE TABLE Reservations (
    ReservationID INT PRIMARY KEY AUTO_INCREMENT,
    CustomerID INT,
    RoomID INT,
    CheckInDate DATE,
    CheckOutDate DATE,
    TotalPrice DECIMAL(10, 2),
    CreatedAt TIMESTAMP,
    FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID),
    FOREIGN KEY (RoomID) REFERENCES Rooms(RoomID)
);
```

## 📝 Lisans

Bu proje MIT Lisansı altında yayınlanmıştır. Detaylar için `LICENSE` dosyasına bakınız.

## 👨‍💻 Geliştirici

**tsakarasts611-ux**

## 🤝 Katkı

Katkılar memnuniyetle karşılanır! Lütfen:
1. Projeyi fork edin
2. Feature branch'i oluşturun (`git checkout -b feature/AmazingFeature`)
3. Değişikliklerinizi commit edin (`git commit -m 'Add some AmazingFeature'`)
4. Branch'e push edin (`git push origin feature/AmazingFeature`)
5. Pull Request açın

## 📧 İletişim

Sorularınız veya önerileriniz için lütfen GitHub Issues'de yeni bir issue açınız.

---

**Otel Kiralama Otomasyonu - Modern Çözüm** 🏨✨

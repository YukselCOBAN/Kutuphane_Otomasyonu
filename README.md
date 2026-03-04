# Kütüphane Otomasyonu

Bu proje, bir kütüphanede kitapların ve üyelerin takibini kolaylaştırmak için geliştirilmiş bir masaüstü uygulamasıdır.  
Uygulama **C#** ve **WinForms** kullanılarak geliştirilmiştir ve **SQL Server** veritabanı ile çalışır.

---

## Özellikler

- Üyelerin kayıt edilmesi ve bilgilerinin yönetimi  
- Kitapların eklenmesi, güncellenmesi ve stok takibi  
- Kitap ödünç alma (emanet) ve iade işlemleri  
- Sepet sistemi ile çoklu kitap ekleme  
- Emanet kitap sayısı kontrolü (max 3 kitap)  
- Emanet ve iade tarihleri takibi  
- Okunan kitap sayısına göre üyelerin sıralanması  

---

## Kullanılan Teknolojiler

- **C#** – Masaüstü uygulama  
- **WinForms** – Kullanıcı arayüzü  
- **SQL Server** – Veritabanı yönetimi  
- **Visual Studio** – Geliştirme ortamı  

---

## Kurulum

1. Projeyi klonlayın veya indirin.
2. SQL Server üzerinde `KutuphaneOtomasyonu` isimli veritabanını oluşturun.  
3. `SqlConnection` stringini kendi bilgisayarınıza göre ayarlayın:

```csharp
SqlConnection baglanti = new SqlConnection("Data Source=SERVER_ADI;Initial Catalog=DATABASE_ADI;Integrated Security=True");
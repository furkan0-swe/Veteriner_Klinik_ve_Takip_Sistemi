# Veteriner Klinik ve Evcil Hayvan Takip Sistemi

Bu proje, **Veri Tabanı Yönetimi** dersi kapsamında geliştirilmektedir. Sistemin amacı; veteriner kliniklerinin hasta, muayene, aşı takibi ve stok operasyonlarını ilişkisel veritabanı kurallarına uygun olarak yönetmesini sağlamaktır.

## Proje Kapsamı ve Hedeflenen Tablo Yapısı
Proje, 3. Normal Form (3NF) kurallarına uygun olarak tasarlanmış en az 8 ilişkisel tablo içermektedir:

1. **Musteriler (Hasta Sahipleri):** Sahip kimlik, iletişim ve adres bilgileri.
2. **Turler (Tür Bilgisi):** Kedi, köpek, kuş vb. temel kategori tanımları.
3. **Irklar (Irk Bilgisi):** Türlere bağlı ırk tanımları (Van Kedisi, Golden vb.).
4. **Hayvanlar (Hastalar):** Çip no, ad, doğum tarihi, cinsiyet ve sahip/ırk ilişkileri.
5. **Veterinerler (Personel):** Klinik hekimlerinin uzmanlık ve iletişim bilgileri.
6. **Muayeneler:** Muayene tarihi, hekim teşhisi, şikayet ve genel durum bilgisi.
7. **Ilaclar (Aşı & İlaç Stoğu):** İlaç adları, stok miktarı, birim fiyatı ve son kullanma tarihleri.
8. **TedaviDetay (Muayene - İlaç İlişkisi):** Çoka-çok ilişkiyi çözen köprü tablo; uygulanan ilaç/aşı, doz ve kullanım notları.
9. **Randevular:** İleri tarihli kontrol ve aşı randevu takvimi.

## Kullanılacak Teknolojiler ve Yöntemler
- **Veritabanı:** MS SQL Server
- **Programatik Nesneler:** 
  - *Views:* Hasta geçmişi ve aşı takip raporlamaları.
  - *Stored Procedures:* Muayene kaydı oluşturma ve randevu tamamlama süreçleri.
  - *Triggers:* Tedavi uygulandığında ilaç stoğunun otomatik düşürülmesi.
- **Arayüz:** ASP.NET Core MVC (Web tabanlı CRUD ve raporlama ekranları)

$$\color{red}\text{-----Proje Geliştirme Günlüğü----
}$$

** 1. Hafta: Veritabanı Mimarisi ve Tablo Tasarımı
- Proje gereksinimleri analiz edilerek sistemin ihtiyaç duyduğu varlıklar (Entities) belirlendi.
- 3NF normalizasyon kurallarına uygun olarak 9 adet ilişkisel tablo tasarlandı.
- Tablolar arası 1-N ve N-N (TedaviDetay köprü tablosu ile) bağlantıları `FOREIGN KEY` kısıtları ile kuruldu.
- Veri tutarlılığını sağlamak amacıyla `CHECK`, `UNIQUE` ve `DEFAULT` kısıtları (constraints) uygulandı.
- `VeterinerDB` veritabanı ve tüm tablolar MS SQL Server üzerinde başarıyla oluşturuldu.**


 ** 2. Hafta: Veri Girişi (DML) ve Kısıt Testleri
Bu haftaki çalışmada veritabanı şemasındaki tablolara örnek verilerin eklenmesi (`INSERT INTO`) ve tablo kısıtlarının (`CONSTRAINTS`) doğrulanması işlemleri tamamlanmıştır.
* **Temel Tablo Verileri:** Tür, ırk, müşteri ve veteriner hekim kayıtları oluşturuldu.
* **Hayvan Kayıtları (`Hayvanlar`):** Çip numarası (`UNIQUE`), cinsiyet (`CHECK`) ve doğum tarihi bilgileriyle birlikte müşteri-ırk-tür bağlantıları (`FOREIGN KEY`) kurularak kayıtlar eklendi.
* **Muayene ve Tedavi Kayıtları (`Muayeneler` & `TedaviDetay`):** Geçmiş muayene kayıtları, teşhisler ve uygulanan tedavi detayları ilişkisel bütünlüğe uygun olarak girildi.
* **Randevu Sistemi (`Randevular`):** İleri ve geçmiş tarihli randevu kayıtları; `Bekliyor`, `Tamamlandı` ve `İptal` durum kısıtlarına (`CHECK`) uygun şekilde sisteme işlendi.
* **Veri Tipi ve Karakter Uyumluluğu:** Türkçe karakter destekleri (`NVARCHAR` / `N'...'`) ve tarih-saat (`DATETIME`) format uyuşmazlıkları giderildi.**


**3. Güncelleme – Programatik Veritabanı Nesneleri
* **View (Görünümler):** Tablolardaki ID değerlerini (Tür, Irk, Müşteri, Veteriner) okunabilir isimlere çeviren `vw_HayvanDetayListesi` ve `vw_MuayeneGecmisi` sanal tabloları oluşturuldu.
* **Stored Procedure (Saklı Yordamlar):** Parametreli yeni muayene kaydı için `sp_MuayeneEkle` ve randevu durumu güncellemek için `sp_RandevuDurumGuncelle` prosedürleri yazıldı.
* **Trigger (Tetikleyici):** `TedaviDetay` tablosuna ilaç eklendiğinde `Ilaclar` tablosundaki stok miktarını otomatik düşüren `trg_IlacStokDusur` tetikleyicisi eklendi.
* Tüm nesneler test edilip **`03_Programatik_Nesneler.sql`** adıyla `SQL_Sorgulari` klasörüne yüklendi.**

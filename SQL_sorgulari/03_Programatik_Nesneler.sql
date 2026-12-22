USE VeterinerDB;
GO

CREATE OR ALTER VIEW vw_HayvanDetayListesi AS

SELECT 
h.HayvanID,
h.CipNo,
h.Ad AS HayvanAdi,
t.TurAdi AS Turu,
i.IrkAdi AS Irki,
h.Cinsiyet,
h.DogumTarihi,
m.Ad + N' ' + m.Soyad AS SahipAdSoyad,
m.Telefon AS SahipTelefon

FROM Hayvanlar h
INNER JOIN Turler t ON h.TurID = t.TurID
INNER JOIN Irklar i ON h.IrkID = i.IrkID
INNER JOIN Musteriler m ON h.MusteriID = m.MusteriID;


CREATE OR ALTER VIEW vw_MuayeneGecmisi AS

SELECT 
mu.MuayeneID,
mu.MuayeneTarihi,
h.Ad AS HayvanAdi,
m.Ad + N' ' + m.Soyad AS SahipAdSoyad,
v.Ad + N' ' + v.Soyad AS VeterinerAdSoyad,
mu.Sikayet,
mu.Teshis,
mu.Ucret

FROM Muayeneler mu
INNER JOIN Hayvanlar h ON mu.HayvanId = h.HayvanID
INNER JOIN Musteriler m ON h.MusteriID = m.MusteriID
INNER JOIN Veterinerler v ON mu.VeterinerID = v.VeterinerID;
GO

CREATE OR ALTER PROCEDURE sp_MuayeneEkle
    @HayvanID INT,
    @VeterinerID INT,
    @Sikayet NVARCHAR(500),
    @Teshis NVARCHAR(500),
    @Ucret DECIMAL(10,2)

    AS 
    BEGIN
        INSERT INTO Muayeneler (HayvanId , VeterinerID , Sikayet , Teshis , Ucret)
        VALUES (@HayvanID , @VeterinerID , @Sikayet , @Teshis , @Ucret);
        END;
        GO

        EXEC sp_MuayeneEkle
        @HayvanID = 1,
        @VeterinerID = 2,
        @Sikayet = N'Kontrol amaçlı getirildi.',
        @Teshis = N'Genel durumu iyi',
        @Ucret = 200.00;

        

        CREATE OR ALTER PROCEDURE sp_RandevuDurumGuncelle
        @RandevuID INT,
        @YeniDurum NVARCHAR(20)

        AS
        BEGIN 
           UPDATE Randevular 
           SET Durum = @YeniDurum
           WHERE RandevuID = @RandevuID;
           END;
           GO

           EXEC sp_RandevuDurumGuncelle
           @RandevuID = 103,
           @YeniDurum = N'Tamamlandı';

          CREATE OR ALTER TRIGGER trg_IlacStokDusur 
          ON TedaviDetay 
          AFTER INSERT

          AS 
          BEGIN
            UPDATE i
            SET i.StokMiktari = i.StokMiktari - ins.Adet
            FROM Ilaclar i
            INNER JOIN inserted ins ON i.IlacID = ins.IlacID;
            END;
            GO

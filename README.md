# HotelBooking — Sistem za rezervaciju hotela (RSOK)

Troslojna ASP.NET Core MVC web aplikacija za pretragu, filtriranje i rezervaciju hotelskih soba, razvijena u okviru predmeta Razvoj softvera otvorenog koda.

## Arhitektura
- **Hotel.DAL** — modeli, `HotelDbContext`, migracije i `DbSeeder`
- **Hotel.BLL** — interfejsi, `RoomFilter` i servisi (provera zauzetosti datuma, obračun cene)
- **Hotel.MVC** — kontroleri, Cookie autentikacija, Razor pogledi

## Tehnologije
- .NET 9
- ASP.NET Core MVC
- Entity Framework Core 9
- SQL Server

## Pokretanje projekta
1. Klonirajte repozitorijum i otvorite `HotelBooking.sln` u Visual Studiju.
2. U `Hotel.MVC/appsettings.json` prilagodite `Server=` svom SQL Serveru (`.`, `.\\SQLEXPRESS` ili `(localdb)\\MSSQLLocalDB`).
3. Postavite `Hotel.MVC` kao startup projekat i pritisnite F5.

Baza `HotelBookingDb` i početni podaci kreiraju se automatski pri prvom pokretanju. Test nalozi se nalaze u `Hotel.DAL/Seed/DbSeeder.cs`.

## Autori
Nikola Mišić, Vasa Priljeva, Konstantin Salontaji, Đorđe Zečević

## Licenca
MIT — videti fajl `LICENSE`.

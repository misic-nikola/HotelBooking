\# HotelBooking — Sistem za rezervaciju hotela (RSOK)



Troslojna ASP.NET Core MVC web aplikacija za pretragu, filtriranje i rezervaciju hotelskih soba, razvijena u okviru predmeta RSOK.



\## Arhitektura

\- \*\*Hotel.DAL\*\* — modeli, `HotelDbContext`, migracije i `DbSeeder`

\- \*\*Hotel.BLL\*\* — interfejsi, `RoomFilter` i servisi (provera zauzetosti datuma, obračun cene)

\- \*\*Hotel.MVC\*\* — kontroleri, Cookie autentikacija, Razor pogledi



\## Tehnologije

\- .NET 9.0

\- ASP.NET Core MVC

\- Entity Framework Core 9.x

\- SQL Server Express




\## Pokretanje projekta

1\. Klonirajte repozitorijum i otvorite `HotelBooking.sln` u Visual Studio 2022.

2\. Proverite konekcioni string u `Hotel.MVC/appsettings.json` (`Server=.\\\\SQLExpress`).

3\. U \*\*Package Manager Console\*\* (Default project: `Hotel.DAL`) pokrenite:

&#x20;  ```powershell

&#x20;  Update-Database -StartupProject Hotel.MVC



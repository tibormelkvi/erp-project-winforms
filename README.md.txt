# ERP Project – Telepítési és használati leírás

Ez az alkalmazás egy C# WinForms alapú tételrögzítő és kimutató rendszer MS SQL Server háttérrel.

## Könyvtárstruktúra
- `Adatbázis/VectorCukraszda_Full_Setup.sql`: adatbázis-szerkezet és kezdeti adatok.
- `VectorCukraszda/VectorCukraszda.sln`: a futtatható alkalmazás forráskódja.

## Előfeltételek
- Telepített Microsoft SQL Server (bármely támogatott példány).
- Jogosultság SQL script futtatásához az adott adatbázison.
- Visual Studio (WinForms/.NET Framework támogatással), ha forrásból futtatja.

## Telepítés (ügyfél oldalon)
1. Csatlakozzon az SQL Server példányhoz (pl. SSMS-ben).
2. Futtassa a `Adatbázis/VectorCukraszda_Full_Setup.sql` scriptet.
	- A script automatikusan létrehozza az `ERPProjectDb` adatbázist.
3. Indítsa el az alkalmazást.
4. A bejelentkezésnél adja meg:
	 - Szervernév
	- Adatbázisnév: `ERPProjectDb`
	 - SQL felhasználónév
	 - SQL jelszó

Alapértelmezett felhasználók a script futtatása után:
- Admin (írás/olvasás): CukraszdaAdmin / AdminPassword123
- Vendég (csak megtekintés): CukraszdaGuest / GuestPassword123

## Használat röviden
- `+ Új tétel`: új tétel rögzítése partner és termék kiválasztásával.
- A partner engedménye automatikusan felajánlásra kerül, mentés előtt módosítható.
- A termék egységára automatikusan töltődik és nem szerkeszthető.
- A képernyőn azonnal látható:
	- kedvezménnyel csökkentett egységár,
	- tétel nettó értéke,
	- tétel bruttó értéke.
- A tétellista nézetben a rögzített sorok kiválaszthatók és módosíthatók.
- `KIMUTATÁS` menüpontban ügyfelenkénti forgalmi összesítés jelenik meg.

## Megjegyzés
- A rendszer SQL Server hitelesítést használ (DB login).
- A script az aktuális adatbázisban hozza létre a táblákat, ezért nem kötött fix adatbázisnévhez.
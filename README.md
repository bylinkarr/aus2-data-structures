# AUS 2 · Dátové štruktúry a aplikácie

Implementácie priestorových stromov a súborových štruktúr v C# spolu so štyrmi desktopovými aplikáciami vo WPF. Projekty vznikli pri predmete **Algoritmy a údajové štruktúry 2**.

Knižnice sú samostatné `.csproj` projekty v `src/`. Aplikácie ich používajú cez `ProjectReference`; algoritmy nie sú skopírované do UI ani testerov. Každá vlastná dátová štruktúra má jednu implementáciu. Kataster aj priestorové POI používajú spoločný KD strom; autoservis aj databáza POI používajú spoločný heap súbor.

## Knižnice

| Projekt | Účel | Použitie |
|---|---|---|
| [KdTree](src/KdTree) | Viacrozmerný KD strom, presné a intervalové hľadanie, mazanie | Kataster, priestorové POI, kombinovaný strom |
| [QuadTree](src/QuadTree) | Priestorové delenie na štyri oblasti | Priestorové POI |
| [QuadWithKDTree](src/QuadWithKDTree) | Quad strom s KD stromami v listoch pri maximálnej hĺbke | Priestorové POI |
| [HeapFile](src/HeapFile) | Blokový heap súbor s opätovným využívaním blokov | Autoservis, databáza POI, rozšíriteľný hash |
| [DynamicHash](src/DynamicHash) | Dynamické hashovanie riadené binárnym trie | Databáza POI |
| [ExtendibleHash](src/ExtendibleHash) | Rozšíriteľné hashovanie s adresárom a hĺbkami | Autoservis |

## Aplikácie

| Aplikácia | Čo ukazuje | Návod |
|---|---|---|
| Kataster | Parcely, nehnuteľnosti, spoločné GPS body, CSV | [Cadastre](apps/Cadastre/README.md) |
| Autoservis | Zákazníci a návštevy, heap + indexy ID/EČV | [ServiceRegistry](apps/ServiceRegistry/README.md) |
| Priestorové POI | Výber KD / quad / kombinovaného stromu, GPS, oblasť a okruh | [SpatialPoi](apps/SpatialPoi/README.md) |
| Databáza POI | Trvalé uloženie bodov, indexy ID/GPS, obsah blokov | [PersistentPoi](apps/PersistentPoi/README.md) |

![Kataster](docs/images/cadastre.png)

## Spustenie

Na zostavenie celej solution a spustenie WPF aplikácií potrebuješ **Windows a .NET 10 SDK**. Samotné knižnice v `src/` cielia na `net10.0` bez WPF. Solution `AUS2.slnx` používa relatívne cesty a môžeš ju otvoriť v IDE s podporou .NET 10 a formátu SLNX alebo použiť terminál:

```powershell
dotnet build AUS2.slnx -c Release
dotnet run --project apps/Cadastre -c Release
```

Ďalšie aplikácie:

```powershell
dotnet run --project apps/ServiceRegistry -c Release
dotnet run --project apps/SpatialPoi -c Release
dotnet run --project apps/PersistentPoi -c Release
```

Príkazy spúšťaj z koreňa repozitára. Autoservis a databáza POI používajú samostatné podpriečinky v `%LOCALAPPDATA%/AUS2`; aplikácie s CSV používajú dialógy na výber súboru.

## Overenie

```powershell
dotnet run --project tests/Verification -c Release
dotnet run --project tests/Spatial/Spatial.Tests.csproj -c Release -- all
```

Prvý príkaz preveruje vloženie, hľadanie, duplicity, mazanie, uloženie, opätovné otvorenie súborov a základné scenáre všetkých štyroch aplikácií. Používa vlastný dočasný priečinok a pri chybe skončí neúspešným návratovým kódom. Druhý porovnáva výsledky intervalových dopytov troch vlastných priestorových stromov s lineárnym zoznamom vrátane duplicít a hraničných bodov.

GitHub Actions vykonáva zostavenie a obe kontroly na Windows. Podrobnosti a diagnostické programy sú v [tests/README.md](tests/README.md).

## Organizácia a pôvod

```text
src/          6 knižníc dátových štruktúr
apps/         4 samostatné WPF aplikácie
tests/        overovanie, porovnávacie testery a malé CSV ukážky
third_party/  importované porovnávacie implementácie
ui/           spoločné vizuálne nastavenia
docs/         architektúra, testovanie a snímky rozhraní
```

- [Architektúra a závislosti](docs/ARCHITECTURE.md)
- [Rozsah overenia a obmedzenia](docs/VALIDATION.md)
- [Pôvod porovnávacích implementácií](third_party/README.md)

Autor: **Peter Neupauer**. Repozitár neurčuje spoločnú open source licenciu; licenčné podmienky prevzatých zdrojov sú uvedené v ich priečinkoch.

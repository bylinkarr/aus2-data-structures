# KD strom

Samostatná C# knižnica pre .NET 10. Trieda: `KdTree.KdTree<T>`. Dátový typ implementuje `KdTree.IComparator<T>`.

Presné hľadanie `Find`, intervalové hľadanie `IntervalFind`, vloženie `Insert`, mazanie `Delete`, výpis `GetAllItems` a počet `GetCount`. Duplicitné súradnice sa uchovávajú pri jednom uzle. Rovnakú knižnicu používajú kataster, priestorové POI aj kombinovaný quad + KD strom.

## Použitie

Z vlastného projektu pridaj referenciu (príklad z koreňa tohto repozitára):

```powershell
dotnet add cesta/k/TvojProjekt.csproj reference src/KdTree/KdTree.csproj
dotnet build src/KdTree/KdTree.csproj -c Release
```

Funkčný príklad integrácie je v [aplikácii SpatialPoi](../../apps/SpatialPoi/README.md), najmä v jej `Managers/MainManager.cs` a `Models/`. [Overenie](../../tests/README.md) preveruje túto knižnicu bez potreby obsluhovať UI.

## Spoločné rozhranie

`CompareTo(other, dimension)` vracia záporné číslo pre menšiu súradnicu, nulu pre rovnakú a kladné pre väčšiu. Počet dimenzií musí byť kladný. `InInterval` definuje príslušnosť do uzavretého intervalu.

`EqualTo(other)` porovnáva súradnice; `EqualTo(other, true)` rozlišuje konkrétny záznam vrátane jeho identifikátora. `Delete` vymaže jednu takto určenú položku, vráti `false`, ak neexistuje, a ponechá ostatné duplicity. Podporuje aj nový objekt s rovnakou identitou. Pri náhrade uzla zachováva rozdelenie ľavej a pravej vetvy a nemení zvyšné záznamy.

Model katastra aj jeho diagnostický tester používajú rovnakú vzostupnú konvenciu ako POI.

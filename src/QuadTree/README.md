# Quad strom

Samostatná C# knižnica pre .NET 10. Trieda: `QuadTree.QuadTree<T, TK>`. Dátový typ implementuje `QuadTree.QuadComparator<T, TK>`.

Konštruktor prijíma rozsahy X/Y a maximálnu hĺbku. Dátový typ definuje príslušnosť k oblasti a prienik. Súradnice musia ležať v rozsahu koreňa.

## Použitie

Z vlastného projektu pridaj referenciu (príklad z koreňa tohto repozitára):

```powershell
dotnet add cesta/k/TvojProjekt.csproj reference src/QuadTree/QuadTree.csproj
dotnet build src/QuadTree/QuadTree.csproj -c Release
```

Funkčný príklad integrácie je v [aplikácii SpatialPoi](../../apps/SpatialPoi/README.md), najmä v jej `Managers/MainManager.cs` a `Models/`. [Overenie](../../tests/README.md) preveruje túto knižnicu bez potreby obsluhovať UI.

Pri súborových štruktúrach musí `GetSize()` zodpovedať presne počtu bajtov v `ToByteList()`, `Instance()` musí vytvoriť nezávislú kópiu a blok musí obsahovať aspoň jeden záznam. Hash a porovnávanie musia byť konzistentné s identitou záznamu. Pri stromoch rozhoduje komparátor o poradí, rovnosti a hraniciach oblasti.

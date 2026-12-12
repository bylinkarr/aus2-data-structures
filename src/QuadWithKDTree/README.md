# Kombinovaný quad + KD strom

Samostatná C# knižnica pre .NET 10. Trieda: `QuadWithKDTree.QuadWithKDTree<T, TK>`. Dátový typ implementuje `QuadWithKDTree.QuadWithKDComparator<T, TK>`.

Priestorové delenie quad stromu; pri maximálnej hĺbke sa záznamy ukladajú do KD stromu. Závisí od samostatnej knižnice `KdTree`.

## Použitie

Z vlastného projektu pridaj referenciu (príklad z koreňa tohto repozitára):

```powershell
dotnet add cesta/k/TvojProjekt.csproj reference src/QuadWithKDTree/QuadWithKDTree.csproj
dotnet build src/QuadWithKDTree/QuadWithKDTree.csproj -c Release
```

Funkčný príklad integrácie je v [aplikácii SpatialPoi](../../apps/SpatialPoi/README.md), najmä v jej `Managers/MainManager.cs` a `Models/`. [Overenie](../../tests/README.md) preveruje túto knižnicu bez potreby obsluhovať UI.

Pri súborových štruktúrach musí `GetSize()` zodpovedať presne počtu bajtov v `ToByteList()`, `Instance()` musí vytvoriť nezávislú kópiu a blok musí obsahovať aspoň jeden záznam. Hash a porovnávanie musia byť konzistentné s identitou záznamu. Pri stromoch rozhoduje komparátor o poradí, rovnosti a hraniciach oblasti.

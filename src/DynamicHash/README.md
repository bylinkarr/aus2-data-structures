# Dynamické hashovanie

Samostatná C# knižnica pre .NET 10. Trieda: `DynamicHash.DynamicHash<T>`. Dátový typ implementuje `DynamicHash.IData<T>`.

Binárne trie riadi delenie dátových blokov podľa bitov hashu. Operácie: `Insert`, `Find`, `Update`, `Delete`, `SaveCor`, `Close`. Riadiace údaje sa načítavajú pri otvorení.

## Použitie

Z vlastného projektu pridaj referenciu (príklad z koreňa tohto repozitára):

```powershell
dotnet add cesta/k/TvojProjekt.csproj reference src/DynamicHash/DynamicHash.csproj
dotnet build src/DynamicHash/DynamicHash.csproj -c Release
```

Funkčný príklad integrácie je v [aplikácii PersistentPoi](../../apps/PersistentPoi/README.md), najmä v jej `Managers/MainManager.cs` a `Models/`. [Overenie](../../tests/README.md) preveruje túto knižnicu bez potreby obsluhovať UI.

Pri súborových štruktúrach musí `GetSize()` zodpovedať presne počtu bajtov v `ToByteList()`, `Instance()` musí vytvoriť nezávislú kópiu a blok musí obsahovať aspoň jeden záznam. Hash a porovnávanie musia byť konzistentné s identitou záznamu. Pri stromoch rozhoduje komparátor o poradí, rovnosti a hraniciach oblasti.

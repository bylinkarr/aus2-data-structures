# Rozšíriteľné hashovanie

Samostatná C# knižnica pre .NET 10. Trieda: `NeupauerPeterAUS.Hash.ExtentibleHash<T>`. Dátový typ implementuje `HeapFile.IData<T>`.

Adresár blokov s globálnou a lokálnou hĺbkou. Závisí od rozhraní `HeapFile`. Operácie: `Insert`, `Find`, `Remove`, `LoadCor`, `SaveCor`, `Close`. Historický názov triedy `ExtentibleHash` je zachovaný. Pri otvorení existujúceho súboru zavolaj `LoadCor`; po zmenách `SaveCor` a pri ukončení `Close`.

## Použitie

Z vlastného projektu pridaj referenciu (príklad z koreňa tohto repozitára):

```powershell
dotnet add cesta/k/TvojProjekt.csproj reference src/ExtendibleHash/ExtendibleHash.csproj
dotnet build src/ExtendibleHash/ExtendibleHash.csproj -c Release
```

Funkčný príklad integrácie je v [aplikácii ServiceRegistry](../../apps/ServiceRegistry/README.md), najmä v jej `Managers/MainManager.cs` a `Models/`. [Overenie](../../tests/README.md) preveruje túto knižnicu bez potreby obsluhovať UI.

Pri súborových štruktúrach musí `GetSize()` zodpovedať presne počtu bajtov v `ToByteList()`, `Instance()` musí vytvoriť nezávislú kópiu a blok musí obsahovať aspoň jeden záznam. Hash a porovnávanie musia byť konzistentné s identitou záznamu. Pri stromoch rozhoduje komparátor o poradí, rovnosti a hraniciach oblasti.

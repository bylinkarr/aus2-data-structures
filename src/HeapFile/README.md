# Heap súbor

Samostatná C# knižnica pre .NET 10. Trieda: `HeapFile.HeapFile<T>`. Dátový typ implementuje `HeapFile.IData<T>`.

Blokové uloženie záznamov pevnej veľkosti. `Insert` vracia adresu bloku, ktorú treba uchovať na ďalšie hľadanie. `Find`, `Update` a `Remove` pracujú s adresou. `Save` zapisuje riadiace údaje; `Close` uvoľní súbory.

## Použitie

Z vlastného projektu pridaj referenciu (príklad z koreňa tohto repozitára):

```powershell
dotnet add cesta/k/TvojProjekt.csproj reference src/HeapFile/HeapFile.csproj
dotnet build src/HeapFile/HeapFile.csproj -c Release
```

Rovnakú knižnicu používa autoservis aj databáza POI. Funkčný príklad integrácie je v [aplikácii PersistentPoi](../../apps/PersistentPoi/README.md), najmä v jej `Managers/MainManager.cs` a `Models/`. [Overenie](../../tests/README.md) preveruje túto knižnicu bez potreby obsluhovať UI.

Pri súborových štruktúrach musí `GetSize()` zodpovedať presne počtu bajtov v `ToByteList()`, `Instance()` musí vytvoriť nezávislú kópiu a blok musí obsahovať aspoň jeden záznam. Hash a porovnávanie musia byť konzistentné s identitou záznamu. Pri stromoch rozhoduje komparátor o poradí, rovnosti a hraniciach oblasti.

## Zachovanie dát

Doménové modely autoservisu používajú spoločné `HeapFile.IData<T>` a `HeapFile.IRecord`. Otvorenie a doplnenie existujúceho binárneho súboru preveruje [regresná ukážka](../../tests/Verification/fixtures/README.md). Veľkosť bloku aj model záznamu musia pri opätovnom otvorení zodpovedať pôvodným hodnotám.

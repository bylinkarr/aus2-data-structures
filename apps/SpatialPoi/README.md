# Priestorové POI · KD / Quad / Quad + KD

Evidencia bodov záujmu s voľbou priestorového indexu. Aplikácia používa samostatné knižnice [KdTree](../../src/KdTree), [QuadTree](../../src/QuadTree) a [QuadWithKDTree](../../src/QuadWithKDTree).

```powershell
dotnet run --project apps/SpatialPoi -c Release
```

## Používanie

1. Vyber **KD strom**, **Quad strom** alebo **Quad KD strom** a stlač **Potvrď**. Výber zostáva pre dané spustenie uzamknutý; na zmenu indexu aplikáciu otvor znovu.
2. Vygeneruj napríklad 1000 bodov alebo načítaj CSV. **Zobraz všetky body** obnoví kompletný zoznam.
3. Vyhľadávaj podľa GPS, v zadanom okruhu v metroch alebo podľa názvu v oblasti určenej dvoma rohmi. Pri číselných vstupoch rešpektuj miestny desatinný oddeľovač.
4. Pravý formulár slúži na pridanie bodu. Povinné sú názov a GPS; popis a adresa sú voliteľné.
5. Dvojklikom vyber bod na úpravu alebo odstránenie. Tlačidlá **Zmeň** a **Vymaž** pracujú s vybraným výsledkom.
6. **Ulož do súboru** exportuje CSV; **Načítaj zo súboru** načíta údaje. Na zachovanie práce pred zavretím aplikácie použi export.

Dáta sú počas behu v pamäti. Formát CSV tejto aplikácie je odlišný od databázovej POI aplikácie; exporty medzi nimi nie sú zameniteľné. Pri prvom skúšaní použi vlastný export a opätovný import.

![Priestorové POI](../../docs/images/spatial-poi.png)

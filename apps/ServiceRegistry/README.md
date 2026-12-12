# Autoservis · Heap + rozšíriteľný hash

Správa zákazníkov a servisných návštev. Záznam zákazníka je v [HeapFile](../../src/HeapFile); dva [rozšíriteľné hash indexy](../../src/ExtendibleHash) slúžia na hľadanie podľa ID a EČV.

```powershell
dotnet run --project apps/ServiceRegistry -c Release
```

## Používanie

1. Pridaj zákazníka cez formulár **Zákazník** alebo vygeneruj 100 zákazníkov horným tlačidlom **Generovať**. Generovanie pridáva dáta do aktuálnej databázy.
2. Vyhľadaj zákazníka podľa ID alebo EČV. V hornej tabuľke sa zobrazí zákazník a pod ním jeho návštevy. Na čerstvej databáze začínajú ID od 1.
3. Dvojklik na zákazníka prenesie údaje do formulára. Zmeny potvrď cez **Uložiť úpravu**.
4. Návštevu pridáš zadaním dátumu `dd/MM/yyyy HH:mm:ss`, ceny, popisu a ID alebo EČV zákazníka do príslušného poľa pre pridanie. Cena používa miestny desatinný oddeľovač.
5. Návštevu na úpravu či odstránenie vyber dvojklikom v druhej tabuľke. Tlačidlá odstránenia podľa ID/EČV používajú identifikátor zo sekcie vyhľadávania.
6. **Uložiť databázu** zapíše metadata a ponechá aplikáciu použiteľnú. Uloženie a zatvorenie súborov prebehne aj pri zavretí okna. Pri ďalšom spustení sa databáza načíta automaticky.
7. **Obnoviť formuláre** vyčistí výsledkové tabuľky a výber návštevy. **Obnoviť bloky** načíta technický obsah pre záložku **Dátové bloky**.

Meno má najviac 15 znakov, priezvisko 20 a EČV 10. Návšteva cez jednoduchý formulár prijíma popis do 20 znakov. Na zákazníka sa ukladá najviac päť návštev.

Súbory sú v `%LOCALAPPDATA%/AUS2/ServiceRegistry`. Rovnakú databázu otváraj iba v jednej inštancii aplikácie. Binárne a riadiace súbory tvoria jeden celok.

![Autoservis](../../docs/images/service-registry.png)

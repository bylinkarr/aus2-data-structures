# Overovanie a testery

Všetky príkazy spúšťaj z koreňa repozitára po `dotnet build AUS2.slnx -c Release`.

## Automatické regresné kontroly

```powershell
dotnet run --project tests/Verification -c Release --no-build
dotnet run --project tests/Spatial/Spatial.Tests.csproj -c Release --no-build -- all
```

`Verification` vykonáva deterministické kontroly spoločného heapu s oboma doménovými modelmi, oboch hashov, spoločného KD stromu a integrácie všetkých štyroch aplikácií. Súborové testy používajú unikátny dočasný priečinok, po skončení ho odstránia a nezávisia od školských dát. Výnimka znamená neúspech procesu.

`Spatial` preveruje priestorové dopyty podľa syntetických CSV: 505 bodov a 53 oblastí vrátane prázdnej oblasti, celého rozsahu, bodovej oblasti, hraničných bodov a duplicít. Výsledky porovnáva ako množiny s násobnosťou s lineárnym zoznamom. Voľby `kd`, `quad`, `hybrid` spustia konkrétnu vlastnú implementáciu.

## Vlastné CSV a porovnávanie

```powershell
dotnet run --project tests/Spatial/Spatial.Tests.csproj -c Release -- kd C:/data/nodes.csv C:/data/queries.csv
```

Hlavička bodov: `id;lat;lon`. Hlavička oblastí: `id;min_lat;min_lon;max_lat;max_lon`. Čísla používajú desatinnú bodku. Pre aktuálne adaptéry quad stromov používaj nezáporné testovacie súradnice. Veľké datasety nie sú súčasťou repozitára; lineárne overovanie má cenu úmernú počtu bodov krát počtu dopytov.

Voľby `kd1`, `kd2`, `kd3`, `quad1`, `quad2`, `quad3` označujú importované implementácie z `third_party`. Sú určené na porovnávanie; ich API, správanie na hraniciach a licenčné podmienky sa môžu líšiť. Predvolená automatická kontrola používa tri vlastné stromy.

## Diagnostické programy

`KdTree`, `ExtendibleStorage` a `Storage` obsahujú konzolové testery s výpismi operácií a pevným seedom 7. Tieto programy môžu vypisovať chyby do konzoly bez zlyhania procesu a niektoré neukladajú riadiace údaje pred koncom; nepoužívajú sa preto ako automatický verdikt. Pre spoľahlivú kontrolu použi `Verification`.

## Doplňujúce scenáre

Overenie mazania KD stromu po každom kroku kontroluje zostávajúce identity, presné a intervalové dopyty. Zahŕňa opakované súradnice, nové objekty s rovnakou identitou, prázdny strom aj päť tvarov dát. Kontrola binárneho formátu heapu používa [malé syntetické súbory](Verification/fixtures/README.md) v blokovom formáte heapu.

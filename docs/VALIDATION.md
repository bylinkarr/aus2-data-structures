# Testovanie

## Spustenie

```powershell
dotnet build AUS2.slnx -c Release
dotnet run --project tests/Verification -c Release --no-build
dotnet run --project tests/Spatial/Spatial.Tests.csproj -c Release --no-build -- all
```

Tieto príkazy vykonáva aj GitHub Actions na Windows.

## Rozsah

`Verification` obsahuje 18 131 kontrol spoločného heap súboru s oboma dátovými modelmi, oboch hashovacích implementácií, KD stromu a manažérov všetkých aplikácií.

Testy KD stromu pracujú s monotónnymi, obrátenými, náhodnými aj rovnakými súradnicami. Po každom odstránení porovnávajú počty, identity, presné a intervalové dopyty s referenčným zoznamom. Zahŕňajú mazanie cez novú inštanciu s rovnakým ID, presun objektov katastra a mazanie konkrétnej duplicity.

Súborové testy používajú unikátny dočasný priečinok. Preverujú uloženie, opätovné otvorenie, doplnenie existujúceho bloku a integráciu heapu s oboma hashovacími indexmi. [Testovacie dáta](../tests/Verification/fixtures/README.md) obsahujú malú syntetickú ukážku binárneho formátu.

`Spatial` preveruje KD, quad a kombinovaný strom nad 505 syntetickými bodmi a 53 intervalovými dopytmi. Výsledky porovnáva s lineárnou referenciou vrátane násobnosti duplicít a hraničných bodov.

## Obmedzenia

Súborové databázy sú určené pre jednu otvorenú inštanciu a nemajú transakcie. Testy nepokrývajú všetky možné sekvencie operácií ani prerušenie zápisu pádom procesu. Textové a zoznamové kapacity sú pevné podľa binárneho formátu.

Priestorové CSV ukážky sú malé syntetické dáta, nie výkonový benchmark na miliónoch bodov. Importované porovnávacie implementácie nie sú súčasťou predvoleného verdiktu správnosti. Rôzne aplikácie majú odlišné CSV formáty.

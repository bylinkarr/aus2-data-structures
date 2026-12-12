# Architektúra

Jeden repozitár obsahuje šesť samostatných knižníc a štyri WPF aplikácie. Každá vlastná dátová štruktúra má jednu implementáciu a jedno spoločné rozhranie pre všetkých spotrebiteľov. Všetky projektové referencie používajú relatívne cesty.

```mermaid
flowchart LR
  C[Kataster WPF] --> KD[KdTree]
  P[Priestorové POI WPF] --> KD
  P --> Q[QuadTree]
  P --> H[QuadWithKDTree]
  H --> KD
  S[Autoservis WPF] --> HF[HeapFile]
  S --> EH[ExtendibleHash]
  EH --> HF
  D[Databáza POI WPF] --> HF
  D --> DH[DynamicHash]
```

Spoločný `KdTree` obsahuje presné hľadanie, intervaly aj mazanie konkrétnej identity medzi duplicitami. Modely katastra aj POI používajú vzostupnú konvenciu komparátora. Kataster vkladá rovnaké identifikátory uzlov do zmiešaného aj typového indexu a po importe pokračuje v prideľovaní ID.

Spoločný `HeapFile` používa autoservis aj databáza POI; rozšíriteľné hashovanie používa jeho rozhrania záznamov. Testy preverujú čítanie a doplnenie existujúceho binárneho súboru.

`Models`, `Managers` a `UIModels` sú v príslušných aplikáciách a obsahujú pravidlá katastra, autoservisu alebo POI. WPF okná používajú obsluhu udalostí a manažéry. Knižnice v `src/` neodkazujú na aplikácie ani testery. Spoločný `ui/Theme.xaml` je zahrnutý do každej aplikácie ako WPF resource.

Testery používajú knižnice cez `ProjectReference`. Projekty `tests/KdTree` a `tests/ExtendibleStorage` obsahujú diagnostické scenáre nad spoločnými knižnicami. Nie sú to ďalšie implementácie štruktúr. Cudzie porovnávacie algoritmy sú osobitne označené v `third_party` a aplikácie ich nepoužívajú.

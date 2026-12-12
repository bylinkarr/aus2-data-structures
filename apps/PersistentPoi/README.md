# Databáza POI · Heap + dynamický hash

Body záujmu uložené v [HeapFile](../../src/HeapFile) s dvoma [dynamickými hash indexmi](../../src/DynamicHash) pre ID a GPS.

```powershell
dotnet run --project apps/PersistentPoi -c Release
```

## Používanie

1. Vpravo vyplň názov, opis a GPS a pridaj bod; prípadne použi **Generuj** alebo **Import CSV**.
2. Vyhľadaj bod podľa ID alebo GPS. Používaj desatinnú bodku; šírka je od -90 do 90 a dĺžka od -180 do 180.
3. Výber bodu prenesie údaje do formulára. Názov a opis môžeš upraviť. Odstránenie sa vykonáva podľa ID.
4. Záložka **Obsah súborov** ukazuje dátové bloky, indexy a informácie o generátore ID.
5. **Export CSV** vytvorí prenosný export. Pri zavretí okna sa uložia riadiace údaje a uzavrú súbory; ďalšie spustenie otvorí rovnakú databázu.

Názov je najviac 10 a opis 12 znakov. GPS sa zaokrúhľuje na päť desatinných miest. Na rovnakom GPS môžu byť najviac dva body.

Databáza sa ukladá do `%LOCALAPPDATA%/AUS2/PersistentPoi`. Otváraj ju iba v jednej inštancii. Pri prenose binárnej databázy prenášaj celý priečinok; CSV je vhodnejšie na výmenu dát.

CSV má hlavičku `id;name;description;lat;lon;created_at;updated_at`. Najjednoduchšie je vytvoriť vzor cez export aplikácie. Import pridáva údaje do existujúcej databázy a zachováva ID; už existujúce ID odmietne. Pri chybe zostanú predchádzajúce úspešne importované riadky pridané a aplikácia oznámi ich počet.

![Databáza POI](../../docs/images/persistent-poi.png)

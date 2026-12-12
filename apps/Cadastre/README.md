# Kataster · KD strom

Správa parciel a nehnuteľností s dvoma GPS bodmi. Používa [KdTree](../../src/KdTree); dátové štruktúry sú oddelené od WPF rozhrania.

```powershell
dotnet run --project apps/Cadastre -c Release
```

## Rýchla ukážka

1. Na záložke **Generovanie a hľadanie** nechaj napríklad 100 parciel, 100 nehnuteľností a 20 % prekrytie. Stlač **Generovať**, potom **Zobraziť objekty**.
2. Skopíruj GPS bod z tabuľky a použi hľadanie parciel alebo nehnuteľností. Formát je napríklad `N 48,1; E 17,1`; rešpektuj medzery a písmená N/S/E/W.
3. Na záložke **Pridanie, úprava a odstránenie** vyplň oba GPS body, číslo a popis a pridaj objekt príslušného typu.
4. Pre úpravu najprv vyhľadaj objekt, zaškrtni **Upravovanie**, dvojklikom vyber riadok a stlač príslušné tlačidlo úpravy.
5. Pre odstránenie zadaj GPS do sekcie odstránenia, vyber typ a dvojklikom potvrď konkrétny výsledok. Dvojklik v tomto režime vykoná odstránenie.
6. **Export CSV** a **Import CSV** otvoria výber súboru. Import nahradí aktuálne dáta v pamäti.

Hľadanie podľa dvoch bodov spája nálezy na zadaných bodoch; nejde o všeobecný geometrický prienik obdĺžnikov. „Prekrytie“ v tejto aplikácii vychádza zo spoločných GPS bodov. **Zobraziť uzly KD stromu** zobrazuje technické uzly, preto sa objekt môže objaviť viackrát.

CSV je bodkočiarkový formát aplikácie, bez hlavičky. Nevkladaj bodkočiarku do popisu. Na prvú ukážku môžeš použiť [cadastre.csv](../../samples/cadastre.csv). Generátor používa syntetické súradnice; nejde o validovaný geografický dataset.

![Kataster](../../docs/images/cadastre.png)

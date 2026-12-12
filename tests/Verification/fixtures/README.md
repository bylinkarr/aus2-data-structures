# Binárne testovacie dáta

`service-heap.dat` obsahuje jeden blok s veľkosťou 448 bajtov. Riadiaci súbor `service-heap.meta` má 8 bajtov.

Blok obsahuje tri syntetické záznamy testovacieho modelu autoservisu: meno `Name`, priezvisko `Surname`, ID 1 až 3 a EČV `BA1` až `BA3`.

Regresná kontrola tieto súbory skopíruje do dočasného priečinka, otvorí ich knižnicou `HeapFile`, overí záznamy, doplní štvrtý záznam do existujúceho bloku a preverí opätovné otvorenie. Testovacie súbory v repozitári nemení.

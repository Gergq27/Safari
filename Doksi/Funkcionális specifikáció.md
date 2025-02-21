# Funkcionális specifikáció

## Alapjáték

### Játék koncepciója
  - Egyjátékos, valós idejű park szimulátor

### Játékmenet
- Háromféle sebességfokozat: óra, nap, hét. A játékos bármikor váltogathat közöttük.
- Nehézségi szintek: könnyű, közepes, nehéz.

### Pálya
  - Nagy méretű, görgethető térkép
  - Bejárat és kijárat a térkép két átellenes sarkában kijelölve
  - A játék kezdetén is vannak már generált terepi objektumok

### Terepi objektumok:
  - A parkba szabadon választott pozíciókra telepíthetők a Szafari park objektumai
  - Az elemek telepítése költséggel jár
  - **Növények: ** fák, bokrok, füves területek
  - **Vizes területek: ** tavak

### Állatok
  - **Növényevő állatok: ** fákból, bokrokból és füves területekből táplálkoznak
  - **Ragadozó állatok: ** a növényevő állatokat vadásszák
  - Az állatok törekszenek a saját csoportjukban maradni
  - Az állatok öregszenek - idővel egyre több táplálékot fogyasztanak
  - Az állatoknak korlátozott élettartama van - ezután elpusztulnak
  - Az állatok szaporodnak, ha a csoportban van legalább kettő felnőtt egyed
  - Az állatok éhesek és szomjasak lehetnek, és ezeket a szükségleteiket a már felfedezett terepi objektumok segítségével kielégítik

### Dzsippek
  - A játékos dzsipeket vásárolhat - ennek költsége van 
  - Egy dzsipp legfeljebb 4 utast szállíthat
  - A dzsippek a bejárattól a kijáratig vezető utakon haladnak
  - A dzsippek az indulás előtt véletlen módon választanak egy utat, és ezen haladnak végig

### Utak
  - A játék során utakat lehet építeni a parkban - ezek költséggel járnak
  - Az utak a bejárattól a kijáratig vezetnek
  - Az utak minden pontja a pályán szabadon választható
  - Az utak keresztezhetik egymást, de egyik útról a másikra eljutni nem lehet
  - Az utak terepi objektumon nem haladhatnak keresztül
  - Egy utat több dzsip is használhat, tekintet nélkül arra, hogy az út során találkozhatnak

### Tőke
- Adott véletlen kezdőtőke
- A tőkéből kell a beruházásokat megvalósítani
- Adósság nem megengedett 
- Bevételként jelentkezik az állatok eladása
- Bevételként jelentkezik turisták látogatása
  - A bevétel függ a látott állatok számától és a diverzitástól
  - A belépő mértékétől

### Játék vége
- A játékot megnyerjük, hogyha a nehézségi szintnek megfelelő időszak alatt (3, 6 vagy 12 hónap) a látogatók, növényevő és ragadozó állatok száma, valamint a tőke egy meghatározott küszöbérték felett kell maradjon
- A játékot elveszítjük, ha csődbe megyünk vagy az összes állat kipusztul.
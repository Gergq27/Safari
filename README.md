# 🦁 Safari Park Simulator

> Egyjátékos, valós idejű parkmenedzsment és ökoszisztéma szimulátor. 

A **Safari Park Simulator** egy komplex menedzsment játék, ahol a játékos feladata egy jól működő, anyagilag fenntartható szafari park felépítése és üzemeltetése. A játék mély ökoszisztéma-szimulációt kombinál gazdasági és infrastrukturális kihívásokkal.


## ✨ Főbb funkciók és Játékmenet

### 🌍 Valós idejű szimuláció
* **Dinamikus időszabályozás:** A játékos valós időben irányítja a parkot, az idő múlása 3 fokozatban (óra, nap, hét) szabadon állítható.
* **Nehézségi szintek:** Könnyű, közepes és nehéz játékmódok.
* **Hatalmas, görgethető térkép:** A bejárat és kijárat között elterülő, szabadon alakítható terület, a játék kezdetén már generált terepi objektumokkal.

### 🦓 Dinamikus Ökoszisztéma
* **Növényevők és Ragadozók:** A növényevők a telepített növényzetből (fák, bokrok, füves területek) táplálkoznak, míg a ragadozók rájuk vadásznak. Az állatok törekszenek a saját csoportjukban maradni.
* **Életszükségletek:** Az állatok éheznek és szomjaznak, ezeket a szükségleteiket a felfedezett terepi objektumok segítségével elégítik ki.
* **Életciklus:** Az állatok öregszenek (idővel egyre több táplálékot fogyasztanak), és korlátozott élettartamuk végén elpusztulnak. Ha a csoportban van legalább két felnőtt egyed, szaporodnak.

### 🚙 Infrastruktúra és Turizmus
* **Úthálózat építése:** Szabadon tervezhető útvonalak a bejárattól a kijáratig. Az utak keresztezhetik egymást, de egyikről a másikra eljutni nem lehet, és terepi objektumon nem haladhatnak keresztül.
* **Dzsipek szafarira:** A játékos dzsipeket vásárolhat (max. 4 utas), amelyek az indulás előtt véletlenszerűen kiválasztott úton haladnak végig. Egy utat több dzsip is használhat.

### 💰 Gazdasági rendszer
* **Tőkekezelés:** A játékos egy véletlenszerű kezdőtőkéből indul. Adósság nem megengedett. Minden építés és telepítés költséggel jár.
* **Bevételi források:** Állatok eladása, valamint a turisták látogatása. A bevétel mértéke függ a belépő árától, illetve a túra során látott állatok számától és diverzitásától.

## 🏆 Célok (Győzelem és Vereség)

* **Győzelem:** A játékos megnyeri a játékot, ha a nehézségi szintnek megfelelő időszak alatt (3, 6 vagy 12 hónap) a látogatók száma, a növényevő és ragadozó állatok száma, valamint a tőke egy meghatározott küszöbérték felett marad.
* **Vereség:** A játék azonnal véget ér, ha a park csődbe megy (elfogy a pénz), vagy az összes állat kipusztul.

---

## 🛠️ Használt Technológiák

* **Nyelv / Keretrendszer:** C#
* **Grafika / UI:** WPF

<h1>NNUI1 - Základy umělé inteligence I</h1>

Desktopová aplikace napsaná v jazyce C# s frameworkem WPF. Aplikace byla vytvořena k vyřešení **2.semestrální práce NNUI1**.

<p>&nbsp</p>
<h2>⚙️ Popis aplikace</h2>

<p>Aplikace pomocí fuzzy inferenčního systému vypočítá doporučený výkon ventilátoru v procentech. Vstupní hodnoty zadává uživatel pomocí posuvníků. Aplikace průběžně zobrazuje funkce příslušnosti, aktivní pravidla, agregovanou výstupní množinu a vypočtený výkon.</p>

Aplikace je rozdělena na **bod A** a **bod B**:

<h3>🔸Bod A</h3>

Základní režim využívá dva vstupy, **koncentraci CO₂** a **teplotu vzduchu v učebně**. Na základě devíti fuzzy pravidel vypočítá doporučený výkon ventilátoru.

<h3>🔹Bod B</h3>

Rozšířený režim přidává třetí vstup, **počet osob v učebně**, a rozšiřuje bázi na 27 pravidel. Uživatel může porovnat **Mamdaniho a Larsenovu inferenci**, pro spojku **AND** zvolit **minimum** nebo **součin**.

<p>Je zde také možnost přepínat mezi metodami defuzzifikace COG, FOM, MOM a LOM. Po každé změně se výsledek ihned přepočítá.</p>

<p>Součástí je také vizualizace jendnotlivých fuzzy množin pro každý vstup.</p>

<p>&nbsp</p>
<h2>🧑‍💻 Autor</h2>

Bc. Milan Cincibus
* [![Discord](https://img.shields.io/badge/Discord-Profil-5865F2?logo=discord&logoColor=white)](https://discord.com/users/848602466694201344)

<p>&nbsp</p>
<h2>📜 Licence</h2>

MIT Licence

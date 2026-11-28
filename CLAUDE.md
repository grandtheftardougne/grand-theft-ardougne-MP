# Grand Theft Ardougne (werktitel)

Singleplayer 2D-sandbox in isometrisch perspectief (zoals Roller Coaster Tycoon / Project Zomboid-sfeer, maar zonnig en tropisch). Je bent een beginnende dealer in een moderne stad en bouwt een imperium op. Producten zijn fictief ("Glitterdust"). Doel van het prototype: €1000 verdienen zonder te lang in de gevangenis te zitten. Op termijn bedoeld voor Steam, dus de titel moet nog vervangen worden (Ardougne = RuneScape, Grand Theft = GTA).

Taal: de speler en ontwikkelaar spreken Nederlands, UI-teksten zijn Nederlands.

## Bestand
- `index.html`: het hele spel in één bestand (HTML + canvas + JavaScript, geen dependencies).
- `GrandTheftArdougne.exe`: launcher met index.html ingebakken; opent het spel als los venster (Chrome/Edge `--app`). Opnieuw bouwen na elke wijziging: `.\build.ps1` (gebruikt csc.exe van .NET Framework, geen installatie nodig). Bron: `launcher/Launcher.cs`.

## Werkwijze (zuinig met tokens)
- Lees index.html nooit helemaal: zoek met Grep de functie en lees alleen dat stuk (offset/limit).
- Kleine gerichte Edits, geen herschrijvingen, korte antwoorden.

## Spelregels
- Lopen: pijltjes of WASD. E of spatie: verkopen aan klant met `$`, inkopen bij het Depot, hulp vragen bij de balie van het ziekenhuis.
- Verkoop verhoogt "Opvallend". Ziet een agent het, dan stijgt het veel meer. Boven 40 jaagt de politie op je.
- Gepakt: 2 minuten gevangenis, politie neemt al je geld en voorraad af, je krijgt daarna €60 en 3 stuks.
- Aangereden door een auto: -15 health. Health 0 betekent dood en opnieuw beginnen.
- Ziekenhuis: €250, 15 seconden in bed, daarna volle health.
- Geen voorraad en geen geld meer: "Blut", opnieuw beginnen.
- Dag/nacht-cyclus van 5 minuten.

## Opbouw van de code
- Constanten bovenaan: `SW` (stoepbreedte), `ST` (straatbreedte), `BW` (blokbreedte), `RW`, `PER`, `NB` (blokken per kant, nu 100), `N` (=NB*PER+RW tegels, nu 1510). De oorspronkelijke stad (7 wegen, 6 blokken, ziekenhuis/burger/gym/kapper/depot) is de "kern" vanaf blok `CB`=47 (tegel `CO`=CB*PER); alle kernconstanten (`DEPOT`, `HX0`, `GYM`, `KAP`, `DKx`...) zijn met `CO`/`CB` verschoven.
- Grote stad = lazy: `BD` wordt per cel (PER x PER tegels) gemaakt door `genCell`/`ensureCells` rond de speler; props per cel (`propsCell`, `PROPS` = actieve lijst), grond per chunk van 1024 px (`bakeChunk`, LRU in `GC`), auto's/geparkeerde auto's/NPC's alleen in een venster (`maint()`: `carsMaint`, `parkMaint`, `recycle`), minimap is een venster (`buildMM`), tekenlussen gebruiken `winB()`. Nooit meer over alle `N`x`N` tegels lopen. Kapper: blok rechtsboven (`KAP`, `kapSign`, schaartje in `drawMini`, interieur `kapItems`, kapselmenu `kapMenu`: E bij de kapper). Verander `ST` voor meer rijbanen.
- `road/asp/cw/ped`: welke tegels weg, asfalt, zebrapad of stoep zijn.
- `S`: spelstatus (speler, klanten, agenten, auto's). `reset()` zet alles terug.
- `update(dt)`: speler, NPC's, politie. `updCars(dt)`: verkeer, stoplichten, afslaan, remmen voor voetgangers.
- Isometrisch tekenen: `iso(x,y,z)`, depth sorting via lijst `L` in `draw()`.
- Prestaties: de grond is vooraf gebakken (`bakeGround`), flatgevels worden per gebouw gecachet (`bakeWalls`), `buildBlocks` maakt van elk huizenblok één gebouw, `cutaway` laat gebouwen inzakken als ze de speler bedekken.
- Ziekenhuis: `genHosp()` bouwt de plattegrond (18x18 tegels).

## Idee voor later
Het prototype is bedoeld om te ontwerpen. Voor een Steam-release is overstappen naar Godot 4 (of een andere engine) een optie. De regels en balans zijn dan herbruikbaar, de code wordt opnieuw geschreven.

## Mogelijke volgende stappen
- Panden kopen als dekmantel, personeel, meerdere producten en wijken.
- Vaardigheden, opslaan/laden, geluid en muziek.
- Auto's: meer afslag-realisme, rijden door de speler.

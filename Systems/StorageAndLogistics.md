# EcoSim – Lager, Straßen und Logistik
**Stand:** 29.10.2026 · **Status:** Designentwurf; heutiger Code verwendet noch globales Lager

## Ziel
Ressourcen sollen perspektivisch von Produktionsgebäuden über ein Straßennetz zu Warenhäusern/Kontor gelangen und von dort für andere Produktionsgebäude verfügbar sein. Die Logistik wird **schrittweise** ausgebaut, statt sofort physische Transporte vorauszusetzen.

## Aktueller Implementierungsstand (gemäß bisheriger Dokumentation)
- `ProductionBuilding` greift derzeit direkt auf `StorageManager.GlobalStorage` zu.
- Eigene Gebäude-Zwischenlager, Straßennetze, Warenhäuser mit Transporten und physische Fahrzeuge sind **noch nicht umgesetzt**.
- Die laufende Umstellung von Ressourcen-Enums auf `ScriptableObject`-Definitionen ist noch nicht abgeschlossen (Stand Nutzerangabe 29.10.).

## Bevorzugte Designrichtung
- **Gemeinsamer Lagerbestand pro Insel**, auf den Kontor und Warenhäuser als Zugangspunkte zugreifen.
- **Offen:** Müssen Warenhäuser über Straßen mit dem Kontor beziehungsweise miteinander verbunden sein, damit sie auf diesen Bestand zugreifen können? Sowohl unabhängige Warenhäuser (kompakte Anno-1404-artige Produktionsgebiete) als auch verbundene Netze (Anno-1800-artig) sind verständliche Optionen.
- Für voneinander entfernte Warenhäuser sind **keine zusätzlichen Nachteile** als eigene Mechanik gewünscht.
- Ein gemeinsamer Inselbestand ist eine bewusste Abstraktion: Holz, das bei Warenhaus A eingelagert wird, kann bei Warenhaus B verfügbar sein, auch wenn Waren nicht physisch zwischen beiden transportiert werden. Ob dafür eine Kontorverbindung nötig ist, bleibt offen.
- **Produktionsgebäude** sollen perspektivisch eigene Ein- und Ausgangs-/Zwischenlager haben.
- Ein Gebäude könnte ohne erreichbares Warenhaus **bis zum vollen lokalen Lager weiterproduzieren**, sofern es Inputs hat. Ein naher direkter Abnehmer (z. B. Sägewerk) ist als mögliche Alternative angedacht, aber noch **nicht entschieden**.
- Ein einstellbarer Abholradius eines Warenhauses ist eine optionale Idee, **nicht vorgesehen als Pflichtfeature**.

## Entwicklungsstufen (Richtung, keine fixierte Roadmap)
### Stufe 1 – Logische Anbindung
Ein Gebäude prüft, ob es über das Straßennetz an einen gültigen Warenzugang angeschlossen ist. Waren können ohne sichtbare Transporte in den Inselbestand gelangen. Die Frage, ob ein direkter Abnehmer genügt, bleibt offen.

### Stufe 2 – Lokale Lager und Warenbewegungen
Gebäude besitzen eigene Eingangs-/Ausgangsbestände. Transfers können zunächst logisch oder zeitverzögert erfolgen. Volle Lager und fehlende Inputs beeinflussen die Produktion.

### Stufe 3 – Physische Transporte
Karren/Fahrzeuge fahren über Straßen und transportieren Waren zwischen Gebäuden und Lagerzugängen. Mögliche Aspekte: Wegfindung, Kapazitäten, Fahrzeiten, Ladeplätze und Wartezeiten.

## Wer transportiert? Zwei offene Modelle
- **A – Produktionsgebäude stellen Transporteure (derzeit leicht bevorzugt):** Gebäude bringen ihre Erzeugnisse zum Warenhaus und holen Inputs ab. Mehr Gebäude bringen potenziell eigene Transportkapazität mit.
- **B – Warenhäuser stellen Transporteure:** Warenhäuser holen Waren ab und liefern sie aus; Fahrzeuge werden zwischen mehreren Betrieben aufgeteilt.
- Beide Modelle können **Laderampen und Warteschlangen** haben. Volle Laderampen sind kein exklusiver Nachteil von B.
- Ein Hybrid ist denkbar, aber nicht beschlossen. **A ist eine Tendenz, keine endgültige Entscheidung.**
- Direkte Lieferungen von Holzfäller zu Sägewerk ohne Umweg über Warenhaus bleiben offen.

## Straßen und Wegfindung
- Die Erkennung einer **Netzverbindung**, die Berechnung eines **konkreten Wegs** und die **Vergabe von Transportaufträgen** sind getrennte Aufgaben.
- A* ist für spätere Wegfindung interessant; eine eigene Implementierung wäre nötig. Übungscode aus AI for Games soll gemäß Wunsch des Professors **nicht öffentlich übernommen** werden.
- Ob Gebäude sich über Collider oder Grid-Nachbarschaften an Straßen registrieren, ist offen.
- Die Straßenreichweite öffentlicher Dienstleistungen ist eine **andere** Mechanik als die grundsätzliche Warenlogistikanbindung.

## Offene Fragen
- Kontorverbindung für Warenhäuser und räumliche Gültigkeit des Insellagers.
- Direkte Lieferungen zwischen Produktionsgebäuden.
- Abholreichweite und Zuständigkeit für Transportaufträge.
- Bauverbote versus Funktionsausfall ohne Anschluss.
- Verhalten bei vollem Lager, Stau und unterbrochenen Straßen.
- Exakte Trennung zwischen lokalen Beständen und gemeinsamem Inselbestand.
- Transportmittel zwischen Inseln: Schiffe **oder** Züge als Alternativen; zunächst nur eines geplant.

## Verweise
- [`Production.md`](Production.md)
- [`IslandGrid.md`](IslandGrid.md)
- [`BuildingPlacement.md`](BuildingPlacement.md)
- [`../Mechanics/PublicServices.md`](../Mechanics/PublicServices.md)

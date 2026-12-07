# EcoSim – Produktionssystem
**Stand:** 22.10.2026 · **Status:** Kernmechanik als Prototyp implementiert

## Ziel
Ressourcen werden durch Produktionsgebäude anhand konfigurierbarer Rezepte in andere Ressourcen umgewandelt. Die Produktion soll unabhängig von der späteren Karten- und Logistikkomplexität funktionieren.

## Bereits implementiert
- `ProductionRecipe` ist ein `ScriptableObject` mit Listen von Input- und Output-Ressourcen sowie `ProductionTime`.
- `ProductionBuilding` hält eine Rezeptreferenz, Produktionsdauer, Fortschritt und `isWorking`.
- Vor einem Produktionszyklus prüft `CanProduce()`, ob alle Eingaben im Lager vorhanden sind.
- Beim Start eines Zyklus werden die Eingaben entnommen.
- Nach Ablauf der Produktionszeit werden Ausgaben ins Lager gelegt.
- Ist anschließend genug Input vorhanden, beginnt der nächste Zyklus; andernfalls stoppt die Produktion.
- Derzeit verwenden Produktionsgebäude `StorageManager.GlobalStorage` direkt. Ein lokales `Storage`-Feld ist bereits für später vorgesehen.
- `ProductionBuilding` wird über `TickController` aktualisiert.
- `BuildCost` ist im aktuellen Stand noch separat referenziert. Die Platzierungskosten gehören fachlich zum **Bausystem**; geplant ist, die Baukosten direkt in `BuildingData` zu speichern (siehe unten).

## Geplante Änderung am Bausystem (Schnittstelle)
- Baukosten sollen künftig als Liste von `ResourceAmount` **direkt in `BuildingData`** liegen, zusammen mit der Gebäude-/Prefab-Definition.
- Das separate `BuildCost`-`ScriptableObject` soll dadurch entfallen; für einen Gebäudetyp muss nicht zusätzlich ein eigenes Baukosten-Asset erstellt werden.
- Die eigentliche Umsetzung und Dokumentation gehören später in `Buildings.md`, nicht in die Produktionslogik.

## Bestehende Designrichtung
- Datenorientierte Konfiguration über `ScriptableObject`-Rezepte.
- Der anfängliche Kernloop lautet: **Ressourcen → Lager → Produktionsgebäude → neue Ressourcen**.
- Einfache Startkette: **Holzfäller → Holz → Lager**.
- Produktion und Wirtschaft werden zunächst **unabhängig vom Grid** entwickelt.
- Später können Transport, lokale Lager und Inselgrenzen hinzukommen.
- Negative Lagerbestände sollen verhindert werden.
- Eine verpflichtende lokale Workforce ist derzeit nicht vorgesehen; eigenständige Produktionsinseln bleiben möglich.

## Produktionsflächen und standortabhängige Leistung (Konzept)
- Produktionsgebäude könnten ihre Leistung aus der nutzbaren Fläche beziehungsweise Ressourcen in ihrem Arbeitsbereich ableiten.
- Beispiel Holzfäller: Er beansprucht geeignete freie Fläche automatisch und könnte selbst Forstwirtschaft betreiben; vorhandene Bäume müssen nicht zwingend eine harte Bauvoraussetzung sein.
- Überschneidende Arbeitsbereiche sollen möglich sein, ohne dass dieselbe Fläche beliebig oft volle Produktion erzeugt.
- Farmen könnten dagegen explizit angelegte Felder benötigen. Ob fehlende Fläche Bau oder nur Produktion einschränkt, ist je Gebäudetyp zu unterscheiden.
- Dies ist **noch nicht implementiert**. Ausführlicher Entwurf: [`../Mechanics/ProductionAreas.md`](../Mechanics/ProductionAreas.md).

## Ideen für spätere Erweiterungen
- **Individuelle Anpassung von Produktionsgebäuden** an lokale Bedingungen oder knappe Ressourcen. Inspiration: flexible Modifikation einzelner Einheiten aus Jurassic World Evolution, aber als möglicherweise komplexeres Wirtschaftssystem. **Langfristige Idee**, kein spezifiziertes Feature.
- Upgrades und individuelle Spezialisierungen einzelner Gebäude sind denkbar.
- Alternative Rezepte könnten interessant werden, sind aber noch nicht beschlossen.
- Eine generelle Pflicht, Rezepte über Forschung freizuschalten, ist derzeit **nicht** geplant.
- Inseln könnten später ihre Wirtschaftsberechnungen möglichst unabhängig ausführen; tatsächliche technische Parallelisierung ist noch offen.

## Grenzen des aktuellen Prototyps
- Ein Gebäude verwendet momentan genau **eine** aktive `ProductionRecipe`-Referenz.
- Kein Transportweg, keine tatsächliche lokale Lagerlogistik, keine Rohstoffvorkommen-/Geländeprüfung.
- Keine endgültige Definition für Produktionsboni, Auslastung, Gebäudemodifikation oder Upgrades.
- Keine ausgearbeitete Workforce-Mechanik.
- Keine Aussage über endgültige Rezepte, Produktionszeiten oder Balancing.

## Schnittstellen
- [`StorageAndLogistics.md`](StorageAndLogistics.md): Entnahme, Zwischenlager, Straßen und Warenfluss.
- `Needs.md`: Einwohner und öffentliche Gebäude verbrauchen langfristig Produktionsgüter.
- [`BuildingPlacement.md`](BuildingPlacement.md): Platzierungsregeln; `Buildings.md` für allgemeine Gebäudedaten ggf. später.
- `Population.md`: Produktion soll nicht zwingend Einwohner auf derselben Insel voraussetzen.

## Offene Fragen
- Lokale versus inselweite Lager und Transportregeln.
- Alternative Rezepte und Umschaltmechanismen.
- Gebäude-Upgrades, Spezialisierung und individuelle Modifikationen.
- Produktionspausen, Effizienz und Ressourcenmangel.
- Rohstoffvorkommen, Gelände und Platzierungsbedingungen.
- Inselweise Simulation und spätere Performance-Optimierung.

# EcoSim – Bevölkerungssystem
**Stand:** 22.10.2026 · **Status:** Entwurf / Testimplementierung

## Ziel
Wohnhäuser beherbergen Einwohner. Die Bevölkerung wächst oder schrumpft schrittweise abhängig von verfügbarer Kapazität und modifizierbaren Ein- und Auszugsgeschwindigkeiten. Die Bevölkerungsverwaltung soll perspektivisch pro Insel funktionieren.

## Bereits implementiert
- `ResidentialBuilding` besitzt `CurrentPopulation`, `MaxPopulation`, einen Tick-Timer und registriert sich beim `PopulationManager`.
- `PopulationManager` verwaltet registrierte Wohnhäuser, summiert deren Einwohner und maximale Kapazität und bietet `CurrentPopulation` an.
- Aktuell berechnet `PopulationManager` eine testweise `GrowthRatePercentage` aus einer einzigen Lagerressource.
- `ResidentialBuilding` verwendet diese Wachstumsrate für testweisen Zuzug.
- Beim Start setzt `ResidentialBuilding` seine Einwohnerzahl testweise auf `MaxPopulation`; dies ist **nicht** das geplante Startverhalten.
- Die derzeitige Wachstumsformel und Verwendung der Gesamtbevölkerung sind ausdrücklich **Prototyp-Code**.

## Bestätigte Designrichtung

### Kapazität und Einwohner
- Die verfügbare Einwohnerkapazität eines Hauses wird langfristig vor allem aus den Erfüllungswerten seiner Bedürfnisse abgeleitet.
- Ein pauschaler Grundwert „10 Plätze + Bedürfnisboni“ ist **nicht** festgelegt; 10 ist aktuell nur ein Testwert.
- **Kapazität ist nicht gleich Einwohnerzahl.**
- Liegt die Einwohnerzahl **unter** der Kapazität, können Einwohner mit einer Einzugsgeschwindigkeit zuziehen.
- Liegt sie **über** der Kapazität, ziehen überschüssige Einwohner mit einer Auszugsgeschwindigkeit aus.
- Bei Gleichstand findet weder Ein- noch Auszug statt.
- Eine Reduzierung der Kapazität führt **nicht** zum sofortigen Löschen von Einwohnern; die Abwanderung erfolgt über Zeit.
- Negative Effekte müssen nicht separat Abwanderung auslösen: Wenn sie die Kapazität senken, entsteht diese durch den Vergleich automatisch.

### Ein- und Auszug
- Einzug und Auszug besitzen **voneinander unabhängige Basiswerte und Zähler/Timer** (beispielsweise jeweils ein Grundintervall von 5 Sekunden; nur Beispiel).
- Beide Richtungen erhalten **eigene Modifikatoren**: Ein Effekt auf den Einzug verändert nicht automatisch den Auszug und umgekehrt.
- Die Benennung und Darstellung von Prozentmodifikatoren (Geschwindigkeit vs. Intervall) wird erst bei der Implementierung festgelegt. Insbesondere soll für Spieler klar sein, ob ein positiver Wert schneller oder langsamer bedeutet.
- Die genaue Berechnung, das Timerverhalten und die Kombination mehrerer Modifikatoren bleiben offen.

### Inselbezogene Verwaltung
- Langfristig ist **ein Bevölkerungsmanagement pro Insel** vorgesehen. Jede Insel besitzt ihre eigene Bevölkerung und den zuständigen `PopulationManager`. Inseln können wirtschaftlich eigenständig funktionieren und später über Handelsrouten verbunden werden.
- Wohnhäuser melden sich beim zuständigen Controller/Manager an und ab.
- Der Manager kennt die Einwohnerzahlen und stellt dem NeedsController die für die Verbrauchsberechnung nötigen Daten zur Verfügung.
- Die bestehende Singleton-Struktur ist ein Prototyp; sie muss bei mehreren Inseln gegebenenfalls angepasst werden.
- Nicht jedes Haus muss alle Ressourcenbedürfnisse in jedem Tick selbst berechnen.

### Bevölkerungsstufen
- Mehrere Stufen (T1, T2, …) sind **geplant, aber noch nicht umgesetzt**.
- Für den Ressourcenverbrauch sollen die Einwohner **pro Stufe** gezählt werden.
- Verschiedene Stufen dürfen dieselbe Ressource benötigen.
- Bedürfnisse werden pro Insel und Stufe dauerhaft freigeschaltet, sobald die Bedingung einmal erfüllt ist.
- Noch **offen**: Welche Bedürfnisse beim Aufstieg erhalten bleiben; automatische oder manuelle Aufstiege; Aufstiegsbedingungen.
- **Idee, nicht beschlossen:** Pflichtbedürfnisse und optionale Bedürfnisse für den Aufstieg.
- Der Aufstieg soll nicht versehentlich dazu führen, dass ein Haus sofort seine gesamte mögliche Bevölkerung verliert. Die genaue Übergangsregel ist offen.

### Workforce
- Eine verpflichtende lokale Workforce ist **nicht beschlossen** und derzeit **nicht vorgesehen**.
- Wichtiges Designziel: Produktionsinseln sollen möglicherweise ohne eigene Wohnbevölkerung funktionieren.
- Workforce bleibt als mögliche spätere Mechanik interessant, ist aber kein Fundament der aktuellen Planung.

## Zusammenarbeit mit anderen Systemen
- `Needs.md`: Erfüllungswerte, Kapazitätsbeiträge und Modifikatoren.
- `Production.md`: Wirtschaft kann auch auf Inseln ohne Wohnhäuser stattfinden.
- `StorageAndLogistics.md` (später): Inselversorgung, Transport und Handel.

## Offene Fragen
- Wie Kapazitätsbeiträge gerundet werden.
- Wie Ein-/Auszugsgeschwindigkeiten zusammengesetzt werden.
- Wie mehrere Stufen pro Haus verwaltet werden.
- Welche Bedingungen einen Stufenaufstieg auslösen.
- Ob Aufstieg manuell, automatisch oder beides sein kann.
- Wie lokale öffentliche Dienstleistungen einzelne Häuser beeinflussen.
- Wie die Inselmanager später technisch miteinander interagieren.

## Nächste Umsetzungsschritte (nicht verbindlich)
1. Die testweise Wachstumsrate langfristig durch Ein- und Auszugsgeschwindigkeiten ersetzen.
2. Hauskapazität aus Bedürfniseffekten statt aus Testwerten beziehen.
3. Später Bevölkerungszählung pro Stufe ermöglichen.
4. Erst bei Bedarf mehrere Inselinstanzen statt eines globalen Managers unterstützen.

# EcoSim – Bedürfnissystem
**Stand:** 22.10.2026 · **Status:** Entwurf / teilweise implementiert

> Dieses Dokument trennt bewusst implementierten Code, besprochene Designentscheidungen und offene Ideen. Beispielwerte sind keine Balancing-Vorgaben.

## Ziel
Einzelne Bedürfnisse beeinflussen die verfügbare Einwohnerkapazität und weitere Spielsysteme. Ressourcenbedürfnisse werden über die Inselwirtschaft gedeckt; öffentliche Dienstleistungen wirken lokal auf Wohnhäuser.

## Bereits implementiert
- `PopulationNeed` ist ein `ScriptableObject` mit einer Liste von `NeedResourceData`.
- `NeedResourceData` enthält `ResourceType`, `AmountPerMinute`, `PopulationPerUnit` und `RequiredPopulationToUnlock`.
- `PopulationNeedsController` erzeugt für jeden Ressourceneintrag einen `NeedState`.
- `NeedState` speichert aktuell die Ressourcendefinition, `AccumulatedNeed` und `Unlocked`.
- Der Controller prüft Freischaltungen und entnimmt Ressourcen in Intervallen (`updateInterval`, derzeit 5 Sekunden) aus `StorageManager.GlobalStorage`.
- `CalculateSupplyRatio` und die eigentliche Erfüllungsberechnung sind noch nicht umgesetzt. `fulfillment` ist in `NeedState` als Zukunftskommentar vorgesehen.
- Der derzeitige Verbrauch verwendet die **gesamte** Bevölkerung. Das ist ein bewusster Teststand für nur eine Bevölkerungsstufe, keine endgültige Regel.
- Die doppelte Tick-Registrierung ist laut aktuellem Projektstand im `TickController` abgesichert.

## Designentscheidungen

### Einzelne Bedürfnisse
- Jede benötigte Ressource wird derzeit als **eigenes Bedürfnis** betrachtet. Fisch und Holz erfüllen nicht automatisch austauschbar eine gemeinsame Kategorie „Nahrung“.
- **Offen:** Ob übergeordnete Bedürfnisgruppen eingeführt werden, etwa für die UI (auf- und zuklappbare Kategorien) oder später auch als Spielmechanik. Dies soll im Zusammenhang mit Bevölkerungsstufen weiter überlegt werden.
- Jedes Bedürfnis besitzt langfristig einen eigenen Erfüllungswert von **0 bis 1**.
- Die Erfüllung startet bei 0 und nähert sich über Zeit dem Versorgungsgrad an. Sie springt nicht sofort auf den neuen Wert.
- Wie schnell die Annäherung erfolgt und wie genau der Versorgungsgrad über Verbrauchsintervalle gemessen wird, ist noch offen.
- Kleine Bruchteile des Verbrauchs werden akkumuliert; eine Periode ohne ganzzahlige Entnahme darf später nicht fälschlich als vollständige Unterversorgung gelten.

### Effekte
- Ein Bedürfnis kann **mehrere unabhängig konfigurierbare Effekte** besitzen.
- Beispiele: zusätzliche mögliche Einwohner, Steuern, Forschung, Zufriedenheit, Brandsicherheit, Ein- oder Auszugsgeschwindigkeit.
- Effekte können positiv, negativ oder gemischt sein und von der Erfüllung abhängen.
- Beispiel: Ein Bedürfnis könnte bei 0 % einen Malus, bei 50 % einen neutralen und bei 100 % einen positiven Effekt haben. **Nur Konzeptbeispiel.**
- Effekte dürfen bei wiederholter Aktualisierung nicht unendlich aufaddiert werden.
- Ob Effekte als eigene `ScriptableObject`-Typen, über Interfaces oder anders umgesetzt werden, ist offen.

### Einwohnerkapazität
- Die **verfügbare maximale Einwohnerzahl** eines Wohnhauses ergibt sich aus den Kapazitätsbeiträgen seiner Bedürfnisse und gegebenenfalls späteren weiteren Modifikatoren.
- Es ist **nicht** beschlossen, einen festen Grundwert von 10 plus Bedürfnisboni zu verwenden. Die derzeitigen 10 Plätze sind lediglich ein Testwert.
- Rechenbeispiel: Fisch maximal +4, Holz +2, Stein +4 → maximal 10. Bei 75 % / 100 % / 50 % Erfüllung ergeben sich rechnerisch 3 + 2 + 2 = 7 Plätze.
- Rundungsregeln und mögliche zusätzliche Kapazitätsquellen bleiben offen.
- Tatsächliche Einwohnerzahl und verfügbare Kapazität sind verschiedene Größen; Ein- und Auszug erfolgen über Zeit (siehe `Population.md`).

### Freischaltungen und Bevölkerungsstufen
- Der Ressourcenverbrauch wird **zentral pro Insel** berechnet. Für ein bestimmtes Bedürfnis zählen dabei die Einwohner der Bevölkerungsstufen, für die es vorgesehen und freigeschaltet ist. Innerhalb einer solchen Stufe gilt das Ressourcenbedürfnis grundsätzlich für alle zugehörigen Einwohner; es hängt nicht vom Standort einzelner Häuser ab.
- Benötigt nur T1 Holz, zählen nur T1-Einwohner. Benötigen T1 und T2 Holz, zählen beide mit ihren gegebenenfalls unterschiedlichen Bedarfswerten.
- Ein einmal für eine Bevölkerungsstufe auf einer Insel freigeschaltetes Bedürfnis **bleibt dort freigeschaltet**, selbst wenn die Bevölkerung später sinkt.
- Freischaltungen sind vorläufig **inselspezifisch**, nicht global.
- Verschiedene Bevölkerungsstufen können dieselbe Ressource mit getrennten `NeedState`-Instanzen benötigen.
- Ob und wie knappe Ressourcen zwischen Stufen priorisiert werden, ist offen.
- Ob höhere Stufen alle bisherigen Bedürfnisse behalten, einzelne ersetzen oder ein hybrides Modell nutzen, ist offen.

### Öffentliche Dienstleistungen
- Öffentliche Gebäude (z. B. Badehaus, Kirche, Marktplatz) versorgen Wohnhäuser **lokal**; Produktionsgebäude müssen dafür nicht neben den Wohnhäusern stehen.
- **Aktuelle Designrichtung:** Radiusversorgung und straßenbasierte Versorgung liefern **additive Beiträge**. Ob ein gemeinsamer 100-%-Deckel gilt oder getrennte Wirkungen auch höhere kombinierte Werte erlauben, ist **offen** (siehe `PublicServices.md`).
- Die Straßenversorgung könnte mit wachsender Weglänge abnehmen. Die Radiusversorgung soll auch weniger optimale Straßenführungen ermöglichen.
- Gewichte, Erreichbarkeitsregeln und die genaue Integration in das Fulfillment sind **nicht entschieden**.
- Details, Beispiele und offene Fragen stehen in [`../Mechanics/PublicServices.md`](../Mechanics/PublicServices.md).

## Architektur – derzeit und perspektivisch
`ResidentialBuilding` → `PopulationManager` (Einwohnerzahlen) → `PopulationNeedsController` (Verbrauch, Versorgung, Erfüllung) → `StorageManager` (Ressourcen).

Perspektivisch braucht die Bedarfsberechnung Einwohnerzahlen **pro Stufe**. `NeedState` beziehungsweise sein Kontext muss erkennen lassen, welcher Stufe ein Bedarf zugeordnet ist. Es ist nicht erforderlich, schon jetzt einen separaten NeedsController pro Stufe zu bauen.

Ressourcenbedürfnisse können zentral pro Insel berechnet werden. Öffentliche Dienstleistungen benötigen später zusätzlich eine **hausbezogene** Reichweitenprüfung.

## Offene Designfragen
- Genaue zeitliche Erfüllungskurve und Auswertung bei kleinen Verbrauchsmengen.
- Effektdefinitionen und -kurven, Aggregation und Rundung.
- Versorgungsknappheit zwischen Stufen und Häusern.
- Verbrauchs- und Freischaltregeln bei mehreren Bevölkerungsstufen.
- Kumulative, stufenspezifische oder hybride Bedürfnisse.
- Mögliche übergeordnete Bedürfnisgruppen: nur UI-/Organisationshilfe oder auch spielmechanisch relevant?
- Prozentanteile von Radius und Straße; Reichweitenberechnung (siehe `PublicServices.md`).
- Verbrauch und Leistungssteigerung öffentlicher Gebäude.
- Bedingungen für Bevölkerungsaufstiege (Pflicht- und optionale Bedürfnisse sind eine **Idee**).

## Inspiration
- **Anno 1404:** Zufriedenheit als Einfluss auf Zuzug; lokale Gebäudeversorgung.
- **Anno 1800:** Einzelne Bedürfnisse erschließen Einwohnerplätze; Straßenreichweite.
- **Anno 117:** Bedürfnisse können vielfältige wirtschaftliche und gesellschaftliche Effekte haben.

## Nächste Umsetzungsschritte (nicht verbindlich)
1. `NeedState` um Versorgung/Erfüllung ergänzen.
2. Tatsächlich benötigte und tatsächlich entnommene Mengen sauber erfassen.
3. Erfüllung über Zeit verändern.
4. Bedürfnis-Effekte zunächst für einen einfachen Fall anbinden.
5. Bei Einführung mehrerer Stufen Verbrauch und Freischaltungen nach Stufe aufteilen.

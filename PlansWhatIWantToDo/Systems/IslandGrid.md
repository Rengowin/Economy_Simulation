# EcoSim – Insel-Grid und Spielwelt
**Stand:** 29.10.2026 · **Status:** Designentwurf, nicht als fertiges Grid implementiert

## Ziel
Ein quadratisches Bau-Grid für Gebäude, Straßen, Produktionsflächen und gegebenenfalls Küsten-/Hafenfelder. Die Inseln liegen in einer gemeinsamen Spielwelt; die Navigationsanforderungen von Transportmitteln zwischen Inseln sollen davon unabhängig planbar bleiben.

## Bevorzugte Richtung
- **Quadratisches statt Hex-Grid** für das künftige Anno-ähnliche Bausystem.
- **Eigenes lokales Bau-Grid pro Insel** ist derzeit bevorzugt; die Inseln teilen sich eine Spielwelt und können über gemeinsame Weltkoordinaten verortet werden.
- Zwischen den Inseln soll später ein Transportmittel verkehren. **Schiffe und Züge sind mögliche Alternativen**; zunächst ist höchstens eines vorgesehen. Beides gleichzeitig bleibt prinzipiell möglich, ist aber kein beschlossener Umfang.
- Für die Navigation zwischen Inseln kann ein **separates System** dienen, etwa ein Navigationsgrid oder Graph. Das ist noch keine technische Festlegung. Schienen könnten gegebenenfalls auf dem Bau-Grid und über Inselgrenzen hinaus verlaufen.
- **Keine zusätzlichen Regionen geplant.** Eine weitere Region wäre nur dann sinnvoll, wenn sie sich spielmechanisch deutlich unterscheidet; Beispiel aus der Diskussion: Wüstenflächen, die erst fruchtbar gemacht werden müssen. Das Beispiel ist **kein geplantes Feature**.

## Gelände und Höhen
- Inseln dürfen Hügel, Hänge, Klippen und Wasserbereiche enthalten.
- **Leichte Neigungen sollen das Bauen normalerweise nicht verhindern.** Deutliche Geländekanten/Klippen können Bauhindernisse sein.
- Höhenwerte als `float` sind eine mögliche technische Idee; `0` könnte den Meeresspiegel darstellen, negative Werte liegen darunter. Ein Schwellenwert wie `0.5f` war **nur ein spontanes Beispiel**.
- Ob Höhe pro Grid-Feld, über Eckpunkte oder über eine separate Geländeoberfläche abgebildet wird, ist offen. Auch die sichtbare Anpassung von Gebäuden an Hänge ist offen.
- Bestimmte Produktionen könnten von Hanglage profitieren (z. B. Weinbau); dies ist eine **optionale** gebäudespezifische Wirkung, keine generelle Pflicht.
- **Aufschüttung/Landgewinnung:** interessante Möglichkeit, weder zugesagt noch ausgeschlossen.

## Küste und Häfen
- Hafen- oder Küstenfelder könnten eine Verbindung zwischen Insel-Grid und späterem Inseltransport herstellen.
- Genaue Küsten-, Wasser- und Hafenplatzierungsregeln sind noch offen.

## Abgrenzung
- [`BuildingPlacement.md`](BuildingPlacement.md): Welche Flächen Gebäude belegen dürfen und welche Regeln gelten.
- [`StorageAndLogistics.md`](StorageAndLogistics.md): Straßennetz, Warenhäuser, Warenfluss und Transport.
- [`../Mechanics/ProductionAreas.md`](../Mechanics/ProductionAreas.md): Flächenabhängige Produktionsleistung.

## Offene Fragen
- Insel-Grid-Datenmodell, Ursprung und Koordinatentransformation.
- Definition von bebaubarem Gelände, Wasser und Klippen.
- Geländeänderungen, Höhenprüfung und Gebäudevisualisierung.
- Schiffs- oder Zugnavigation und Verbindung zu Hafen-/Übergangspunkten.

# EcoSim – Öffentliche Dienstleistungen
**Stand:** 29.10.2026 · **Status:** Designkonzept, nicht implementiert

## Ziel
Öffentliche Gebäude wie Badehaus, Kirche oder Marktplatz sollen Wohnhäuser lokal versorgen. Das System soll sowohl funktionale Straßennetze als auch freiere, optisch gestaltete Siedlungen unterstützen.

## Aktuelle Designrichtung
- **Zwei ergänzende Versorgungswege:** direkter Wirkungsradius und Straßenverbindung.
- **Additive Kombination bevorzugt:** Radius- und Straßenbeiträge sollen sich ergänzen. **Offen ist, ob ein gemeinsamer Erfüllungswert bei 100 % gedeckelt wird oder getrennte Beiträge/Wirkungen auch rechnerische Werte über 100 % (z. B. 200 % oder 300 % in früheren Gedankenexperimenten) ermöglichen.**
- **Straßenanteil möglicherweise entfernungsabhängig:** nahe am öffentlichen Gebäude volle Wirkung, entlang längerer Straßenwege abnehmende Wirkung, jenseits der Reichweite kein Straßenbeitrag.
- **Radiusanteil unabhängig von der Straßenweglänge:** Ein Haus **innerhalb des Radius** soll auch dann den Radiusbeitrag erhalten, wenn der Straßenweg so lang ist, dass sein **Straßenbonus 0** beträgt; eine grundsätzlich vorhandene Siedlungsanbindung ist davon getrennt zu betrachten. Eine mögliche grundlegende Netzanbindung als Voraussetzung ist davon zu unterscheiden.
- Die Gewichte und Kurven sind **nicht festgelegt**. Frühere Beispiele wie 33 % Radius + 67 % Straße oder 100/200/300 % waren Überlegungen, **keine Vorgaben**. Weder eine Deckelung bei 100 % noch ein darüber hinausgehender kombinierter Wirkungswert ist derzeit beschlossen.
- Produktionsgebäude wie Fischer decken Warenbedürfnisse über die Wirtschaft; sie müssen dafür nicht in der Nähe der Wohnhäuser stehen.

## Mögliche technische Ansätze (nicht entschieden)
- Gebäude könnten sich an benachbarten Straßensegmenten registrieren, beispielsweise über Collider oder Grid-Nachbarschaft.
- Ein Straßennetz könnte die Verbindungen zwischen Gebäuden verwalten und die Dienstleistungsreichweite entlang verbundener Straßen bestimmen.
- Eine Radiusprüfung könnte Wohnhäuser direkt erfassen. Debug-Gizmos (Kreis/Sphäre und farbige Straßenabschnitte) dienen nur der Visualisierung.
- Ein Anschluss an ein Siedlungszentrum (z. B. Kontor oder Markt) könnte als separate Grundvoraussetzung gelten; die genaue Regel ist offen.

## Optionale Erweiterungen
- Öffentliche Gebäude könnten Waren verbrauchen, um Wirkung oder Reichweite zu verbessern (z. B. Badehaus mit Wassereimern). Nur Idee.
- Ob Radiusversorgung allein für einen Bevölkerungsaufstieg ausreichen soll, ist offen; die gestalterische Freiheit ist dabei ein wichtiges Ziel.

## Offene Fragen
- Höhe und Verhältnis von Radius- und Straßenbeitrag; gemeinsamer 100-%-Deckel oder getrennte Wirkungen/über 100 % hinausgehende Kombination.
- Straßenreichweite, Distanzmaß und Abfallkurve.
- Bedeutung der allgemeinen Siedlungsanbindung für Radiusversorgung.
- Überlappung mehrerer öffentlicher Gebäude und deren Zusammenwirken.
- Integration lokaler Dienstleistungserfüllung in das allgemeine `NeedState`-/Fulfillment-System.
- Optionaler Ressourcenverbrauch und zusätzliche Gebäudeeffekte.

## Schnittstellen
- [`../Systems/Needs.md`](../Systems/Needs.md): Fulfillment und Bedürfniseffekte.
- [`../Systems/Population.md`](../Systems/Population.md): Wohnhäuser, Kapazität und Aufstieg.
- Zukünftiges Straßen-/Gebäudesystem: Netzanbindung und Reichweiten.

- [`../Systems/BuildingPlacement.md`](../Systems/BuildingPlacement.md): Allgemeine Anschlussregeln.

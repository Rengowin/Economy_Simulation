# EcoSim – Gebäudeplatzierung
**Stand:** 29.10.2026 · **Status:** Designentwurf; Regeln noch nicht als vollständig implementiert dokumentiert

## Ziel
Gebäude sollen auf einem quadratischen Insel-Grid platziert werden. Dabei sind **Platzierbarkeit**, **Produktionsfähigkeit** und **Logistikanbindung** getrennte Fragen.

## Grundflächen und Drehung
- Gebäude besitzen **unterschiedliche Grundflächen**, z. B. 3×4, 3×3 oder andere passende Abmessungen.
- **Für den Anfang rechteckige Grundflächen** und Drehungen in **90°-Schritten** (0°, 90°, 180°, 270°).
- **45°-Drehungen und dreieckige Rasterunterteilungen** sind aktuell nicht vorgesehen.
- **Unregelmäßige Belegungsflächen** (z. B. L-Formen) wären eine interessante spätere Erweiterung, aber keine MVP-Anforderung. Eine Belegungsmaske ist eine mögliche Umsetzung, noch keine festgelegte Datenstruktur.
- Belegte Felder und Überschneidungen sollen bei der Platzierung geprüft werden; Details der Datenhaltung bleiben offen.

## Gelände und Standort
- **Leicht unebenes oder geneigtes Gelände soll im Regelfall bebaubar bleiben**, ähnlich dem großzügigen Platzierungsgefühl klassischer Anno-Inseln.
- Größere Höhenunterschiede/Klippen können eine Platzierung verhindern. Konkrete Grenzwerte und Prüfverfahren sind nicht beschlossen.
- Sichtbare Fundamente, Anpassung an Hänge oder Glättung des Geländes sind offen.
- Gebäudespezifische Standortbedingungen sind möglich (z. B. Minen an Vorkommen, Hafen an Küste). Ob ein fehlendes Produktionsgebiet den Bau oder nur die Produktion einschränkt, hängt gegebenenfalls vom Gebäudetyp ab.
- Produktionsflächen und Wirkungsgrade werden in [`../Mechanics/ProductionAreas.md`](../Mechanics/ProductionAreas.md) beschrieben.

## Straßen und Anschlüsse
- **Produktionsgebäude sollen für den Warenfluss eine gültige Verbindung zu einem Warenhaus/Kontor oder möglicherweise einem anderen Abnehmer benötigen.**
- Ob die fehlende Verbindung bereits **den Bau verhindert** oder lediglich **den Warenabtransport beziehungsweise die Produktion einschränkt**, ist offen.
- **Wohnhäuser:** Eine Anbindung an die Siedlungsinfrastruktur ist als Richtung angedacht; ob diese über Kontor, Warenhaus oder einen Marktplatz/ein bestimmtes öffentliches Gebäude definiert wird, ist offen.
- **Öffentliche Gebäude:** Ihre Radius- und Straßenwirkung auf Bedürfnisse ist von der grundsätzlichen Siedlungsanbindung zu unterscheiden; siehe [`../Mechanics/PublicServices.md`](../Mechanics/PublicServices.md).
- Eine Verbindung kann grundsätzlich über längere, verschlungene Straßenwege bestehen; für lokale Dienstleistungsboni kann die Weglänge trotzdem relevant sein.

## Wichtige Unterscheidung
1. **Darf ich hier bauen?** (Grid-Belegung, Gelände, mögliche Standortvoraussetzungen)
2. **Kann das Gebäude produzieren/versorgen?** (Produktionsfläche, Inputs, lokale Bedingungen)
3. **Kann es Waren bewegen?** (Straßennetz, Abnehmer, Zwischenlager, Transport)

## Technische Ideen – noch nicht entschieden
- Collider oder Nachbarschaftsprüfungen könnten Straßenanschlüsse erkennen und Gebäude bei Straßensegmenten registrieren.
- Eine spätere Belegungsmaske könnte unregelmäßige Gebäudeformen unterstützen.
- `BuildingData` als Datenquelle für Gebäudeabmessungen und Baukosten ist eine naheliegende Schnittstelle; konkrete Struktur erst beim Implementieren festlegen.

## Offene Fragen
- Welche Verbindungen sind zwingende Bauvoraussetzung und welche nur Betriebsbedingung?
- Siedlungszentrum/Anschlussregeln für Wohnhäuser.
- Straßenanschlusspunkte und Prüfung zusammenhängender Netze.
- Küsten-, Rohstoff- und Hangregeln je Gebäudetyp.
- Unregelmäßige Grundflächen und deren Rotation.

## Verweise
- [`IslandGrid.md`](IslandGrid.md)
- [`StorageAndLogistics.md`](StorageAndLogistics.md)
- [`../Mechanics/ProductionAreas.md`](../Mechanics/ProductionAreas.md)
- [`../Mechanics/PublicServices.md`](../Mechanics/PublicServices.md)

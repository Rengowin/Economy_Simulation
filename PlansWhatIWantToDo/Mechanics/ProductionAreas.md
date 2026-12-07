# EcoSim – Produktionsflächen und Arbeitsbereiche
**Stand:** 27.10.2026 · **Status:** Designkonzept, nicht implementiert

## Ziel
Bestimmte Produktionsgebäude sollen abhängig von nutzbarer Fläche, Arbeitsbereichen oder lokalen Vorkommen unterschiedlich gut arbeiten. Nicht jede Voraussetzung muss eine harte Platzierungssperre sein.

## Holzfäller – bisherige Designrichtung
- Ein Holzfäller könnte einen Arbeitsradius besitzen und **automatisch nutzbare Fläche beanspruchen**, ähnlich der Forstwirtschaft in Anno.
- Entscheidend ist zunächst eher **verfügbare freie Fläche beziehungsweise deren Produktionspotenzial** als eine starre Mindestzahl bereits vorhandener Bäume.
- Eigene Aufforstung/Forstwirtschaft ist denkbar. Ob Bäume tatsächlich wachsen, geerntet oder nur als Flächenwert modelliert werden, ist offen.
- Mehr nutzbare Fläche könnte höhere Produktionsleistung ermöglichen, bis zu einem Maximum.
- Gebäude oder andere Nutzungen könnten die verfügbare Fläche einschränken.

## Überlappende Arbeitsbereiche
- Überlappungen sollen **erlaubt** sein; Gebäude sollen sich nicht einfach vollständig gegenseitig blockieren.
- Gemeinsame Fläche soll **nicht von jedem Gebäude unabhängig mit voller Leistung gezählt** werden. Stattdessen wird ihr Produktionspotenzial auf beteiligte Gebäude verteilt.
- **Illustration, keine Formel:** Reichen zehn Flächeneinheiten für einen Holzfäller mit 100 % Leistung, könnten zwei Holzfäller mit ausschließlich diesen gemeinsamen zehn Einheiten jeweils ungefähr 50 % erreichen. Zusammen entsteht dadurch nicht automatisch mehr Produktion als bei einem Holzfäller.
- Ein pauschaler Bonus wie 70 % für jedes zusätzliche Gebäude wäre problematisch, wenn beliebig viele Gebäude dieselbe Fläche mehrfach ausnutzen könnten.
- Hat ein Holzfäller zusätzlich eigene, nicht überlappende Fläche, könnte seine Leistung entsprechend höher sein.
- Ob die Fläche eine feste Gesamtproduktion begrenzt oder primär einen Effizienzfaktor pro Gebäude bestimmt, ist **offen**. Auch Upgrades und Produktionsgeschwindigkeiten können davon abhängen.

## Weitere Gebäudetypen
- **Farmen:** könnten eigens platzierte Felder als Arbeitsfläche benötigen, im Gegensatz zur automatisch beanspruchten Fläche eines Holzfällers.
- **Rohstoffgebäude/Bergwerke:** könnten an bestimmte Vorkommen oder Geländetypen gebunden sein.
- Zu unterscheiden sind **Platzierungsvoraussetzungen** (Darf das Gebäude hier gebaut werden?) und **Produktionsvoraussetzungen bzw. Leistungsfaktoren** (Wie gut arbeitet es nach dem Bau?).
- Es ist **nicht entschieden**, ob jedes Gebäude diese Mechanik verwendet.

## Offene Fragen
- Definition nutzbarer Fläche: Grid-Zellen, Bäume, Gelände, Ressourcen oder Kombination.
- Verteilungsverfahren bei überlappenden Radien, insbesondere bei drei oder mehr Gebäuden und teilweise exklusiven Flächen.
- Aktualisierung bei Bau, Abriss, Aufforstung oder Geländeänderungen.
- Maximale Fläche je Gebäude, Wirkungsradius und mögliche Upgrades.
- Einfluss von Zwischenlagern, Produktionszyklen und Transport auf die effektive Leistung.
- Explizite Felder für Farmen: Platzierung, Anzahl, Zuordnung und Produktionswirkung.
- Technische Erkennung und Registrierung (Collider, Grid, andere Ansätze).

## Schnittstellen
- [`../Systems/Production.md`](../Systems/Production.md): Rezepte, Produktionszyklen und Effizienz.
- Zukünftiges `Buildings.md`: Platzierung und Baubedingungen.
- Zukünftiges `StorageAndLogistics.md`: Zwischenlager und Warenfluss.

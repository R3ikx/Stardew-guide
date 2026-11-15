# Game-Design-Dokument (Entwurf v0.1)

Arbeitstitel: **Arena Clash** (Platzhalter)
Plattform: Mobile (Android zuerst), Engine: Unity 6 LTS mit URP

## 1. Kurzbeschreibung

Ein mobiles 5v5-Arena-Spiel aus der Third-Person-Ansicht. Zwei Teams kämpfen mit Champions auf einer kompakten Arena um Kontrollpunkte und zerstören am Ende den gegnerischen Kern. Ein Match dauert 8 bis 12 Minuten. Der Start ist Solo gegen Bots mit einstellbarer Schwierigkeit.

## 2. Spielziel (Variante C: Hybrid)

1. **Phase 1, Erobern:** Drei Kontrollpunkte (links, Mitte, rechts). Wer einen Punkt hält, sammelt Teampunkte (Tick alle Sekunde) und erhält Boni.
2. **Phase 2, Zerstören:** Erreicht ein Team 100 Punkte oder hält es alle 3 Punkte für 20 Sekunden, wird der gegnerische **Kern verwundbar**. Dieses Team muss ihn zerstören.
3. **Sudden Death:** Nach 12 Minuten wird der Kern beider Teams verwundbar. Wer zuerst zerstört wird, verliert.

### Boni durch gehaltene Punkte
- Seitenpunkt: stärkere Minions der eigenen Welle.
- Mittelpunkt: schnellerer XP-Gewinn für das Team.
- Alle drei Punkte: Schild für den eigenen Kern.

## 3. Arena

- Eine kompakte Fläche, ungefähr 60 x 40 Einheiten, symmetrisch.
- Zwei Basen (je ein Kern und ein Spawnpunkt mit Heilzone).
- Drei Kontrollpunkte in einer Linie zwischen den Basen.
- Deckung und Engstellen, damit Fähigkeiten taktisch genutzt werden.
- Kein Jungle, keine neutralen Monster.

## 4. Minions

- Welle alle 30 Sekunden, je 3 Nahkampf- und 1 Fernkampf-Minion pro Team.
- Sie laufen zum nächsten gegnerischen Kontrollpunkt und greifen ihn an.
- Sie geben dem Team XP, wenn sie getötet werden.

## 5. Champions

### Werte pro Champion
Leben, Rüstung, Magieresistenz, Angriffsschaden, Reichweite, Lauftempo, Fähigkeitsstärke.

### Fähigkeiten (alle 10 Champions)
- **Basisangriff** (automatisches Zielen auf den nächsten Gegner)
- **Fähigkeit 1 bis 3**
- **Ultimate** (ab Level 4 freigeschaltet, lange Abklingzeit)

### Rollen und Platzhalter-Champions
| # | Rolle | Platzhalter | Kurzidee |
|---|---|---|---|
| 1 | Tank | Bollwerk | Provoziert, Schild, Bodenstoß |
| 2 | Tank | Fels | Hält Punkte, Zonenkontrolle |
| 3 | Kämpfer | Klinge | Dash, Wirbel, Ult: Zielgebiet-Sprung |
| 4 | Kämpfer | Hammer | Betäubung, Flächenschaden |
| 5 | Magier | Funke | Fernkampf, Flächenschaden |
| 6 | Magier | Frost | Verlangsamung, Wand, Ult: Eissturm |
| 7 | Schütze | Falke | Hohe Reichweite, Rückstoß-Falle |
| 8 | Schütze | Salve | Dauerschaden, Ult: Raketenschauer |
| 9 | Assassine | Schatten | Unsichtbarkeit, Backstab |
| 10 | Supporter | Licht | Heilung, Schild, Wiederbelebung als Ult |

(Namen, Optik und Setting sind noch offen.)

## 6. Progression im Match (Upgrade-System)

- Kein Shop, kein Gold.
- Es gibt 8 Level-ups pro Match, ausgelöst durch XP aus Minions, Kills und Kontrollpunkten.
- Bei jedem Level-up wählt der Spieler **1 von 3 Upgrades**.
- Upgrade-Kategorien: Angriff, Verteidigung, Fähigkeiten (z. B. -15 % Abklingzeit), Bewegung, Spezial (verändert eine Fähigkeit).
- Upgrades gelten nur für das aktuelle Match.

## 7. Steuerung (Mobile)

- **Links:** Virtueller Joystick (Bewegung).
- **Rechts:** Angriffsknopf plus 4 Fähigkeiten-Buttons.
- Fähigkeiten: Antippen für Autoziel, ziehen für gezieltes Ausrichten.
- Auto-Targeting wählt den nächsten Gegner; ein Tippen auf einen Gegner wechselt das Ziel.

## 8. Bots

### Verhalten (State Machine)
Angreifen, Fliehen, Punkt erobern, Verteidigen, Upgrade wählen.

### Schwierigkeit
| Stufe | Reaktionszeit | Zielgenauigkeit | Fähigkeitsnutzung | Upgrade-Wahl |
|---|---|---|---|---|
| Leicht | 0,8 s | niedrig | selten, unkoordiniert | zufällig |
| Normal | 0,4 s | mittel | situativ | solide |
| Schwer | 0,15 s | hoch | Combos, Ultimates gezielt | optimiert |

Der Spieler stellt die Schwierigkeit vor dem Match ein. Später sind getrennte Einstellungen für die eigenen Teammitglieder und die Gegner denkbar.

## 9. Technik

- Unity 6 LTS, Universal Render Pipeline, Input System, NavMesh.
- Champions als ScriptableObjects (Werte plus Fähigkeiten-Referenzen).
- Bots über State Machine, später optional Behavior Trees.
- Ziel: 60 FPS auf Mittelklasse-Geräten, 10 Einheiten plus Minions gleichzeitig.
- Multiplayer: vorerst nicht, die Architektur wird aber so angelegt, dass Spielzustand und Eingabe getrennt sind.

## 10. Prototyp-Plan

1. Prototyp 1: Ein Champion, Joystick, 4 Fähigkeiten, leere Arena.
2. Prototyp 2: Minion-Wellen, 3 Kontrollpunkte, Kern.
3. Prototyp 3: Ein Bot-Gegner und das Upgrade-System.
4. Danach: 10 Champions, Bot-Schwierigkeiten, Menüs, Balancing.

## 11. Offene Punkte

- Setting und Art-Style (z. B. nordisch, Sci-Fi, Fantasy)
- Alleinstellungsmerkmal über die Hybrid-Mechanik hinaus (Arena-Events, Fähigkeiten-Combos)
- Namen, Hintergrundgeschichte und Fähigkeiten der Champions im Detail
- Monetarisierung (vorerst ausgelassen)

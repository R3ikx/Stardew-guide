# Arena Clash (Unity-Projekt)

Prototyp 1: ein Champion, Joystick, 4 Fähigkeiten. Design: `../../docs/game-design.md`.

## Einrichtung

Das Repo enthält `Assets/` (Skripte, Struktur). Die Unity-Projektdateien erzeugt Unity selbst:

1. Unity Hub öffnen und ein neues Projekt **Unity 6 LTS, Template "Universal 3D (URP)"** anlegen, z. B. unter `unity/ArenaClash-Temp`.
2. Den Inhalt von `Assets/` aus diesem Ordner in das neue Projekt kopieren
   (oder: neues Projekt in diesem Ordner anlegen, `Assets/Scripts` bleibt erhalten).
3. Prüfen, dass `Packages/manifest.json` und `ProjectSettings/` ins Repo committet werden.

## Szene für Prototyp 1 aufbauen

1. Boden (Plane) und eine Kapsel als **Champion**: `CharacterController`, `Health`, `ChampionController`.
2. Einige Kapseln als Trainingsziele mit `Health` und Collider.
3. Projektil-Prefab: Kugel mit Collider (Is Trigger), `Rigidbody`, `Projectile`.
4. ScriptableObjects anlegen (Rechtsklick, `ArenaClash > Ability` / `Champion`):
   Basisangriff (Projectile), Fähigkeit 1 (Projectile), 2 (Dash), 3 (AreaAroundSelf), 4 (Ultimate, AreaAroundSelf).
5. UI: Canvas mit linkem Panel (`VirtualJoystick`) und 4 Buttons (`AbilityButton`, Slots 0 bis 3).
6. Kamera schräg von oben (Third-Person-Optik), folgt dem Champion.
7. Build-Ziel Android einstellen und auf dem Handy testen.

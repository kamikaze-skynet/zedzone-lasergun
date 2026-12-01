# Changelog

## 1.1.1 (2026-12-01)
- Loot fix: the game builds its table of items that lie on room floors before Workshop items are added, so modded
  items could never spawn on floors. The mod now rebuilds that table once all mods are loaded (and when the mod list
  changes), so these items drop on floors again. The log shows the new table size and each item's chance per roll.


## 1.1.0 (2026-11-17)
- New Laser Battery Pack: a rechargeable battery with 2000 energy, about 50 shots. The rifle uses battery feeding:
  R swaps a pack in, firing drains it, the game's chargers refill it. Game batteries also fit (fewer shots).
- New rifle and battery pack art. Laser Charge is retired (hidden) but still loads for old saves.
- Fire rate is now about 300 shots a minute ([Laser] FireRate). Each shot leaves a glowing trail that lingers and fades ([Visuals] TrailLinger).
- Each shot uses 40 Wh of the loaded battery ([Battery] EnergyPerShot); the pack is drawn on the gun while loaded.
- New [Battery] settings: PackCapacity, ShotsPerBattery, ReferenceBatteryId, EnergyPerSecond.

## 1.0.0 (2026-11-17)
- First release: Laser Rifle, Laser Battery (50), Laser Charge.
- 350 damage, ~400 RPM, 1500 m/s shots, 15% chance to set a hit target on fire (game's own fire system),
  5% chance to start a ground fire.
- Red beam visual, custom laser sound (fire.wav), other players' shots get the same beam and sound.
- Laser Charges craft from the game's battery when one is found by name.

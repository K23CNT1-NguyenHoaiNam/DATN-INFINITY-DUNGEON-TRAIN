# Balancing Reference

All tuning constants are centralized in `src/data/balancing.ts`.

## Difficulty Scaling Per Carriage

| Parameter | Scale/Carriage | Cap |
|-----------|---------------|-----|
| Enemy HP | +8% | None |
| Enemy Damage | +5% | None |
| Enemy Speed | +2% | 2.0x |
| Enemy Count | +6% | None |
| Elite Chance | +2% | 50% |

## XP Formula

```
XP needed = 20 × 1.25^(level - 1)
```

## Boss Parameters

- Boss HP = base × 8.0 × carriage multiplier
- Boss Damage = base × 2.0 × carriage multiplier
- Boss appears every 10 carriages

## Upgrade Rarity Weights

| Rarity | Weight |
|--------|--------|
| Common | 50 |
| Uncommon | 30 |
| Rare | 15 |
| Epic | 5 |

## Weapon: Pulse Blade (Starting)

| Stat | Value |
|------|-------|
| Damage | 12 |
| Cooldown | 600ms |
| Projectile Speed | 280 |
| Range | 180 |
| Crit Chance | 5% |
| Crit Multiplier | 1.5x |

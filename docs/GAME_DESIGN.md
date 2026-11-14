# Game Design Document

## Core Pillar

**Survive as many train carriages as possible.**

## Narrative

An adventurer boards an impossible train that should not exist. Every carriage contains a dungeon. The train has no visible final destination. The deeper the player goes, the less physically reasonable the train becomes.

## Combat Philosophy

Inspired by Archero-style combat:
- Move to dodge
- Stand still to auto-attack
- Simple, skill-based, satisfying

## Progression (Per Run Only)

- XP from enemies → level up → choose 1 of 3 temporary upgrades
- All upgrades are lost on death
- No permanent stat progression

## Enemy Design

5 base archetypes: Crawler, Dart Beetle, Charger, Wisp, Guard

## Room Types

Standard, Elite, Treasure, Trap, Rest, Event, Boss

## Difficulty Scaling

Gradual increase through HP, damage, speed, density, elite frequency.
Boss every 10 carriages. All formulas in `balancing.ts`.

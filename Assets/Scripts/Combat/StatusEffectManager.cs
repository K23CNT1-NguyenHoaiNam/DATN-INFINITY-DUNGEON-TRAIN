using System;
using System.Collections.Generic;
using InfiniteDungeon.Core;

namespace InfiniteDungeon.Combat
{
    [Serializable]
    public class ActiveStatusEffect
    {
        public StatusEffectType type;
        public float durationRemaining; // seconds
        public float tickInterval = 0.5f;
        public float tickTimer = 0f;
        public float power;
    }

    public class StatusEffectManager
    {
        private readonly List<ActiveStatusEffect> _effects = new List<ActiveStatusEffect>();

        public event Action<StatusEffectType, int> OnDamageTick;

        public void ApplyEffect(StatusEffectType type, float durationSec, float power)
        {
            if (type == StatusEffectType.NONE) return;

            var existing = _effects.Find(e => e.type == type);
            if (existing != null)
            {
                existing.durationRemaining = Math.Max(existing.durationRemaining, durationSec);
                existing.power = Math.Max(existing.power, power);
            }
            else
            {
                _effects.Add(new ActiveStatusEffect
                {
                    type = type,
                    durationRemaining = durationSec,
                    power = power,
                    tickTimer = 0f
                });
            }
        }

        public bool HasEffect(StatusEffectType type)
        {
            return _effects.Exists(e => e.type == type);
        }

        public void Update(float deltaTime)
        {
            for (int i = _effects.Count - 1; i >= 0; i--)
            {
                var effect = _effects[i];
                effect.durationRemaining -= deltaTime;
                effect.tickTimer += deltaTime;

                if (effect.tickTimer >= effect.tickInterval)
                {
                    effect.tickTimer = 0f;
                    if (effect.type == StatusEffectType.BURN || effect.type == StatusEffectType.POISON || effect.type == StatusEffectType.BLEED)
                    {
                        int tickDmg = (int)Math.Max(1, Math.Round(effect.power));
                        OnDamageTick?.Invoke(effect.type, tickDmg);
                    }
                }

                if (effect.durationRemaining <= 0)
                {
                    _effects.RemoveAt(i);
                }
            }
        }

        public void Clear()
        {
            _effects.Clear();
        }
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class StatusEffectManager : MonoBehaviour
{
    private class ActiveEffect
    {
        public StatusEffect effect;
        public float timeLeft;
        public float elapsed;

        public ActiveEffect(StatusEffect effect, float timeLeft)
        {
            this.effect = effect;
            this.timeLeft = timeLeft;
            this.elapsed = 0f;
        }
    }

    private readonly List<ActiveEffect> activeEffects = new List<ActiveEffect>();

    //Eventos
    public event Action<StatusEffect> onStatusEffectAdded;
    public event Action<StatusEffect> onStatusEffectRemoved;

    //Utils
    private List<ActiveEffect> toDelete = new List<ActiveEffect>();


    public void Apply(StatusEffect effect)
    {
        ActiveEffect existing = activeEffects.Find(a => a.effect == effect);

        if (existing != null)
        {
            if (effect.mode == AcumulationMode.Refresh)
            {
                existing.timeLeft = effect.duration;
                return;
            }
            if (effect.mode == AcumulationMode.Ignore)
            {
                return;
            }
            //El acumulate es el por defecto
        }

        //Añado el efecto a los que ya tenia, se lo aplico y aviso 
        activeEffects.Add(new ActiveEffect(effect, effect.duration));
        effect.Apply(gameObject);
        onStatusEffectAdded?.Invoke(effect);
    }

    private void Update()
    {
        //Recorro la lista hacia atras porque es una lista y borrar moveria la lista, haciendo que te saltes posiciones
        for (int i = activeEffects.Count - 1; i >= 0; i--)
        {
            ActiveEffect active = activeEffects[i];
            active.elapsed += Time.deltaTime;
            active.effect.Tick(gameObject, Time.deltaTime, active.elapsed);
            active.timeLeft -= Time.deltaTime;

            if (active.timeLeft <= 0f)
            {
                RemoveEffect(i);
            }
        }
    }

    public void RemoveAll()
    {
        for (int i = activeEffects.Count - 1; i >= 0; i--)
        {
            RemoveEffect(i);
        }
    }

    private void RemoveEffect(int position)
    {
        StatusEffect effect = activeEffects[position].effect;
        activeEffects.RemoveAt(position);
        effect.Remove(gameObject);
        onStatusEffectRemoved?.Invoke(effect);
    }
}
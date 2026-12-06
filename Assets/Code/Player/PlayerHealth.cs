using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField]
    float health = 1;

    private int maxHealth = 1;

    private Coroutine regenActive = null;

    [SerializeField]
    private float regenTimer = 0f;

    [SerializeField]
    private int timeToStartRegen = 2;

    [SerializeField]
    private int regenDuration = 3;

    public event Action onDead;

    void Start()
    {
        health = maxHealth;
    }

    void Update()
    {
        if (health == maxHealth || regenActive != null)
        {
            regenTimer = 0f;
            return;
        }

        regenTimer += Time.deltaTime;

        if (regenTimer >= timeToStartRegen)
        {
            regenTimer = 0f;
            RegenHealth(regenDuration);
        }
    }

    public void TakeDamage(float dmgAmount)
    {
        if (regenActive != null)
        {
            StopCoroutine(regenActive);
        }

        health -= dmgAmount;

        if (health <= 0)
        {
            onDead?.Invoke();
        }
    }

    IEnumerator RegenHealth(float seconds)
    {
        while (health < maxHealth)
        {
            health = Mathf.MoveTowards(health, maxHealth, Time.deltaTime / seconds);
            yield return null;
        }

        regenActive = null;
    }

    
}

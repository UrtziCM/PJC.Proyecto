using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class HealthComponent : MonoBehaviour
{
    [Header("Vida")]
    [SerializeField] float health = 1;
    [SerializeField] private int maxHealth = 1;

    [Header("Regeneracion de vida")]
    [SerializeField] private bool canRegen = false;
    [SerializeField] private float regenStartTimer = 0f;
    [SerializeField] private int timeToStartRegen = 2;
    [SerializeField] private int regenDuration = 3;

    [Header("Status Modifiers")]
    public float takeDmgModifier = 0f;


    public event Action onDead;
    private Coroutine regenActive = null;

    void Start()
    {
        health = maxHealth;
    }

    void Update()
    {
        if (!canRegen)
        {
            return;
        }

        if (health == maxHealth || regenActive != null)
        {
            regenStartTimer = 0f;
            return;
        }

        regenStartTimer += Time.deltaTime;

        if (regenStartTimer >= timeToStartRegen)
        {
            regenStartTimer = 0f;
            regenActive = StartCoroutine(RegenHealth(regenDuration));
        }
    }

    public void TakeDamage(float dmgAmount)
    {
        if (regenActive != null)
        {
            StopCoroutine(regenActive);
            regenActive = null;
        }

        regenStartTimer = 0f;
        health -= dmgAmount * Mathf.Max(0f, 1f + takeDmgModifier);

        if (health <= 0)
        {
            onDead?.Invoke();
            GameState.instance.DuelEnded((GetComponent<PlayerRespawn>().playerType == PlayerType.PLAYER_A) ? PlayerType.PLAYER_B : PlayerType.PLAYER_A);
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

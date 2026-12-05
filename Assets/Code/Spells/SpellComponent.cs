using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class SpellComponent : MonoBehaviour
{
    [SerializeField]
    Spell spellInfo;
    Rigidbody rb;
    GameObject caster;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb.linearVelocity = transform.forward * spellInfo.speed;



        Cast();
    }

    // Update is called once per frame
    void Update()
    {
    }

    private void OnCollisionEnter(Collision collision)
    {
        spellInfo.OnCollision?.Invoke(collision, spellInfo);
    }

    void Cast()
    {

        spellInfo.OnCast?.Invoke(spellInfo);
    }

}

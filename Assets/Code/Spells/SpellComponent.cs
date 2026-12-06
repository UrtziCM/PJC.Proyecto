using UnityEngine;


[RequireComponent(typeof(Rigidbody))]
public class SpellComponent : MonoBehaviour
{
    [SerializeField]
    public Spell spellInfo;
    Rigidbody rb;
    public GameObject Caster;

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

    private void FixedUpdate()
    {
        rb.linearVelocity = transform.forward * spellInfo.speed;
    }

    private void OnCollisionEnter(Collision collision)
    {
        spellInfo.OnCollision?.Invoke(collision, spellInfo);
        Debug.Log(collision.collider.gameObject);
        if (collision.collider.gameObject != Caster)
        {

            Destroy(gameObject);
        }
    }

    void Cast()
    {

        spellInfo.OnCast?.Invoke(spellInfo);
    }

}

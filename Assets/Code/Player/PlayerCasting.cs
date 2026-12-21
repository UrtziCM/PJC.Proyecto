using UnityEngine;

public class PlayerCasting : MonoBehaviour
{
    PlayerAnimation anim;
    [SerializeField]
    GameObject spellPrefab;
    PlayerMovement movement;
    [SerializeField]
    Spell primarySpell;
    [SerializeField]
    public Spell[] spells;
    int selectedSpell;
    [SerializeField]
    private float spellCastDistance;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<PlayerAnimation>();
        movement = GetComponent<PlayerMovement>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnShoot()
    {
        GameObject spell = Instantiate(spellPrefab, movement.head.transform.position + movement.head.transform.forward * spellCastDistance, Quaternion.identity);
        spell.transform.forward = movement.head.transform.forward;
        spell.transform.position = movement.head.transform.position + movement.head.transform.forward * spellCastDistance;
        SpellComponent sc = spell.GetComponent<SpellComponent>();
        sc.spellInfo = primarySpell;
        sc.Caster = gameObject;
        anim.CastBasic();
    }

    public void OnCast()
    {
        GameObject spell = Instantiate(spellPrefab, movement.head.transform.position + movement.head.transform.forward * spellCastDistance, Quaternion.identity);
        spell.transform.forward = movement.head.transform.forward;
        SpellComponent sc = spell.GetComponent<SpellComponent>();
        sc.spellInfo = spells[selectedSpell];
        sc.Caster = gameObject;
        anim.CastBasic();
    }

    public void OnNextSpell()
    {
        selectedSpell = mod(selectedSpell + 1, spells.Length);
    }
    public void OnPreviousSpell()
    {
        selectedSpell = mod(selectedSpell - 1, spells.Length);
    }
    int mod(int a, int b)
    {
        int r = a % b;
        return r < 0 ? r + b : r;
    }
}

using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class SpellSelect : MonoBehaviour
{
    [SerializeReference] public List<Spell> Spells;
    [SerializeField] PlayerCasting playerCasting;
    public static int jugadoresListos = 0;
    public bool listo = false;

    private int currentSpellIndex1 = 0;
    private int currentSpellIndex2 = 0;
    private int currentSpellIndex3 = 0;

    public TMP_Text SpellName1;
    public TMP_Text SpellName2;
    public TMP_Text SpellName3;


    void Start() 
    {
        playerCasting = GetComponentInParent<PlayerCasting>();
    }

    void Update()
    {
        //chapuza mesopotamica pero no se me ocurre otra forma de hacerlo ahora para que loopee
        if (currentSpellIndex1 >= Spells.Count)
            currentSpellIndex1 = 0;
        if (currentSpellIndex1 < 0)
            currentSpellIndex1 = Spells.Count - 1;

        if (currentSpellIndex2 >= Spells.Count)
            currentSpellIndex2 = 0;
        if (currentSpellIndex2 < 0)
            currentSpellIndex2 = Spells.Count - 1;

        if (currentSpellIndex3 >= Spells.Count)
            currentSpellIndex3 = 0;
        if (currentSpellIndex3 < 0)
            currentSpellIndex3 = Spells.Count - 1;

        UpdateName();
    }

    public void ReadySpells()
    {
        if (listo) return; 

        playerCasting.spells[0] = Spells[currentSpellIndex1];
        playerCasting.spells[1] = Spells[currentSpellIndex2];
        playerCasting.spells[2] = Spells[currentSpellIndex3];

        listo = true;
        jugadoresListos++;

        this.gameObject.SetActive(false);
    }

    public void NextSpell1()
    {
        currentSpellIndex1++;
    }
    public void PreviousSpell1()
    {
        currentSpellIndex1--;
    }

    public void NextSpell2()
    {
        currentSpellIndex2++;
    }
    public void PreviousSpell2()
    {
        currentSpellIndex2--;
    }

    public void NextSpell3()
    {
        currentSpellIndex3++;
    }
    public void PreviousSpell3()
    {
        currentSpellIndex3--;
    }

    void UpdateName()
    {
        if (Spells.Count > 0)
        {
            SpellName1.text = Spells[currentSpellIndex1].name;
            SpellName2.text = Spells[currentSpellIndex2].name;
            SpellName3.text = Spells[currentSpellIndex3].name;
        }
        else
        {
            SpellName1.text = "No Spells";
            SpellName2.text = "No Spells";
            SpellName3.text = "No Spells";
        }   
    }
}

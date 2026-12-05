using UnityEngine;

public class PlayerCasting : MonoBehaviour
{
    PlayerAnimation anim;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<PlayerAnimation>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnShoot()
    {
        anim.CastBasic();
    }

}

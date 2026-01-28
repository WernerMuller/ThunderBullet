using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class takeDmg : MonoBehaviour
{

    private float health;
    private float lerpTimer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {


    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        lerpTimer = 0f;
    }

   
}

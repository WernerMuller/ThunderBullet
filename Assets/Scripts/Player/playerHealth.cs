using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;



public class playerHealth : MonoBehaviour
{
    private float health;
    private float lerpTimer;
    public float maxHealth = 100;
    public float chipSpeed = 2f;
    public Image fronthealthbar;
    public Image backhealthbar;
    private InputManager inputManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = maxHealth;
        inputManager = GetComponent<InputManager>();
    }

    // Update is called once per frame
    void Update()
    {

        health = math.clamp(health, 0, maxHealth);
        updateHealthBarUI();
  
    }

    public void updateHealthBarUI()
    {
        float fillfront = fronthealthbar.fillAmount;
        float fillback = backhealthbar.fillAmount;
        float hFraction = health / maxHealth;
        if(fillback > hFraction)
        {
            fronthealthbar.fillAmount = hFraction;
            backhealthbar.color = Color.red;
            lerpTimer += Time.deltaTime;
            float percentComplete = lerpTimer / chipSpeed;
            //nice trick to make it look that speed up at the end 
            percentComplete = percentComplete * percentComplete;
            backhealthbar.fillAmount = math.lerp(fillback, hFraction, percentComplete);
        }

        if(fillfront < hFraction)
        {
            backhealthbar.fillAmount = hFraction;
            backhealthbar.color = Color.green;
            lerpTimer += Time.deltaTime;
            float percentComplete = lerpTimer / chipSpeed;
            //nice trick to make it look that speed up at the end 
            percentComplete = percentComplete * percentComplete;
            fronthealthbar.fillAmount = math.lerp(fillfront, backhealthbar.fillAmount, percentComplete);
        }
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        lerpTimer = 0f;
    }

    public void RestoreHealth(float healAmount)
    {
        health += healAmount;
        lerpTimer = 0f;
    }
}

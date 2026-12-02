using UnityEngine;

public class BossDummyScript : MonoBehaviour
{
    public HealthSlide healthBar;
    public int bossHealth = 1000;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        healthBar.SetHealth(bossHealth);
    }
}

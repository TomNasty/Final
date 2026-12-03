using UnityEngine;

public class BossDummyScript : MonoBehaviour
{
    public HealthSlide healthBar;
    public int hp = 1000;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "HeroHitbox")
        {
            Debug.Log("heroic");
            SetCurrentHealth(-50);
        }
    }
    //set boss current health
    public void SetCurrentHealth(int health)
    {
        hp += health;
        if (hp > 1000)
        {
            hp = 1000;
        }
        healthBar.SetHealth(hp);
        if (hp <= 0)
        {
            gameObject.SetActive(false);
        }
    }
}

using UnityEngine;
using System.Collections;

public class health : MonoBehaviour
{
    public static health instance;
    public int maxHealth = 5;
    int currentHealth;
    private SpriteRenderer spriteRenderer;
    public Material originalMaterial;
    [SerializeField] public Material Newmaterial;

    void Awake()
    {
        instance = this;
        currentHealth = maxHealth;
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        originalMaterial = spriteRenderer.material;

    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        ChangeMaterial();

        if (currentHealth <= 0) Die();
    }

    public void ChangeMaterial()
    {
        StartCoroutine(MaterialChange());
    }

    private IEnumerator MaterialChange()
    {
        
        spriteRenderer.material = Newmaterial;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.material = originalMaterial;
    }

    void Die()
    {
        Destroy(gameObject,0.1f);
    }
}
using UnityEngine;

public class EnemyTarget : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        Debug.Log($"{gameObject.name} получил {damage} урона. Осталось HP: {currentHealth}");

        if (currentHealth <= 0f)
        {
            Destroy(gameObject);
        }
    }
}
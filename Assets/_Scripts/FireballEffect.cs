using UnityEngine;

public class FireballEffect : AbilityEffect
{
    [SerializeField] private float speed = 15f;
    private Vector3 direction;

    protected override void Execute()
    {
        direction = (target - transform.position).normalized;
        Destroy(gameObject, 5f);
    }

    private void Update()
    {
        transform.position += speed * direction * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyTarget enemy = other.GetComponent<EnemyTarget>();
            if (enemy != null)
            {
                enemy.TakeDamage(data.damage);
            }

            Destroy(gameObject);
        }
    }
}
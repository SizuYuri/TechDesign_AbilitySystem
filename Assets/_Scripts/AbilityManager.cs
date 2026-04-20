using System.Collections.Generic;
using UnityEngine;

public class AbilityManager : MonoBehaviour
{
    [Header("Abilities")]
    public List<AbilityData> learnedAbilities = new List<AbilityData>();

    private Dictionary<AbilityData, float> cooldowns = new Dictionary<AbilityData, float>();
    private PlayerResources resources;

    private void Start()
    {
        resources = GetComponent<PlayerResources>();

        foreach (AbilityData ability in learnedAbilities)
        {
            if (ability != null && !cooldowns.ContainsKey(ability))
            {
                cooldowns.Add(ability, 0f);
            }
        }
    }

    private void Update()
    {
        List<AbilityData> keys = new List<AbilityData>(cooldowns.Keys);

        foreach (AbilityData ability in keys)
        {
            if (cooldowns[ability] > 0f)
            {
                cooldowns[ability] -= Time.deltaTime;

                if (cooldowns[ability] < 0f)
                    cooldowns[ability] = 0f;
            }
        }
    }

    public bool CanCast(AbilityData ability)
    {
        if (ability == null)
            return false;

        if (!learnedAbilities.Contains(ability))
            return false;

        if (!cooldowns.ContainsKey(ability))
            cooldowns.Add(ability, 0f);

        if (cooldowns[ability] > 0f)
            return false;

        if (resources != null && resources.currentMana < ability.manaCost)
            return false;

        return true;
    }

    public void CastAbility(AbilityData ability, Vector3 targetPoint)
    {
        if (!CanCast(ability))
            return;

        if (resources != null)
        {
            bool spent = resources.SpendMana(ability.manaCost);
            if (!spent)
                return;
        }

        cooldowns[ability] = ability.cooldown;

        if (ability.effectPrefab != null)
        {
            GameObject effect = Instantiate(ability.effectPrefab, transform.position + Vector3.up * 1f, Quaternion.identity);

            AbilityEffect effectComp = effect.GetComponent<AbilityEffect>();
            if (effectComp != null)
            {
                effectComp.Initialize(ability, targetPoint, gameObject);
            }
        }
        else
        {
            RaycastHit hit;
            Vector3 dir = (targetPoint - transform.position).normalized;

            if (Physics.Raycast(transform.position + Vector3.up * 1f, dir, out hit, ability.range))
            {
                EnemyTarget enemy = hit.collider.GetComponent<EnemyTarget>();
                if (enemy != null)
                {
                    enemy.TakeDamage(ability.damage);
                }
            }
        }

        if (ability.castSound != null)
        {
            AudioSource.PlayClipAtPoint(ability.castSound, transform.position);
        }
    }

    public float GetCooldownRemaining(AbilityData ability)
    {
        if (ability == null)
            return 0f;

        if (!cooldowns.ContainsKey(ability))
            return 0f;

        return cooldowns[ability];
    }

    public void LearnAbility(AbilityData ability)
    {
        if (ability == null)
            return;

        if (!learnedAbilities.Contains(ability))
        {
            learnedAbilities.Add(ability);
        }

        if (!cooldowns.ContainsKey(ability))
        {
            cooldowns.Add(ability, 0f);
        }
    }
}
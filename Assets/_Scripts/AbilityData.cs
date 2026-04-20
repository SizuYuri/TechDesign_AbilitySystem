using UnityEngine;

[CreateAssetMenu(fileName = "NewAbility", menuName = "Abilities/Ability Data")]
public class AbilityData : ScriptableObject
{
    [Header("Basic Info")]
    public string abilityName = "New Ability";
    public Sprite icon;

    [Header("Stats")]
    public float cooldown = 3f;
    public float manaCost = 10f;
    public float damage = 20f;
    public float range = 10f;

    [Header("Visual & Audio")]
    public GameObject effectPrefab;
    public AudioClip castSound;
}
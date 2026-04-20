using UnityEngine;
using UnityEngine.UI;

public class AbilityUI : MonoBehaviour
{
    public AbilityManager abilityManager;
    public Transform slotContainer;
    public GameObject slotPrefab;

    private Image[] cooldownOverlays;
    private Text[] cooldownTexts;
    private AbilityData[] abilities;

    private void Start()
    {
        if (abilityManager == null)
        {
            Debug.LogError("AbilityManager не назначен в AbilityUI");
            return;
        }

        abilities = abilityManager.learnedAbilities.ToArray();
        cooldownOverlays = new Image[abilities.Length];
        cooldownTexts = new Text[abilities.Length];

        for (int i = 0; i < abilities.Length; i++)
        {
            GameObject slot = Instantiate(slotPrefab, slotContainer);

            Transform iconTransform = slot.transform.Find("Icon");
            if (iconTransform != null)
            {
                if (iconTransform.TryGetComponent<Image>(out var icon))
                    icon.sprite = abilities[i].icon;
            }

            Transform overlayTransform = slot.transform.Find("CooldownOverlay");
            if (overlayTransform != null)
            {
                overlayTransform.TryGetComponent<Image>(out cooldownOverlays[i]);
            }

            Transform textTransform = slot.transform.Find("CooldownText");
            if (textTransform != null)
            {
                textTransform.TryGetComponent<Text>(out cooldownTexts[i]);
            }
        }
    }

    private void Update()
    {
        if (abilities == null)
            return;

        for (int i = 0; i < abilities.Length; i++)
        {
            float remaining = abilityManager.GetCooldownRemaining(abilities[i]);

            if (cooldownOverlays[i] != null)
            {
                float fill = abilities[i].cooldown > 0f ? remaining / abilities[i].cooldown : 0f;
                cooldownOverlays[i].fillAmount = fill;
                cooldownOverlays[i].gameObject.SetActive(remaining > 0f);
            }

            if (cooldownTexts[i] != null)
            {
                cooldownTexts[i].text = remaining > 0f ? Mathf.CeilToInt(remaining).ToString() : "";
            }

            KeyCode key = KeyCode.Alpha1 + i;
            if (Input.GetKeyDown(key))
            {
                Vector3 target = GetMouseWorldPosition();
                abilityManager.CastAbility(abilities[i], target);
            }
        }
    }

    private Vector3 GetMouseWorldPosition()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
            return hit.point;

        return Vector3.zero;
    }
}
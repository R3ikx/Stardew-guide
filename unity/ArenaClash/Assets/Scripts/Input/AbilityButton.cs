using ArenaClash.Champions;
using UnityEngine;
using UnityEngine.UI;

namespace ArenaClash.Input
{
    /// <summary>Auf einen UI-Button legen. Slot 0-3 = Fähigkeit 1 bis Ultimate.</summary>
    [RequireComponent(typeof(Button))]
    public class AbilityButton : MonoBehaviour
    {
        [SerializeField] private ChampionController champion;
        [SerializeField, Range(0, 3)] private int slot;
        [SerializeField] private Image cooldownOverlay;

        private void Awake() => GetComponent<Button>().onClick.AddListener(() => champion.TryCast(slot));

        private void Update()
        {
            if (cooldownOverlay == null || champion.Data == null) return;
            var ability = champion.Data.abilities[slot];
            if (ability == null) return;
            cooldownOverlay.fillAmount = champion.CooldownRemaining(slot) / ability.cooldown;
        }
    }
}


using UnityEngine;

public class BattleUnit : MonoBehaviour
{
    [SerializeField] bool isPlayerUnit;
    [SerializeField] BattleHUD hud;

    public Unit unit { get; private set; }

    public BattleHUD Hud => hud;
    public bool IsPlayerUnit => isPlayerUnit;

    public void Setup(Unit existingUnit)
    {
        if (existingUnit == null)
        {
            Debug.LogError("Setup received a NULL Unit!", this);
            return;
        }

        if (existingUnit.Base == null)
        {
            Debug.LogError("The Unit has no UnitBase assigned!", this);
            return;
        }

        if (existingUnit.Base.BattleSprite == null)
        {
            Debug.LogError("The UnitBase has no BattleSprite assigned!", this);
            return;
        }

        if (hud == null)
        {
            Debug.LogError("BattleHUD is not assigned!", this);
            return;
        }

        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer == null)
        {
            Debug.LogError("BattleUnit has no SpriteRenderer!", this);
            return;
        }

        unit = existingUnit;
        spriteRenderer.sprite = unit.Base.BattleSprite;

        hud.SetData(unit);
    }
}

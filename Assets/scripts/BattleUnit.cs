
using UnityEngine;
using UnityEngine.UI;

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
            Debug.LogError("BattleHUD is not assigned on this BattleUnit!", this);
            return;
        }

        Image unitImage = GetComponent<Image>();

        if (unitImage == null)
        {
            Debug.LogError("BattleUnit GameObject has no Image component!", this);
            return;
        }

        unit = existingUnit;
        unitImage.sprite = unit.Base.BattleSprite;

        hud.SetData(unit);
    }
}

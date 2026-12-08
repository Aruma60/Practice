using UnityEngine;
using UnityEngine.UI;

public class BattleUnit : MonoBehaviour
{
    public Unit unit { get; private set; }

    public void Setup(Unit existingUnit)
    {
        if (existingUnit == null)
        {
            Debug.LogError("Setup received a NULL Unit!", this);
            return;
        }

        unit = existingUnit;

        if (unit.Base == null)
        {
            Debug.LogError("The Unit has no UnitBase assigned!", this);
            return;
        }

        if (unit.Base.BattleSprite == null)
        {
            Debug.LogError("The UnitBase has no BattleSprite assigned!", this);
            return;
        }

        Image unitImage = GetComponent<Image>();

        if (unitImage == null)
        {
            Debug.LogError("This BattleUnit GameObject has no Image component!", this);
            return;
        }

        unitImage.sprite = unit.Base.BattleSprite;
    }
}
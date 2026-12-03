using UnityEngine;
using UnityEngine.UI;

public class BattleUnit : MonoBehaviour 
{
    [SerializeField] UnitBase _base;
    [SerializeField] int level;
    [SerializeField] bool isPlayerUnit;

    public Unit unit { get; set; }


    public void Setup()
    {
        if (_base == null)
        {
            Debug.LogError("UnitBase is missing on " + gameObject.name);
            return;
        }

        unit = new Unit(_base, level);

        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer == null)
        {
            Debug.LogError("SpriteRenderer is missing on " + gameObject.name);
            return;
        }

        spriteRenderer.sprite = unit.Base.BattleSprite;
    }


}

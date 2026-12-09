using UnityEngine;
using UnityEngine.UI;

public class XPBar : MonoBehaviour
{
    [SerializeField] GameObject fill;

    public void SetXP(float normalizedXP)
    {
        normalizedXP = Mathf.Clamp01(normalizedXP);

        fill.transform.localScale = new Vector3(
            normalizedXP,
            1f,
            1f
        );
    }
}
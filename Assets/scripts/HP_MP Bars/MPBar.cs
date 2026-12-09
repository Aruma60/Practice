using UnityEngine;

public class MPBar : MonoBehaviour
{
    [SerializeField] GameObject mana;

    public void SetMP(float mpNormalized)
    {
        mpNormalized = Mathf.Clamp01(mpNormalized);

        mana.transform.localScale = new Vector3(
            mpNormalized,
            1f,
            1f
        );
    }
}
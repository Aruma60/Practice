using UnityEngine;

public class HPBar : MonoBehaviour
{
    [SerializeField] GameObject health;

    public void SetHP(float hpNormalized)
    {
        hpNormalized = Mathf.Clamp01(hpNormalized);

        health.transform.localScale = new Vector3(
            hpNormalized,
            1f,
            1f
        );
    }
}
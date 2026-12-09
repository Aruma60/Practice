
using UnityEngine;
using TMPro;

public class PartyScreen : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI messageText;

    PartyMemberUI[] memberSlots;

    public void Init()
    {
        memberSlots = GetComponentsInChildren<PartyMemberUI>(true);
    }

    public void SetPartyData(System.Collections.Generic.List<Unit> units)
    {
        for (int i = 0; i < memberSlots.Length; i++)
        {
            if (i < units.Count)
            {
                memberSlots[i].gameObject.SetActive(true);
                memberSlots[i].SetData(units[i]);
            }
            else
            {
                memberSlots[i].gameObject.SetActive(false);
            }
        }

        messageText.text = "Choose a Pokemon";
    }
}

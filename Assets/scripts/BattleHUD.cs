using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BattleHUD : MonoBehaviour
{

    [SerializeField] TextMeshProUGUI nameText;
    [SerializeField] TextMeshProUGUI levelText;
    [SerializeField] HPBar hpBar;
    [SerializeField] MPBar mpBar;
    [SerializeField] XPBar xpBar;

    //DW about mpbar script yet
    Unit _unit;
    public void SetData(Unit unit)
    {
        _unit = unit;

        nameText.text = unit.Base.Name;
        levelText.text = "Lvl" + unit.Level;
        hpBar.SetHP((float)unit.HP / unit.MaxHp);
        mpBar.SetMP((float)unit.Mp / unit.MaxMp);
       
    }

    public void UpdateHP()
    { 
        hpBar.SetHP((float)_unit.HP/ _unit.MaxHp);
        
    }
    public void UpdateMP()
    {
        mpBar.SetMP((float)_unit.Mp / _unit.MaxMp);
    }

    public void UpdateXP()
    {
        int currentLevelXP = _unit.Base.GetXPForLevel(_unit.Level);
        int nextLevelXP = _unit.Base.GetXPForLevel(_unit.Level + 1);

        float normalizedXP = (float)(_unit.XP - currentLevelXP) /
                             (nextLevelXP - currentLevelXP);

        xpBar.SetXP(normalizedXP);
    }
}   

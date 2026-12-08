using System.Collections.Generic;
using UnityEngine;

public class Squad : MonoBehaviour
{
    public static Squad Instance { get; private set; }

    [System.Serializable]
    public class PartyMember
    {
        [SerializeField] UnitBase unitBase;
        [SerializeField] int level;

        public UnitBase Base => unitBase;
        public int Level => level;
    }

    [SerializeField] List<PartyMember> startingUnits = new List<PartyMember>();

    List<Unit> units = new List<Unit>();

    public List<Unit> Units => units;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        InitializeParty();
    }

    void InitializeParty()
    {
        if (units.Count > 0)
            return;

        foreach (PartyMember member in startingUnits)
        {
            if (member == null || member.Base == null)
            {
                Debug.LogWarning("A party member is missing its UnitBase.");
                continue;
            }

            Unit unit = new Unit(member.Base, member.Level);
            units.Add(unit);
        }
    }

    public Unit GetHealthyUnit()
    {
        foreach (Unit unit in units)
        {
            if (unit != null && unit.HP > 0)
                return unit;
        }

        return null;
    }

    public bool HasHealthyUnit()
    {
        return GetHealthyUnit() != null;
    }

    public void AddUnit(Unit unit)
    {
        if (unit != null)
            units.Add(unit);
    }
}

using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using TMPro.EditorUtilities;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using static UnitBase;

[System.Serializable] 

public class Unit
{
    [SerializeField] UnitBase _base;
    [SerializeField] int level;

    public UnitBase Base {
        get { return _base; }
    }
    public int Level {
        get { return level; }
            
      }
    public int Mp { get; set; }
    public int HP { get; set; }
    public int XP { get; set; }
    public List<Move> Moves { get; set; }
    public Unit(UnitBase unitBase, int level)
    {
        _base = unitBase;
        this.level = level;
        Init();
    }

    public Dictionary<Stat, int> Stats { get; private set; }
    public Dictionary<Stat, int> StatBoosts { get; private set; }

    public Queue<string> StatusChanges { get; private set; } = new Queue<string>();

    public void Init()
    {
       // Generate Moves
        Moves = new List<Move>();

        foreach (var move in Base.LearnableMoves)
        {
            if (move.Level <= Level)
            {
                Moves.Add(new Move(move.Base, move.Base.Mpcost));
            }

            if (Moves.Count >= UnitBase.MaxNumberOfMoves)
        break;
        }




        CalculateStats();

        XP = Base.GetXPForLevel(Level);


        HP = MaxHp;
        Mp = MaxMp;

        ResetStatBoost();
    }

    public LearnableMove GetLearnableMoveAtCurrentLevel()
    {
        return Base.LearnableMoves
            .Where(x => x.Level == Level)
            .FirstOrDefault();
    }

    public void LearnMove(LearnableMove moveToLearn)
    {
        if (Moves.Count >= UnitBase.MaxNumberOfMoves)
            return;

        Moves.Add(new Move(moveToLearn.Base, moveToLearn.Base.Mpcost));
    }

    void ResetStatBoost()
    {
        StatBoosts = new Dictionary<Stat, int>()
        {
            { Stat.Attack, 0},
            { Stat.Magic, 0},
            { Stat.Defense, 0},
            { Stat.MagicDefense, 0},
            { Stat.Speed, 0},
        };
    }

    void CalculateStats()
    {
        Stats = new Dictionary<Stat, int>();
        Stats.Add(Stat.Attack, Mathf.FloorToInt((Base.Attack * Level) / 100f) + 5);
        Stats.Add(Stat.Magic, Mathf.FloorToInt((Base.Magic * Level) / 100f) + 5);
        Stats.Add(Stat.Defense, Mathf.FloorToInt((Base.Defense * Level) / 100f) + 5);
        Stats.Add(Stat.MagicDefense, Mathf.FloorToInt((Base.MagicDefense * Level) / 100f) + 5);
        Stats.Add(Stat.Speed, Mathf.FloorToInt((Base.Speed * Level) / 100f) + 5);

        MaxHp = Mathf.FloorToInt((Base.MaxHp * Level) / 100f) + 10;
        MaxMp = Mathf.FloorToInt((Base.MaxMp * Level) / 100f) + 5;
    }

    int GetStat (Stat stat)
    {
        int statVal = Stats[stat];

        int boost = StatBoosts [stat];
        var boostValues = new float[] { 1f, 1.25f, 2f, 3f, 5f };

        if (boost >= 0)
            statVal = Mathf.FloorToInt(statVal * boostValues[boost]);
        else
            statVal = Mathf.FloorToInt(statVal * boostValues[-boost]);

        return statVal;

    }



    public void ApplyBoosts(List<StatBoost> statBoosts)
    {
        foreach (var statBoost in statBoosts)
        {
            var stat = statBoost.stat;
            var boost = statBoost.boost;

            StatBoosts[stat] = Mathf.Clamp(StatBoosts[stat] + boost, -5, 5);

           

            if (boost > 0)
                StatusChanges.Enqueue($"{Base.Name}'s {stat} rose!");
            else
                StatusChanges.Enqueue($"{Base.Name}'s {stat} fell!");
           
            Debug.Log($"Stat has been boosted to {StatBoosts[stat]}");

        }
    }
    public bool CheckForLevelUp()
    {
        if (XP >= Base.GetXPForLevel(Level + 1))
        {
            level++;
            CalculateStats();
            HP = MaxHp;
            Mp = MaxMp;
            return true;
        }

        return false;

    }

    public int Attack
    {
        get { return GetStat(Stat.Attack); }
    }

    public int Magic
    {
        get { return GetStat(Stat.Magic); }
    }

    public int Defense
    {
        get { return GetStat(Stat.Defense); }
    }

    public int MagicDefense
    {
        get { return GetStat(Stat.MagicDefense);  }
    }
    public int Speed
    {
        get { return GetStat(Stat.Speed); }
    }

    public int MaxHp { get; private set; }
    
    
    public int MaxMp { get; private set;  }
    
    public bool HasEnoughMp(int cost)
    {
        return Mp >= cost;
    }

    public bool UseMp(int cost)
    {
        if (cost < 0 || Mp < cost)
            return false;

        Mp -= cost;
        return true;
    }

    public void RestoreMp(int amount)
    {
        if (amount <= 0)
            return;

        Mp = Mathf.Min(Mp + amount, MaxMp);
    }

    
    


    public DamageDetails TakeDamage(Move move, Unit attacker)
    {
        float crit = 1f;
        if (Random.value * 100f <= 7.37f)
            crit = 2f;

        var damageDetails = new DamageDetails()
        {
            Critical = crit,
            Fainted = false
        };


        float modifiers = Random.Range(0.99f, 1f) * crit;
        float a = (2 * attacker.Level + 10) / 250f;
        float d = a * move.Base.Power * ((float)attacker.Attack / Defense) + 2;
        int damage = Mathf.FloorToInt(d);
        //dw bout modifiers

        HP -= damage;
        if (HP <= 0)
        {
            HP = 0;
            damageDetails.Fainted = true;
        }

       return damageDetails;
    }

   
    public DamageDetails TakeBasicAttack(Unit attacker)
    {
        float crit = 1f;

   
        if (Random.value * 100f <= 7.37f)
            crit = 2f;

    
        int damage = Mathf.FloorToInt(attacker.Attack * crit);

        var damageDetails = new DamageDetails()
        {
            Critical = crit,
            Fainted = false
        };

        HP -= damage;

        if (HP <= 0)
        {
            HP = 0;
            damageDetails.Fainted = true;
        }

        return damageDetails;
    }

    public Move GetRandomMove()
    {
        int r = Random.Range(0, Moves.Count);
        return Moves[r];
    }

    public void OnBattleOver()
    {
        ResetStatBoost();
    }

   
        
}
public class DamageDetails
{
    public bool Fainted { get; set; }

    public float Critical { get; set; }

}
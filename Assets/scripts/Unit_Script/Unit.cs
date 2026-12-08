
using System.Collections;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using TMPro.EditorUtilities;
using UnityEngine;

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

    public List<Move> Moves { get; set; }
    public Unit(UnitBase unitBase, int level)
    {
        _base = unitBase;
        this.level = level;
        Init();
    }



    public void Init()
    {

        HP = MaxHp;
        Mp = MaxMp;

        // Generate Moves
        Moves = new List<Move>();

        foreach (var move in Base.LearnableMoves)
        {
            if (move.Level <= Level)
            {
                Moves.Add(new Move(move.Base, move.Base.Mpcost));
            }

            if (Moves.Count >= 4)
                break;
        }
    }

    public int Attack
    {
        get { return Mathf.FloorToInt((Base.Attack * Level) / 100f) + 5; }
    }

    public int Magic
    {
        get { return Mathf.FloorToInt((Base.Magic * Level) / 100f) + 5; }
    }

    public int Defense
    {
        get { return Mathf.FloorToInt((Base.Defense * Level) / 100f) + 5; }
    }

    public int MagicDefense
    {
        get { return Mathf.FloorToInt((Base.MagicDefense * Level) / 100f) + 5; }
    }
    public int Speed
    {
        get { return Mathf.FloorToInt((Base.Speed * Level) / 100f) + 5; }
    }

    public int MaxHp
    {
        get { return Mathf.FloorToInt((Base.MaxHp * Level) / 100f) + 10; }
    }
    public int MaxMp
    {
        get { return Mathf.FloorToInt((Base.MaxMp * Level) / 100f) + 5; }
    }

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
    
   
    public Move GetRandomMove()
    {
        int r = Random.Range(0, Moves.Count);
        return Moves[r];
    }

   
        
}
public class DamageDetails
{
    public bool Fainted { get; set; }

    public float Critical { get; set; }

}
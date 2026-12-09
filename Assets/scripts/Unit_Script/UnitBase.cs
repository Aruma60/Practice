
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Char/Enemy", menuName = "Create Character/Enemy")]
public class UnitBase : ScriptableObject
{
    [SerializeField] string name;
    [TextArea]
    [SerializeField] string description;
    [SerializeField] Sprite battleSprite;

    [SerializeField] int maxHp;
    [SerializeField] int attack;
    [SerializeField] int magic;
    [SerializeField] int maxMp;
    [SerializeField] int speed;
    [SerializeField] int defense;
    [SerializeField] int magicDefense;
    [SerializeField] int expYield;

    [SerializeField] List<LearnableMove> learnableMoves;
    public const int MaxNumberOfMoves = 4;
    public string Name => name;
    public string Description => description;
    public Sprite BattleSprite => battleSprite;
    public int MaxHp => maxHp;
    public int Attack => attack;
    public int Magic => magic;
    public int Defense => defense;
    public int MagicDefense => magicDefense;
    public int MaxMp => maxMp;
    public int Speed => speed;

    public List<LearnableMove> LearnableMoves => learnableMoves;
    [SerializeField] GrowthRate growthRate;

    [System.Serializable]

    public class LearnableMove
    {
        [SerializeField] MoveBase moveBase;
        [SerializeField] int level;

        public MoveBase Base => moveBase;
        public int Level => level;
    }

    public int ExpYield => expYield;
    public GrowthRate GrowthRate => growthRate;

    public int GetXPForLevel(int level)
    {
        if (growthRate == GrowthRate.Fast)
            return (4 * level * level * level) / 5;

        if (growthRate == GrowthRate.MediumFast)
            return level * level * level;

        return -1;
    }

}

public enum Stat
{
    Attack, Magic, Defense, MagicDefense, Speed, 

}

public enum GrowthRate
{
    Fast,
    MediumFast
}

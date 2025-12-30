using UnityEngine;

public enum TowerType
{
    Basic,      // バランス型
    Sniper,     // 長射程・高ダメージ・低速
    MachineGun, // 短射程・低ダメージ・超高速
    Slow,       // ダメージなし・敵を減速
    Cannon,     // 範囲攻撃・高ダメージ
    Tesla       // チェイン攻撃
}

[System.Serializable]
public class TowerInfo
{
    public TowerType type;
    public string displayName;
    public int cost;
    public float range;
    public float fireRate;
    public int damage;
    public bool isSlowTower;
    public float slowAmount;
    public bool isAreaDamage;
    public float areaRadius;
    public Color color;
    public int maxLevel;
    public int[] upgradeCosts;
    
    // Per-level multipliers
    public float[] damageMultipliers;
    public float[] rangeMultipliers;
    public float[] fireRateMultipliers;
}

[System.Serializable]
public class EnemyInfo
{
    public EnemyType type;
    public string displayName;
    public int maxHealth;
    public float speed;
    public int moneyReward;
    public int damageToBase;
    public Color color;
    public bool isBoss;
    public bool canSplit;
    public int splitCount;
}

public enum EnemyType
{
    Normal,     // 基本の敵
    Speed,      // 速いが脆い
    Tank,       // 遅いが硬い
    Healer,     // 周囲の敵を回復
    Boss,       // ボス
    Splitter,   // 倒すと分裂
    Stealth     // 見えにくい
}

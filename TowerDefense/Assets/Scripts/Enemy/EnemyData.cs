using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemy", menuName = "Tower Defense/Enemy Data")]
public class EnemyData : ScriptableObject
{
    public string enemyName;
    public float speed = 3f;
    public int maxHealth = 10;
    public int moneyReward = 10;
    public int damageToBase = 1;
    public Color color = Color.red;
    public Sprite sprite;
}

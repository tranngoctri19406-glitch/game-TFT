using UnityEngine;

[CreateAssetMenu(fileName = "New Boss Stage", menuName = "TFT/Boss Stage Data")]
public class BossStageData : ScriptableObject
{
    [Header("Stage Info")]
    public string stageName = "Stage 1";
    public int stageNumber = 1;

    [Header("Normal Monsters")]
    public ChampionData[] normalMonsters;
    public int normalMonsterCount = 2;
    public int normalMonsterStarLevel = 1;

    [Header("Boss")]
    public ChampionData bossMonster;
    public int bossStarLevel = 1;
    public Vector2Int bossCoordinate = new Vector2Int(3, 3);

    [Header("Reward")]
    public int rewardGold = 5;
}
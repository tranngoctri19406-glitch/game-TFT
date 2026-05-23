using UnityEngine;

public class UnitTeam : MonoBehaviour
{
    [SerializeField] private BattleTeamType team = BattleTeamType.Player;

    public BattleTeamType Team => team;

    public void SetTeam(BattleTeamType newTeam)
    {
        team = newTeam;
    }
}
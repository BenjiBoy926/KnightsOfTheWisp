using UnityEngine;

public class BattleSetup : MonoBehaviour
{
    private Battle _battle;

    public void Prepare(Battle battle)
    {
        _battle = battle;
        _battle.ClearFactions();
        _battle.ClearHistory();
        RegisterAllCharacters();
        RegisterAllSquads();
    }

    public void Begin()
    {
        _battle.StartPlayerTurn();
    }

    private void RegisterAllCharacters()
    {
        Character[] characters = GetComponentsInChildren<Character>();
        foreach (var character in characters)
        {
            _battle.Register(character);
        }
    }

    private void RegisterAllSquads()
    {
        Squad[] squads = GetComponentsInChildren<Squad>();
        foreach (var squad in squads)
        {
            _battle.Register(squad);
        }
    }
}
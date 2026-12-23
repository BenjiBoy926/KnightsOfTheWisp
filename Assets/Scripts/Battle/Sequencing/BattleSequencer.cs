using System;
using System.Collections;
using UnityEngine;

public class BattleSequencer : MonoBehaviour
{
    private BattleSequence[] _sequences;

    private void Awake()
    {
        _sequences = GetComponentsInChildren<BattleSequence>(true);
        Array.Sort(_sequences, BattleSequence.Comparison);
    }

    public bool ShouldRespondTo(BattleEvent e)
    {
        foreach (var sequence in _sequences)
        {
            if (sequence.ShouldPlay(e))
            {
                return true;
            }
        }
        return false;
    }

    public IEnumerator GetSequence(BattleEvent e)
    {
        foreach (var sequence in _sequences)
        {
            if (sequence.ShouldPlay(e))
            {
                yield return sequence.Play(e);
            }
        }
    }
}
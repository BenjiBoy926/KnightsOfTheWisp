using System.Collections;
using UnityEngine;

namespace VerticalSlice
{
    [RequireComponent(typeof(Squad))]
    public class BattleSequence_MiddleSquadIntro : BattleSequence
    {
        [SerializeField] private Character _goblin1;
        [SerializeField] private Character _goblin2;
        [SerializeField] private Character _goblin3;
        [SerializeField] private Character _goblin4;
        private Squad _squad;

        protected override void Awake()
        {
            base.Awake();
            _squad = GetComponent<Squad>();
        }

        public override bool ShouldPlay(BattleEvent e)
        {
            return !HasPlayed && e.Type == BattleEvent.EventType.TurnStart && _squad.ShouldWakeUp();
        }

        protected override IEnumerator GetSequence(BattleEvent e)
        {
            yield return Battle.CameraGlide(_goblin1.transform.position);
            yield return _goblin1.Say("Hey, if we help capture Sunland Castle, do you think we'll get a share of the Treasure hidden beneath it?");
            yield return _goblin2.Say("Idiot!");
            yield return _goblin2.Say("It's not that kind of treasure.");
            yield return _goblin2.Say("Besides, we're not capturing anything until we deal with these interlopers.");
            yield return _goblin1.Say("Garuff!");
            yield return _goblin1.Say("How did they get so far into our caves, anyway?");
            yield return _goblin2.Say("Some reports say that a ghost led them here.");
            yield return _goblin1.Say("Idiot!");
            yield return _goblin1.Say("Everyone knows that there's no such thing!");

            string line1 = "Quiet, you two!";
            string line2 = "They're in range. Time to move out!";
            yield return Dialogue.FirstLiveCharacterSay(
                new(_goblin3, line1),
                new(_goblin4, line1));
            yield return Dialogue.FirstLiveCharacterSay(
                new(_goblin3, line2),
                new(_goblin4, line2));

            yield return _goblin1.Say("Garahaa!");
            yield return _goblin1.Say("For Ha'all! For glory! For GOLD!");
            yield return _goblin2.Say("Idiot...");
        }
    }
}
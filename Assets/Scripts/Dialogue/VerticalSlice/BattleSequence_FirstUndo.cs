using System.Collections;
using static UniqueCharacters;

namespace VerticalSlice
{
    public class BattleSequence_FirstUndo : BattleSequence
    {
        public override bool ShouldPlay(BattleEvent e)
        {
            return e.Type == BattleEvent.EventType.UndoRedoEnd && !HasPlayed;
        }

        protected override IEnumerator GetSequence(BattleEvent e)
        {
            Character playerWhoWasDead = GetPlayerWhoWasDead();
            Character movedPlayer = GetMovedPlayer();
            if (playerWhoWasDead)
            {
                yield return UndoDeathDialogue(playerWhoWasDead);
            }
            else if (DidUndoEnemyTurn())
            {
                yield return UndoEnemyTurnDialogue();
            }
            else if (movedPlayer)
            {
                yield return UndoMoveDialogue(movedPlayer);
            }
            // No one was revived, enemy turn didn't undo, and no one actually moved.
            // Basically you made one character wait right where they are and then did an undo.
            // The characters have no comment to make
            else
            {
                Cancel();
            }
        }

        private IEnumerator UndoDeathDialogue(Character playerWhoWasDead)
        {
            yield return UndoDeathIntro(playerWhoWasDead);
            if (CountLiveMainCharacters() > 1)
            {
                yield return UndoDeath2PlusComments(playerWhoWasDead);
            }
        }

        private static IEnumerator UndoDeathIntro(Character playerWhoWasDead)
        {
            yield return Dialogue.FirstMatchingMainCharacterSay(playerWhoWasDead,
                "GAH! What was that?!",
                "What on earth?!",
                "Woah, WAOH! WHAT?!",
                "...What was that?");

            yield return Dialogue.FirstMatchingMainCharacterSay(playerWhoWasDead,
                "Did I just... die?!",
                "I thought I had just taken a fatal blow...",
                "I thought for sure I was done for!",
                "I had just taken a fatal blow...");

            yield return Dialogue.FirstMatchingMainCharacterSay(playerWhoWasDead,
                "I seem fine now... and I'm right back where I started...",
                "But now I seem fine. And I'm back where I was before...",
                "But now I feel great! And everything looks oddly familiar...",
                "But now everything is back to the way it was before.");

            yield return Dialogue.FirstMatchingMainCharacterSay(playerWhoWasDead,
                "It's like time just... turned back!",
                "It's like time just... turned back...",
                "Is this what time travel feels like?!",
                "It's like time just... turned back...");
        }

        private IEnumerator UndoDeath2PlusComments(Character playerWhoWasDead)
        {
            // If these are the only two characters alive then only "I" saw you die,
            // otherwise "we" saw you die
            int aliveCharacters = CountLiveMainCharacters();
            string IOrWe = aliveCharacters > 2 ? "We" : "I";
            bool OtherAliveCharacter(Character c) => c.IsAlive && c != playerWhoWasDead;
            yield return Dialogue.Say(OtherAliveCharacter,
                new(Hayden, $"It's not just you. {IOrWe} saw it too"),
                new(Gregory, $"I know. {IOrWe} saw it too."),
                new(Alfred, $"It's not in your head! {IOrWe} saw it too!"),
                new(Robin, $"...{IOrWe} saw it too."));

            yield return Dialogue.Say(OtherAliveCharacter,
                new(Hayden, $"It's good to see that you're alright! You had me worried there."),
                new(Gregory, $"I'm glad you're alright in any case."),
                new(Alfred, $"I'm just thrilled that you're okay now, you looked like you were really out!"),
                new(Robin, "Good thing you're okay now."));

            yield return Dialogue.FirstLiveCharacterSay(
                new(Gregory, "Is this some goblin trick?"),
                new(Hayden, "I wonder if this is some kind of trap?"),
                new(Alfred, "Is this some stunt that the goblins are trying to pull?!"));

            yield return Dialogue.FirstLiveCharacterSay(
                new(Robin, "I don't think so. There was a blue flash... it looked like it came from the Wisp."),
                new(Gregory, "No... There was a blue flash... did it come from the Wisp?"),
                new(Hayden, "But there was a blue flash... did it come from the Wisp?"));

            yield return playerWhoWasDead.Say("How strange...");
        }

        private IEnumerator UndoEnemyTurnDialogue()
        {
            yield return Dialogue.FirstLiveCharacterSay(
                new(Gregory, "That's strange. It looks like the goblins retreated..."),
                new(Hayden, "Huh? It looks like the goblins just retreated..."),
                new(Alfred, "What's going on? They're running for the hills!"),
                new(Robin, "That makes no sense. It looks like they retreated..."));

            if (CountLiveMainCharacters() > 1)
            {
                yield return UndoEnemyTurn2PlusComments();
            }
        }

        private static IEnumerator UndoEnemyTurn2PlusComments()
        {
            yield return Dialogue.FirstLiveCharacterSay(
                new(Hayden, "There was a bright blue flash and suddenly they all moved back!"),
                new(Gregory, "I saw a blue flash and then... they all moved back."),
                new(Alfred, "There was a bright blue flash and suddenly they all moved back!"));

            yield return Dialogue.FirstLiveCharacterSay(
                new(Gregory, "Is this some goblin trick?"),
                new(Hayden, "I wonder if this is some kind of trap?"),
                new(Alfred, "Is this some stunt that the goblins are trying to pull?!"));

            yield return Dialogue.FirstLiveCharacterSay(
                new(Robin, "I don't think so. The blue flash looked like it came from the Wisp."),
                new(Gregory, "No... The blue flash looked like it came from the Wisp."),
                new(Hayden, "But the blue flash looked like it came from the Wisp..."));

            yield return Dialogue.FirstLiveCharacterSay(
                new(Gregory, "How strange..."),
                new(Alfred, "How bizarre!"),
                new(Robin, "How strange..."));
        }

        private IEnumerator UndoMoveDialogue(Character movedPlayer)
        {
            yield return UndoMoveIntro(movedPlayer);
            if (CountLiveMainCharacters() > 1)
            {
                yield return UndoMove2PlusComments(movedPlayer);
            }
        }

        private static IEnumerator UndoMoveIntro(Character movedPlayer)
        {
            yield return Dialogue.FirstMatchingMainCharacterSay(movedPlayer,
                "What was that?",
                "What on earth?",
                "Woah, woah! What?!",
                "...What was that?");

            yield return Dialogue.FirstMatchingMainCharacterSay(movedPlayer,
                "I was just over there...",
                "I was just over there...",
                "Wasn't I just over there?!",
                "I was just over there...");

            yield return Dialogue.FirstMatchingMainCharacterSay(movedPlayer,
                "But now I'm back where I started!",
                "But now I'm back where I started...",
                "But now I'm back where I started!",
                "But now I'm back where I started...");

            yield return Dialogue.FirstMatchingMainCharacterSay(movedPlayer,
                "It's like time just... turned back!",
                "It's like time turned back...",
                "Is this what time travel feels like?!",
                "It's like time turned back...");
        }

        private IEnumerator UndoMove2PlusComments(Character movedPlayer)
        {
            // If these are the only two characters alive then only "I" saw you die,
            // otherwise "we" saw you die
            string IOrWe = CountLiveMainCharacters() > 2 ? "We" : "I";
            bool OtherCharacter(Character c) => c.IsAlive && c != movedPlayer;
            yield return Dialogue.Say(OtherCharacter,
                new(Hayden, $"It's not just you. {IOrWe} saw it too"),
                new(Gregory, $"I know. {IOrWe} saw it too."),
                new(Alfred, $"It's not in your head! {IOrWe} saw it too!"),
                new(Robin, $"...{IOrWe} saw it too."));

            yield return Dialogue.FirstLiveCharacterSay(
                new(Gregory, "Is this some goblin trick?"),
                new(Hayden, "I wonder if this is some kind of trap?"),
                new(Alfred, "Is this some stunt that the goblins are trying to pull?!"));

            yield return Dialogue.FirstLiveCharacterSay(
                new(Robin, "I don't think so. There was a blue flash... it looked like it came from the Wisp."),
                new(Gregory, "No... There was a blue flash... did it come from the Wisp."),
                new(Hayden, "But there was a blue flash... did it come from the Wisp?"));

            yield return movedPlayer.Say("How strange...");
        }

        private Character GetPlayerWhoWasDead()
        {
            for (int i = Battle.CurrentStateIndex + 1; i < Battle.StateCount; i++)
            {
                BattleState state = Battle.GetState(i);
                Character character = GetPlayerWhoWasDead(state);
                if (character)
                {
                    return character;
                }
            }
            return null;
        }

        private Character GetPlayerWhoWasDead(BattleState state)
        {
            CharacterState playerState = GetPlayerState(state);
            if (playerState != null && playerState.Character && playerState.Character.IsAlive && playerState.Health <= 0)
            {
                return playerState.Character;
            }
            return null;
        }

        private bool DidUndoEnemyTurn()
        {
            for (int i = Battle.CurrentStateIndex + 1; i < Battle.StateCount; i++)
            {
                BattleState state = Battle.GetState(i);
                if (state.CurrentTurn != Battle.PlayerFaction)
                {
                    return true;
                }
            }
            return false;
        }

        private Character GetMovedPlayer()
        {
            BattleState undoneState = Battle.GetState(Battle.CurrentStateIndex + 1);
            CharacterState playerState = GetPlayerState(undoneState);
            if (playerState == null)
            {
                return null;
            }
            bool didCellChange = playerState.Character.CurrentCell != playerState.Cell;
            bool didHealthChange = playerState.Character.CurrentHealth != playerState.Health;
            bool didAnythingChange = didCellChange || didHealthChange;
            return didAnythingChange ? playerState.Character : null;
        }

        private CharacterState GetPlayerState(BattleState state)
        {
            for (int i = 0; i < state.CharacterStateCount; i++)
            {
                CharacterState characterState = state.GetCharacterState(i);
                if (characterState.Character.Faction == Battle.PlayerFaction)
                {
                    return characterState;
                }
            }
            return null;
        }

        private int CountLiveMainCharacters()
        {
            int count = 0;
            for (int i = 0; i < MainCharacters.Count; i++)
            {
                if (MainCharacters[i].IsAlive)
                {
                    count++;
                }
            }
            return count;
        }
    }
}
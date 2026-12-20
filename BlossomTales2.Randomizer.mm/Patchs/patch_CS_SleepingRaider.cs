using System;
using BlossomTales2.Extensions;
using BlossomTales2.Randomizer.mm;
using Microsoft.Xna.Framework;
using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod;
using MonoMod.Cil;
using MonoMod.InlineRT;
using MonoMod.Utils;

namespace BlossomTales2
{
    public class patch_CS_SleepingRaider : CS_SleepingRaider
    {
        //Private fields so that the code compile
        private Puppet sleepingRaider;
        private Puppet bard;
        private bool showSheet;
        private bool shownotes;

        [MonoModIgnore]
        [PatchCSSleepingRaiderInit]
        public extern override void Init();

        internal void talkBard()
        {
            Game1.SwitchBGMusic("stop");
            Game1.Gui.HideHud = true;
            Game1.player.LockPosition = true;
            Game1.player.LockDirection = true;
            Game1.player.RemovePlayerControls = true;
            if (Game1.player.ghostTimer > 0)
            {
                Game1.player.DeGhostMe();
            }
            Mod_SkipPreLessonDialog();
        }

        public void startLesson()
        {
            //Skip lesson
            startTheSong();
        }

        public void startTheSong()
        {
            Mod_GiveSong();
            showSheet = false;
            Game1.player.StopUpdating = false;
            Game1.player.RemovePlayerControls = false;
            Mod_SkipPerformance();
        }

        public void bardTalkAgain()
        {
            //Skip dialog
            jumpOff();
        }

        public void bardTalkLast()
        {
            bard.play("kill");
            NPC_2 nPC_ = new NPC_2(bard.getPosition());
            nPC_.IDNumber = 48;
            nPC_.linePointer = 115;
            nPC_.Se = bard.Se;
            Game1.CurrentLevel.LevelObjects.Add(nPC_);
            sleepingRaider.play("kill");
            NPC_2 nPC_2 = new NPC_2(sleepingRaider.getPosition());
            nPC_2.IDNumber = 45;
            nPC_2.linePointer = 114;
            nPC_2.Se = sleepingRaider.Se;
            Game1.CurrentLevel.LevelObjects.Add(nPC_2);
            Mod_SkipLastDialog();
        }

        public void goPlayer()
        {
            focusCam = false;
            Game1.player.RemovePlayerControls = false;
            Game1.player.LockDirection = false;
            Game1.player.LockPosition = false;
            //Remove objective change.
            Game1.Gui.AddGuiTicker(EquipableItem.IngredientList.MapUpdated, 1);
            Game1.Gui.HideHud = false;
            Game1.SwitchBGMusic();
            Game1.player.HasMoved = false;
            Game1.player.CamOffset = Vector2.Zero;
        }

        private void Mod_SkipPreLessonDialog()
        {
            startLesson();
        }

        private void Mod_SkipLastDialog()
        {
            goPlayer();
        }

        private void Mod_GiveSong()
        {
            string location = bard.name + "_song";
            RandomizerSingleton.Instance.GiveItemAtLocation(location, Vector3.Zero);
            Game1Extensions.AddLevelPermaObject(location, Vector3.Zero);
        }

        private void Mod_SkipPerformance()
        {
            tweener.Timer(2f).OnComplete(turnPlayer);
        }
    }

    public class ModCSSleepingRaider
    {
        public static bool Mod_HasReceivedBardItem()
        {
            return Game1Extensions.HasLevelPermaObject("bard_song");
        }
    }
}

namespace MonoMod
{
    [MonoModCustomMethodAttribute(nameof(MonoModRules.PatchCSSleepingRaiderInit))]
    class PatchCSSleepingRaiderInitAttribute : Attribute { }

    static partial class MonoModRules
    {
        public static void PatchCSSleepingRaiderInit(ILContext context, CustomAttribute attrib)
        {
            TypeDefinition modCsSleepingRaiderType = MonoModRule.Modder.FindType("BlossomTales2.ModCSSleepingRaider").Resolve();
            MethodDefinition mod_HasReceivedBardItem = modCsSleepingRaiderType.FindMethod("Mod_HasReceivedBardItem");

            ILCursor cursor = new ILCursor(context);
            //Find L.38
            //if (Game1.Globals.Learned_Songs.Contains(Globaler.Songs.WakeUp))
            cursor.GotoNext(MoveType.Before,
                instr => instr.MatchLdsfld("BlossomTales2.Game1", "Globals"),
                instr => instr.MatchLdfld("BlossomTales2.Globaler", "Learned_Songs"),
                instr => instr.MatchLdcI4(1)
            );
            //Replace with
            //if (ModCSSleepingRaider.Mod_HasReceivedBardItem())
            cursor.RemoveRange(4);
            cursor.Emit(OpCodes.Call, mod_HasReceivedBardItem);
        }
    }
}

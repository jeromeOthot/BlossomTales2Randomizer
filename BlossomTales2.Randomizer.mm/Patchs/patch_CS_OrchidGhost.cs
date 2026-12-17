using System;
using BlossomTales2.Extensions;
using BlossomTales2.Randomizer.mm;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod;
using MonoMod.Cil;
using MonoMod.InlineRT;
using MonoMod.Utils;

namespace BlossomTales2
{
    internal class patch_CS_OrchidGhost : CS_OrchidGhost
    {
        //Private fields so that the code compile.
        private Puppet orchid;
        private Puppet orchidTomb;

        public override void Init()
        {
            orchidTomb = new Puppet("orchidTomb", new Vector3(608f, 0f, 284f));
            foreach (Light light in Game1.CurrentLevel.Lights)
            {
                if (light.position.X == 492f)
                {
                    light.opacity = 0f;
                    light.maxOpacity = 255;
                    light.minOpacity = 255;
                }
            }

            puppets.Add(orchidTomb);
            puppetList.Add(orchidTomb);
            Game1.CurrentLevel.LevelObjects.Add(new CollisionRect(new Vector3(1248f, 0f, 448f)));
            orchidTomb.play("closed");

            if (Mod_HasNotDefeatedOrchidGhost())
            {
                return;
            }

            foreach (LevelObject levelObject in Game1.CurrentLevel.LevelObjects)
            {
                if (levelObject is Sign)
                {
                    levelObject.Alive = false;
                }
            }
        }

        [MonoModIgnore]
        [PatchCSOrchidGhostWakeOrchid]
        public extern void wakeOrchid();

        public void howDareYou()
        {
            Mod_SkipToBoss();
        }

        public void talkOrchid()
        {
            //Skip dialog
            giveHeart();
        }

        public void giveHeart()
        {
            Game1.Gui.HideHud = false;
            Mod_OrchidGiveItem("_heart");
            tweener.Timer(3f).OnComplete(delegate
            {
                //Skip dialogs
                openTomb();
            });

        }

        public void openTomb()
        {
            tweener.Timer(1f).OnComplete(delegate
            {
                Game1.Camera.Shake(16f, 0.96f);
                orchidTomb.play("empty");
                Game1.playSoundCue("unlock_4");
                Game1.SControl.playSounds(new List<string> { "blank103", "blank103" }, new List<int> { 200, 200 });
                Game1.Particles.Add(new Shockwave(orchid.getPosition(), 0f, 12));
                Game1.makeLightOrb(orchidTomb.getPosition(), 30, 1f);
                tweener.Timer(1f).OnComplete(Mod_SkipOpenTombCutscene);
            });
        }

        public void takeSword()
        {
            Game1.Achievementer.CheckAchievment(1);
            Mod_OrchidGiveItem("_sword");
            tweener.Timer(3f).OnComplete(delegate
            {
                orchidTomb.play("empty");
                Mod_OrchidGiveItem("_shield");
                tweener.Timer(3f).OnComplete(Mod_SkipMorklaCutscene);
            });
        }

        public void fadeOut()
        {
            Mod_SkipChrysJailCutscene();
        }

        private bool Mod_HasNotDefeatedOrchidGhost()
        {
            return !Game1Extensions.IsObjectiveCompleted(Globaler.MainGameObjective.intro_enterCatacombs);
        }

        private void Mod_SkipToBoss()
        {
            //I have to add a delay to fix issues when the boss is defeated.
            //I don't really know what the issue is, probably some value that is not properly set when
            //switching to the boss object too quickly.
            tweener.Timer(0.5f).OnComplete(SwitchWithBoss);
        }

        private void Mod_OrchidGiveItem(string locationName)
        {
            Vector3 position = orchid.getPosition();
            position.Y = 0;
            RandomizerSingleton.Instance.GiveItemAtLocation(orchid.name + locationName, position);
        }

        private void Mod_SkipOpenTombCutscene()
        {
            takeSword();
        }

        private void Mod_SkipMorklaCutscene()
        {
            Game1Extensions.MarkObjectiveComplete(Globaler.MainGameObjective.intro_enterCatacombs);
            orchidVanish();
        }

        private void Mod_SkipChrysJailCutscene()
        {
            //Copied from CS_ChrysJail.loadMap()
            Game1.FadeOut = true;
            Game1.TransitionType = Game1.Transitions.FadeBlack;
            Game1.FadeAlpha = 255;
            Game1.FadeNewDoorNumber = 1;
            Game1.FadeNewLevelName = "overworld-20x18.tmx";
            Game1.player.RemovePlayerControls = false;
        }
    }
}

namespace MonoMod
{
    [MonoModCustomMethodAttribute(nameof(MonoModRules.PatchCSOrchidGhostWakeOrchid))]
    class PatchCSOrchidGhostWakeOrchidAttribute : Attribute
    {
    }

    static partial class MonoModRules
    {
        public static void PatchCSOrchidGhostWakeOrchid(ILContext context, CustomAttribute attrib)
        {
            TypeDefinition csOrchidGhostType = MonoModRule.Modder.FindType("BlossomTales2.CS_OrchidGhost").Resolve();
            MethodDefinition wakeOrchidLambda = csOrchidGhostType.FindMethod("<wakeOrchid>b__6_0");
            new ILContext(wakeOrchidLambda).Invoke(PatchCSOrchidGhostWakeOrchidLambda);
        }

        public static void PatchCSOrchidGhostWakeOrchidLambda(ILContext context)
        {
            TypeDefinition orchidGhostType = MonoModRule.Modder.FindType("BlossomTales2.CS_OrchidGhost").Resolve();
            MethodDefinition howDareYouMethod = orchidGhostType.FindMethod("howDareYou");

            ILCursor cursor = new ILCursor(context);
            //Find L.121
            //Game1.Dialoger.AddLine("<E>Old King: *yawn*", howDareYou);
            cursor.GotoNext(MoveType.Before,
                instr => instr.MatchLdsfld("BlossomTales2.Game1", "Dialoger"),
                instr => instr.MatchLdstr("<E>Old King: *yawn*"));

            //Replace with
            //howDareYou();
            cursor.RemoveRange(6);
            cursor.Emit(OpCodes.Ldarg_0);
            cursor.Emit(OpCodes.Callvirt, howDareYouMethod);
        }
    }
}

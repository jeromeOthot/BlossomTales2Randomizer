using BlossomTales2.Randomizer.mm;
using Microsoft.Xna.Framework;

namespace BlossomTales2
{
    class patch_CS_LilysHouse : CS_LilysHouse
    {
        //Private fields for compilation
        private Puppet lily;

        public extern void orig_Init();
        public void Init()
        {
            Game1.player.StopUpdating = true;
            Game1.player.StopDrawing = true;
            Game1.Gui.HideHud = true;
            Game1.Gui.HudOpacity = 0f;
            Mod_Init();
        }

        public void equipShield()
        {
            lily.play("getItem");
            Game1.playSoundCue("newWeapon");
            Game1.player.Position = lily.getPosition();
            Mod_GrandmaGiveItem("Grandma 1");
            tweener.Timer(2.3f).OnComplete(delegate
            {
                lily.play("idleDown");
                tweener.Timer(0.2f).OnComplete(equipSword);
            });
        }

        public void equipSword()
        {
            lily.play("getItem");
            Game1.playSoundCue("newWeapon");
            Mod_GrandmaGiveItem("Grandma 2");
            tweener.Timer(2.3f).OnComplete(delegate
            {
                lily.play("idleDown");
                Mod_SkipToEndCutscene();
            });
        }

        public extern void orig_endCutScene();
        public void endCutScene()
        {
            Mod_SetOpenWorldState();

            //Remaining original code of the method after removing the intro.
            giveControlToPlayer(lily, false, 3);
            Game1.LOPuppets.Clear();
            Game1.Gui.HideHud = false;
            Running = false;

            //Uncomment to unlock everything
            //patch_Game1.UnlockAllForDebug();
        }

        private void Mod_Init()
        {
            //Removing much of the intro cutscene code.
            //Only spawn Lily in the middle of the room, and trigger the item gifts.
            Game1.player.SwordLevel = 0;
            Game1.player.ShieldLevel = 0;
            lily = new Puppet("lily", new Vector3(480, 0, 328));
            lily.play("idleDown");
            puppetList.Add(lily);
            puppets.Add(lily);
            Game1.player.EnteringDoor = false;
            if (puppetList.Count > 0)
                targetPuppet = puppetList[0];

            tweener.Timer(0.01f).OnComplete(delegate
            {
                Game1.SwitchBGMusic("BT2_Inn", 1);
            });
            tweener.Timer(0.5f).OnComplete(equipShield);
        }

        private void Mod_GrandmaGiveItem(string locationName)
        {
            RandomizerSingleton.Instance.GiveItemAtLocation(locationName, Vector3.Zero);
        }

        private void Mod_SkipToEndCutscene()
        {
            tweener.Timer(0.2f).OnComplete(endCutScene);
        }

        private void Mod_SetOpenWorldState()
        {
            Game1.Globals.MainQuestObjective = Globaler.MainGameObjective.lab_openDoor;
            Game1.Globals.blossomInvasionState = 2;
            Game1.Globals.Engineer_State = 1;
            Game1.Globals.Stan_State = 1;
            Game1.Globals.FishTrader_State = 1;
            Game1.Globals.FlowerShop_State = 1;
            Game1.Globals.Archaeologist_State = 1;
            Game1.Globals.Chipmunk_State = 1;
            Game1.Globals.GolemForge_State = 1;
            Game1.Globals.playedGenieIntro = true;
        }
    }
}

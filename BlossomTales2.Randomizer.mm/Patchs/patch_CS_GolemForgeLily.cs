using BlossomTales2.Randomizer.mm;
using Microsoft.Xna.Framework;

namespace BlossomTales2
{
    public class patch_CS_GolemForgeLily : CS_GolemForgeLily
    {
        private Puppet golem;
        private Puppet masterSword;


        public void talkGolem()
	    {
		    Game1.player.Direction = 1;
		    golem.play("talk");
		    golem.bounce();
            Mod_GolemDialogs();
        }

        public void getSword()
        {
            Game1.Globals.GolemForge_State = 3;
            Mod_GiveItem();
            Game1.player.Velocity.Y = 8f;
            Game1.playSoundCue("hop_11");
            Game1.player.Health = Game1.player.MaxHealth;
            Game1.Achievementer.CheckAchievment(6);
            tweener.Timer(0.2f).OnComplete(delegate
            {
                masterSword.play("hide");
                tweener.Timer(2f).OnComplete(Mod_SkipPostDialog);
            });
        }

        private void Mod_GiveItem()
        {
            RandomizerSingleton.Instance.GiveItemAtLocation(golem.name, Vector3.Zero);
        }

        private void Mod_GolemDialogs()
        {
            //Removed the case for GolemForge_State == 0, to skip the first encounter dialogs.
            if (Game1.Globals.GolemForge_State <= 1)
		    {
				//Removed handling of sword levels.
			    if (Game1.player.Count_Gems > 49)
			    {
                    Game1.Dialoger.AddLine("Golem: I see you have collected <D>50 <D>Gems.");
                    DialogLibrary.LineTrigger("doSwordUpgrade", 1);
                    //Removed choice
			    }
			    else
			    {
				    Game1.Dialoger.AddLine("Golem: Come back when you have collected <D>50 <D>Gems.", goPlayer);
                    //Removed dialogs
			    }
		    }
		    else if (Game1.Globals.GolemForge_State == 3)
		    {
			    Game1.Dialoger.AddLine("Golem: Hope you are enjoying the new sword.", goPlayer);
		    }
        }

        private void Mod_SkipPostDialog()
        {
            goPlayer();
        }
    }
}

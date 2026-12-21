using System.Threading;
using BlossomTales2.Extensions;
using BlossomTales2.Randomizer.mm;
using Microsoft.Xna.Framework;

namespace BlossomTales2
{
    internal class patch_DialogLibrary : DialogLibrary
    {
        private static string[] randomLines;

        public static extern void orig_NPC_RunLine(int number, int dialogPointer, Vector2 position);
        public static extern void orig_LineTrigger(string Event, int choice);

        public static void NPC_RunLine(int number, int dialogPointer, Vector2 position)
        {
            switch (dialogPointer)
            {
                case 73:
                    WitchDialog();
                    break;
                case 81:
                    MorklaDialog();
                    break;
                case 95:
                    BarbDialog();
                    break;
                case 102:
                    BlacksmithDialog();
                    break;
                case 103:
                    DarkOwlDialog();
                    break;
                case 106:
                    GhostGuardDialog();
                    break;
                case 109:
                    FarmerConnyDialog();
                    break;
                case 147:
                    DojoMasterDialog();
                    break;
                case 175:
                    ChipmunkKingDialog();
                    break;
                default:
                    orig_NPC_RunLine(number, dialogPointer, position);
                    break;
            }
        }

        public static void LineTrigger(string Event, int choice)
        {
            if (Event.Contains("buy_"))
            {
                BuyItemEvent(Event, choice);
                return;
            }

            if (Event.StartsWith("giveStatueItem_"))
            {
                GiveStatueItemEvent(Event);
                return;
            }

            switch (Event)
            {
                case "postal_giveHeart":
                    GivePostalHeartEvent();
                    break;
                case "giveFishingHeart":
                    GiveFishingHeartEvent();
                    break;
                case "giveFlowerHeart":
                    GiveFlowerHeartEvent();
                    break;
                case "giveBow":
                    GiveBowEvent();
                    break;
                case "archGiveCrystal":
                    ArchGiveCrystalEvent();
                    break;
                case "giveShovel":
                    GiveShovelEvent();
                    break;
                case "giveTriBow":
                    GiveNpcItem("hunter");
                    break;
                case "giveBeePendant":
                    GiveBeePendantEvent();
                    break;
                case "giveFarmerItem":
                    GiveNpcItem("farmer");
                    break;
                case "giveChipmunkItem":
                    GiveNpcItem("chipmunk");
                    break;
                case "arrow_goldcoin":
                    GiveArrowGameRewardEvent();
                    break;
                case "removeGgiveC":
                    RemoveGemsGiveCrystalEvent();
                    break;
                case "removeNgiveH":
                    RemoveNecklaceGiveHeartEvent();
                    break;
                case "race_crystal":
                    GiveRaceCrystalEvent();
                    break;
                case "treeLord_giveSeeds":
                    GiveAcorns();
                    break;
                case "randomRollChests":
                    ChestMinigame_giveItem(choice);
                    break;
                case "dojo_combatScroll":
                    Mod_DojoMasterGiveCombatSkills();
                    break;
                case "dojo_firstAttack":
                    Mod_FirstAttack(choice);
					break;
				case "dojo_secondAttack":
                    Mod_SecondAttack(choice);
                    break;
				case "dojo_thirdAttack":
                    Mod_ThirdAttack(choice);
                    break;
				case "dojo_lastAttack":
                    Mod_LastAttack(choice);
                    break;
                default:
                    orig_LineTrigger(Event, choice);
                    break;
            }
        }

        private static void WitchDialog()
        {
            //Added case when you don't have a bottle.
            if (Game1.Globals.Witch_State < 2)
            {
                if (Game1.CutSceneController != null && Game1.CutSceneController is CS_WitchHut)
                {
                    ((CS_WitchHut)Game1.CutSceneController).DidYouBring();
                }
            }
            else if (Game1.Globals.Witch_State < 3 && Game1.Globals.MainQuestObjective < Globaler.MainGameObjective.jungles_headToTown)
		    {
			    Game1.Globals.Witch_State = 3;
			    Game1.Dialoger.AddLine("Witch: Yes?");
			    Game1.Dialoger.AddLine("Lily: I need help making <R>Nomnom <R>Juice. <B>Gruff won't let me pass his bridge without it.");
			    Game1.Dialoger.AddLine("Witch: That putrid troll is always sick. It's what he deserves! He ate my cat, you know!");
			    Game1.Dialoger.AddLine("Witch: <R>Nomnom <R>Juice is what he calls a <R>Health <R>Potion.");
		    }
		    else if (Game1.Globals.Witch_State < 4)
		    {
			    if (Mod_HasNotCompletedMorkla())
			    {
				    randomLines = new string[4] { "Witch: Please, feel free to use my cauldron anytime.", "Witch: You're too early for the next lesson. Come back later.", "Witch: It's not easy being a witch!", "Witch: Hope everything worked out with <N>Gruff and that <R>Health <R>Potion." };
				    Game1.Dialoger.AddLine(randomLines[Game1.RandomNumber.Next(randomLines.Length)]);
			    }
			    else if (!Game1.Globals.BorrowedJar)
			    {
				    if (Game1.CutSceneController != null && Game1.CutSceneController is CS_WitchHut)
				    {
					    ((CS_WitchHut)Game1.CutSceneController).continueLessonB();
				    }
			    }
			    else
			    {
				    Game1.Globals.Witch_State = 4;
				    Game1.Dialoger.AddLine("Witch: Hello again, are you back for your second lesson?");
				    Game1.Dialoger.AddLine("Witch: Before we begin, please return the <B>bottle you borrowed from me.", "returnBottle", new string[2] { "Return bottle", "Can't yet" });
			    }
		    }
		    else if (Game1.Globals.Witch_State == 4)
		    {
			    Game1.Dialoger.AddLine("Witch: Before we begin, please return the <B>bottle you borrowed from me.", "returnBottle", new string[2] { "Return bottle", "Can't yet" });
		    }
		    else if (Game1.Globals.Witch_State == 5)
		    {
			    if (Game1.CutSceneController != null && Game1.CutSceneController is CS_WitchHut)
			    {
				    ((CS_WitchHut)Game1.CutSceneController).continueLesson1b();
			    }
		    }
		    else if (Game1.Globals.Witch_State == 6)
		    {
			    if (Mod_IsHeadToConstructionNotCompleted())
			    {
				    randomLines = new string[4] { "Witch: Please, feel free to use my cauldron anytime.", "Witch: You're too early for the next lesson. Come back later.", "Witch: It's not easy being a witch!", "Witch: You're on quite the adventure, aren't you?" };
				    Game1.Dialoger.AddLine(randomLines[Game1.RandomNumber.Next(randomLines.Length)]);
			    }
			    else
			    {
				    Game1.Globals.Witch_State = 7;
				    Game1.Dialoger.AddLine("Witch: Hello again! Right on time for the third and final lesson.");
				    Game1.Dialoger.AddLine("Witch: Before we begin, I noticed you aren't actually on my course registry.");
				    Game1.Dialoger.AddLine("Witch: I don't know how it happened, but you have not paid the course fee.");
				    Game1.Dialoger.AddLine("Witch: I'm going to need that <Y>150 <Y>gold before we continue.", "payCourseFee", new string[2] { "Pay course fee", "Not right now" });
			    }
		    }
		    else if (Game1.Globals.Witch_State == 7)
		    {
			    Game1.Dialoger.AddLine("Witch: I don't know how it happened, but you have not paid the course fee.");
			    Game1.Dialoger.AddLine("Witch: I'm going to need that <Y>150 <Y>gold before we continue.", "payCourseFee", new string[2] { "Pay course fee", "Not right now" });
		    }
		    else if (Game1.Globals.Witch_State == 8)
		    {
			    if (Game1.CutSceneController != null && Game1.CutSceneController is CS_WitchHut)
			    {
				    ((CS_WitchHut)Game1.CutSceneController).continueLesson3b();
			    }
		    }
		    else if (Game1.Globals.Witch_State == 10)
		    {
			    Game1.Dialoger.AddLine("Witch: Hope the lessons I taught you are coming in helpful.");
		    }
        }

        private static void MorklaDialog()
        {
            if (Mod_ShouldFishCrabs())
            {
                randomLines = new string[4]
                {
                    "<P>Morkla: Those cursed pirates! They filled my waters with foul sea creatures! Use a <R>Fishing <R>Rod to get them out!",
                    "<P>Morkla: Please, use a <R>Fishing <R>Rod to remove these crabs from around me!",
                    "<P>Morkla: The pirates dumped crabs in the waters around my shell! Use a <R>Fishing <R>Rod to get them out!",
                    "<P>Morkla: You have to help me, you're my only hope."
                };
                if (!Game1.player.Inventory.Contains(EquipableItem.ItemList.FishingRod))
                {
                    randomLines = new string[1]
                    {
                        "<P>Morkla: Go to <J>Anchortown and get a <R>Fishing <R>Rod. Use it to fish the crabs from the waters around my shell!"
                    };
                }

                Game1.Dialoger.AddLine(randomLines[Game1.RandomNumber.Next(randomLines.Length)]);
            }
            else if (Mod_ShouldPlayLowerMorklaDialog())
            {
                Mod_LowerMorkla();
            }
            else
            {
                randomLines = new string[3]
                {
                    "<P>Morkla: The <N>Sunkiss <N>Canyons to the <R>West are a dangerous place...",
                    "<P>Morkla: We do hope you find your brother.", "<P>Morkla: Good luck on your quest."
                };
                Game1.Dialoger.AddLine(randomLines[Game1.RandomNumber.Next(randomLines.Length)]);
            }
        }

        private static void BarbDialog()
        {
            if (Mod_IsSaveBettyNotCompleted())
            {
                Game1.Dialoger.AddLine("Barb: Oh, hey! Sorry, but the bridge is out!");
                Game1.Dialoger.AddLine("Barb: My co-worker Betty disappeared, and she had all the nails!");
                Game1.Dialoger.AddLine("Barb: Please, Miss Knight! Find Betty so we can finish the bridge!");
                if (Mod_IsHeadToConstructionNotCompleted())
                {
                    Game1.Dialoger.AddLine(
                        "Barb: I saw her last just <R>South of here poking around a cave! Please hurry!", "updateMap");
                    Mod_CompleteHeadToConstructionObjective();
                }
                else
                {
                    Game1.Dialoger.AddLine(
                        "Barb: I saw her last just <R>South of here poking around a cave! Please hurry!");
                }
            }
            else
            {
                randomLines = new string[4]
                {
                    "Barb: Thank you again, Miss Knight! You truly are a hero!",
                    "Barb: You're going to cross the bridge to the <P>Periwinkle <P>Woods? Be careful!",
                    "Barb: I've heard an owl hoot on the other side of the river late at night!",
                    "Barb: You saved Betty! We would never have finished the bridge without you!"
                };
                Game1.Dialoger.AddLine(randomLines[Game1.RandomNumber.Next(randomLines.Length)]);
            }
        }

        private static void BlacksmithDialog()
        {
            if (Game1.Globals.MainQuestObjective == Globaler.MainGameObjective.lab_talkToBlacksmith)
            {
                Game1.Dialoger.AddLine(
                    "Blacksmith: Ah, you're still alive and well! Thanks to my superior quality weapons, no doubt.");
                Game1.Dialoger.AddLine(
                    "Blacksmith: Oooh, what's this? These look to be key pieces! Yes, very old, very powerful.");
                Game1.Dialoger.AddLine(
                    "Blacksmith: I can't help you, lass. You see, that which magic separated must be reforged in like manner.");
                Game1.Dialoger.AddLine(
                    "Blacksmith: Since these relics are part of our past, I'd ask your Grandma. She's our town's very own historian!");
                Game1.Globals.MainQuestObjective = Globaler.MainGameObjective.lab_talkToGrandma;
            }
            else if (Mod_HasNotCompletedMorkla())
            {
                if (Game1.Globals.Blacksmith_State == 0)
                {
                    Game1.Globals.Blacksmith_State = 1;
                    Game1.Dialoger.AddLine(
                        "Blacksmith: <B>Lily! I've been trying to think of some way I could help you on your quest to rescue your brother.");
                    Game1.Dialoger.AddLine(
                        "Blacksmith: There is a very ancient weapon called a <R>Bow. It shoots pointy things called arrows.");
                    Game1.Dialoger.AddLine(
                        "Blacksmith: I could build one if I had the materials. For some reason I'm not getting shipments from <J>Anchortown.");
                    Game1.Dialoger.AddLine("Blacksmith: If you're over that way maybe you could check things out.");
                }
                else if (Game1.Globals.Blacksmith_State == 1)
                {
                    Game1.Globals.Blacksmith_State = 2;
                    Game1.Dialoger.AddLine("Blacksmith: The <R>Bow I'm going to build you is going to be great!");
                    Game1.Dialoger.AddLine(
                        "Blacksmith: Have you figured out why I stopped getting shipments from <J>Anchortown?");
                }
                else if (Game1.Globals.Blacksmith_State == 2)
                {
                    Game1.Dialoger.AddLine(
                        "Blacksmith: Have you figured out why I stopped getting shipments from <J>Anchortown?");
                }
            }
            else if (Game1.Globals.Blacksmith_State == 0)
            {
                Game1.Globals.Blacksmith_State = 1;
                Game1.Dialoger.AddLine(
                    "Blacksmith: <B>Lily! I've been trying to think of some way I could help you on your quest to rescue your brother.");
                Game1.Dialoger.AddLine(
                    "Blacksmith: There is a very ancient weapon called a <R>Bow. It shoots pointy things called arrows.");
                Game1.Dialoger.AddLine(
                    "Blacksmith: I could make you one, but the materials are expensive. It would cost you <Y>200 <Y>gold <Y>coins.");
                Game1.Dialoger.AddLine("Blacksmith: Should I get started?", "buyBow",
                    new string[2] { "Pay 200 gold", "Not right now" });
            }
            else if (Game1.Globals.Blacksmith_State == 1 || Game1.Globals.Blacksmith_State == 2)
            {
                Game1.Dialoger.AddLine(
                    "Blacksmith: Now that I'm getting shipments from <J>Anchortown again, I can make you a <R>Bow!");
                Game1.Dialoger.AddLine("Blacksmith: It'll cost you, of course. Blacksmith's gotta make a living.",
                    "buyBow", new string[2] { "Pay 200 gold", "Not right now" });
            }
            else if (Game1.Globals.Blacksmith_State == 3)
            {
                if (Mod_HasReceivedBlacksmithItem())
                {
                    Game1.Dialoger.AddLine("Blacksmith: Take it outside if you want to shoot it.");
                }
                else
                {
                    Game1.Dialoger.AddLine("Blacksmith: I finished your <R>Bow!", "giveBow");
                }
            }
            else if (Game1.Globals.Blacksmith_State == 4)
            {
                Game1.Dialoger.AddLine("Blacksmith: You enjoying that <R>Bow?");
            }
        }

        private static void DarkOwlDialog()
        {
            if (Mod_IsTalkToOwlObjectiveNotCompleted())
            {
                randomLines = new string[2] { "Owl: zzzZZZzzzZZZ...", "Owl: hoo ZZZ hooo..." };
                Game1.Dialoger.AddLine(randomLines[Game1.RandomNumber.Next(randomLines.Length)]);
            }
            else
            {
                Game1.playSoundCue("blank124");
                randomLines = new string[1] { "Owl: Be careful on your quest." };
                Game1.Dialoger.AddLine(randomLines[Game1.RandomNumber.Next(randomLines.Length)]);
            }
        }

        private static void GhostGuardDialog()
        {
            if (Game1.player.ghostTimer > 0 && Mod_HasNeverEnteredMonsterton())
            {
                if (Game1.Globals.lastGhoulixerLevelName == Game1.LevelName && Game1.player.ghostTimer > 10000)
                {
                    Game1.Dialoger.AddLine("Ghost Guard: Oh my gosh! I just saw you die!!!");
                    Game1.Dialoger.AddLine("Ghost Guard: That was quite the specter-cle! But don't panic; death is just a part of life — or soul they say.");
                    Game1.Dialoger.AddLine("Ghost Guard: Please, come in, come in. You boo-long with us now!", "moveGhostGuard");
                }
                else
                {
                    Game1.Dialoger.AddLine("Ghost Guard: Greetings. Woke up on the wrong side of the grass, did ya?");
                    Game1.Dialoger.AddLine("Ghost Guard: It's OK because now you're one of us!");
                    Game1.Dialoger.AddLine("Ghost Guard: You are one of us, right?", "ghostGuard", new string[2] { "BoOoOoOo!", "Ooooohhhh!" });
                }
            }
            else if (Mod_HasNeverEnteredMonsterton())
            {
                Game1.Dialoger.AddLine("Ghost Guard: Stop! Who ghost there?");
                Game1.Dialoger.AddLine("Ghost Guard: Until further notice, we are NOT accepting new mortal visitors at this time.");
                Game1.Dialoger.AddLine("Ghost Guard: I'm afraid it's a dead-end for you! Hah!");
                Game1.Dialoger.AddLine("Ghost Guard: Seriously, go away.");
            }
            else
            {
                Game1.Dialoger.AddLine("Ghost Guard: It's tough being a ghost guard. I need a vacation to the Boo-hamas.");
            }
        }

        private static void FarmerConnyDialog()
        {
            const string mod_giveFarmerItemFlag = "giveFarmerItem";

            if (Game1.Globals.SpiderFarmer_State < 2)
            {
                Game1.Dialoger.AddLine("Farmer Conny: Those dag nabbit spiders!");
                Game1.Dialoger.AddLine(
                    "Farmer Conny: I had to move all my chickens inside the mill or they'd be eaten!");
            }
            else if (Game1.Globals.SpiderFarmer_State == 2)
            {
                Game1.Globals.SpiderFarmer_State = 3;
                Game1.Dialoger.AddLine("Farmer Conny: You did it! Oh, I am so glad!");
                Game1.Dialoger.AddLine("Farmer Conny: Please, take this as a token of my appreciation.",
                    mod_giveFarmerItemFlag);
            }
            else if (Game1.Globals.SpiderFarmer_State == 3)
            {
                Game1.Dialoger.AddLine("Farmer Conny: Now if I could only get these chickens outta here!");
            }
            else if (Game1.Globals.SpiderFarmer_State == 4)
            {
                Game1.Dialoger.AddLine("Farmer Conny: Now I can finally get back to work.");
            }
        }

        private static void DojoMasterDialog()
        {
            //Quete du courrier livraison du paquet.
            if (Game1.Globals.Postal_DeliveryMap == Game1.LevelName && Game1.Globals.Postal_DeliveryStatus == 2)
            {
                if (Game1.Globals.Postal_DeliveryTimer > 0)
                {
                    Game1.Globals.Postal_DeliveryTimer = -3000;
                    Game1.Globals.Postal_DeliveryStatus = 5;
                    Vector3 vector9 = Vector3.Zero;
                    foreach (LevelObject levelObject17 in Game1.CurrentLevel.LevelObjects)
                    {
                        if (levelObject17 is NPC_2)
                        {
                            vector9 = levelObject17.Position;
                        }
                    }
                    Game1.Particles.Add(new P_GiveNPCItem(Game1.player.Position, 38, vector9 + new Vector3(0f, 32f, 0f)));
                    if (Game1.player.Inventory_NE.Contains(EquipableItem.ItemList.Package))
                    {
                        Game1.player.Inventory_NE.Remove(EquipableItem.ItemList.Package);
                    }
                }
                else
                {
                    Game1.Globals.Postal_DeliveryStatus = 3;
                    Game1.Dialoger.AddLine("Dojo Dani: Thanks for trying, but you're too late. Return to the post office and pick up another one.");
                }
            }
            //Si on donne les scrolls au dojo master
            else
            {
                if (RandomizerSettings.GamePlay.RandomizeCombatSkill.HasValue && RandomizerSettings.GamePlay.RandomizeCombatSkill.Value)
                {
                    DojoMasterGiveItem();
                }
                else
                {
                    Orig_DojoMasterGiveItem();
                }
            }
        }

        private static void DojoMasterGiveItem()
        {
            if (Game1.Globals.DojoDani_State < 4)
            {
                RandomizerSingleton singleton = RandomizerSingleton.Instance;

                var item = singleton.GetItemAtLocation("overworld-16x19.tmx", $"Skill_{Game1.Globals.DojoDani_State+1}", Vector3.Zero);

                singleton.GiveItem(item);
                Game1.player.RemoveItem_NEReflection(EquipableItem.ItemList.CombatScroll);
                Game1.Globals.DojoDani_State++;
            }
        }

        private static void Orig_DojoMasterGiveItem()
        {
			if (Game1.Globals.DojoDani_State == 0)
			{
				Game1.Globals.DojoDani_State = 1;
				if (Game1.player.Count_CombatScrolls > 0)
                {
                    Game1.Dialoger.AddLine("Dojo Dani: I see you found another <R>Combat <R>Scroll! I can decipher it for you.", "dojo_combatScroll");
					Game1.Globals.DojoDani_State = 2;
				}
				else
				{
					Game1.Dialoger.AddLine("Dojo Dani: If you find any <R>Combat <R>Scrolls out there, bring them to me straight away!");
					Game1.Dialoger.AddLine("Dojo Dani: I will teach you new moves that will make you a better warrior!");
				}
			}
			else if (Game1.Globals.DojoDani_State == 1)
			{
				if (Game1.player.Count_CombatScrolls > 0)
				{
                    Game1.Dialoger.AddLine("Dojo Dani: I see you found another <R>Combat <R>Scroll! I can decipher it for you.", "dojo_combatScroll");
					Game1.Globals.DojoDani_State = 2;
				}
				else
				{
					Game1.Dialoger.AddLine("Dojo Dani: Have you come by any <R>Combat <R>Scrolls yet?");
					Game1.Dialoger.AddLine("Dojo Dani: Keep an eye out for them! I know there has to be some out there!");
				}
			}
			else if (Game1.Globals.DojoDani_State == 5)
			{
				if (Game1.player.Count_CombatScrolls > 0)
				{
                    Game1.Dialoger.AddLine("Dojo Dani: I see you found another <R>Combat <R>Scroll! I can decipher it for you.", "dojo_combatScroll");
				}
				else
				{
					Game1.Dialoger.AddLine("Dojo Dani: Keep an eye out for the last <R>Combat <R>Scrolls!");
				}
			}
			else if (Game1.Globals.DojoDani_State == 10)
			{
				Game1.Dialoger.AddLine("Dojo Dani: Congrats! You've learnt all the special attacks, but knowledge is nothing without experience.");
				Game1.Dialoger.AddLine("Dojo Dani: And remember to consult the scrolls if you are having trouble performing a special attack.");
			}
			else if (Game1.Globals.DojoDani_State > 1)
			{
				if (Game1.player.Count_CombatScrolls > 0)
				{
					Game1.Dialoger.AddLine("Dojo Dani: I see you found another <R>Combat <R>Scroll! I can decipher it for you.", "dojo_combatScroll");
                    return;
				}
				Game1.Dialoger.AddLine("Dojo Dani: Keep an eye out for those <R>Combat <R>Scrolls!");
				Game1.Dialoger.AddLine("Dojo Dani: And don't forget, you can consult the scrolls if you forget how to perform a special attack.");
			}
			return;
        }

        private static void ChipmunkKingDialog()
        {
            const string mod_giveChipmunkItemEvent = "giveChipmunkItem";

            if (Game1.Globals.Chipmunk_State == 0)
            {
                Game1.Globals.Chipmunk_State = 1;
                Game1.Dialoger.AddLine("Chipmunk King: Welcome to the realm of the mighty Chipmunks!");
                Game1.Dialoger.AddLine("Chipmunk King: Stand fast! Are thou friend or foe?!");
                Game1.Dialoger.AddLine("Chipmunk King: Friend, you say?! I challenge you to prove your allegiance!");
                Game1.Dialoger.AddLine(
                    "Chipmunk King: Bring me <R>100 <R>Apples from across our land. Only then shall you be considered Chipmunk Friend!");
            }
            else if (Game1.Globals.Chipmunk_State == 1)
            {
                Game1.Dialoger.AddLine(
                    "Chipmunk King: Does thou have the <R>100 <R>Apples to prove your undying allegiance to the Chipmunk Realm?!");
                if (Game1.player.Items_Count[8] >= 100)
                {
                    Game1.Globals.Chipmunk_State = 2;
                    Game1.Dialoger.AddLine(
                        "Chipmunk King: A brave knight you are! Behold chipmunks! The tall one has brought <R>100 <R>Apples!");
                    Game1.Dialoger.AddLine(
                        "Chipmunk King: Truly you are friend to the Chipmunks! Forever shall our friendship endure.");
                    Game1.Dialoger.AddLine("Chipmunk King: Take this as a token of our appreciation.",
                        mod_giveChipmunkItemEvent);
                    Game1.player.RemoveIngredientReflection(EquipableItem.IngredientList.Apple, 100);
                }
                else
                {
                    Game1.Dialoger.AddLine(
                        "Chipmunk King: Nay! The tall one has failed our royal request for <R>100 <R>Apples!");
                    Game1.Dialoger.AddLine(
                        "Chipmunk King: Begone, I say! Begone and do not return until your task is complete!");
                }
            }
            else if (Game1.Globals.Chipmunk_State == 2)
            {
                randomLines = new string[4]
                {
                    "Chipmunk King: Behold a true friend of the Chipmunk Realm! The tall one known as <B>Lily!",
                    "Chipmunk King: Tall and stronger than a thousand chipmunks this one is, sworn to protect the weak and defenseless!",
                    "Chipmunk King: Behold! <B>Lily! True friend to the Chipmunk Realm!",
                    "Chipmunk King: The realm of the Chipmunks has been restored by your donation of <R>100 <R>Apples!"
                };
                Game1.Dialoger.AddLine(randomLines[Game1.RandomNumber.Next(randomLines.Length)]);
            }
        }

        private static void BuyItemEvent(string Event, int choice)
        {
            switch (choice)
            {
                case 1:
                    {
                        int num3 = int.Parse(Event.Substring(4, 3));
                        string text = Event.Substring(8, Event.Length - 8);
                        if (Game1.player.Gold >= num3)
                        {
                            Mod_PurchaseItem(text, num3);
                            for (int j = 0; j < Game1.CurrentLevel.LevelObjects.Count; j++)
                            {
                                if (Game1.CurrentLevel.LevelObjects[j] is ShopItem &&
                                    Game1.CurrentLevel.LevelObjects[j].Velocity.X == 1f)
                                {
                                    Game1.CurrentLevel.LevelObjects[j].Velocity.X = 0f;
                                    Game1.CurrentLevel.LevelObjects[j].Row = 24;
                                    Game1.Globals.ShopItems[Game1.CurrentLevel.LevelObjects[j].IDNumber - 1] = 24;
                                    break;
                                }
                            }

                            break;
                        }

                        Game1.Dialoger.AddLine("Lily: I don't have enough gold coins.");
                        if (Game1.LevelName == "pirateShip-shop.tmx")
                        {
                            Game1.Dialoger.AddLine("Pirate Jimmy: You can always come back when you do!");
                        }
                        else
                        {
                            Game1.Dialoger.AddLine("Shop Owner: You can always come back when you do!");
                        }

                        for (int k = 0; k < Game1.CurrentLevel.LevelObjects.Count; k++)
                        {
                            if (Game1.CurrentLevel.LevelObjects[k] is ShopItem)
                            {
                                Game1.CurrentLevel.LevelObjects[k].Velocity.X = 0f;
                            }
                        }

                        break;
                    }
                case 2:
                    {
                        if (Game1.LevelName == "pirateShip-shop.tmx")
                        {
                            Game1.Dialoger.AddLine("Pirate Jimmy: Please come again!");
                        }
                        else
                        {
                            Game1.Dialoger.AddLine("Shop Owner: Please come again!");
                        }

                        for (int i = 0; i < Game1.CurrentLevel.LevelObjects.Count; i++)
                        {
                            if (Game1.CurrentLevel.LevelObjects[i] is ShopItem)
                            {
                                Game1.CurrentLevel.LevelObjects[i].Velocity.X = 0f;
                            }
                        }

                        break;
                    }
            }
        }

        private static void GiveStatueItemEvent(string Event)
        {
            char id = Event[Event.Length - 1];
            switch (id)
            {
                case '0':
                    RandomizerSingleton.Instance.GiveSideQuestReward("frog_statue_award");
                    break;
                case '1':
                    RandomizerSingleton.Instance.GiveSideQuestReward("bunny_statue_award");
                    break;
                case '2':
                    RandomizerSingleton.Instance.GiveSideQuestReward("chipmunk_statue_award");
                    break;
                case '3':
                    RandomizerSingleton.Instance.GiveSideQuestReward("lizard_statue_award");
                    break;
            }
        }

        private static void GiveNpcItem(string npc)
        {
            RandomizerSingleton.Instance.GiveItemAtLocation(npc, Vector3.Zero);
            Game1Extensions.AddLevelPermaObject(npc, Vector3.Zero);
        }

        private static void GivePostalHeartEvent()
        {
            GiveNpcItem("postal_heart");
            Game1.player.giveNewItemDescription = 100;
        }

        private static void GiveFishingHeartEvent()
        {
            Game1.Globals.FishShop_State = 11;
            GiveNpcItem("fisherman");
        }

        private static void GiveFlowerHeartEvent()
        {
            Game1.Globals.FlowerShop_State = 11;
            GiveNpcItem("flowerShop");
        }

        private static void GiveBowEvent()
        {
            Game1.Globals.Blacksmith_State = 4;
            Game1.player.Direction = 3;
            GiveNpcItem("npc21");
        }

        private static void ArchGiveCrystalEvent()
        {
            Game1.player.RemoveItem_NEReflection(EquipableItem.ItemList.CanyonBone, playAnimation: false, 20);
            GiveNpcItem("archCanyon");
        }

        private static void GiveShovelEvent()
        {
            Game1.Globals.ArchJungle_State = 3;
            GiveNpcItem("archJungle");
        }

        private static void GiveBeePendantEvent()
        {
            Game1.Globals.QueenBee_State = 2;
            Game1.player.Inventory_NE.Remove(EquipableItem.ItemList.Honeycomb);
            Game1.player.Count_Honeycombs = 0;
            GiveNpcItem("queenBee");
            Game1.player.Direction = 3;
        }

        private static void GiveArrowGameRewardEvent()
        {
            Game1.Globals.ArrowGame_State = 9;
            GiveNpcItem("arrowGame");
        }

        private static void GiveRaceCrystalEvent()
        {
            Game1.Globals.OWRace_State = 9;
            GiveNpcItem("raceGame");
        }

        private static void GiveAcorns()
        {
            Game1.Globals.TreeLord_State = 1;
            GiveNpcItem("treeLordGiftAcorns");
        }

        private static void Mod_DojoMasterGiveCombatSkills()
        {
            if (Game1.Globals.DojoDani_State == 2)
			{
				Game1.Narrator.AddLine("Grandpa: Well, the special attack that will help <B>Lily the most is ...", 12, "dojo_firstAttack", new string[2] { "Ground Pound", "Whirlwind" });
			}
			else if (Game1.Globals.DojoDani_State == 3)
			{
				if (Game1.player.CombatMove_Pound)
				{
					Game1.Narrator.AddLine("Grandpa: The combat scroll revealed a secret move called the ...", 12, "dojo_secondAttack", new string[2] { "Whirlwind", "Dash Strike" });
				}
				else
				{
					Game1.Narrator.AddLine("Grandpa: The combat scroll revealed a secret move called the ...", 12, "dojo_secondAttack", new string[2] { "Ground Pound", "Dash Strike" });
				}
			}
			else if (Game1.Globals.DojoDani_State == 4)
			{
				if (!Game1.player.CombatMove_Pound)
				{
					Game1.Narrator.AddLine("Grandpa: Well kids, the combat scroll revealed a secret move called the ...", 12, "dojo_thirdAttack", new string[2] { "Ground Pound", "Orb Blast" });
				}
				if (!Game1.player.CombatMove_Roll)
				{
					Game1.Narrator.AddLine("Grandpa: Well kids, the combat scroll revealed a secret move called the ...", 12, "dojo_thirdAttack", new string[2] { "Dash Strike", "Orb Blast" });
				}
				if (!Game1.player.CombatMove_Spin)
				{
					Game1.Narrator.AddLine("Grandpa: Well kids, the combat scroll revealed a secret move called the ...", 12, "dojo_thirdAttack", new string[2] { "Whirlwind", "Orb Blast" });
				}
			}
			else if (Game1.Globals.DojoDani_State == 5)
			{
				if (!Game1.player.CombatMove_Pound)
				{
					Game1.Dialoger.AddLine("Dojo Dani: The pictures in this scroll show a powerful attack called the Ground Pound.", "dojo_lastAttack");
				}
				if (!Game1.player.CombatMove_Roll)
				{
					Game1.Dialoger.AddLine("Dojo Dani: The pictures in this scroll show a powerful attack called the Dash Strike.", "dojo_lastAttack");
				}
				if (!Game1.player.CombatMove_Spin)
				{
					Game1.Dialoger.AddLine("Dojo Dani: The pictures in this scroll show a powerful attack called the Whirlwind.", "dojo_lastAttack");
				}
				if (!Game1.player.CombatMove_Blast)
				{
					Game1.Dialoger.AddLine("Dojo Dani: The pictures in this scroll show a powerful attack called the Orb Blast.", "dojo_lastAttack");
				}
			}
        }

        private static void Mod_FirstAttack(int choice)
        {
            if (choice == 1)
            {
            	Game1.player.CombatMove_Pound = true;
                Game1.player.LearnCombatSwordSkill(new ItemData(ItemType.JumpSlash));
            }
            else
            {
                Game1.player.LearnCombatSwordSkill(new ItemData(ItemType.WhirldWind));
            	Game1.player.CombatMove_Spin = true;
            	Game1.Dialoger.AddLine("Dojo Dani: To perform, hold down # until your roundhouse is charged, then release and immediately press {.");
            }
            Game1.player.RemoveItem_NEReflection(EquipableItem.ItemList.CombatScroll);
            MoveScrolls();
            Game1.Globals.DojoDani_State = 3;
        }

        private static void Mod_SecondAttack(int choice)
        {
            if (choice == 1)
            {
                if (!Game1.player.CombatMove_Pound)
                {
                    Game1.player.LearnCombatSwordSkill(new ItemData(ItemType.JumpSlash));
                    Game1.player.CombatMove_Pound = true;
                    Game1.Dialoger.AddLine("Dojo Dani: Hold down # until your roundhouse is charged, then release and immediately press # again.");
                }
                else
                {
                    Game1.player.LearnCombatSwordSkill(new ItemData(ItemType.WhirldWind));
                    Game1.player.CombatMove_Spin = true;
                    Game1.Dialoger.AddLine("Dojo Dani: To perform, hold down # until your roundhouse is charged, then release and immediately press {.");
                }
            }
            else
            {
                Game1.player.LearnCombatSwordSkill(new ItemData(ItemType.SwordDash));
                Game1.player.CombatMove_Roll = true;
                Game1.Dialoger.AddLine("Dojo Dani: Press ^ to roll. While rolling, press # to strike.");
            }
            Game1.player.RemoveItem_NEReflection(EquipableItem.ItemList.CombatScroll);
            MoveScrolls();
            Game1.Globals.DojoDani_State = 4;
        }

        private static void Mod_ThirdAttack(int choice)
        {
            if (choice == 1)
            {
                if (!Game1.player.CombatMove_Pound)
                {
                    Game1.player.LearnCombatSwordSkill(new ItemData(ItemType.JumpSlash));
                    Game1.player.CombatMove_Pound = true;
                    Game1.Dialoger.AddLine("Dojo Dani: Hold down # until your roundhouse is charged, then release and immediately press # again.");
                }
                else if (!Game1.player.CombatMove_Spin)
                {
                    Game1.player.LearnCombatSwordSkill(new ItemData(ItemType.WhirldWind));
                    Game1.player.CombatMove_Spin = true;
                    Game1.Dialoger.AddLine("Dojo Dani: To perform, hold down # until your roundhouse is charged, then release and immediately press {.");
                }
                else if (!Game1.player.CombatMove_Roll)
                {
                    Game1.player.LearnCombatSwordSkill(new ItemData(ItemType.SwordDash));
                    Game1.player.CombatMove_Roll = true;
                    Game1.Dialoger.AddLine("Dojo Dani: Press ^ to roll. While rolling, press # to strike.");
                }
            }
            else
            {
                Game1.player.LearnCombatSwordSkill(new ItemData(ItemType.OrbBlast));
                Game1.player.CombatMove_Blast = true;
                Game1.Dialoger.AddLine("Dojo Dani: To perform, hold down # until your roundhouse is charged, then release and immediately press $.");
            }
            Game1.player.RemoveItem_NEReflection(EquipableItem.ItemList.CombatScroll);
            MoveScrolls();
            Game1.Globals.DojoDani_State = 5;
        }

        private static void Mod_LastAttack(int choice)
        {
            if (!Game1.player.CombatMove_Pound)
            {
                Game1.player.LearnCombatSwordSkill(new ItemData(ItemType.JumpSlash));
                Game1.player.CombatMove_Pound = true;
                Game1.Dialoger.AddLine("Dojo Dani: Hold down # until your roundhouse is charged, then release and immediately press # again.");
            }
            else if (!Game1.player.CombatMove_Spin)
            {
                Game1.player.LearnCombatSwordSkill(new ItemData(ItemType.WhirldWind));
                Game1.player.CombatMove_Spin = true;
                Game1.Dialoger.AddLine("Dojo Dani: To perform, hold down # until your roundhouse is charged, then release and immediately press {.");
            }
            else if (!Game1.player.CombatMove_Roll)
            {
                Game1.player.LearnCombatSwordSkill(new ItemData(ItemType.SwordDash));
                Game1.player.CombatMove_Roll = true;
                Game1.Dialoger.AddLine("Dojo Dani: Press ^ to roll. While rolling, press # to strike.");
            }
            else if (!Game1.player.CombatMove_Blast)
            {
                Game1.player.LearnCombatSwordSkill(new ItemData(ItemType.OrbBlast));
                Game1.player.CombatMove_Blast = true;
                Game1.Dialoger.AddLine("Dojo Dani: To perform, hold down # until your roundhouse is charged, then release and immediately press $.");
            }
            Game1.player.RemoveItem_NEReflection(EquipableItem.ItemList.CombatScroll);
            MoveScrolls();
            Game1.Globals.DojoDani_State = 10;
            Game1.Achievementer.CheckAchievment(10);
        }

        private static void ChestMinigame_giveItem(int choice)
        {
              switch (choice)
              {
                case 1:
                  if (Game1.player.Gold > 29)
                  {
                      Game1.player.ChangeGoldAmountReflection(-30);
                    for (int index = 0; index < Game1.CurrentLevel.LevelObjects.Count; ++index)
                    {
                      if (Game1.CurrentLevel.LevelObjects[index] is Chest_RandomRoll)
                      {
                        Game1.CurrentLevel.LevelObjects[index].Alive = false;
                        Game1.Particles.Add((Particle) new SmokePuff(Game1.CurrentLevel.LevelObjects[index].Position));
                      }
                    }
                    Game1.playSoundCue("chestFall");
                    Chest_RandomRoll chestRandomRoll1 = new Chest_RandomRoll(new Vector3(288f, 0.0f, 288f));
                    chestRandomRoll1.Position.Y = 700f;
                    chestRandomRoll1.Velocity.Y = -20f;
                    Chest_RandomRoll chestRandomRoll2 = new Chest_RandomRoll(new Vector3(480f, 0.0f, 288f));
                    chestRandomRoll2.Position.Y = 700f;
                    chestRandomRoll2.Velocity.Y = -20f;
                    Chest_RandomRoll chestRandomRoll3 = new Chest_RandomRoll(new Vector3(672f, 0.0f, 288f));
                    chestRandomRoll3.Position.Y = 700f;
                    chestRandomRoll3.Velocity.Y = -20f;

                    if (Game1.Globals.RandomRoll_Interaction < 2)
                    {
                        chestRandomRoll1.IDNumber = 1;
                        chestRandomRoll2.IDNumber = 1;
                        chestRandomRoll3.IDNumber = 1;
                    }
                    else if (Game1.Globals.RandomRoll_Interaction == 2)
                    {
                        chestRandomRoll1.IDNumber = 2;
                        chestRandomRoll2.IDNumber = 2;
                        chestRandomRoll3.IDNumber = 2;
                    }
                    else if (Game1.Globals.RandomRoll_Interaction == 3)
                    {
                        chestRandomRoll1.IDNumber = 3;
                        chestRandomRoll2.IDNumber = 3;
                        chestRandomRoll3.IDNumber = 3;
                    }

                    Game1.CurrentLevel.LevelObjects.Add((LevelObject) chestRandomRoll1);
                    Game1.CurrentLevel.LevelObjects.Add((LevelObject) chestRandomRoll2);
                    Game1.CurrentLevel.LevelObjects.Add((LevelObject) chestRandomRoll3);
                    if (Game1.Globals.RandomRoll_Interaction != 0)
                      break;
                    Game1.Globals.RandomRoll_Interaction = 1;
                    break;
                  }
                  Game1.Dialoger.AddLine("Lily: But I don't have <Y>30 <Y>gold coins.");
                  Game1.Dialoger.AddLine("Gambling Gabby: Come back if you're feeling lucky... and have <Y>30 <Y>gold coins.");
                  break;
                case 2:
                  Game1.Dialoger.AddLine("Gambling Gabby: Come back if you're feeling lucky.");
                  break;
              }
            }

        private static void RemoveGemsGiveCrystalEvent()
        {
            Game1.player.RemoveItem_NEReflection(EquipableItem.ItemList.Ingred_Gem, playAnimation: false, 10);
            GiveNpcItem("ghostCanyon");
            Game1.Globals.Benjamin_State = 10;
        }

        private static void RemoveNecklaceGiveHeartEvent()
        {
            Game1.player.RemoveItem_NEReflection(EquipableItem.ItemList.HeartNecklace);
            GiveNpcItem("ghostJungle");
            Game1.Globals.Rose_State = 10;
        }

        private static bool Mod_ShouldFishCrabs()
        {
            return !Game1Extensions.IsObjectiveCompleted(Globaler.MainGameObjective.jungles_fishCrabsMorkla);
        }

        private static bool Mod_ShouldPlayLowerMorklaDialog()
        {
            return Game1Extensions.IsObjectiveCompleted(Globaler.MainGameObjective.jungles_fishCrabsMorkla) && !Game1Extensions.IsObjectiveCompleted(Globaler.MainGameObjective.jungles_crabsCaughtMorkla);
        }

        private static bool Mod_HasNotCompletedMorkla()
        {
            return !Game1Extensions.IsObjectiveCompleted(Globaler.MainGameObjective.jungles_morklaComplete);
        }

        private static void Mod_LowerMorkla()
        {
            LineTrigger("lowerMorkla", 0);
        }

        private static bool Mod_HasReceivedBlacksmithItem()
        {
            return Game1Extensions.HasLevelPermaObject("npc21");
        }

        private static bool Mod_IsSaveBettyNotCompleted()
        {
            return !Game1Extensions.IsObjectiveCompleted(Globaler.MainGameObjective.dark_saveBetty);
        }

        private static bool Mod_IsHeadToConstructionNotCompleted()
        {
            return !Game1Extensions.IsObjectiveCompleted(Globaler.MainGameObjective.dark_headToConstruction);
        }

        private static void Mod_CompleteHeadToConstructionObjective()
        {
            Game1Extensions.MarkObjectiveComplete(Globaler.MainGameObjective.dark_headToConstruction);
        }

        private static bool Mod_HasNeverEnteredMonsterton()
        {
            return !Game1Extensions.IsObjectiveCompleted(Globaler.MainGameObjective.dark_enterTown);
        }

        public static bool Mod_IsTalkToOwlObjectiveNotCompleted()
        {
            return !Game1Extensions.IsObjectiveCompleted(Globaler.MainGameObjective.dark_talkToOwl);
        }

        private static void Mod_PurchaseItem(string itemName, int price)
        {
            Game1.player.ChangeGoldAmountReflection(price * -1);
            RandomizerSingleton.Instance.GiveItemAtLocation(itemName, Vector3.Zero);
        }
    }
}

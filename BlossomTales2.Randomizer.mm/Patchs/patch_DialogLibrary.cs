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
                case 116:
                    CanyonArchaeologistDialog();
                    break;
                case 125:
                    ColiseumClerkDialog();
                    break;
                case 135:
                    FlowerShopDialog();
                    break;
                case 140:
                    CampCupGameDialog();
                    break;
                case 141:
                    WinCampCupGameDialog();
                    break;
                case 145:
                    TrollHunterDialog();
                    break;
			case 147:
                    DojoMasterDialog();
                    break;
                case 150:
                    QueenBeeDialog();
                    break;
                case 158:
                    LighthouseKeeperDialog();
                    break;
                case 169:
                    GhostRejuvPotionDialog();
                    break;
                case 175:
                    ChipmunkKingDialog();
                    break;
                case 209:
                    GhostBenjaminDialog();
                    break;
                case 210:
                    GhostRoseDialog();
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
                case "treeLord_help":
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
                case "colosseum_enterTournament":
                    EnterTournament(choice);
                    break;
                //The Room easter egg triggers
                case "giveFlowers":
                    Game1.player.GiveIngredientReflection(EquipableItem.IngredientList.Willow, 12);
                    break;
                case "giveMoney":
                    Game1.player.ChangeGoldAmountReflection(-18);
                    break;
                //end easter egg.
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
				    //Removed dialogs
				    Game1.Dialoger.AddLine("Witch: I'm going to need that <Y>150 <Y>gold before we continue.", "payCourseFee", new string[2] { "Pay course fee", "Not right now" });
			    }
		    }
		    else if (Game1.Globals.Witch_State == 7)
		    {
			    //Removed dialogs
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
                //Removed some dialogs
                if (Mod_IsHeadToConstructionNotCompleted())
                {
                    Game1.Dialoger.AddLine("Barb: I saw her last just <R>South of here poking around a cave! Please hurry!", "updateMap");
                    Mod_CompleteHeadToConstructionObjective();
                }
                else
                {
                    Game1.Dialoger.AddLine("Barb: I saw her last just <R>South of here poking around a cave! Please hurry!");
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
                Game1.Dialoger.AddLine("Blacksmith: Ah, you're still alive and well! Thanks to my superior quality weapons, no doubt.");
                Game1.Dialoger.AddLine("Blacksmith: Oooh, what's this? These look to be key pieces! Yes, very old, very powerful.");
                Game1.Dialoger.AddLine("Blacksmith: I can't help you, lass. You see, that which magic separated must be reforged in like manner.");
                Game1.Dialoger.AddLine("Blacksmith: Since these relics are part of our past, I'd ask your Grandma. She's our town's very own historian!");
                Game1.Globals.MainQuestObjective = Globaler.MainGameObjective.lab_talkToGrandma;
            }
            else if (Mod_HasNotCompletedMorkla())
            {
                if (Game1.Globals.Blacksmith_State == 0)
                {
                    Game1.Globals.Blacksmith_State = 1;
                    Game1.Dialoger.AddLine("Blacksmith: <B>Lily! I've been trying to think of some way I could help you on your quest to rescue your brother.");
                    Game1.Dialoger.AddLine("Blacksmith: There is a very ancient weapon called a <R>Bow. It shoots pointy things called arrows.");
                    Game1.Dialoger.AddLine("Blacksmith: I could build one if I had the materials. For some reason I'm not getting shipments from <J>Anchortown.");
                    Game1.Dialoger.AddLine("Blacksmith: If you're over that way maybe you could check things out.");
                }
                else if (Game1.Globals.Blacksmith_State == 1)
                {
                    Game1.Globals.Blacksmith_State = 2;
                    Game1.Dialoger.AddLine("Blacksmith: The <R>Bow I'm going to build you is going to be great!");
                    Game1.Dialoger.AddLine("Blacksmith: Have you figured out why I stopped getting shipments from <J>Anchortown?");
                }
                else if (Game1.Globals.Blacksmith_State == 2)
                {
                    Game1.Dialoger.AddLine("Blacksmith: Have you figured out why I stopped getting shipments from <J>Anchortown?");
                }
            }
            else if (Game1.Globals.Blacksmith_State == 0)
            {
                Game1.Globals.Blacksmith_State = 1;
                //Removed dialogs
                Game1.Dialoger.AddLine("Blacksmith: Should I get started?", "buyBow", new string[2] { "Pay 200 gold", "Not right now" });
            }
            else if (Game1.Globals.Blacksmith_State == 1 || Game1.Globals.Blacksmith_State == 2)
            {
                //Removed dialog
                Game1.Dialoger.AddLine("Blacksmith: It'll cost you, of course. Blacksmith's gotta make a living.", "buyBow", new string[2] { "Pay 200 gold", "Not right now" });
            }
            else if (Game1.Globals.Blacksmith_State == 3)
            {
                if (Mod_HasReceivedBlacksmithItem())
                {
                    Game1.Dialoger.AddLine("Blacksmith: Take it outside if you want to shoot it.");
                }
                else
                {
                    Mod_SkipGiveBowDialog();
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
                Mod_SkipGhostGuardDialog();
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
            if (Game1.Globals.SpiderFarmer_State < 2)
            {
                Game1.Dialoger.AddLine("Farmer Conny: Those dag nabbit spiders!");
                Game1.Dialoger.AddLine("Farmer Conny: I had to move all my chickens inside the mill or they'd be eaten!");
            }
            else if (Game1.Globals.SpiderFarmer_State == 2)
            {
                Game1.Globals.SpiderFarmer_State = 3;
                Mod_SkipFarmerItemDialog();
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

        private static void CanyonArchaeologistDialog()
        {
            if (Game1.Globals.Archaeologist_State == 0)
			{
				Game1.Globals.Archaeologist_State = 1;

				//Removed dialogs
				Game1.Dialoger.AddLine("Archeologist: My only hope is to find all 20 lost bones...");
				if (Game1.player.Count_CanyonBones > 19)
				{
					Game1.Globals.Archaeologist_State = 2;
                    Mod_GiveBonesDialog();
				}
			}
			else if (Game1.Globals.Archaeologist_State == 1)
			{
				if (Game1.player.Count_CanyonBones > 19)
				{
					Game1.Globals.Archaeologist_State = 2;
                    Mod_GiveBonesDialog();
				}
				else if (Game1.player.Count_CanyonBones > 0)
				{
					Game1.Dialoger.AddLine("Archeologist: Thanks for finding some of the missing bones. I'm afraid this archeological find is worthless without every piece.");
					Game1.Dialoger.AddLine("Archeologist: I need a complete specimen to present to my colleagues! And more importantly, to outdo my brother.");
				}
				else
				{
					Game1.Dialoger.AddLine("Archeologist: Yup, I'm missing 20 bones exactly.");
				}
			}
			else if (Game1.Globals.Archaeologist_State == 2)
			{
				Game1.Dialoger.AddLine("Archeologist: Now I just have to remember where each piece went.");
			}
        }

        private static void ColiseumClerkDialog()
        {
            if (Game1.Globals.Colosseum_State == 0)
            {
                Game1.Globals.Colosseum_State = 1;
                //Remove dialogs.
                Game1.Dialoger.AddLine("Guard: It costs <Y>50 <Y>gold <Y>coins to enter. Would you like to participate in the tournament?", "colosseum_enterTournament", new string[2] { "Yes", "No" });
            }
            else if (Game1.Globals.Colosseum_State == 1)
            {
                Game1.Dialoger.AddLine("Guard: Hello again. Did you change your mind? <Y>50 <Y>gold <Y>coins to enter the tournament.", "colosseum_enterTournament", new string[2] { "Pay", "No" });
            }
            else if (Game1.Globals.Colosseum_State == 2)
            {
                Game1.Dialoger.AddLine("Guard: You've already paid the fee. Just walk through the door there. Don't be nervous.", "colosseum_openDoor");
            }
            else if (Game1.Globals.Colosseum_State == 3)
            {
                Game1.Dialoger.AddLine("Guard: No shame in dropping out. Nobody makes it all 10 rounds. <Y>50 <Y>gold <Y>coins to try again.", "colosseum_enterTournament", new string[2] { "Pay", "No" });
            }
            else if (Game1.Globals.Colosseum_State == 4)
            {
                Game1.Globals.Colosseum_State = 5;
                Game1.Dialoger.AddLine("Guard: Ouch! Saw you go down. But glad you are back! <Y>50 <Y>gold <Y>coins to try again.", "colosseum_enterTournament", new string[2] { "Pay", "No" });
            }
            else if (Game1.Globals.Colosseum_State == 10)
            {
                Game1.Dialoger.AddLine("Guard: Congratulations on your victory in the arena! Enjoy your retirement.");
            }
            else
            {
                Game1.Dialoger.AddLine("Guard: You're back! Do you want to enter the tournament? Still just <Y>50 <Y>gold <Y>coins to participate.", "colosseum_enterTournament", new string[2] { "Pay", "No" });
            }
        }

        private static void FlowerShopDialog()
        {
            if (Game1.Globals.Postal_DeliveryStatus == 1 && Game1.Globals.Postal_DeliveryMap == Game1.LevelName)
			{
				Game1.Globals.Postal_DeliveryStatus = 5;
				Vector3 vector2 = Vector3.Zero;
				foreach (LevelObject levelObject16 in Game1.CurrentLevel.LevelObjects)
				{
					if (levelObject16 is NPC_2)
					{
						vector2 = levelObject16.Position;
					}
				}
				Game1.Particles.Add(new P_GiveNPCItem(Game1.player.Position, 30, vector2 + new Vector3(0f, 32f, 0f)));
				if (Game1.player.Inventory_NE.Contains(EquipableItem.ItemList.Letter))
				{
					Game1.player.Inventory_NE.Remove(EquipableItem.ItemList.Letter);
				}
				Game1.Dialoger.AddLine("Flo: My permit approval!! It finally came!");
				Game1.Dialoger.AddLine("Flo: I took a leaf of faith opening my shop before it arrived. Thanks so mulch for the delivery!");
			}
			else if (Game1.Globals.FlowerShop_State == 0)
			{
				Game1.Globals.FlowerShop_State = 1;
                Mod_TheRoomEasterEgg();
            }
			else if (Game1.Globals.FlowerShop_State == 10)
            {
                Mod_SkipFlowerRewardDialog();
            }
			else if (Game1.Globals.FlowerShop_State == 11)
			{
				Game1.Globals.FlowerShop_State = 12;
				Game1.Dialoger.AddLine("Flo: Thanks again for collecting all those flowers for me! Do you have any more you'd like to sell?", "sellFlowers");
			}
			else
			{
				randomLines = new string[5] { "Flo: Do you have any flowers you'd like to sell me?", "Flo: I pay top coin and no I'm not dandelion!", "Flo: Well aren't you a buttercup! What flowers do you have today?!", "Flo: Yes, I pay good coin for flowers! Get clover it!", "Flo: Flowers make my daisy! Have you any for sale!" };
				Game1.Dialoger.AddLine(randomLines[Game1.RandomNumber.Next(randomLines.Length)], "sellFlowers");
			}
        }

        private static void CampCupGameDialog()
        {
            if (Game1.Globals.CampCups_State == 0)
            {
                //Removed dialogs.
                Game1.Dialoger.AddLine("Carnival Worker: Only <Y>15 <Y>gold <Y>coins to play.", "camp_cups_intro", new string[2] { "Play", "No" });
            }
            else if (Game1.Globals.CampCups_State == 1)
            {
                Game1.Dialoger.AddLine("Carnival Worker: You have to select a cup.");
            }
            else if (Game1.Globals.CampCups_State == 2)
            {
                Game1.Dialoger.AddLine("Carnival Worker: Want to try again? Only another <Y>15 <Y>gold <Y>coins.", "camp_cups_again", new string[2] { "Play", "No" });
            }
            else if (Game1.Globals.CampCups_State == 10)
            {
                Game1.Dialoger.AddLine("Carnival Worker: I give up, you are the best.");
            }
        }

        private static void WinCampCupGameDialog()
        {
            Mod_GiveCupItem();
        }

        private static void TrollHunterDialog()
        {
            if (Game1.Globals.trollHunterState == 0)
			{
				Game1.Globals.trollHunterState = 1;
                //Removed some dialogs.
				Game1.Dialoger.AddLine("Hunter Conner: Return to me when you've caught the beastly troll! Now then, I have some weenies to roast!");
			}
			else if (Game1.Globals.trollHunterState == 1)
			{
				randomLines = new string[4] { "Hunter Conner: You must be silent as a mouse and quick as a catch the troll! Be sure to have your wits about you!", "Hunter Conner: Every time I get close to the wild troll, he vanishes like a puff of smoke!", "Hunter Conner: If you can catch the elusive troll, I will create a very powerful <R>Bow for you!", "Hunter Conner: Search the areas around my camp for the beast. I know he must be somewhere nearby." };
				Game1.Dialoger.AddLine(randomLines[Game1.RandomNumber.Next(randomLines.Length)]);
			}
			else if (Game1.Globals.trollHunterState == 2)
			{
				Game1.Globals.trollHunterState = 3;
                Mod_HunterGiveTribow();
            }
			else if (Game1.Globals.trollHunterState == 3)
			{
				randomLines = new string[3] { "Hunter Conner: Dunker and I are going to roast some weenies later!", "Hunter Conner: Who'd ever thought I'd be friends with a troll!", "Hunter Conner: Oi! Dunker, my lad! Let's go fishing later!" };
				Game1.Dialoger.AddLine(randomLines[Game1.RandomNumber.Next(randomLines.Length)]);
			}
        }

        private static void QueenBeeDialog()
        {
            if (Game1.player.Count_Honeycombs > 9)
            {
                Mod_GiveBeeReward();
            }
            else if (Game1.Globals.QueenBee_State == 1)
            {
                Game1.Dialoger.AddLine("Queen Bee: Please, Miss Knight! Return our <R>10 <R>Honeycombs stolen from us and I'll grant you a sweet reward!");
                Game1.Dialoger.AddLine("Queen Bee: The Furcoons probably hide them away all over the place!");
            }
            else if (Game1.Globals.QueenBee_State == 2)
            {
                Game1.Dialoger.AddLine("Queen Bee: Thank you again, kind knight! My bees are forever in your debt.");
            }
        }

        private static void LighthouseKeeperDialog()
        {
            if (Game1.Globals.Lighthouse_State == 0)
            {
                Game1.Globals.Lighthouse_State = 1;
                //Removed dialogs
                Game1.Dialoger.AddLine("Keeper Tegan: Tell ya what, if you fish me up some grub, I'll let you in on a little secret.", "tradeMenu_Lighthouse");
            }
            else if (Game1.Globals.Lighthouse_State == 1)
            {
                //Removed dialogs
                Game1.Dialoger.AddLine("Keeper Tegan: Did you get have any luck with the fish!?", "tradeMenu_Lighthouse");
            }
            else if (Game1.Globals.Lighthouse_State == 2)
            {
                Game1.Globals.Lighthouse_State = 3;
                //Removed dialogs
                Game1.Dialoger.AddLine("Keeper Tegan: The map showed 5 trees arranged in a X. The treasure was buried at the base.");
            }
            else if (Game1.Globals.Lighthouse_State == 3)
            {
                Game1.Dialoger.AddLine("Keeper Tegan: Thank you again for all the fish! Did you find the treasure?");
                Game1.Dialoger.AddLine("Keeper Tegan: On the map the buried treasure was at the base of 5 trees arranged in an X.");
            }
            else if (Game1.Globals.Lighthouse_State == 4)
            {
                Game1.Dialoger.AddLine("Keeper Tegan: You found the treasure but you didn't open it?");
                Game1.Dialoger.AddLine("Keeper Tegan: I understand. You are worried about the pirate curse. It's probably not worth the risk.");
            }
            else if (Game1.Globals.Lighthouse_State == 5)
            {
                Game1.Dialoger.AddLine("Keeper Tegan: Make good use of that pirate booty!");
            }
        }

        private static void GhostRejuvPotionDialog()
        {
            //Mod moved item check to top to skip dialog.
            if (Mod_CanCompleteGhostRejuvQuest())
            {
                ((CS_Cemetery)Game1.CutSceneController).rejuvPotionFound();
            }
            else if (Game1.Globals.ghostRejuvPotionState == 0)
            {
                Game1.Globals.ghostRejuvPotionState = 1;
                //Removed dialog
                Game1.Dialoger.AddLine("Ghost: Please! Oh please! Would you go and find me a <R>Rejuvenation <R>Potion so that I may return to life?");
            }
            else if (Game1.Globals.ghostRejuvPotionState == 1 && !Game1.player.Inventory.Contains(EquipableItem.ItemList.Jar_Resurrection))
            {
                Game1.Dialoger.AddLine("Ghost: Please! Oh please! Would you go and find me a <R>Rejuvenation <R>Potion so that I may return to life?");
            }
            else if (Game1.Globals.ghostRejuvPotionState == 2)
            {
                Game1.Dialoger.AddLine("Villager: Thank you again! It feels good to be alive!!!");
            }
        }

        private static void ChipmunkKingDialog()
        {
            if (Game1.Globals.Chipmunk_State == 0)
            {
                Game1.Globals.Chipmunk_State = 1;
                //Removed dialogs.
                Game1.Dialoger.AddLine("Chipmunk King: Bring me <R>100 <R>Apples from across our land. Only then shall you be considered Chipmunk Friend!");
            }
            else if (Game1.Globals.Chipmunk_State == 1)
            {
                //Removed dialog
                if (Game1.player.Items_Count[8] >= 100)
                {
                    Game1.Globals.Chipmunk_State = 2;
                    //Removed dialog
                    Game1.player.tweener.Timer(0.1f).OnComplete(Mod_SkipChipmunkDialog);
                    Game1.player.RemoveIngredientReflection(EquipableItem.IngredientList.Apple, 100);
                }
                else
                {
                    Game1.Dialoger.AddLine("Chipmunk King: Nay! The tall one has failed our royal request for <R>100 <R>Apples!");
                    Game1.Dialoger.AddLine("Chipmunk King: Begone, I say! Begone and do not return until your task is complete!");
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

        private static void GhostBenjaminDialog()
        {
            //Moved quest completion to the top to skip first dialog.
            if (Mod_CanCompleteGhostBenjaminQuest())
            {
                Game1.Dialoger.AddLine("Benjamin: A deal is a deal! May my <G>Energy <G>Crystal serve you well in your future adventures.", "removeGgiveC");
            }
            else if (Game1.Globals.Benjamin_State == 0)
            {
                Game1.Globals.Benjamin_State = 1;
                //Removed dialogs
                Game1.Dialoger.AddLine("Benjamin: If you fetch me <D>10 <D>Blue <D>Gems I would be willing to part with my precious rare <G>Energy <G>Crystal!");
            }
            else if (Game1.Globals.Benjamin_State == 10)
            {
                Game1.Dialoger.AddLine("Benjamin: Thanks for the trade.");
            }
            else
            {
                Game1.Dialoger.AddLine("Benjamin: Did you get me <D>10 <D>Blue <D>Gems?");
            }
        }

        private static void GhostRoseDialog()
        {
            //Mod move the give necklace to the top to skip dialogs.
            if (Mod_CanCompleteGhostRoseQuest())
            {
                Mod_SkipGhostRoseRewardDialog();
            }
            else if (Game1.Globals.Rose_State == 0)
            {
                Game1.Globals.Rose_State = 1;
                Game1.Dialoger.AddLine("Rose: Oh no! Where is it?! I've lost my <R>Heart <R>Shaped <R>Necklace!");
                //Removed dialogs.
            }
            else if (Game1.Globals.Rose_State == 10)
            {
                Game1.Dialoger.AddLine("Rose: Thank you so much for returning my necklace.");
            }
            else
            {
                Game1.Dialoger.AddLine("Rose: Have you found my <R>Heart <R>Shaped <R>Necklace? I threw it in the ocean just <R>South of here.");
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
            GiveNpcItem("treeLordGiftAcorns");
        }

        private static void Mod_DojoMasterGiveCombatSkills()
        {
            if (Game1.Globals.DojoDani_State == 2)
			{
                //Removed dialogs
				Game1.Narrator.AddLine("Grandpa: Well, the special attack that will help <B>Lily the most is ...", 12, "dojo_firstAttack", new string[2] { "Ground Pound", "Whirlwind" });
			}
			else if (Game1.Globals.DojoDani_State == 3)
			{
				if (Game1.player.CombatMove_Pound)
				{
                    //Removed dialogs
					Game1.Narrator.AddLine("Grandpa: The combat scroll revealed a secret move called the ...", 12, "dojo_secondAttack", new string[2] { "Whirlwind", "Dash Strike" });
				}
				else
				{
                    //Removed dialogs
					Game1.Narrator.AddLine("Grandpa: The combat scroll revealed a secret move called the ...", 12, "dojo_secondAttack", new string[2] { "Ground Pound", "Dash Strike" });
				}
			}
			else if (Game1.Globals.DojoDani_State == 4)
			{
				if (!Game1.player.CombatMove_Pound)
				{
                    //Removed dialogs
					Game1.Narrator.AddLine("Grandpa: Well kids, the combat scroll revealed a secret move called the ...", 12, "dojo_thirdAttack", new string[2] { "Ground Pound", "Orb Blast" });
				}
				if (!Game1.player.CombatMove_Roll)
				{
                    //Removed dialogs
					Game1.Narrator.AddLine("Grandpa: Well kids, the combat scroll revealed a secret move called the ...", 12, "dojo_thirdAttack", new string[2] { "Dash Strike", "Orb Blast" });
				}
				if (!Game1.player.CombatMove_Spin)
				{
                    //Removed dialogs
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
                Game1.Dialoger.AddLine("Dojo Dani: Hold down # until your roundhouse is charged, then release and immediately press # again.");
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

        private static void EnterTournament(int choice)
        {
            if (choice == 1)
            {
                if (Game1.player.Gold >= 50)
                {
                    Game1.player.ChangeGoldAmountReflection(-50);
                    foreach (LevelObject levelObject2 in Game1.CurrentLevel.LevelObjects)
                    {
                        if (levelObject2 is DoorGate)
                        {
                            levelObject2.Velocity.Y = 0f;
                        }
                    }
                    Game1.Globals.Colosseum_State = 2;
                    //Removed dialog
                }
                else
                {
                    Game1.Dialoger.AddLine("Guard: Come back when you have <Y>50 <Y>gold <Y>coins.");
                }
            }
            else
            {
                Game1.Dialoger.AddLine("Guard: That's probably for the best.");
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

        private static void Mod_HunterGiveTribow()
        {
            LineTrigger("giveTriBow",0);
        }

        private static void Mod_SkipGiveBowDialog()
        {
            LineTrigger("giveBow",0);
        }

        private static void Mod_SkipFarmerItemDialog()
        {
            LineTrigger("giveFarmerItem", 0);
        }

        private static void Mod_GiveCupItem()
        {
            LineTrigger("camp_cups_goldcoin", 0);
        }

        private static void Mod_SkipGhostGuardDialog()
        {
            LineTrigger("moveGhostGuard", 0);
        }

        private static void Mod_SkipGhostRoseRewardDialog()
        {
            LineTrigger("removeNgiveH", 0);
        }

        private static void Mod_GiveBonesDialog()
        {
            LineTrigger("archGiveCrystal", 0);
        }

        private static void Mod_GiveBeeReward()
        {
            LineTrigger("giveBeePendant", 0);
        }

        private static void Mod_SkipChipmunkDialog()
        {
            LineTrigger("giveChipmunkItem", 0);
        }

        private static void Mod_SkipFlowerRewardDialog()
        {
            LineTrigger("giveFlowerHeart", 0);
        }

        private static bool Mod_CanCompleteGhostRejuvQuest()
        {
            return Game1.Globals.ghostRejuvPotionState < 2 && Game1.player.Inventory.Contains(EquipableItem.ItemList.Jar_Resurrection);
        }

        private static bool Mod_CanCompleteGhostBenjaminQuest()
        {
            return Game1.Globals.Benjamin_State < 10 && Game1.player.Count_Gems > 9;
        }

        private static bool Mod_CanCompleteGhostRoseQuest()
        {
            return Game1.Globals.Rose_State < 10 && Game1.player.Inventory_NE.Contains(EquipableItem.ItemList.HeartNecklace);
        }

        private static void Mod_TheRoomEasterEgg()
        {
            Game1.Dialoger.AddLine("Lily: Hiii.");
            Game1.Dialoger.AddLine("Flo: Can I help you?");
            Game1.Dialoger.AddLine("Lily: Yea, can I have a dozen red roses please?");
            Game1.Dialoger.AddLine("Flo: Oh hi <B>Lily, I didn't know it was you.");
            Game1.Dialoger.AddLine("Flo: Here you go.", "giveFlowers");
            Game1.Dialoger.AddLine("Lily: That's meee.");
            Game1.Dialoger.AddLine("Lily: How much is it?");
            Game1.Dialoger.AddLine("Flo: It'll be <Y>18 <Y>gold <Y>coins.", "giveMoney");
            Game1.Dialoger.AddLine("Lily: Here you gooo, keep the change. \nHi doggie.");
            Game1.Dialoger.AddLine("Flo: You're my favorite customer.");
            Game1.Dialoger.AddLine("Lily: Thanks a lot, byyye.");
            Game1.Dialoger.AddLine("Flo: Ba-bye..");
        }
    }
}

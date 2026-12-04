// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Collections.Generic;
using System.Reflection;
using Microsoft.Xna.Framework;

namespace BlossomTales2
{
    public class patch_SpawnRectangle : SpawnRectangle
    {
        public patch_SpawnRectangle(Vector3 position) : base(position)
        {
        }

        private int choiceStep;

        private void Mod_CloseDoors()
        {
            MethodInfo info = typeof(SpawnRectangle).GetMethod("CloseDoors", BindingFlags.NonPublic | BindingFlags.Instance);
            info.Invoke(this, null);
        }

        private void Mod_SwitchWalls()
        {
            MethodInfo info = typeof(SpawnRectangle).GetMethod("SwitchWalls", BindingFlags.NonPublic | BindingFlags.Instance);
            info.Invoke(this, null);
        }

        private void Step(int trigNum, int step)
        {
            if ((Game1.player.CurrentAnimation == Player.Animations.Run_Down || Game1.player.CurrentAnimation == Player.Animations.Run_Side || Game1.player.CurrentAnimation == Player.Animations.Run_Up) && Game1.player.Frame == 5)
            {
                Game1.player.Frame = 0;
            }

            switch (step)
            {
                case 1:
                    if (Velocity.Y == 0f)
                    {
                        Mod_CloseDoors();
                    }

                    if (SwitchRaisingWalls)
                    {
                        Mod_SwitchWalls();
                    }

                    Game1.player.RemovePlayerControls = true;
                    break;
                case 2:
                    Mod_SpawnStep2();
                    break;
            }

            if (trigNum == 3)
            {
                switch (step)
                {
                    case 2:
                        {
                            List<Point> list = new List<Point>();
                            for (int num = 0; num < (int)Velocity.X; num++)
                            {
                                int num2 = (int)Position.X / 64;
                                int num3 = (int)Position.Z / 64;
                                num2 += Game1.RandomNumber.Next(1, (int)Size.X / 16);
                                num3 += Game1.RandomNumber.Next(1, (int)Size.Z / 16);
                                int num4 = (int)Game1.player.Position.X / 64;
                                int num5 = (int)Game1.player.Position.Z / 64;
                                int num6 = 100;
                                list.Add(new Point(num4 + 1, num5 + 1));
                                list.Add(new Point(num4, num5 + 1));
                                list.Add(new Point(num4 - 1, num5 + 1));
                                list.Add(new Point(num4 + 1, num5 - 1));
                                list.Add(new Point(num4, num5 - 1));
                                list.Add(new Point(num4 - 1, num5 - 1));
                                list.Add(new Point(num4 + 1, num5));
                                list.Add(new Point(num4, num5));
                                list.Add(new Point(num4 - 1, num5));
                                while (Game1.CurrentLevel.Grid_Collision[num3, num2] != 0 || (list.Contains(new Point(num2, num3)) && num6 > 0))
                                {
                                    num6--;
                                    num2 = (int)Position.X / 64;
                                    num3 = (int)Position.Z / 64;
                                    num2 += Game1.RandomNumber.Next(1, (int)Size.X / 16);
                                    num3 += Game1.RandomNumber.Next(1, (int)Size.Z / 16);
                                }

                                Vector3 vector = new Vector3(num2 * 64 + 32, 0f, num3 * 64 + 32);
                                if (Game1.CurrentLevel.Name.Contains("morkla-17") /* Split if in two in order to handle the overworld changes*/)
                                {
                                    if (IDNumber == 1)
                                    {
                                        num3 -= Game1.RandomNumber.Next(1, 8);
                                        PirateRapier pirateRapier = new PirateRapier(vector);
                                        pirateRapier.SecondTimer = 1000;
                                        pirateRapier.AttackRadius = new Point(700, 700);
                                        Game1.CurrentLevel.Enemies.Add(pirateRapier);
                                        Game1.Particles.Add(new BlackSmokeA(vector + new Vector3(0f, 0f, 16f)));
                                        LightOrb lightOrb = new LightOrb(vector);
                                        lightOrb.scaleThis(Game1.RandomNumber.Next(8, 12), 0.5f, fadeOut: true, 0, 0f);
                                        Game1.Particles.Add(lightOrb);
                                    }
                                }
                                else if (Game1.CurrentLevel.Name.Contains("overworld-21x18.tmx"))
                                {
                                    if (IDNumber == 1)
                                    {
                                        num3 -= Game1.RandomNumber.Next(1, 8);
                                        //Added random choice
                                        Enemy pirateRapier = Game1.RandomNumber.Next(0, 2) == 0 ? new PirateRapier(vector) : new CanyonArcher(vector) as Enemy;
                                        pirateRapier.SecondTimer = 1000;
                                        pirateRapier.AttackRadius = new Point(700, 700);
                                        Game1.CurrentLevel.Enemies.Add(pirateRapier);
                                        Game1.Particles.Add(new BlackSmokeA(vector + new Vector3(0f, 0f, 16f)));
                                        LightOrb lightOrb = new LightOrb(vector);
                                        lightOrb.scaleThis(Game1.RandomNumber.Next(8, 12), 0.5f, fadeOut: true, 0, 0f);
                                        Game1.Particles.Add(lightOrb);
                                    }
                                }
                                else if (Game1.CurrentLevel.Name == "overworld-19x21.tmx")
                                {
                                    num3 -= Game1.RandomNumber.Next(1, 8);
                                    //Added random choice
                                    Enemy snail = Game1.RandomNumber.Next(0, 2) == 0 ? new Snail(vector) : new Wolf(vector) as Enemy;
                                    snail.AttackTimer = 1000;
                                    snail.AttackRadius = new Point(700, 700);
                                    Game1.CurrentLevel.Enemies.Add(snail);
                                    Game1.Particles.Add(new BlackSmokeA(vector + new Vector3(0f, 0f, 16f)));
                                    LightOrb lightOrb2 = new LightOrb(vector);
                                    lightOrb2.scaleThis(Game1.RandomNumber.Next(8, 12), 0.5f, fadeOut: true, 0, 0f);
                                    Game1.Particles.Add(lightOrb2);
                                }
                                else if (Game1.CurrentLevel.Name == "jungles-24x22.tmx")
                                {
                                    num3 -= Game1.RandomNumber.Next(1, 8);
                                    //Added random choice
                                    Enemy frogBurp = Game1.RandomNumber.Next(0, 2) == 0 ? new FrogBurp(vector) : new Furcoon(vector) as Enemy;
                                    frogBurp.AttackTimer = 1000;
                                    frogBurp.AttackRadius = new Point(700, 700);
                                    Game1.CurrentLevel.Enemies.Add(frogBurp);
                                    Game1.Particles.Add(new BlackSmokeA(vector + new Vector3(0f, 0f, 16f)));
                                    LightOrb lightOrb3 = new LightOrb(vector);
                                    lightOrb3.scaleThis(Game1.RandomNumber.Next(8, 12), 0.5f, fadeOut: true, 0, 0f);
                                    Game1.Particles.Add(lightOrb3);
                                }
                                else if (Game1.CurrentLevel.Name == "overworld-25x18.tmx")
                                {
                                    num3 -= Game1.RandomNumber.Next(1, 8);
                                    //Added random choice
                                    Enemy darkZombie = Game1.RandomNumber.Next(0, 2) == 0 ? new DarkZombie(vector) : new CanyonSkeleton(vector) as Enemy;
                                    darkZombie.AttackTimer = 1000;
                                    darkZombie.AttackRadius = new Point(700, 700);
                                    Game1.CurrentLevel.Enemies.Add(darkZombie);
                                    Game1.Particles.Add(new BlackSmokeA(vector + new Vector3(0f, 0f, 16f)));
                                    LightOrb lightOrb4 = new LightOrb(vector);
                                    lightOrb4.scaleThis(Game1.RandomNumber.Next(8, 12), 0.5f, fadeOut: true, 0, 0f);
                                    Game1.Particles.Add(lightOrb4);
                                }
                                else if (Game1.CurrentLevel.Name == "temple-10.tmx")
                                {
                                    if (IDNumber == 1)
                                    {
                                        num3 -= Game1.RandomNumber.Next(1, 8);
                                        CanyonBat canyonBat = new CanyonBat(vector);
                                        canyonBat.AttackRadius = new Point(700, 700);
                                        Game1.CurrentLevel.Enemies.Add(canyonBat);
                                        Game1.Particles.Add(new BlackSmokeA(vector + new Vector3(0f, 0f, 16f)));
                                        LightOrb lightOrb5 = new LightOrb(vector);
                                        lightOrb5.scaleThis(Game1.RandomNumber.Next(8, 12), 0.5f, fadeOut: true, 0, 0f);
                                        Game1.Particles.Add(lightOrb5);
                                    }
                                }
                                else if (Game1.CurrentLevel.Name == "mansion-3.tmx")
                                {
                                    TerraOzzling terraOzzling = new TerraOzzling(vector);
                                    terraOzzling.AttackRadius = new Point(700, 700);
                                    Game1.CurrentLevel.Enemies.Add(terraOzzling);
                                    Game1.Particles.Add(new BlackSmokeA(vector + new Vector3(0f, terraOzzling.puffOffset, 0f)));
                                }
                                else if (Game1.CurrentLevel.Name == "mansion-11.tmx")
                                {
                                    DarkAxeGuy darkAxeGuy = new DarkAxeGuy(vector);
                                    darkAxeGuy.AttackRadius = new Point(700, 700);
                                    Game1.CurrentLevel.Enemies.Add(darkAxeGuy);
                                    Game1.Particles.Add(new BlackSmokeA(vector + new Vector3(0f, darkAxeGuy.puffOffset, 0f)));
                                }
                                else if (Game1.CurrentLevel.Name == "mansion-19.tmx")
                                {
                                    DarkReaper darkReaper = new DarkReaper(vector);
                                    darkReaper.AttackRadius = new Point(700, 700);
                                    Game1.CurrentLevel.Enemies.Add(darkReaper);
                                    Game1.Particles.Add(new BlackSmokeA(vector + new Vector3(0f, darkReaper.puffOffset, 0f)));
                                }
                                else if (Game1.CurrentLevel.Name == "mansion-21.tmx")
                                {
                                    DarkCouch darkCouch = new DarkCouch(vector);
                                    darkCouch.AttackRadius = new Point(700, 700);
                                    Game1.CurrentLevel.Enemies.Add(darkCouch);
                                    Game1.Particles.Add(new BlackSmokeA(vector + new Vector3(0f, darkCouch.puffOffset, 0f)));
                                }
                                else if (Game1.CurrentLevel.Name == "castle-11.tmx")
                                {
                                    LabCyclops labCyclops = new LabCyclops(vector);
                                    labCyclops.AttackRadius = new Point(700, 700);
                                    Game1.CurrentLevel.Enemies.Add(labCyclops);
                                    Game1.Particles.Add(new BlackSmokeA(vector + new Vector3(0f, labCyclops.puffOffset, 0f)));
                                }
                                else if (Game1.CurrentLevel.Name == "temple-7-8.tmx")
                                {
                                    CanyonArcher canyonArcher = new CanyonArcher(vector);
                                    canyonArcher.AttackRadius = new Point(700, 700);
                                    Game1.CurrentLevel.Enemies.Add(canyonArcher);
                                    Game1.Particles.Add(new BlackSmokeA(vector + new Vector3(0f, canyonArcher.puffOffset, 0f)));
                                }
                                else if (Game1.CurrentLevel.Name == "temple-15-16.tmx")
                                {
                                    Cactus cactus = new Cactus(vector);
                                    cactus.AttackRadius = new Point(700, 700);
                                    Game1.CurrentLevel.Enemies.Add(cactus);
                                    Game1.Particles.Add(new BlackSmokeA(vector + new Vector3(0f, cactus.puffOffset, 0f)));
                                }
                                else
                                {
                                    Rat rat = new Rat(vector);
                                    rat.AttackRadius = new Point(700, 700);
                                    Game1.CurrentLevel.Enemies.Add(rat);
                                    Game1.Particles.Add(new BlackSmokeA(vector + new Vector3(0f, rat.puffOffset, 0f)));
                                }

                                list.Add(new Point(num2 + 1, num3 + 1));
                                list.Add(new Point(num2, num3 + 1));
                                list.Add(new Point(num2 - 1, num3 + 1));
                                list.Add(new Point(num2 + 1, num3 - 1));
                                list.Add(new Point(num2, num3 - 1));
                                list.Add(new Point(num2 - 1, num3 - 1));
                                list.Add(new Point(num2 + 1, num3));
                                list.Add(new Point(num2, num3));
                                list.Add(new Point(num2 - 1, num3));
                            }

                            break;
                        }
                    case 3:
                        choiceStep = 0;
                        //Removed all choice code.
                        break;
                }
            }
            else if (step == 1 && trigNum == 4)
            {
                _ = Game1.CurrentLevel.Name == "Overworld-28x24.tmx";
            }
        }

        private void Mod_SpawnStep2()
        {
            Game1.player.RemovePlayerControls = false;
        }
    }
}

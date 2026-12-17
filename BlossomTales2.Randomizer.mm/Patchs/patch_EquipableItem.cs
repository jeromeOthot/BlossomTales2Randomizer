// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel;
using MonoMod;

namespace BlossomTales2
{
    public class patch_EquipableItem : EquipableItem
    {
        public static string ReturnItemName(patch_EquipableItem.ItemList item)
        {
            switch (item)
            {
              case patch_EquipableItem.ItemList.Sword:
                return "Sword";
              case patch_EquipableItem.ItemList.Shield:
                return "Shield";
              case patch_EquipableItem.ItemList.Bow:
                return "Bow & Arrows";
              case patch_EquipableItem.ItemList.Bombs:
                return "Bombs";
              case patch_EquipableItem.ItemList.Boomerang:
                return "Boomerang";
              case patch_EquipableItem.ItemList.Tomahawk:
                return "Tomahawk";
              case patch_EquipableItem.ItemList.Torch:
                return "Torch";
              case patch_EquipableItem.ItemList.FishingRod:
                return "Fishing Rod";
              case patch_EquipableItem.ItemList.Accordian:
                return "Accordion";
              case patch_EquipableItem.ItemList.Guitar:
                return "Guitar";
              case patch_EquipableItem.ItemList.RexTeleporter:
                return "Teleporter";
              case patch_EquipableItem.ItemList.Jar_Empty:
                return "Empty Bottle";
              case patch_EquipableItem.ItemList.Jar_Health:
                return "Health";
              case patch_EquipableItem.ItemList.Jar_ReduceCost:
                return "Mushroom Soup";
              case patch_EquipableItem.ItemList.Jar_DoubleDamage:
                return "Double Damage";
              case patch_EquipableItem.ItemList.Jar_SlowTime:
                return "Slow Time";
              case patch_EquipableItem.ItemList.Jar_BubbleShield:
                return "Bubble Shield";
              case patch_EquipableItem.ItemList.Jar_ArmorOrbs:
                return "Orb Shield";
              case patch_EquipableItem.ItemList.Jar_Resurrection:
                return "Rejuvenation";
              case patch_EquipableItem.ItemList.Jar_Ghost:
                return "Ghoul-ixir";
              case patch_EquipableItem.ItemList.Jar_Fire:
                return "Dragonheart";
              case patch_EquipableItem.ItemList.Jar_Speedster:
                return "Speedster";
              case patch_EquipableItem.ItemList.Jar_Sludge:
                return "Sludge";
              case patch_EquipableItem.ItemList.GrappleHook:
                return "Yo-Yo";
              case patch_EquipableItem.ItemList.Empty:
                return "Empty";
              case patch_EquipableItem.ItemList.Gold_Key:
                return "Key";
              case patch_EquipableItem.ItemList.HeartQ_1:
                return "Quarter Heart";
              case patch_EquipableItem.ItemList.Crystal:
                return "Quarter Crystal";
              case patch_EquipableItem.ItemList.Ingred_Gem:
                return "Gem";
              case patch_EquipableItem.ItemList.Letter:
                return "Letter";
              case patch_EquipableItem.ItemList.BeeMedallion:
                return "Bee Medallion";
              case patch_EquipableItem.ItemList.Honeycomb:
                return "Honeycomb";
              case patch_EquipableItem.ItemList.CanyonBone:
                return "Old Bone";
              case patch_EquipableItem.ItemList.TriBow:
                return "Tri-Bow";
              case patch_EquipableItem.ItemList.Package:
                return "Package";
              case patch_EquipableItem.ItemList.Shovel:
                return "Shovel";
              case patch_EquipableItem.ItemList.HeartNecklace:
                return "Necklace";
              case patch_EquipableItem.ItemList.TreeSeed:
                return "Tree Seed";
              case patch_EquipableItem.ItemList.WoodShield:
                return "Wood Shield";
              case patch_EquipableItem.ItemList.GreenGem:
                return "Green Gem";
              case patch_EquipableItem.ItemList.BlueGem:
                return "Blue Gem";
              case patch_EquipableItem.ItemList.Flippers:
                return "Floaties";
              case patch_EquipableItem.ItemList.MirrorShield:
                return "Mirror Shield";
              case patch_EquipableItem.ItemList.CombatScroll:
                return "Combat Scroll";
              case patch_EquipableItem.ItemList.MinotaurCoin:
                return "Minotaur Coin";
              case patch_EquipableItem.ItemList.WhirldWind:
                return "WhirldWind Skill";
              case patch_EquipableItem.ItemList.JumpSlash:
                  return "JumpSlash Skill";
              case patch_EquipableItem.ItemList.SwordDash:
                  return "SwordDash Skill";
              case patch_EquipableItem.ItemList.OrbBlast:
                  return "OrbBlast Skill";
              default:
                return "No name";
            }
        }
        [MonoModEnumReplace]
        public enum ItemList
        {
            Sword,
            Shield,
            Bow,
            Bombs,
            Boomerang,
            Tomahawk,
            Torch,
            FishingRod,
            Accordian,
            Guitar,
            RexTeleporter,
            Jar_Empty,
            Jar_Health,
            Jar_ReduceCost,
            Jar_DoubleDamage,
            Jar_SlowTime,
            Jar_BubbleShield,
            Jar_ArmorOrbs,
            Jar_Resurrection,
            Jar_Ghost,
            Jar_Fire,
            Jar_Speedster,
            Jar_Sludge,
            GrappleHook,
            Empty,
            Gold_Key,
            HeartQ_1,
            HeartQ_4,
            Crystal,
            Ingred_Gem,
            Letter,
            BeeMedallion,
            Honeycomb,
            CanyonBone,
            ResurrectionFlower,
            Crystal_4,
            TriBow,
            Five_Gems,
            Package,
            Shovel,
            KeyPiece1,
            KeyPiece2,
            KeyPiece3,
            HeartNecklace,
            TreeSeed,
            GoldCoin,
            WoodSword,
            WoodShield,
            GreenGem,
            BlueGem,
            Flippers,
            MirrorShield,
            KingSword,
            CombatScroll,
            MinotaurCoin,
            Falcon,

            //Songs
            [Description("Minuet of the Desert")]
            OpenSesame,
            [Description("Aria to the Morning")]
            WakeUp,
            [Description("Rising Wind Sonata")]
            SummonBalloon,
            [Description("Concerto of the Hoof")]
            CallHorse,
            [Description("Overture of the Wise")]
            GrandpaHint,

            //Combat sword skills
            [Description("WhirldWind Skill")]
            WhirldWind,
            [Description("JumpSlash Skill")]
            JumpSlash,
            [Description("SwordDash Skill")]
            SwordDash,
            [Description("OrbBlast Skill")]
            OrbBlast,
        }
    }
}

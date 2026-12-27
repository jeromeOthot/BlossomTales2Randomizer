﻿// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel;
using MonoMod;

namespace BlossomTales2
{
    public class patch_EquipableItem : EquipableItem
    {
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

            //Combat sword skills
            //Recipes
            [Description("Recipe Health")]
            RecipeHealth,
            [Description("Recipe Rejuvenation")]
            RecipeRejuvenation,
            [Description("Recipe Mushroom Soup")]
            RecipeMushroomSoup,
            [Description("Recipe Dragonheart")]
            RecipeDragonheart,
            [Description("Recipe Speedster")]
            RecipeSpeedster,
            [Description("Recipe Slow Time")]
            RecipeSlowTime,
            [Description("Recipe Double Damage")]
            RecipeDoubleDamage,
            [Description("Recipe Bubble Shield")]
            RecipeBubbleShield,
            [Description("Recipe Ghoul-ixir")]
            RecipeGhoulIxir,
            [Description("Recipe Armor Orbs")]
            RecipeArmorOrbs
        }
    }
}

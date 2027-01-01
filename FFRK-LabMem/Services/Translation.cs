using FFRK_LabMem.Config;
using FFRK_LabMem.Machines;
using Microsoft.VisualBasic.Devices;
using Quartz.Impl.Matchers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FFRK_Machines;
using static FFRK_LabMem.Services.TranslationLookups;
using System.Drawing;

namespace FFRK_LabMem.Services
{
    internal static class Translation
    {
        public const string HeroMote = "Hero Mote";
        public const string Mote = "Mote";
        public const string Crystal = "Crystal";
        public const string Orb = "Orb";
        public const string AnimaLens = "Anima Lens";
        public const string RatTail = "Rat Tail";
        public const string Arcana = "Arcana";

        public const string EnemySuffix = " (Labyrinth)";

        public const string HeroMoteJP = "英雄専用フラグメント";
        public const string AnimaLensJP = "アニマレンズ";
        public const string CrystalJP = "の結晶";
        public const string OrbJP = "のオーブ";
        public const string MoteJP = "のフラグメント";
        public const string RatTailJP = "ねずみのしっぽ";
        public const string ArcanaJP = "アルカナ";


        // Translates dungeon names
        public static string TranslateDungeon(string name)
        {
            if (!ColorConsole.Translate) return name;
            else
            {
                int index = name.IndexOf(" S");
                if (index >= 0)
                {
                    string dungeon = name.Substring(0, index);
                    string season = name.Replace(dungeon, string.Empty);

                    if (Dungeons.TryGetValue(dungeon, out string dungeonName)) return dungeonName + season;
                    else return name;
                }
                else throw new InvalidDataException();
            }
        }
        
        // Translates painting names
        public static string TranslatePainting(string name)
        {
            if (ColorConsole.Translate && PaintingStrings.TryGetValue(name, out string paintingName)) return paintingName;
            else return name;
        }

        // Translates enemy names, with option to ignore setting for use in blocklist checks
        public static string TranslateEnemy(string name, bool ignoreSetting = false)
        {
            if (!ColorConsole.Translate && !ignoreSetting) return name;
            else if (Enemies.TryGetValue(name, out string enemyName))
            {
                if (!ignoreSetting) return NumberEnemies(enemyName);
                else return enemyName;
            }
            else return name;
        }

        // Appends the enemy count to console output, where appropriate
        private static string NumberEnemies(string name)
        {
            if (EnemyNumber.TryGetValue(name, out string enemyCount)) return name + enemyCount + EnemySuffix;
            else return name + EnemySuffix;
        }

        // Translates item names (and ignores Translate setting if ignoreSetting == true)
        public static string TranslateItem(string name, bool ignoreSetting = false)
        {
            // Checks if translation is turned on and aborts method if not (unless called with ignoreSetting, for use with Counters)
            if (!ColorConsole.Translate && !ignoreSetting) return name;

            // Checks if item name requires a more complex translation procedure
            else if (name.Contains(HeroMoteJP)) return TranslateHeroMote(name);
            else if (name.Contains(AnimaLensJP)) return TranslateAnima(name);
            else if (name.Contains(OrbJP)) return TranslateOrb(name);
            else if (name.Contains(CrystalJP)) return TranslateCrystal(name);
            else if (name.Contains(MoteJP)) return TranslateMote(name);
            else if (name.Contains(RatTailJP)) return TranslateRatTail(name);
            else if (name.Contains(ArcanaJP)) return TranslateArcana(name);

            // Checks for item in translation dictionaries
            else if (Items.TryGetValue(name, out string itemName)) return itemName;
            else if (HeroEquipment.TryGetValue(name, out string equipName)) return equipName;
            else return name;
        }

        //Translates Hero Mote names
        private static string TranslateHeroMote(string name)
        {
            // Strip brackets and Japanese "Hero Mote" text from mote name
            string s = name.Replace(HeroMoteJP, string.Empty);
            s = s.Replace("【", string.Empty);
            s = s.Replace("】", string.Empty);

            // Remove the tier of the mote from the hero name as well as text marking the realm if present
            string heroName = s.Replace("I", string.Empty);
            heroName = heroName.Replace("V", string.Empty);
            heroName = heroName.Replace("X", string.Empty);
            heroName = heroName.Replace("(", string.Empty);
            heroName = heroName.Replace(")", string.Empty);

            // Check if hero's name has stripped characters in their name other than a realm designation
            if (name.Contains("レッドXIII")) heroName = "レッドXIII";
            else if (name.Contains("セシル(暗黒騎士)")) heroName = "セシル(暗黒騎士)";
            else if (name.Contains("セシル(パラディン)")) heroName = "セシル(パラディン)";

            // Check if hero's name has a realm in their name (e.g. the Cids) and re-add it
            else if (s.Contains("("))
            {
                heroName = heroName + "(" + s.Split('(', ')')[1] + ")";
            }
            // Get tier of Hero Mote
            string moteTier = s.Replace(heroName, string.Empty);

            // Generate full Hero Mote name if possible
            if (Characters.TryGetValue(heroName, out string hero)) return HeroMote + " (" + hero + ") " + moteTier;
            else return name;
        }

        // Translates Anima Lens names
        private static string TranslateAnima(string name)
        {
            return AnimaTypes.TryGetValue(name.Replace(AnimaLensJP, string.Empty), out string lensType) ? AnimaLens + lensType : name;
        }

        // Translates Crystal names
        private static string TranslateCrystal(string name)
        {
            return OrbTypes.TryGetValue(name.Replace(CrystalJP, string.Empty), out string crystalType) ? crystalType + Crystal : name;
        }
        
        // Translate Orb names
        private static string TranslateOrb(string name)
        {
            string s = name.Replace("(", String.Empty);
            s = s.Replace(")", string.Empty);
            s = s.Replace(OrbJP, string.Empty);

            int index = s.Contains("召喚") ? 2 : 1;

            if (OrbTypes.TryGetValue(s.Substring(0, index), out string orbType))
            {
                return OrbRarities.TryGetValue(s.Substring(index), out string orbRarity) ? orbRarity + orbType + Orb : name;
            }
            else return name;
        }

        //Translates mote names
        private static string TranslateMote(string name)
        {
            string moteType = name[0].ToString();
            string moteRarity = name.Remove(0, 1);
            moteRarity = moteRarity.Replace(MoteJP + "(★", string.Empty);

            return MoteTypes.TryGetValue(moteType, out string type) && Rarities.TryGetValue(moteRarity, out string rarity)
                ? type + Mote + rarity
                : name;
        }

        // Translates Rat Tail names
        private static string TranslateRatTail(string name)
        {
            if (Sizes.TryGetValue(name.Replace(RatTailJP, string.Empty), out string size)) return size + RatTail;
            else return name;
        }

        // Translates Arcana names
        private static string TranslateArcana(string name)
        {
            string s = name.Replace("【", String.Empty);
            s = s.Replace("】", String.Empty);
            s = s.Replace(ArcanaJP, String.Empty);

            return OrbRarities.TryGetValue(s, out string rarity) ? rarity + Arcana : name;
        }
    }
}

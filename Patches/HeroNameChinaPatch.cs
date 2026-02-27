using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x0200002D RID: 45
	[HarmonyPatch]
	internal class HeroNameChinaPatch
	{
		// Token: 0x060000B1 RID: 177 RVA: 0x0000F260 File Offset: 0x0000D460
		[HarmonyPostfix]
		[HarmonyPatch(typeof(NameGenerator), "GenerateHeroNameAndHeroFullName")]
		public static void GenerateHeroFullNamePostfix(NameGenerator __instance, Hero hero, out TextObject firstName, out TextObject fullName, bool useDeterministicValues = true)
		{
			MethodInfo method = typeof(NameGenerator).GetMethod("GenerateHeroFullName", BindingFlags.Instance | BindingFlags.NonPublic);
			firstName = NameGenerator.Current.GenerateHeroFirstName(hero);
			bool flag = method != null;
			if (flag)
			{
				fullName = (TextObject)method.Invoke(__instance, new object[]
				{
					hero,
					firstName,
					useDeterministicValues
				});
			}
			else
			{
				fullName = hero.Name;
				Debug.Print("GenerateHeroFullName 方法未找到", 0, 12, 17592186044416UL);
			}
			string text = firstName.ToString() + fullName.ToString();
			bool flag2 = hero.Clan == null && hero.Culture.IsMainCulture;
			if (flag2)
			{
				string str = Extensions.GetRandomElementInefficiently<TextObject>(hero.Culture.ClanNameList).ToString();
				bool isFemale = hero.IsFemale;
				if (isFemale)
				{
					string str2 = Extensions.GetRandomElementInefficiently<TextObject>(hero.Culture.FemaleNameList).ToString();
					text = str + str2;
					firstName = new TextObject(text, null);
					fullName = new TextObject(text, null);
				}
				else
				{
					string str3 = Extensions.GetRandomElementInefficiently<TextObject>(hero.Culture.MaleNameList).ToString();
					text = str + str3;
					firstName = new TextObject(text, null);
					fullName = new TextObject(text, null);
				}
			}
			else
			{
				bool flag3 = hero.Clan != null && hero.Culture.IsMainCulture;
				if (flag3)
				{
					TextObject randomElementInefficiently = Extensions.GetRandomElementInefficiently<TextObject>(hero.Clan.Culture.ClanNameList);
					Hero father = hero.Father;
					string text2;
					if (father == null)
					{
						text2 = null;
					}
					else
					{
						TextObject firstName2 = father.FirstName;
						text2 = ((firstName2 != null) ? firstName2.ToString() : null);
					}
					string str4 = text2 ?? randomElementInefficiently.ToString();
					bool isFemale2 = hero.IsFemale;
					if (isFemale2)
					{
						string str5 = Extensions.GetRandomElementInefficiently<TextObject>(hero.Culture.FemaleNameList).ToString();
						text = str4 + str5;
						firstName = new TextObject(text, null);
						fullName = new TextObject(text, null);
					}
					else
					{
						string str6 = Extensions.GetRandomElementInefficiently<TextObject>(hero.Culture.MaleNameList).ToString();
						text = str4 + str6;
						firstName = new TextObject(text, null);
						fullName = new TextObject(text, null);
					}
				}
				else
				{
					CultureObject culture = CharacterObject.Find("sili_sol_3001").Culture;
					string str7 = Extensions.GetRandomElementInefficiently<TextObject>(culture.ClanNameList).ToString();
					bool isFemale3 = hero.IsFemale;
					if (isFemale3)
					{
						string str8 = Extensions.GetRandomElementInefficiently<TextObject>(culture.FemaleNameList).ToString();
						text = str7 + str8;
						firstName = new TextObject(text, null);
						fullName = new TextObject(text, null);
					}
					else
					{
						string str9 = Extensions.GetRandomElementInefficiently<TextObject>(culture.MaleNameList).ToString();
						text = str7 + str9;
						firstName = new TextObject(text, null);
						fullName = new TextObject(text, null);
					}
				}
			}
		}
	}
}

using System;
using HarmonyLib;
using Serilog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.KingdomHeroAndClanSystem
{
	// Token: 0x020001E6 RID: 486
	[HarmonyPatch(typeof(HeroSpawnCampaignBehavior), "GetBestAvailableCommander")]
	public static class GetBestAvailableCommanderPatch
	{
		// Token: 0x06000F7D RID: 3965 RVA: 0x00093188 File Offset: 0x00091388
		public static void Postfix(ref Hero __result, Clan clan)
		{
			bool flag = clan.Companions.Count < 1;
			bool flag2 = !flag;
			if (flag2)
			{
				Hero hero = null;
				float num = 0f;
				foreach (Hero hero2 in clan.Heroes)
				{
					bool flag3 = hero2.IsActive && hero2.IsAlive && hero2.PartyBelongedTo == null && hero2.PartyBelongedToAsPrisoner == null && hero2.Age > (float)Campaign.Current.Models.AgeModel.HeroComesOfAge;
					bool flag4 = flag3;
					if (flag4)
					{
						float num2 = 3f * (float)hero2.GetSkillValue(DefaultSkills.Tactics) + 2f * (float)hero2.GetSkillValue(DefaultSkills.Leadership) + (float)hero2.GetSkillValue(DefaultSkills.Scouting) + (float)hero2.GetSkillValue(DefaultSkills.Steward) + (float)hero2.GetSkillValue(DefaultSkills.OneHanded) + (float)hero2.GetSkillValue(DefaultSkills.TwoHanded) + (float)hero2.GetSkillValue(DefaultSkills.Polearm) + (float)hero2.GetSkillValue(DefaultSkills.Riding) + ((hero2.Clan.Leader == hero2) ? 1000f : 0f) + ((hero2.GovernorOf == null) ? 500f : 0f);
						bool flag5 = num2 > num;
						bool flag6 = flag5;
						if (flag6)
						{
							num = num2;
							hero = hero2;
						}
					}
				}
				bool flag7 = hero != null;
				bool flag8 = flag7;
				if (flag8)
				{
					bool flag9 = hero.Occupation == 16;
					bool flag10 = flag9;
					if (flag10)
					{
						ILogger instance = TKLog.Instance;
						if (instance != null)
						{
							instance.Debug(string.Format("{0}成为一支部队的指挥官！", hero));
						}
					}
					__result = hero;
				}
			}
		}
	}
}

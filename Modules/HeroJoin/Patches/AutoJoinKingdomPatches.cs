using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.HeroJoin.Patches
{
	// Token: 0x0200021C RID: 540
	public static class AutoJoinKingdomPatches
	{
		// Token: 0x060011D7 RID: 4567 RVA: 0x000AD2D0 File Offset: 0x000AB4D0
		private static Dictionary<Clan, CampaignTime> GetIndependentClans(FactionDiscontinuationCampaignBehavior instance)
		{
			return (Dictionary<Clan, CampaignTime>)AutoJoinKingdomPatches.IndependentClansField.GetValue(instance);
		}

		// Token: 0x040007FD RID: 2045
		private static readonly FieldInfo IndependentClansField = AccessTools.Field(typeof(FactionDiscontinuationCampaignBehavior), "_independentClans");

		// Token: 0x020003AA RID: 938
		[HarmonyPatch(typeof(FactionDiscontinuationCampaignBehavior), "AddIndependentClan")]
		public class AddIndependentClanPatch
		{
			// Token: 0x060019D8 RID: 6616 RVA: 0x000D2504 File Offset: 0x000D0704
			private static bool Prefix(FactionDiscontinuationCampaignBehavior __instance, Clan clan)
			{
				Dictionary<Clan, CampaignTime> independentClans = AutoJoinKingdomPatches.GetIndependentClans(__instance);
				bool flag = independentClans.ContainsKey(clan);
				bool result;
				if (flag)
				{
					result = false;
				}
				else
				{
					bool flag2 = !AutoJoinKingdomUtils.CanJoin(clan);
					if (flag2)
					{
						result = false;
					}
					else
					{
						independentClans.Add(clan, CampaignTime.WeeksFromNow(0f));
						bool flag3 = AutoJoinKingdomUtils.JoinNewKingdom(clan);
						if (flag3)
						{
							bool flag4 = clan.Kingdom != null;
							if (flag4)
							{
								independentClans.Remove(clan);
							}
						}
						result = false;
					}
				}
				return result;
			}
		}

		// Token: 0x020003AB RID: 939
		[HarmonyPatch(typeof(FactionDiscontinuationCampaignBehavior), "DiscontinueClan")]
		public class DiscontinueClanPatch
		{
			// Token: 0x060019DA RID: 6618 RVA: 0x000D2580 File Offset: 0x000D0780
			private static bool Prefix(FactionDiscontinuationCampaignBehavior __instance, Clan clan)
			{
				bool flag = AutoJoinKingdomUtils.JoinNewKingdom(clan);
				if (flag)
				{
					Dictionary<Clan, CampaignTime> independentClans = AutoJoinKingdomPatches.GetIndependentClans(__instance);
					bool flag2 = clan.Kingdom != null;
					if (flag2)
					{
						independentClans.Remove(clan);
					}
				}
				return false;
			}
		}

		// Token: 0x020003AC RID: 940
		[HarmonyPatch(typeof(FactionDiscontinuationCampaignBehavior), "DailyTickClan")]
		public class DailyTickClanPatch
		{
			// Token: 0x060019DC RID: 6620 RVA: 0x000D25C4 File Offset: 0x000D07C4
			private static void Postfix(FactionDiscontinuationCampaignBehavior __instance, Clan clan)
			{
				Dictionary<Clan, CampaignTime> independentClans = AutoJoinKingdomPatches.GetIndependentClans(__instance);
				CampaignTime campaignTime;
				bool flag = independentClans.TryGetValue(clan, out campaignTime) && campaignTime.IsPast;
				if (flag)
				{
					bool flag2 = AutoJoinKingdomUtils.JoinNewKingdom(clan);
					if (flag2)
					{
						bool flag3 = clan.Kingdom != null;
						if (flag3)
						{
							independentClans.Remove(clan);
						}
					}
				}
			}
		}
	}
}

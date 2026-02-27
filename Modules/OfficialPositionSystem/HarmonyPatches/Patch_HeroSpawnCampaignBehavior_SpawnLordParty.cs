using System;
using HarmonyLib;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.HarmonyPatches
{
	// Token: 0x02000162 RID: 354
	[HarmonyPatch(typeof(HeroSpawnCampaignBehavior), "SpawnLordParty")]
	public class Patch_HeroSpawnCampaignBehavior_SpawnLordParty
	{
		// Token: 0x06000B67 RID: 2919 RVA: 0x00069760 File Offset: 0x00067960
		[HarmonyPrefix]
		private static bool Prefix(Hero hero, ref MobileParty __result)
		{
			Settlement settlement = SettlementHelper.GetBestSettlementToSpawnAround(hero);
			bool flag = settlement != null && settlement.MapFaction == hero.MapFaction;
			if (flag)
			{
				__result = MobilePartyHelper.SpawnLordParty(hero, settlement);
			}
			else
			{
				bool isValid = hero.MapFaction.InitialPosition.IsValid;
				if (isValid)
				{
					__result = MobilePartyHelper.SpawnLordParty(hero, hero.MapFaction.InitialPosition, 30f);
				}
				else
				{
					foreach (Settlement settlement2 in Settlement.All)
					{
						bool flag2 = settlement2.Culture == hero.Culture;
						if (flag2)
						{
							settlement = settlement2;
							break;
						}
					}
					bool flag3 = settlement != null;
					if (flag3)
					{
						__result = MobilePartyHelper.SpawnLordParty(hero, settlement);
					}
					else
					{
						__result = MobilePartyHelper.SpawnLordParty(hero, Extensions.GetRandomElement<Settlement>(Settlement.All));
					}
				}
			}
			TKLog.Instance.Debug(string.Format("{0}被委任统帅军队。", hero.Name));
			return false;
		}
	}
}

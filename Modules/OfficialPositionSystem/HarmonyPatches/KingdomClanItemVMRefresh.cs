using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.CampaignSystem.ViewModelCollection.KingdomManagement.Clans;
using TaleWorlds.Library;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.HarmonyPatches
{
	// Token: 0x02000176 RID: 374
	[HarmonyPatch(typeof(KingdomClanItemVM))]
	public class KingdomClanItemVMRefresh
	{
		// Token: 0x06000B97 RID: 2967 RVA: 0x0006AA74 File Offset: 0x00068C74
		[HarmonyPostfix]
		[HarmonyPatch("Refresh")]
		public static void Postfix(KingdomClanItemVM __instance, ref MBBindingList<HeroVM> ____members, ref int ____numOfMembers)
		{
			bool isUnderMercenaryService = Clan.PlayerClan.IsUnderMercenaryService;
			if (!isUnderMercenaryService)
			{
				bool flag = __instance.Clan.Kingdom == Hero.MainHero.Clan.Kingdom && !Hero.MainHero.IsKingdomLeader;
				if (flag)
				{
					HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
					bool flag2 = heroActiveOfficialPosition != null;
					if (flag2)
					{
						OfficialPosition heroMilitaryOP = heroActiveOfficialPosition.GetHeroMilitaryOP();
						bool flag3 = heroMilitaryOP.CanPlayerControlHimself && !heroMilitaryOP.CanPlayerInPolitics;
						if (flag3)
						{
							bool flag4 = __instance.Clan == heroActiveOfficialPosition.GovernedByHero.Clan;
							if (flag4)
							{
								____members.Add(new HeroVM(Hero.MainHero, false));
								____numOfMembers = ____members.Count;
							}
						}
					}
				}
			}
		}
	}
}

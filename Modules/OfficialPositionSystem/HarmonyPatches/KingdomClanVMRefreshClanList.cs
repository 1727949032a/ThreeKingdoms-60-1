using System;
using System.Linq;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.KingdomManagement.Clans;
using TaleWorlds.Library;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.HarmonyPatches
{
	// Token: 0x02000175 RID: 373
	[HarmonyPatch(typeof(KingdomClanVM))]
	public class KingdomClanVMRefreshClanList
	{
		// Token: 0x06000B95 RID: 2965 RVA: 0x0006A92C File Offset: 0x00068B2C
		[HarmonyPostfix]
		[HarmonyPatch("RefreshClanList")]
		public static void Postfix(KingdomClanVM __instance, MBBindingList<KingdomClanItemVM> ____clans)
		{
			bool isUnderMercenaryService = Clan.PlayerClan.IsUnderMercenaryService;
			if (!isUnderMercenaryService)
			{
				bool flag = __instance.CurrentSelectedClan.Clan.Kingdom == Hero.MainHero.Clan.Kingdom && !Hero.MainHero.IsKingdomLeader;
				if (flag)
				{
					OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero);
					bool flag2 = heroActiveMilitaryOP != null && (!heroActiveMilitaryOP.CanPlayerControlHimself || (heroActiveMilitaryOP.CanPlayerControlHimself && !heroActiveMilitaryOP.CanPlayerInPolitics));
					if (flag2)
					{
						int num = -1;
						for (int i = 0; i < ____clans.Count; i++)
						{
							KingdomClanItemVM kingdomClanItemVM = ____clans[i];
							TKLog.Official.Debug(string.Format("[王国页面：分区管辖]: Clan={0} Leader={1}", kingdomClanItemVM.Clan.Name, kingdomClanItemVM.Clan.Leader.Name));
							bool flag3 = kingdomClanItemVM.Clan == Clan.PlayerClan;
							if (flag3)
							{
								num = i;
							}
						}
						bool flag4 = num != -1;
						if (flag4)
						{
							____clans.RemoveAt(num);
							__instance.SelectClan(____clans.FirstOrDefault<KingdomClanItemVM>().Clan);
						}
					}
				}
			}
		}
	}
}

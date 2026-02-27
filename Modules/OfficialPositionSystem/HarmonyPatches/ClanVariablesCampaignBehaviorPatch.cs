using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.HarmonyPatches
{
	// Token: 0x02000161 RID: 353
	[HarmonyPatch(typeof(ClanVariablesCampaignBehavior), "UpdateGovernorsOfClan")]
	public class ClanVariablesCampaignBehaviorPatch
	{
		// Token: 0x06000B65 RID: 2917 RVA: 0x00069360 File Offset: 0x00067560
		[HarmonyPrefix]
		public static bool Prefix(Clan clan)
		{
			bool flag = ((clan != null) ? clan.Fiefs : null) == null || clan.Fiefs.Count == 0;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				List<ValueTuple<Town, float>> list = new List<ValueTuple<Town, float>>();
				foreach (Town town in clan.Fiefs)
				{
					bool flag2 = town == null || town.Governor != null;
					if (!flag2)
					{
						float num = 0f;
						num += (town.IsTown ? 3f : 1f);
						num += MathF.Sqrt(Math.Max(town.Prosperity, 1f) / 1000f);
						num += (float)town.Settlement.BoundVillages.Count * 1.2f;
						num *= ((clan.Culture == town.Settlement.Culture) ? 1f : 0.5f);
						float val = clan.Leader.MapFaction.IsKingdomFaction ? Campaign.Current.Models.MapDistanceModel.GetDistance(town.Settlement, clan.Leader.MapFaction.FactionMidSettlement) : 100f;
						num *= 1f - MathF.Sqrt(Math.Min(val, Campaign.MaximumDistanceBetweenTwoSettlements) / Campaign.MaximumDistanceBetweenTwoSettlements);
						float num2 = MBRandom.RandomFloat * 0.5f + 0.75f;
						num *= num2;
						list.Add(new ValueTuple<Town, float>(town, num));
					}
				}
				List<Hero> list2 = (from hero in clan.Lords
				where hero != null && Campaign.Current.Models.ClanPoliticsModel.CanHeroBeGovernor(hero) && hero.PartyBelongedTo == null && hero.GovernorOf == null && hero.Clan != Clan.PlayerClan
				select hero).Distinct<Hero>().ToList<Hero>();
				bool flag3 = !list.Any<ValueTuple<Town, float>>() || !list2.Any<Hero>();
				if (flag3)
				{
					result = false;
				}
				else
				{
					List<ValueTuple<Town, float>> list3 = (from t in list
					orderby t.Item2 descending
					select t).ToList<ValueTuple<Town, float>>();
					foreach (ValueTuple<Town, float> valueTuple in list3)
					{
						Town item = valueTuple.Item1;
						float item2 = valueTuple.Item2;
						bool flag4 = item2 <= 0.01f;
						if (flag4)
						{
							break;
						}
						float num3 = 0f;
						Hero hero3 = null;
						foreach (Hero hero2 in list2)
						{
							float heroGoverningStrengthForClan = Campaign.Current.Models.DiplomacyModel.GetHeroGoverningStrengthForClan(hero2);
							bool flag5 = heroGoverningStrengthForClan < 2f;
							if (!flag5)
							{
								float num4 = (hero2.Culture == item.Settlement.Culture) ? 1.2f : 0.8f;
								float num5 = (item.Governor == hero2) ? 1f : 0.75f;
								float num6 = heroGoverningStrengthForClan * num4 * num5;
								float num7 = MBRandom.RandomFloat * 0.3f + 0.85f;
								num6 *= num7;
								bool flag6 = num6 > num3;
								if (flag6)
								{
									num3 = num6;
									hero3 = hero2;
								}
							}
						}
						bool flag7 = hero3 != null;
						if (flag7)
						{
							ChangeGovernorAction.Apply(item, hero3);
							list2.Remove(hero3);
							bool flag8 = !list2.Any<Hero>();
							if (flag8)
							{
								break;
							}
						}
					}
					result = false;
				}
			}
			return result;
		}

		// Token: 0x04000564 RID: 1380
		private const float MinGoverningAbility = 2f;
	}
}

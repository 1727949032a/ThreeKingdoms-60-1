using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Party;
using YiGu.ThreeKingdoms.Modules.LordRecruitment.CampaignBehaviors;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.LordRecruitment.Patch
{
	// Token: 0x020001DA RID: 474
	public class AIRecruitmentCulturePatches
	{
		// Token: 0x0200037D RID: 893
		[HarmonyPatch(typeof(RecruitmentCampaignBehavior), "ApplyInternal")]
		public class ApplyInternal_Patch
		{
			// Token: 0x0600190E RID: 6414 RVA: 0x000CEC7C File Offset: 0x000CCE7C
			private static void Prefix(MobileParty side1Party, ref CharacterObject troop, int number)
			{
				bool flag = side1Party == null || troop == null;
				if (!flag)
				{
					Occupation occupation = troop.Occupation;
					bool flag2 = occupation == 2 || occupation == 18;
					bool flag3 = flag2;
					if (!flag3)
					{
						Hero owner = side1Party.Owner;
						bool flag4 = owner == null;
						if (!flag4)
						{
							bool flag5 = side1Party == MobileParty.MainParty;
							if (!flag5)
							{
								CultureObject culture = troop.Culture;
								string value = (culture != null) ? culture.StringId : null;
								bool flag6 = string.IsNullOrEmpty(value);
								if (!flag6)
								{
									List<string> list;
									bool flag7 = Campaign.Current.CampaignBehaviorManager.GetBehavior<LordRecruitmentBehavior>().LeaderAllowedCultures.TryGetValue(owner.StringId, out list);
									if (flag7)
									{
										bool flag8 = list.Contains(value, StringComparer.OrdinalIgnoreCase);
										if (!flag8)
										{
											CharacterObject bestMatchTroopFromCultures = GameSoldierUtil.GetBestMatchTroopFromCultures(troop, list);
											bool flag9 = bestMatchTroopFromCultures != null && bestMatchTroopFromCultures != troop;
											if (flag9)
											{
												TKLog.Instance.Debug(string.Format("{0} 替换: {1} → {2}", side1Party.Name, troop.Name, bestMatchTroopFromCultures.Name));
												troop = bestMatchTroopFromCultures;
											}
										}
									}
									else
									{
										Clan clan = owner.Clan;
										Kingdom kingdom = (clan != null) ? clan.Kingdom : null;
										bool flag10 = kingdom == null;
										if (!flag10)
										{
											CharacterObject factionBasicTroop = GameSoldierUtil.GetFactionBasicTroop(kingdom);
											bool flag11 = factionBasicTroop == null;
											if (!flag11)
											{
												CharacterObject characterObject = GameSoldierUtil.FindEquivalentTroopInTroopTree(troop, factionBasicTroop);
												bool flag12 = characterObject != null && characterObject != troop;
												if (flag12)
												{
													TKLog.Instance.Debug(string.Format("{0} : {1} → {2}", side1Party.Name, troop.Name, characterObject.Name));
													troop = characterObject;
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
	}
}

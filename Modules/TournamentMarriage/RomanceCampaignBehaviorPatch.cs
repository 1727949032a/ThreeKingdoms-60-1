using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.TournamentMarriage
{
	// Token: 0x0200004E RID: 78
	public class RomanceCampaignBehaviorPatch
	{
		// Token: 0x06000173 RID: 371 RVA: 0x00014054 File Offset: 0x00012254
		private static bool IsClanSuitableForNpcMarriage(Clan clan)
		{
			return clan != Clan.PlayerClan && Campaign.Current.Models.MarriageModel.IsClanSuitableForMarriage(clan);
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00014088 File Offset: 0x00012288
		private static bool PrefixCheckNpcMarriages(RomanceCampaignBehavior __instance, Clan consideringClan)
		{
			bool result;
			try
			{
				bool isFemale = Hero.MainHero.IsFemale;
				if (isFemale)
				{
					result = true;
				}
				else
				{
					bool flag = MBRandom.RandomInt(0, 100) > Clan.PlayerClan.Tier;
					if (flag)
					{
						result = false;
					}
					else
					{
						TKLog.Instance.Debug(string.Format("检查{0}的适婚状况", consideringClan.Name));
						TournamentMarriageCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<TournamentMarriageCampaignBehavior>();
						bool flag2;
						if (RomanceCampaignBehaviorPatch.IsClanSuitableForNpcMarriage(consideringClan) && !campaignBehavior.OnGoingGame)
						{
							flag2 = !consideringClan.Fiefs.Any((Town fief) => fief != null && fief.IsTown && !fief.HasTournament && !fief.IsUnderSiege);
						}
						else
						{
							flag2 = true;
						}
						bool flag3 = flag2;
						if (flag3)
						{
							result = false;
						}
						else
						{
							MarriageModel marriageModel = Campaign.Current.Models.MarriageModel;
							Hero bride = consideringClan.Lords.First((Hero hero) => hero.IsFemale && hero.CanMarry());
							List<Hero> list = (from hero in Hero.AllAliveHeroes.Where(delegate(Hero hero)
							{
								if (hero != null && hero.IsActive && !hero.IsFemale)
								{
									Clan clan = hero.Clan;
									if (clan != null && clan.IsNoble && hero.CanMarry() && RomanceCampaignBehaviorPatch.IsClanSuitableForNpcMarriage(hero.Clan))
									{
										return marriageModel.ShouldNpcMarriageBetweenClansBeAllowed(consideringClan, hero.Clan);
									}
								}
								return false;
							})
							orderby marriageModel.NpcCoupleMarriageChance(bride, hero) descending
							select hero).ToList<Hero>();
							bool flag4 = list.Count >= 16;
							if (flag4)
							{
								campaignBehavior.ArrangeTournament(bride, list);
							}
							result = false;
						}
					}
				}
			}
			catch
			{
				result = true;
			}
			return result;
		}
	}
}

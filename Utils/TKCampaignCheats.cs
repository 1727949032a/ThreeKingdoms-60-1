using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Utils
{
	// Token: 0x0200000E RID: 14
	public static class TKCampaignCheats
	{
		// Token: 0x0600005B RID: 91 RVA: 0x0000A33C File Offset: 0x0000853C
		[CommandLineFunctionality.CommandLineArgumentFunction("set_officialposition", "campaign")]
		public static string SetOfficialPosition(List<string> strings)
		{
			bool flag = !CampaignCheats.CheckCheatUsage(ref CampaignCheats.ErrorType);
			string result;
			if (flag)
			{
				result = CampaignCheats.ErrorType;
			}
			else
			{
				string text = "Format is \"campaign.set_officialposition [OfficialPositionId]\" to set OfficialPosition for Player.\nFormat is \"campaign.set_officialposition [OfficialPositionId] [HeroId]\" to set OfficialPosition for NPC.";
				bool flag2 = (!CampaignCheats.CheckParameters(strings, 1) && !CampaignCheats.CheckParameters(strings, 2)) || CampaignCheats.CheckHelp(strings);
				if (flag2)
				{
					result = text;
				}
				else
				{
					bool flag3 = strings.Count == 1;
					if (flag3)
					{
						OfficialPosition officialPositionByID = TKCampaign.Current.OfficialPositionSystem.GetOfficialPositionByID(strings[0]);
						bool flag4 = officialPositionByID == null;
						if (flag4)
						{
							return "OfficialPositionId not found: " + strings[0];
						}
						bool flag5 = Clan.PlayerClan.Kingdom == null;
						if (flag5)
						{
							return "Player must be in a kingdom.";
						}
						HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
						bool flag6 = heroActiveOfficialPosition == null;
						if (flag6)
						{
							return string.Format("Player is not allowed to have official position in current kingdom: {0}", Clan.PlayerClan.Kingdom.Name);
						}
						switch (officialPositionByID.Type)
						{
						case OfficialPositionIndex.Military:
							heroActiveOfficialPosition.SetHeroMilitaryOP(officialPositionByID);
							TKCampaign.Current.Military.UpdateHeroMilitaryOfficialPositionRecord(Hero.MainHero, Clan.PlayerClan.Kingdom, officialPositionByID);
							break;
						case OfficialPositionIndex.WarTemp:
							heroActiveOfficialPosition.SetHeroWarTempOP(officialPositionByID);
							Campaign.Current.DuDuComponent().TryDuDuSettlement(Hero.MainHero, Clan.PlayerClan.Kingdom.Settlements.First((Settlement settlement) => settlement.IsTown));
							break;
						case OfficialPositionIndex.Noble:
							Campaign.Current.NobleOPComponent().GrantNobleOPToHero(Hero.MainHero, Clan.PlayerClan.Kingdom, officialPositionByID, null);
							break;
						}
					}
					else
					{
						OfficialPosition officialPositionByID2 = TKCampaign.Current.OfficialPositionSystem.GetOfficialPositionByID(strings[0]);
						bool flag7 = officialPositionByID2 == null;
						if (flag7)
						{
							return "OfficialPositionId not found: " + strings[0];
						}
						Hero hero2 = Hero.AllAliveHeroes.FirstOrDefault((Hero hero) => hero.StringId == strings[1]);
						bool flag8 = hero2 == null;
						if (flag8)
						{
							return "Hero not found: " + strings[1];
						}
						bool flag9 = hero2.Clan == null || hero2.Clan.Kingdom == null;
						if (flag9)
						{
							return "Hero must be in a clan and a kingdom.";
						}
						HeroOfficialPosition heroActiveOfficialPosition2 = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(hero2);
						bool flag10 = heroActiveOfficialPosition2 == null;
						if (flag10)
						{
							return string.Format("Hero is not allowed to have official position in current kingdom: {0}", hero2.Clan.Kingdom.Name);
						}
						switch (officialPositionByID2.Type)
						{
						case OfficialPositionIndex.Military:
							heroActiveOfficialPosition2.SetHeroMilitaryOP(officialPositionByID2);
							TKCampaign.Current.Military.UpdateHeroMilitaryOfficialPositionRecord(hero2, hero2.Clan.Kingdom, officialPositionByID2);
							break;
						case OfficialPositionIndex.WarTemp:
							heroActiveOfficialPosition2.SetHeroWarTempOP(officialPositionByID2);
							Campaign.Current.DuDuComponent().TryDuDuSettlement(hero2, hero2.Clan.Kingdom.Settlements.First((Settlement settlement) => settlement.IsTown));
							break;
						case OfficialPositionIndex.Noble:
							Campaign.Current.NobleOPComponent().GrantNobleOPToHero(hero2, hero2.Clan.Kingdom, officialPositionByID2, null);
							break;
						}
					}
					result = "Success";
				}
			}
			return result;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x0000A710 File Offset: 0x00008910
		[CommandLineFunctionality.CommandLineArgumentFunction("add_merit", "campaign")]
		public static string SetMerit(List<string> strings)
		{
			bool flag = !CampaignCheats.CheckCheatUsage(ref CampaignCheats.ErrorType);
			string result;
			if (flag)
			{
				result = CampaignCheats.ErrorType;
			}
			else
			{
				string text = "Format is \"campaign.add_merit [Merit Integer Number]\" to add Merit to Player.\nFormat is \"campaign.add_merit [Merit Integer Number] [HeroId]\" to add Merit to NPC.";
				bool flag2 = (!CampaignCheats.CheckParameters(strings, 1) && !CampaignCheats.CheckParameters(strings, 2)) || CampaignCheats.CheckHelp(strings);
				if (flag2)
				{
					result = text;
				}
				else
				{
					bool flag3 = strings.Count == 1;
					if (flag3)
					{
						bool flag4 = Clan.PlayerClan.Kingdom == null;
						if (flag4)
						{
							return "Player must be in a kingdom.";
						}
						HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
						bool flag5 = heroActiveOfficialPosition == null;
						if (flag5)
						{
							return string.Format("Player is not allowed to have official position in current kingdom: {0}", Clan.PlayerClan.Kingdom.Name);
						}
						int meritChange = 0;
						bool flag6 = !int.TryParse(strings[0], out meritChange);
						if (flag6)
						{
							return "Merit to add must be an integer: " + strings[0];
						}
						heroActiveOfficialPosition.ApplyMeritChange(meritChange);
					}
					else
					{
						int meritChange2 = 0;
						bool flag7 = !int.TryParse(strings[0], out meritChange2);
						if (flag7)
						{
							return "Merit to add must be an integer: " + strings[0];
						}
						Hero hero2 = Hero.AllAliveHeroes.FirstOrDefault((Hero hero) => hero.StringId == strings[1]);
						bool flag8 = hero2 == null;
						if (flag8)
						{
							return "Hero not found: " + strings[1];
						}
						bool flag9 = hero2.Clan == null || hero2.Clan.Kingdom == null;
						if (flag9)
						{
							return "Hero must be in a clan and a kingdom.";
						}
						HeroOfficialPosition heroActiveOfficialPosition2 = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(hero2);
						bool flag10 = heroActiveOfficialPosition2 == null;
						if (flag10)
						{
							return string.Format("Hero is not allowed to have official position in current kingdom: {0}", hero2.Clan.Kingdom.Name);
						}
						heroActiveOfficialPosition2.ApplyMeritChange(meritChange2);
					}
					result = "Success";
				}
			}
			return result;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x0000A940 File Offset: 0x00008B40
		[CommandLineFunctionality.CommandLineArgumentFunction("kill_enemies_perc", "mission")]
		public static string KillEnemyAgentPerc(List<string> strings)
		{
			bool isSessionActive = GameNetwork.IsSessionActive;
			string result;
			if (isSessionActive)
			{
				result = "Does not work on multiplayer.";
			}
			else
			{
				bool flag = Mission.Current == null;
				if (flag)
				{
					result = "Current mission does not exist.";
				}
				else
				{
					int num;
					bool flag2 = strings.Count == 0 || !int.TryParse(strings[0], out num);
					if (flag2)
					{
						result = "Please write the arguments in the correct format. Correct format is: 'mission.kill_enemies_perc [percentile(int)]', example: 'mission.kill_enemies_perc 80'";
					}
					else
					{
						List<Agent> list = (from agent in Mission.Current.AllAgents
						where agent.IsEnemyOf(Agent.Main)
						select agent).ToList<Agent>();
						int count = list.Count;
						int enemyCountToKill = count * num / 100;
						list.ForEach(delegate(Agent agent)
						{
							int enemyCountToKill;
							bool flag3 = enemyCountToKill > 0;
							if (flag3)
							{
								bool flag4 = agent.State == 1;
								if (flag4)
								{
									Mission.Current.KillAgentCheat(agent);
									enemyCountToKill = enemyCountToKill;
									enemyCountToKill--;
								}
							}
						});
						result = string.Format("{0}% enemy agents have been killed.", num);
					}
				}
			}
			return result;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x0000AA24 File Offset: 0x00008C24
		[CommandLineFunctionality.CommandLineArgumentFunction("flee_enemies_via_morale", "mission")]
		public static string FleeEnemyAgentPerc(List<string> strings)
		{
			bool isSessionActive = GameNetwork.IsSessionActive;
			string result;
			if (isSessionActive)
			{
				result = "Does not work on multiplayer.";
			}
			else
			{
				bool flag = Mission.Current == null;
				if (flag)
				{
					result = "Current mission does not exist.";
				}
				else
				{
					int num;
					bool flag2 = strings.Count == 0 || !int.TryParse(strings[0], out num);
					if (flag2)
					{
						result = "Please write the arguments in the correct format. Correct format is: 'mission.flee_enemies_via_morale [percentile(int)]', example: 'mission.flee_enemies_via_morale 80'";
					}
					else
					{
						List<Agent> list = (from agent in Mission.Current.AllAgents
						where agent.IsEnemyOf(Agent.Main)
						select agent).ToList<Agent>();
						int count = list.Count;
						int enemyCountToKill = count * num / 100;
						list.ForEach(delegate(Agent agent)
						{
							int enemyCountToKill;
							bool flag3 = enemyCountToKill > 0;
							if (flag3)
							{
								bool flag4 = agent.State == 1;
								if (flag4)
								{
									AgentComponentExtensions.ChangeMorale(agent, -100f);
									enemyCountToKill = enemyCountToKill;
									enemyCountToKill--;
								}
							}
						});
						result = string.Format("{0}% enemy agents are to flee due to morale.", num);
					}
				}
			}
			return result;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x0000AB08 File Offset: 0x00008D08
		[CommandLineFunctionality.CommandLineArgumentFunction("set_hitpoints", "campaign")]
		public static string SetHitPoint(List<string> strings)
		{
			int num;
			bool flag = strings.Count == 0 || !int.TryParse(strings[0], out num);
			string result;
			if (flag)
			{
				result = "Please write the arguments in the correct format. Correct format is: 'campaign.set_hitpoints [hitPoint(int)]', example: 'campaign.set_hitpoints 16'";
			}
			else
			{
				bool flag2 = strings.Count == 1;
				Hero hero2;
				if (flag2)
				{
					hero2 = Hero.MainHero;
				}
				else
				{
					hero2 = Hero.AllAliveHeroes.FirstOrDefault((Hero hero) => hero.StringId == strings[1]);
					bool flag3 = hero2 == null;
					if (flag3)
					{
						return "Hero not found: " + strings[1];
					}
				}
				hero2.HitPoints = num;
				result = string.Format("Hero: {0} HitPoints set as {1}.", hero2.Name, num);
			}
			return result;
		}
	}
}

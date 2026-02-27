using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Modules.Algorithm;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.SubCommanders
{
	// Token: 0x020000B2 RID: 178
	public class SubCommandersCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x060003D6 RID: 982 RVA: 0x0003C74D File Offset: 0x0003A94D
		public override void RegisterEvents()
		{
			CampaignEvents.DailyTickPartyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.DailyTickParty));
			CampaignEvents.CanHeroLeadPartyEvent.AddNonSerializedListener(this, new ReferenceAction<Hero, bool>(this.CanHeroLeadParty));
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x0003C780 File Offset: 0x0003A980
		private void CanHeroLeadParty(Hero hero, ref bool canLeadParty)
		{
			bool flag = hero.Clan == Clan.PlayerClan || hero.IsPlayerCompanion || hero.GovernorOf == null;
			if (flag)
			{
				canLeadParty = true;
			}
			else
			{
				bool flag2 = !hero.IsPartyLeader && hero.PartyBelongedTo != null;
				if (flag2)
				{
					canLeadParty = false;
				}
			}
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x0003C7D6 File Offset: 0x0003A9D6
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x0003C7DC File Offset: 0x0003A9DC
		private void DailyTickParty(MobileParty party)
		{
			bool flag = party != null && !party.IsMainParty && party.IsActive && party.IsLordParty && party.LeaderHero != null && (ulong)(party.Id.SubId % 7U) == (ulong)((long)CampaignTime.Now.GetDayOfWeek);
			if (flag)
			{
				this.AssignSubCommanders(party);
				this.AssignPartyRole(party);
			}
		}

		// Token: 0x060003DA RID: 986 RVA: 0x0003C848 File Offset: 0x0003AA48
		private void AssignSubCommanders(MobileParty party)
		{
			try
			{
				bool flag = party != null && party.IsActive;
				if (flag)
				{
					Hero hero2 = (from hero in Hero.AllAliveHeroes
					where hero != null && !hero.IsFemale && hero.HeroState == 1 && !hero.IsPartyLeader && !hero.IsClanLeader && !hero.IsChild && hero.PartyBelongedTo == null && hero.GovernorOf == null && hero.Clan != Clan.PlayerClan && hero.Clan == party.LeaderHero.Clan && hero.PartyBelongedTo == null && party.LeaderHero.GetHeroTopOfficialPositionLevel() > hero.GetHeroTopOfficialPositionLevel()
					orderby hero.GetRelation(party.LeaderHero) + this.GetSubCommanderConsiderValue(party, hero) descending
					select hero).FirstOrDefault<Hero>();
					bool flag2 = hero2 != null;
					if (flag2)
					{
						AddHeroToPartyAction.Apply(hero2, party, true);
						TKLog.Instance.Debug(string.Format("添加{0}为{1}的副将", hero2.Name, party.Name));
					}
					else
					{
						TKLog.Instance.Debug("没有找到符合条件的副将候选人");
					}
				}
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error(ex, ex.Message);
			}
		}

		// Token: 0x060003DB RID: 987 RVA: 0x0003C938 File Offset: 0x0003AB38
		private int GetSubCommanderConsiderValue(MobileParty party, Hero hero)
		{
			return new List<int>
			{
				hero.GetSkillValue(DefaultSkills.Engineering) - party.EffectiveEngineer.GetSkillValue(DefaultSkills.Engineering),
				hero.GetSkillValue(DefaultSkills.Scouting) - party.EffectiveScout.GetSkillValue(DefaultSkills.Scouting),
				hero.GetSkillValue(DefaultSkills.Steward) - party.EffectiveQuartermaster.GetSkillValue(DefaultSkills.Steward),
				hero.GetSkillValue(DefaultSkills.Medicine) - party.EffectiveSurgeon.GetSkillValue(DefaultSkills.Medicine)
			}.Max();
		}

		// Token: 0x060003DC RID: 988 RVA: 0x0003C9DC File Offset: 0x0003ABDC
		private void AssignPartyRole(MobileParty party)
		{
			try
			{
				List<Hero> list = (from element in party.MemberRoster.GetTroopRoster()
				where element.Character.IsHero
				select element.Character.HeroObject).ToList<Hero>();
				while (list.Count < 4)
				{
					list.Add(party.LeaderHero);
				}
				int[,] array = new int[list.Count, list.Count];
				for (int i = 0; i < list.Count; i++)
				{
					array[i, 0] = list[i].GetSkillValue(DefaultSkills.Engineering);
					array[i, 1] = list[i].GetSkillValue(DefaultSkills.Scouting);
					array[i, 2] = list[i].GetSkillValue(DefaultSkills.Steward);
					array[i, 3] = list[i].GetSkillValue(DefaultSkills.Medicine);
					for (int j = 4; j < list.Count; j++)
					{
						array[i, j] = 0;
					}
				}
				int[] array2 = array.FindMaxCostAssignments();
				for (int k = 0; k < array2.Length; k++)
				{
					switch (array2[k])
					{
					case 0:
						party.SetPartyEngineer(list[k]);
						TKLog.Instance.Debug(string.Format("分配{0}为{1}的工程师", list[k].Name, party.Name));
						break;
					case 1:
						party.SetPartyScout(list[k]);
						TKLog.Instance.Debug(string.Format("分配{0}为{1}的斥候", list[k].Name, party.Name));
						break;
					case 2:
						party.SetPartyQuartermaster(list[k]);
						TKLog.Instance.Debug(string.Format("分配{0}为{1}的军需官", list[k].Name, party.Name));
						break;
					case 3:
						party.SetPartySurgeon(list[k]);
						TKLog.Instance.Debug(string.Format("分配{0}为{1}的外科医生", list[k].Name, party.Name));
						break;
					}
				}
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error(ex, ex.Message);
			}
		}
	}
}

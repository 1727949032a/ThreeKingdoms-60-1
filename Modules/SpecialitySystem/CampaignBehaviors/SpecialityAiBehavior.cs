using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Serilog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.SpecialitySystem.CampaignBehaviors
{
	// Token: 0x020000C5 RID: 197
	public class SpecialityAiBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000482 RID: 1154 RVA: 0x000402DC File Offset: 0x0003E4DC
		public override void RegisterEvents()
		{
			CampaignEvents.MapEventStarted.AddNonSerializedListener(this, new Action<MapEvent, PartyBase, PartyBase>(this.OnMapEventStarted));
			CampaignEvents.MapEventEnded.AddNonSerializedListener(this, new Action<MapEvent>(this.OnMapEventEnded));
			CampaignEvents.PerkOpenedEvent.AddNonSerializedListener(this, new Action<Hero, PerkObject>(this.OnPerkOpened));
			CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreated));
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x0004034C File Offset: 0x0003E54C
		private void OnNewGameCreated(CampaignGameStarter starter)
		{
			foreach (Hero hero in Campaign.Current.AliveHeroes)
			{
				bool flag = hero != null;
				if (flag)
				{
					bool perkValue = hero.GetPerkValue(DefaultPerks.OneHanded.DeadlyPurpose);
					if (perkValue)
					{
						StackTrace stackTrace = new StackTrace(true);
						TKLog.Speciality.Debug(string.Format("{0}因为Perk{1}获得特性DeadlyPurpose", hero.Name, DefaultPerks.OneHanded.DeadlyPurpose.Name));
						TKCampaign.Current.SpecialitySystem.AddSpeciality(hero, SpecialityCollection.DeadlyPurpose, 9, MBRandom.RandomInt(1, 4), 0);
					}
					else
					{
						bool perkValue2 = hero.GetPerkValue(DefaultPerks.OneHanded.ChinkInTheArmor);
						if (perkValue2)
						{
							StackTrace stackTrace2 = new StackTrace(true);
							TKLog.Speciality.Debug(string.Format("{0}因为Perk{1}获得特性ForceVolunteer", hero.Name, DefaultPerks.OneHanded.ChinkInTheArmor.Name));
							TKCampaign.Current.SpecialitySystem.AddSpeciality(hero, SpecialityCollection.ForceVolunteer, 9, MBRandom.RandomInt(1, 4), 0);
						}
						else
						{
							bool perkValue3 = hero.GetPerkValue(DefaultPerks.Bow.RenownedArcher);
							if (perkValue3)
							{
								StackTrace stackTrace3 = new StackTrace(true);
								TKLog.Speciality.Debug(string.Format("{0}因为Perk{1}获得特性ArcherLeader", hero.Name, DefaultPerks.Bow.RenownedArcher.Name));
								TKCampaign.Current.SpecialitySystem.AddSpeciality(hero, SpecialityCollection.ArcherLeader, 9, MBRandom.RandomInt(1, 4), 0);
							}
							else
							{
								bool perkValue4 = hero.GetPerkValue(DefaultPerks.TwoHanded.Terror);
								if (perkValue4)
								{
									StackTrace stackTrace4 = new StackTrace(true);
									TKLog.Speciality.Debug(string.Format("{0}因为Perk{1}获得特性Warden", hero.Name, DefaultPerks.TwoHanded.Terror.Name));
									TKCampaign.Current.SpecialitySystem.AddSpeciality(hero, SpecialityCollection.Warden, 9, MBRandom.RandomInt(1, 4), 0);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x0004054C File Offset: 0x0003E74C
		private void OnMapEventStarted(MapEvent mapEvent, PartyBase attackerParty, PartyBase defenderParty)
		{
			foreach (MapEventParty mapEventParty in mapEvent.PartiesOnSide(1))
			{
				bool flag = mapEventParty.Party.Owner != null && mapEventParty.Party.MemberRoster != null;
				if (flag)
				{
					bool flag2 = !this._partyOwnerToTroopCompositionDict.ContainsKey(mapEventParty.Party.Owner);
					if (flag2)
					{
						TKLog.Speciality.Information(string.Format("战斗{0}, 进攻方{1} 被加入记录.", mapEvent.ToString(), mapEventParty.Party.Owner.Name));
						this._partyOwnerToTroopCompositionDict[mapEventParty.Party.Owner] = this.CalculatePartyComposition(mapEventParty.Party.MemberRoster);
					}
				}
			}
			foreach (MapEventParty mapEventParty2 in mapEvent.PartiesOnSide(0))
			{
				bool flag3 = mapEventParty2.Party.Owner != null && mapEventParty2.Party.MemberRoster != null;
				if (flag3)
				{
					bool flag4 = !this._partyOwnerToTroopCompositionDict.ContainsKey(mapEventParty2.Party.Owner);
					if (flag4)
					{
						TKLog.Speciality.Information(string.Format("战斗{0}, 防守方{1} 被加入记录.", mapEvent.ToString(), mapEventParty2.Party.Owner.Name));
						this._partyOwnerToTroopCompositionDict[mapEventParty2.Party.Owner] = this.CalculatePartyComposition(mapEventParty2.Party.MemberRoster);
					}
				}
			}
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x00040728 File Offset: 0x0003E928
		private PartyComposition CalculatePartyComposition(TroopRoster troopRoster)
		{
			PartyComposition partyComposition = new PartyComposition();
			foreach (TroopRosterElement troopRosterElement in troopRoster.GetTroopRoster())
			{
				int num = troopRosterElement.Number - troopRosterElement.WoundedNumber;
				int num2 = troopRosterElement.Character.Tier * num;
				bool isInfantry = troopRosterElement.Character.IsInfantry;
				if (isInfantry)
				{
					partyComposition.InfantryWeight += num2;
				}
				bool flag = troopRosterElement.Character.IsRanged && !troopRosterElement.Character.HasMount();
				if (flag)
				{
					partyComposition.FootArcherWeight += num2;
				}
				bool isRanged = troopRosterElement.Character.IsRanged;
				if (isRanged)
				{
					partyComposition.ArcherWeight += num2;
				}
				bool isMounted = troopRosterElement.Character.IsMounted;
				if (isMounted)
				{
					partyComposition.CavalryWeight += num2;
				}
				bool flag2 = troopRosterElement.Character.IsMounted && !troopRosterElement.Character.IsRanged;
				if (flag2)
				{
					partyComposition.MeleeCavalryWeight += num2;
				}
				partyComposition.CommonWeight += num2 / 5;
				partyComposition.TotalWeight += num2;
			}
			return partyComposition;
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x000408A4 File Offset: 0x0003EAA4
		private void OnMapEventEnded(MapEvent mapEvent)
		{
			bool hasWinner = mapEvent.HasWinner;
			if (hasWinner)
			{
				List<MapEventParty> list = mapEvent.PartiesOnSide(1).ToList<MapEventParty>();
				List<MapEventParty> list2 = mapEvent.PartiesOnSide(0).ToList<MapEventParty>();
				bool flag = mapEvent.WinningSide == 1;
				if (flag)
				{
					list.ForEach(delegate(MapEventParty x)
					{
						TKLog.Official.Debug(string.Format("戰鬥勝利側：{0}, 戰鬥貢獻={1}", (x.Party.LeaderHero == null) ? "" : x.Party.LeaderHero.Name.ToString(), x.ContributionToBattle));
					});
					list2.ForEach(delegate(MapEventParty x)
					{
						TKLog.Official.Debug(string.Format("戰鬥敗北側：{0}, 戰鬥貢獻={1}", (x.Party.LeaderHero == null) ? "" : x.Party.LeaderHero.Name.ToString(), x.ContributionToBattle));
					});
					this.TryApplySpecialityExp(mapEvent, list, list2);
				}
				else
				{
					list2.ForEach(delegate(MapEventParty x)
					{
						TKLog.Official.Debug(string.Format("戰鬥勝利側：{0}, 戰鬥貢獻={1}", (x.Party.LeaderHero == null) ? "" : x.Party.LeaderHero.Name.ToString(), x.ContributionToBattle));
					});
					list.ForEach(delegate(MapEventParty x)
					{
						TKLog.Official.Debug(string.Format("戰鬥敗北側：{0}, 戰鬥貢獻={1}", (x.Party.LeaderHero == null) ? "" : x.Party.LeaderHero.Name.ToString(), x.ContributionToBattle));
					});
					this.TryApplySpecialityExp(mapEvent, list2, list);
				}
			}
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x0004099C File Offset: 0x0003EB9C
		private void OnPerkOpened(Hero hero, PerkObject perk)
		{
			bool flag = hero != null;
			if (flag)
			{
				HeroSpeciality heroSpeciality = null;
				bool flag2 = perk == DefaultPerks.OneHanded.DeadlyPurpose;
				if (flag2)
				{
					StackTrace stackTrace = new StackTrace(true);
					TKLog.Speciality.Debug(string.Format("{0}因为Perk{1}获得特性DeadlyPurpose", hero.Name, perk.Name));
					heroSpeciality = TKCampaign.Current.SpecialitySystem.AddSpeciality(hero, SpecialityCollection.DeadlyPurpose, 9, MBRandom.RandomInt(1, 4), 0);
				}
				else
				{
					bool flag3 = perk == DefaultPerks.OneHanded.ChinkInTheArmor;
					if (flag3)
					{
						StackTrace stackTrace2 = new StackTrace(true);
						TKLog.Speciality.Debug(string.Format("{0}因为Perk{1}获得特性ForceVolunteer", hero.Name, perk.Name));
						heroSpeciality = TKCampaign.Current.SpecialitySystem.AddSpeciality(hero, SpecialityCollection.ForceVolunteer, 9, MBRandom.RandomInt(1, 4), 0);
					}
					else
					{
						bool flag4 = perk == DefaultPerks.Bow.RenownedArcher;
						if (flag4)
						{
							StackTrace stackTrace3 = new StackTrace(true);
							TKLog.Speciality.Debug(string.Format("{0}因为Perk{1}获得特性ArcherLeader", hero.Name, perk.Name));
							heroSpeciality = TKCampaign.Current.SpecialitySystem.AddSpeciality(hero, SpecialityCollection.ArcherLeader, 9, MBRandom.RandomInt(1, 4), 0);
						}
						else
						{
							bool flag5 = perk == DefaultPerks.TwoHanded.Terror;
							if (flag5)
							{
								StackTrace stackTrace4 = new StackTrace(true);
								TKLog.Speciality.Debug(string.Format("{0}因为Perk{1}获得特性Warden", hero.Name, perk.Name));
								heroSpeciality = TKCampaign.Current.SpecialitySystem.AddSpeciality(hero, SpecialityCollection.Warden, 9, MBRandom.RandomInt(1, 4), 0);
							}
						}
					}
				}
				bool flag6 = heroSpeciality != null;
				if (flag6)
				{
					this.TryNotifyPlayerOnPerkNewSpeciality(hero, heroSpeciality);
				}
			}
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x00040B3C File Offset: 0x0003ED3C
		private void TryNotifyPlayerOnPerkNewSpeciality(Hero hero, HeroSpeciality heroSpeciality)
		{
			bool flag = hero == Hero.MainHero;
			if (flag)
			{
				MBInformationManager.AddQuickInformation(new TextObject("习得了特性：" + heroSpeciality.Speciality.Name.ToString(), null), 500, CharacterObject.PlayerCharacter, "");
			}
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x00040B90 File Offset: 0x0003ED90
		private void TryApplySpecialityExp(MapEvent mapEvent, List<MapEventParty> winnerParties, List<MapEventParty> loserParties)
		{
			int num = 0;
			foreach (MapEventParty mapEventParty in winnerParties)
			{
				PartyBase party3 = mapEventParty.Party;
				bool flag = party3 == null || party3.Owner == null;
				if (!flag)
				{
					bool isDead = party3.Owner.IsDead;
					if (isDead)
					{
						TKLog.Speciality.Information(string.Format("战斗{0}, 获胜方{1} 被移除记录. 原因：此NPC已阵亡。", mapEvent.ToString(), party3.Owner.Name));
						this._partyOwnerToTroopCompositionDict.Remove(party3.Owner);
					}
					else
					{
						int num2 = mapEventParty.ContributionToBattle / this._winnerSideSpecialityExpGainDifficulty;
						bool flag2 = num2 > 0;
						if (flag2)
						{
							num += num2;
							TKLog.Speciality.Information(string.Format("战斗{0}, 获胜方{1} 战斗前兵力{2}, 战斗贡献{3}， 获得特性经验值{4}.", new object[]
							{
								mapEvent.ToString(),
								party3.Owner.Name,
								mapEventParty.HealthyManCountAtStart,
								mapEventParty.ContributionToBattle,
								num2
							}));
							this.ApplySpecialityExpToNpc(party3.Owner, num2);
						}
						TKLog.Speciality.Information(string.Format("战斗{0}, 获胜方{1} 被移除记录. 原因：完成特性经验值结算。", mapEvent.ToString(), party3.Owner.Name));
						this._partyOwnerToTroopCompositionDict.Remove(party3.Owner);
					}
				}
			}
			int num3 = 0;
			foreach (MapEventParty mapEventParty2 in loserParties)
			{
				PartyBase party2 = mapEventParty2.Party;
				bool flag3 = party2 == null || party2.Owner == null;
				if (!flag3)
				{
					bool isDead2 = party2.Owner.IsDead;
					if (isDead2)
					{
						TKLog.Speciality.Information(string.Format("战斗{0}, 败北方{1} 被移除记录. 原因：此NPC已阵亡。", mapEvent.ToString(), party2.Owner.Name));
						this._partyOwnerToTroopCompositionDict.Remove(party2.Owner);
					}
					else
					{
						int num4 = mapEventParty2.ContributionToBattle / this._loserSideSpecialityExpGainDifficulty;
						bool flag4 = num4 > 0;
						if (flag4)
						{
							num3 += num4;
							TKLog.Speciality.Information(string.Format("战斗{0}, 败北方{1} 战斗前兵力{2}, 战斗贡献{3}， 获得特性经验值{4}.", new object[]
							{
								mapEvent.ToString(),
								party2.Owner.Name,
								mapEventParty2.HealthyManCountAtStart,
								mapEventParty2.ContributionToBattle,
								num4
							}));
							this.ApplySpecialityExpToNpc(party2.Owner, num4);
						}
						TKLog.Speciality.Information(string.Format("战斗{0}, 败北方{1} 被移除记录. 原因：完成特性经验值结算。", mapEvent.ToString(), party2.Owner.Name));
						this._partyOwnerToTroopCompositionDict.Remove(party2.Owner);
					}
				}
			}
			ILogger speciality = TKLog.Speciality;
			string format = "战斗{0}, IsFieldBattle={1},IsSiegeAssault={2}, IsRaid={3} 戰鬥勝利方總參與人數：{4} 總特性經驗獲得：{5} | 戰鬥敗北方總參與人數：{6} 總特性經驗獲得：{7}";
			object[] array = new object[8];
			array[0] = mapEvent.ToString();
			array[1] = mapEvent.IsFieldBattle;
			array[2] = mapEvent.IsSiegeAssault;
			array[3] = mapEvent.IsRaid;
			array[4] = winnerParties.Sum((MapEventParty party) => party.HealthyManCountAtStart);
			array[5] = num;
			array[6] = loserParties.Sum((MapEventParty party) => party.HealthyManCountAtStart);
			array[7] = num3;
			speciality.Debug(string.Format(format, array));
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00040F74 File Offset: 0x0003F174
		private void ApplySpecialityExpToNpc(Hero owner, int specialityExp)
		{
			bool flag = this._partyOwnerToTroopCompositionDict.ContainsKey(owner);
			if (flag)
			{
				HashSet<HeroSpeciality> heroAllSpecialitiesReadOnly = TKCampaign.Current.SpecialitySystem.GetHeroAllSpecialitiesReadOnly(owner);
				bool flag2 = heroAllSpecialitiesReadOnly == null;
				if (!flag2)
				{
					PartyComposition partyComposition = this._partyOwnerToTroopCompositionDict[owner];
					int totalWeight = partyComposition.TotalWeight;
					bool flag3 = (float)totalWeight <= 0.01f;
					if (!flag3)
					{
						foreach (HeroSpeciality heroSpeciality in heroAllSpecialitiesReadOnly)
						{
							switch (heroSpeciality.Speciality.Class)
							{
							case SpecialityClass.Skill:
							{
								int num = (int)((float)specialityExp * (float)partyComposition.CommonWeight / (float)totalWeight);
								heroSpeciality.ApplyExp(num);
								TKLog.Speciality.Debug(string.Format("英雄 {0} 的技能特性({1}) 获得特性经验值 {2}.", owner.Name, heroSpeciality.Speciality.Name, num));
								break;
							}
							case SpecialityClass.Infantry:
							{
								int num = (int)((float)specialityExp * (float)partyComposition.InfantryWeight / (float)totalWeight);
								heroSpeciality.ApplyExp(num);
								TKLog.Speciality.Debug(string.Format("英雄 {0} 的步兵特性({1}) 获得特性经验值 {2}.", owner.Name, heroSpeciality.Speciality.Name, num));
								break;
							}
							case SpecialityClass.FootArcher:
							{
								int num = (int)((float)specialityExp * (float)partyComposition.FootArcherWeight / (float)totalWeight);
								heroSpeciality.ApplyExp(num);
								TKLog.Speciality.Debug(string.Format("英雄 {0} 的步弓手特性({1}) 获得特性经验值 {2}.", owner.Name, heroSpeciality.Speciality.Name, num));
								break;
							}
							case SpecialityClass.Archer:
							{
								int num = (int)((float)specialityExp * (float)partyComposition.ArcherWeight / (float)totalWeight);
								heroSpeciality.ApplyExp(num);
								TKLog.Speciality.Debug(string.Format("英雄 {0} 的弓箭手特性({1}) 获得特性经验值 {2}.", owner.Name, heroSpeciality.Speciality.Name, num));
								break;
							}
							case SpecialityClass.Cavalry:
							{
								int num = (int)((float)specialityExp * (float)partyComposition.CavalryWeight / (float)totalWeight);
								heroSpeciality.ApplyExp(num);
								TKLog.Speciality.Debug(string.Format("英雄 {0} 的骑兵特性({1}) 获得特性经验值 {2}.", owner.Name, heroSpeciality.Speciality.Name, num));
								break;
							}
							case SpecialityClass.MeleeCavalry:
							{
								int num = (int)((float)specialityExp * (float)partyComposition.MeleeCavalryWeight / (float)totalWeight);
								heroSpeciality.ApplyExp(num);
								TKLog.Speciality.Debug(string.Format("英雄 {0} 的近战骑兵特性({1}) 获得特性经验值 {2}.", owner.Name, heroSpeciality.Speciality.Name, num));
								break;
							}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00041238 File Offset: 0x0003F438
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<Hero, PartyComposition>>("SpecialityAi_partyOwnerToTroopCompositionDict", ref this._partyOwnerToTroopCompositionDict);
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600048C RID: 1164 RVA: 0x00041250 File Offset: 0x0003F450
		// (set) Token: 0x0600048D RID: 1165 RVA: 0x0004126B File Offset: 0x0003F46B
		public int WinnerSideSpecialityExpGainDifficulty
		{
			get
			{
				return this._winnerSideSpecialityExpGainDifficulty / 100;
			}
			set
			{
				this._winnerSideSpecialityExpGainDifficulty = value * 100;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x0600048E RID: 1166 RVA: 0x00041278 File Offset: 0x0003F478
		// (set) Token: 0x0600048F RID: 1167 RVA: 0x00041293 File Offset: 0x0003F493
		public int LoserSideSpecialityExpGainDifficulty
		{
			get
			{
				return this._loserSideSpecialityExpGainDifficulty / 100;
			}
			set
			{
				this._loserSideSpecialityExpGainDifficulty = value * 100;
			}
		}

		// Token: 0x04000219 RID: 537
		private int _winnerSideSpecialityExpGainDifficulty = 500;

		// Token: 0x0400021A RID: 538
		private int _loserSideSpecialityExpGainDifficulty = 400;

		// Token: 0x0400021B RID: 539
		private Dictionary<Hero, PartyComposition> _partyOwnerToTroopCompositionDict = new Dictionary<Hero, PartyComposition>();
	}
}

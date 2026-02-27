using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using CsvHelper;
using CsvHelper.Configuration;
using Serilog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.Issues.HighAuthorityIssue.Quests.PlayerPromotion;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Helpers;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors
{
	// Token: 0x020001C1 RID: 449
	public class OfficialPositionMilitaryBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000E4B RID: 3659 RVA: 0x0008381C File Offset: 0x00081A1C
		public override void RegisterEvents()
		{
			CampaignEvents.OnPlayerCharacterChangedEvent.AddNonSerializedListener(this, new Action<Hero, Hero, MobileParty, bool>(this.OnPlayerCharacterChanged));
			CampaignEvents.MapEventEnded.AddNonSerializedListener(this, new Action<MapEvent>(this.OnMapEventEnded));
			CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, new Action(this.DailyTickEvent));
			CampaignEvents.HeroKilledEvent.AddNonSerializedListener(this, new Action<Hero, Hero, KillCharacterAction.KillCharacterActionDetail, bool>(this.OnHeroKilled));
			CampaignEvents.OnGovernorChangedEvent.AddNonSerializedListener(this, new Action<Town, Hero, Hero>(this.OnGovernorChanged));
			CampaignEvents.KingdomCreatedEvent.AddNonSerializedListener(this, new Action<Kingdom>(this.OnKingdomCreated));
		}

		// Token: 0x06000E4C RID: 3660 RVA: 0x000838BC File Offset: 0x00081ABC
		public void InitializeOfficialPositionsForAllHeroesNewGame()
		{
			bool flag = !this.hasCompletedHeroInitialMilitaryOPsSet;
			if (flag)
			{
				TKCampaign.Current.OfficialPositionSystem.OfficialPositionDelayedInitialization();
				foreach (OfficialPosition officialPosition in from op in TKCampaign.Current.OfficialPositionSystem.idToPositionDict.Values
				where op.IsMilitaryOP()
				select op)
				{
					bool flag2 = !this.Level2SoldierBonusDict.ContainsKey(officialPosition.Level);
					if (flag2)
					{
						this.Level2SoldierBonusDict.Add(officialPosition.Level, officialPosition.PartySizeLimitBonus);
					}
					bool flag3 = !this.Level2CompanionBonusDict.ContainsKey(officialPosition.Level);
					if (flag3)
					{
						this.Level2CompanionBonusDict.Add(officialPosition.Level, officialPosition.CompanionNumberBonus);
					}
					bool flag4 = !this.Level2ArmyBonusDict.ContainsKey(officialPosition.Level);
					if (flag4)
					{
						this.Level2ArmyBonusDict.Add(officialPosition.Level, officialPosition.ArmyNumberBonus);
					}
				}
				string codeDataCsvPath = PathHelper.GetCodeDataCsvPath(OfficialPositionSubModule.ModuleName, "群雄割据");
				bool flag5 = File.Exists(codeDataCsvPath);
				if (flag5)
				{
					List<HeroInitOfficialPosition> list;
					try
					{
						CsvConfiguration csvConfiguration = new CsvConfiguration(CultureInfo.InvariantCulture)
						{
							AllowComments = true,
							Comment = '#',
							Encoding = Encoding.UTF8
						};
						using (StreamReader streamReader = new StreamReader(codeDataCsvPath))
						{
							using (CsvReader csvReader = new CsvReader(streamReader, csvConfiguration, false))
							{
								list = csvReader.GetRecords<HeroInitOfficialPosition>().ToList<HeroInitOfficialPosition>();
								list = (from r in list
								where !string.IsNullOrEmpty(r.HeroID) && !string.IsNullOrEmpty(r.HeroID)
								select r).ToList<HeroInitOfficialPosition>();
							}
						}
					}
					catch (Exception ex)
					{
						ILogger instance = TKLog.Instance;
						string str = "[官職系統]：[初始官职]初始化加载失败：Reason=";
						Exception ex2 = ex;
						instance.Debug(str + ((ex2 != null) ? ex2.ToString() : null));
						return;
					}
					OfficialPositionCoreBehavior officialPositionSystem = TKCampaign.Current.OfficialPositionSystem;
					using (List<HeroInitOfficialPosition>.Enumerator enumerator2 = list.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							HeroInitOfficialPosition record = enumerator2.Current;
							Hero hero4 = Campaign.Current.CampaignObjectManager.Find<Hero>((Hero hero) => hero.StringId == record.HeroID);
							OfficialPosition officialPositionByID = officialPositionSystem.GetOfficialPositionByID(record.OfficialPositionID);
							bool flag6 = hero4 != null && officialPositionByID != null;
							if (flag6)
							{
								bool flag7 = hero4 != Hero.MainHero;
								if (flag7)
								{
									OfficialPositionIndex type = officialPositionByID.Type;
									OfficialPositionIndex officialPositionIndex = type;
									if (officialPositionIndex != OfficialPositionIndex.Military)
									{
										if (officialPositionIndex == OfficialPositionIndex.Noble)
										{
											HeroOfficialPosition heroActiveOfficialPosition = officialPositionSystem.GetHeroActiveOfficialPosition(hero4);
											heroActiveOfficialPosition.SetHeroNobleOP(officialPositionByID);
											Campaign.Current.NobleOPComponent().GrantWangNobleOPToHero(hero4, hero4.Clan.Kingdom, officialPositionByID, officialPositionByID.Name, false);
										}
									}
									else
									{
										officialPositionSystem.NpcHeroJoinForceWithInitialMilitaryOp(hero4, hero4.Clan.Kingdom.Name.ToString(), officialPositionByID, MBRandom.RandomInt(officialPositionByID.MeritNeeded / 6, officialPositionByID.MeritNeeded / 3));
										this.UpdateHeroMilitaryOfficialPositionRecord(hero4, hero4.Clan.Kingdom, officialPositionByID);
									}
									Tuple<string, string> tuple;
									bool flag8 = OfficialPositionIDs.LordDict.TryGetValue(record.HeroID, out tuple);
									if (flag8)
									{
										officialPositionByID = officialPositionSystem.GetOfficialPositionByID(tuple.Item2);
										Campaign.Current.NobleOPComponent().GrantWangNobleOPToHero(hero4, hero4.Clan.Kingdom, officialPositionByID, new TextObject(tuple.Item1, null), false);
									}
								}
							}
							foreach (KeyValuePair<string, Tuple<string, string>> keyValuePair in OfficialPositionIDs.GeneralDict)
							{
								string heroId = keyValuePair.Key;
								Hero hero2 = Campaign.Current.CampaignObjectManager.Find<Hero>((Hero hero) => hero.StringId == heroId);
								Tuple<string, string> value = keyValuePair.Value;
								string item = value.Item1;
								string item2 = value.Item2;
								OfficialPosition officialPositionByID2 = officialPositionSystem.GetOfficialPositionByID(item2);
								HeroOfficialPosition heroActiveOfficialPosition2 = officialPositionSystem.GetHeroActiveOfficialPosition(hero2);
								heroActiveOfficialPosition2.SetHeroNobleOP(officialPositionByID2);
								Campaign.Current.NobleOPComponent().GrantWangNobleOPToHero(hero2, hero2.Clan.Kingdom, officialPositionByID2, new TextObject(item, null), false);
							}
						}
					}
					foreach (Kingdom kingdom in Campaign.Current.Kingdoms)
					{
						OfficialPosition heroMilitaryOfficialPositionRecord = this.GetHeroMilitaryOfficialPositionRecord(kingdom.Leader, kingdom);
						bool flag9 = heroMilitaryOfficialPositionRecord == null;
						if (flag9)
						{
							TKLog.Official.Debug(string.Format("[官職系統]：势力{0}|{1}君主，武职没有被初始化。", kingdom.Leader.Name, kingdom.Leader.StringId));
						}
						else
						{
							List<Hero> list2 = (from heroInfo in (from hero in kingdom.Heroes
							where hero.IsActive && hero.IsReady && hero.IsAlive
							where OfficialPositionUtilities.IsHeroDuDu(hero) || OfficialPositionUtilities.IsHeroGeneral(hero)
							select hero).Select(delegate(Hero hero)
							{
								int num2 = CharacterSkillHelper.GetCharacterTotalSkillValue(hero.CharacterObject);
								bool flag14 = OfficialPositionUtilities.IsHeroDuDu(hero);
								if (flag14)
								{
									num2 += 500;
								}
								return new
								{
									Hero = hero,
									TotalSkillValue = num2
								};
							})
							orderby heroInfo.TotalSkillValue descending
							select heroInfo.Hero).ToList<Hero>();
							OfficialPosition officialPositionByID3 = TKCampaign.Current.OfficialPositionSystem.GetOfficialPositionByID("sg_op_biebusima");
							for (uint num = heroMilitaryOfficialPositionRecord.Level - 1U; num >= officialPositionByID3.Level; num -= 1U)
							{
								bool flag10 = !list2.Any<Hero>() || num >= 100U;
								if (flag10)
								{
									break;
								}
								List<OfficialPosition> forceOfficialPositionsAtLevel = TKCampaign.Current.OfficialPositionSystem.GetForceOfficialPositionsAtLevel(kingdom, num, OfficialPositionIndex.Military);
								List<OfficialPosition> collection = (from op in forceOfficialPositionsAtLevel
								where op.IsMilitaryOP() && op.UnlockCondition == UnlockCondition.Nil
								select op).ToList<OfficialPosition>();
								List<OfficialPosition> collection2 = this.RefreshOPListByTerritory(kingdom, (int)num);
								List<OfficialPosition> list3 = new List<OfficialPosition>();
								list3.AddRange(collection);
								list3.AddRange(collection2);
								this.AssignHeroesToOfficialPositionsInit(kingdom, list2, list3, num == officialPositionByID3.Level);
							}
							bool flag11 = list2.Count > 0;
							if (flag11)
							{
								TKLog.Official.Debug(string.Format("[官職系統]：[初始官职]初始化警告。势力{0}依然有{1}名带兵将领没有被授予武职。", kingdom.Name, list2.Count<Hero>()));
							}
						}
					}
					foreach (Hero hero3 in Campaign.Current.AliveHeroes)
					{
						bool flag12 = hero3.Clan == Clan.PlayerClan;
						if (flag12)
						{
							officialPositionSystem.HeroJoinForceWithInitialMilitaryOp(hero3, null, OfficialPositionConstants.BelongToNoForce.ToString(), officialPositionSystem.GetOfficialPositionByID("sg_op_baishen"), 0);
						}
						else
						{
							bool flag13 = hero3.Clan == null || hero3.Clan.IsMapFaction;
							if (flag13)
							{
							}
						}
					}
					this.hasCompletedHeroInitialMilitaryOPsSet = true;
					TKLog.Instance.Debug("[Official Position System | New Game]: New Game Start Heroes OfficialPosition initialization completed.");
				}
				else
				{
					TKLog.Instance.Debug("[官職系統]：[初始官职]初始化加载失败：Reason=File_Not_Found. FilePath=" + codeDataCsvPath);
				}
			}
		}

		// Token: 0x06000E4D RID: 3661 RVA: 0x0008415C File Offset: 0x0008235C
		public Hero GetHeroWithMilitaryOpInForce(Kingdom kingdom, OfficialPosition militaryOP)
		{
			Dictionary<Hero, OfficialPosition> source;
			bool flag = !this.force2HeroOfficialPositionDict.TryGetValue(kingdom, out source);
			Hero result;
			if (flag)
			{
				result = null;
			}
			else
			{
				result = (from kvp in source
				where kvp.Value == militaryOP
				select kvp.Key).FirstOrDefault<Hero>();
			}
			return result;
		}

		// Token: 0x06000E4E RID: 3662 RVA: 0x000841D0 File Offset: 0x000823D0
		public OfficialPosition GetHeroActiveCourtOp(Hero hero)
		{
			HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(hero);
			return heroActiveOfficialPosition.GetHeroMilitaryOP();
		}

		// Token: 0x06000E4F RID: 3663 RVA: 0x000841FC File Offset: 0x000823FC
		public Dictionary<Hero, OfficialPosition> GetAllHero2CourtOfficialPositionAsDict(Kingdom kingdom)
		{
			Dictionary<Hero, OfficialPosition> dictionary;
			bool flag = !this.force2HeroOfficialPositionDict.TryGetValue(kingdom, out dictionary);
			if (flag)
			{
				dictionary = new Dictionary<Hero, OfficialPosition>();
				this.force2HeroOfficialPositionDict[kingdom] = dictionary;
			}
			return dictionary;
		}

		// Token: 0x06000E50 RID: 3664 RVA: 0x0008423C File Offset: 0x0008243C
		public Dictionary<OfficialPosition, Hero> GetAllUnlockedCourtOfficialPosition2HeroAsDict(Kingdom kingdom)
		{
			Dictionary<Hero, OfficialPosition> dictionary;
			bool flag = !this.force2HeroOfficialPositionDict.TryGetValue(kingdom, out dictionary);
			Dictionary<OfficialPosition, Hero> result;
			if (flag)
			{
				result = new Dictionary<OfficialPosition, Hero>();
			}
			else
			{
				Dictionary<int, List<OfficialPosition>> dictionary2;
				bool flag2 = !this._force2UnlockedMilitrayOPsDict.TryGetValue(kingdom, out dictionary2);
				if (flag2)
				{
					result = new Dictionary<OfficialPosition, Hero>();
				}
				else
				{
					Dictionary<OfficialPosition, Hero> dictionary3 = new Dictionary<OfficialPosition, Hero>();
					foreach (List<OfficialPosition> list in dictionary2.Values)
					{
						foreach (OfficialPosition officialPosition in list)
						{
							Hero heroWithMilitaryOpInForce = this.GetHeroWithMilitaryOpInForce(kingdom, officialPosition);
							dictionary3[officialPosition] = heroWithMilitaryOpInForce;
						}
					}
					result = dictionary3;
				}
			}
			return result;
		}

		// Token: 0x06000E51 RID: 3665 RVA: 0x00084338 File Offset: 0x00082538
		public Dictionary<OfficialPosition, Hero> GetAllCourtOfficialPosition2HeroAsDict(Kingdom kingdom)
		{
			Dictionary<Hero, OfficialPosition> dictionary;
			bool flag = !this.force2HeroOfficialPositionDict.TryGetValue(kingdom, out dictionary);
			Dictionary<OfficialPosition, Hero> result;
			if (flag)
			{
				result = new Dictionary<OfficialPosition, Hero>();
			}
			else
			{
				List<OfficialPosition> list = TKCampaign.Current.OfficialPositionSystem.GetForceAllOfficialPositions(kingdom).Values.ToList<OfficialPosition>();
				Dictionary<OfficialPosition, Hero> dictionary2 = new Dictionary<OfficialPosition, Hero>();
				foreach (OfficialPosition officialPosition in list)
				{
					bool flag2 = officialPosition.IsMilitaryOP() && !officialPosition.IsLowLevelMilitaryOP() && officialPosition.ID != "sg_op_biebusima" && officialPosition.ID != "sg_op_baishen";
					if (flag2)
					{
						Hero heroWithMilitaryOpInForce = this.GetHeroWithMilitaryOpInForce(kingdom, officialPosition);
						dictionary2[officialPosition] = heroWithMilitaryOpInForce;
						TKLog.Official.Debug(string.Format("官职：{0}, 武将：{1}", officialPosition.Name, (heroWithMilitaryOpInForce == null) ? string.Empty : heroWithMilitaryOpInForce.Name.ToString()));
					}
				}
				result = dictionary2;
			}
			return result;
		}

		// Token: 0x06000E52 RID: 3666 RVA: 0x00084460 File Offset: 0x00082660
		public void UpdateHeroMilitaryOfficialPositionRecord(Hero hero, Kingdom kingdom, OfficialPosition militaryOp)
		{
			bool flag = hero == null;
			if (!flag)
			{
				Dictionary<Hero, OfficialPosition> dictionary;
				bool flag2 = !this.force2HeroOfficialPositionDict.TryGetValue(kingdom, out dictionary);
				if (flag2)
				{
					dictionary = new Dictionary<Hero, OfficialPosition>();
					this.force2HeroOfficialPositionDict[kingdom] = dictionary;
				}
				dictionary[hero] = militaryOp;
				this.UpdateForceUnlockedMilitaryOfficialPositionRecord(kingdom, militaryOp, true);
			}
		}

		// Token: 0x06000E53 RID: 3667 RVA: 0x000844B8 File Offset: 0x000826B8
		public OfficialPosition GetHeroMilitaryOfficialPositionRecord(Hero hero, Kingdom kingdom)
		{
			Dictionary<Hero, OfficialPosition> dictionary;
			bool flag = !this.force2HeroOfficialPositionDict.TryGetValue(kingdom, out dictionary);
			OfficialPosition result;
			if (flag)
			{
				result = null;
			}
			else
			{
				OfficialPosition officialPosition;
				bool flag2 = !dictionary.TryGetValue(hero, out officialPosition);
				if (flag2)
				{
					result = null;
				}
				else
				{
					result = officialPosition;
				}
			}
			return result;
		}

		// Token: 0x06000E54 RID: 3668 RVA: 0x000844FC File Offset: 0x000826FC
		private void RemoveHeroMilitaryOfficialPositionRecord(Hero hero, Kingdom kingdom)
		{
			Dictionary<Hero, OfficialPosition> dictionary;
			bool flag = !this.force2HeroOfficialPositionDict.TryGetValue(kingdom, out dictionary);
			if (!flag)
			{
				dictionary.Remove(hero);
			}
		}

		// Token: 0x06000E55 RID: 3669 RVA: 0x0008452C File Offset: 0x0008272C
		public void UpdateForceUnlockedMilitaryOfficialPositionRecord(Kingdom kingdom, OfficialPosition militaryOp, bool isUnlock = true)
		{
			Dictionary<int, List<OfficialPosition>> dictionary;
			bool flag = !this._force2UnlockedMilitrayOPsDict.TryGetValue(kingdom, out dictionary);
			if (flag)
			{
				dictionary = new Dictionary<int, List<OfficialPosition>>();
				this._force2UnlockedMilitrayOPsDict[kingdom] = dictionary;
			}
			List<OfficialPosition> list;
			bool flag2 = !dictionary.TryGetValue((int)militaryOp.Level, out list);
			if (flag2)
			{
				list = new List<OfficialPosition>();
				dictionary[(int)militaryOp.Level] = list;
			}
			if (isUnlock)
			{
				bool flag3 = !list.Contains(militaryOp);
				if (flag3)
				{
					list.Add(militaryOp);
				}
			}
			else
			{
				bool flag4 = list.Contains(militaryOp);
				if (flag4)
				{
					list.Remove(militaryOp);
				}
			}
		}

		// Token: 0x06000E56 RID: 3670 RVA: 0x000845D0 File Offset: 0x000827D0
		public List<OfficialPosition> GetForceUnlockedMilitaryOfficialPositionsAtLevel(Kingdom kingdom, int level)
		{
			Dictionary<int, List<OfficialPosition>> dictionary;
			bool flag = this._force2UnlockedMilitrayOPsDict.TryGetValue(kingdom, out dictionary);
			if (flag)
			{
				List<OfficialPosition> result;
				bool flag2 = dictionary.TryGetValue(level, out result);
				if (flag2)
				{
					return result;
				}
			}
			return new List<OfficialPosition>();
		}

		// Token: 0x06000E57 RID: 3671 RVA: 0x00084610 File Offset: 0x00082810
		private void OnPlayerCharacterChanged(Hero oldPlayer, Hero newPlayer, MobileParty newMainParty, bool isMainPartyChanged)
		{
			bool flag = oldPlayer == null || newPlayer == null;
			if (!flag)
			{
				bool flag2 = oldPlayer.Clan.Kingdom == null && newPlayer.Clan.Kingdom == null;
				if (!flag2)
				{
					bool flag3 = oldPlayer.Clan.Kingdom == newPlayer.Clan.Kingdom;
					bool flag4 = flag3;
					if (flag4)
					{
						HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(oldPlayer);
						OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(oldPlayer);
						bool flag5 = heroActiveOfficialPosition != null && heroActiveMilitaryOP != null && !heroActiveMilitaryOP.IsLowLevelMilitaryOP();
						if (flag5)
						{
							string text = string.Format("{0}为我军效力至最后一刻，忠勇可嘉。今以其继任者{1}为{2}，承其职责，以继其志！", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP(oldPlayer), newPlayer.Name, heroActiveMilitaryOP.Name);
							MBInformationManager.AddQuickInformation(new TextObject(text, null), 3000, newPlayer.Clan.Kingdom.Leader.CharacterObject, "");
							TKCampaign.Current.OfficialPositionSystem.HeroJoinForceWithInitialMilitaryOp(newPlayer, heroActiveOfficialPosition.GovernedByHero, newPlayer.Clan.Kingdom.Name.ToString(), heroActiveMilitaryOP, MBRandom.RandomInt(100, 1000));
							this.UpdateHeroMilitaryOfficialPositionRecord(newPlayer, newPlayer.Clan.Kingdom, heroActiveMilitaryOP);
						}
					}
				}
			}
		}

		// Token: 0x06000E58 RID: 3672 RVA: 0x0008475C File Offset: 0x0008295C
		private void OnMapEventEnded(MapEvent mapEvent)
		{
			bool hasWinner = mapEvent.HasWinner;
			if (hasWinner)
			{
				List<MapEventParty> list = mapEvent.PartiesOnSide(1).ToList<MapEventParty>();
				List<MapEventParty> list2 = mapEvent.PartiesOnSide(0).ToList<MapEventParty>();
				TKLog.Official.Debug("战斗结束======================");
				bool flag = mapEvent.WinningSide == 1;
				if (flag)
				{
					list.ForEach(delegate(MapEventParty x)
					{
						TKLog.Official.Debug(string.Format("戰鬥勝利側：{0}, 戰鬥貢獻={1}", (x.Party.Owner == null) ? "" : x.Party.Owner.Name.ToString(), x.ContributionToBattle));
					});
					list2.ForEach(delegate(MapEventParty x)
					{
						TKLog.Official.Debug(string.Format("戰鬥敗北側：{0}, 戰鬥貢獻={1}", (x.Party.Owner == null) ? "" : x.Party.Owner.Name.ToString(), x.ContributionToBattle));
					});
					this.TryApplyMeritChange(list, list2);
				}
				else
				{
					list2.ForEach(delegate(MapEventParty x)
					{
						TKLog.Official.Debug(string.Format("戰鬥勝利側：{0}, 戰鬥貢獻={1}", (x.Party.Owner == null) ? "" : x.Party.Owner.Name.ToString(), x.ContributionToBattle));
					});
					list.ForEach(delegate(MapEventParty x)
					{
						TKLog.Official.Debug(string.Format("戰鬥敗北側：{0}, 戰鬥貢獻={1}", (x.Party.Owner == null) ? "" : x.Party.Owner.Name.ToString(), x.ContributionToBattle));
					});
					this.TryApplyMeritChange(list2, list);
				}
			}
		}

		// Token: 0x06000E59 RID: 3673 RVA: 0x00084860 File Offset: 0x00082A60
		private void TryApplyMeritChange(List<MapEventParty> winnerParties, List<MapEventParty> loserParties)
		{
			int num = 0;
			foreach (MapEventParty mapEventParty in winnerParties)
			{
				PartyBase party = mapEventParty.Party;
				bool flag = ((party != null) ? party.Owner : null) == null;
				if (!flag)
				{
					int num2 = 300;
					bool flag2 = party.Owner != Hero.MainHero;
					if (flag2)
					{
						num2 = 100;
						bool isKingdomLeader = party.Owner.IsKingdomLeader;
						if (isKingdomLeader)
						{
							num2 = 50;
						}
						TKCampaign.Current.OfficialPositionSystem.ApplyMeritChange(party.Owner, mapEventParty.ContributionToBattle / num2, false);
					}
					num += mapEventParty.ContributionToBattle / num2;
				}
			}
			int num3 = 0;
			foreach (MapEventParty mapEventParty2 in loserParties)
			{
				PartyBase party2 = mapEventParty2.Party;
				bool flag3 = party2 == null || party2.Owner == null;
				if (!flag3)
				{
					OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(party2.Owner);
					bool flag4 = heroActiveMilitaryOP != null;
					if (flag4)
					{
						num3 += (int)heroActiveMilitaryOP.Level;
					}
				}
			}
			num = (int)((float)num * 0.7f);
			foreach (MapEventParty mapEventParty3 in loserParties)
			{
				PartyBase party3 = mapEventParty3.Party;
				bool flag5 = ((party3 != null) ? party3.Owner : null) == null;
				if (!flag5)
				{
					HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(party3.Owner);
					OfficialPosition heroMilitaryOP = heroActiveOfficialPosition.GetHeroMilitaryOP();
					bool flag6 = heroMilitaryOP != null && heroActiveOfficialPosition.IsOfficialForce();
					if (flag6)
					{
						int num4 = (int)((float)num * (heroMilitaryOP.Level / (float)num3));
						bool flag7 = party3.Owner != Hero.MainHero;
						if (flag7)
						{
							TKCampaign.Current.OfficialPositionSystem.ApplyMeritChange(party3.Owner, -num4, false);
						}
					}
				}
			}
		}

		// Token: 0x06000E5A RID: 3674 RVA: 0x00084AC0 File Offset: 0x00082CC0
		private void DailyTickEvent()
		{
			foreach (Kingdom kingdom in Campaign.Current.Kingdoms)
			{
				bool flag = kingdom.IsReady && !kingdom.IsEliminated;
				if (flag)
				{
					bool flag2 = this.KingdomOwnsAllSettlements(kingdom) && kingdom.Leader.Clan == Clan.PlayerClan;
					if (flag2)
					{
						OfficialPosition officialPositionByID = TKCampaign.Current.OfficialPositionSystem.GetOfficialPositionByID("sg_op_huangdi");
						HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(kingdom.Leader);
						bool flag3 = heroActiveOfficialPosition.GetHeroMilitaryOP().Level != officialPositionByID.Level;
						if (flag3)
						{
							TKCampaign.Current.OfficialPositionSystem.PromoteNpcCharacter(kingdom.Leader, officialPositionByID, OfficialPositionPromoteReason.ASSESSMENT, false);
							InformationManager.ShowTextInquiry(new TextInquiryData("一统天下", "汝已扫平群雄，一统乱世。 天下归心！", true, false, "确认", string.Empty, delegate(string input)
							{
							}, null, false, null, "", ""), true, false);
						}
					}
					this.ProcessKingdomDailyTick(kingdom);
				}
			}
		}

		// Token: 0x06000E5B RID: 3675 RVA: 0x00084C2C File Offset: 0x00082E2C
		private bool KingdomOwnsAllSettlements(Kingdom kingdom)
		{
			bool flag = kingdom == null;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				int num = Town.AllTowns.Count + Town.AllCastles.Count;
				int num2 = kingdom.Settlements.Count((Settlement s) => s.IsTown || s.IsCastle);
				result = (num2 == num);
			}
			return result;
		}

		// Token: 0x06000E5C RID: 3676 RVA: 0x00084C90 File Offset: 0x00082E90
		private void ProcessKingdomDailyTick(Kingdom kingdom)
		{
			bool flag = kingdom == null;
			if (flag)
			{
				TKLog.Official.Error("【每日刷新】势力对象为空，无法处理每日官职刷新");
			}
			else
			{
				try
				{
					Dictionary<Hero, OfficialPosition> allHero2CourtOfficialPositionAsDict = this.GetAllHero2CourtOfficialPositionAsDict(kingdom);
					this.UpdateKingdomHeroOfficialPositions(kingdom, allHero2CourtOfficialPositionAsDict);
					List<Hero> list = this.RankHeroesByMerit(kingdom, allHero2CourtOfficialPositionAsDict) ?? new List<Hero>();
					OfficialPosition heroMilitaryOfficialPositionRecord = this.GetHeroMilitaryOfficialPositionRecord(kingdom.Leader, kingdom);
					bool flag2 = heroMilitaryOfficialPositionRecord == null;
					if (flag2)
					{
						ILogger official = TKLog.Official;
						string format = "【每日刷新】{0} 主公{1}的官职为空。跳过本次官职评定。";
						object name = kingdom.Name;
						Hero leader = kingdom.Leader;
						official.Information(string.Format(format, name, (leader != null) ? leader.Name : null));
					}
					else
					{
						TKCampaign tkcampaign = TKCampaign.Current;
						OfficialPosition officialPosition;
						if (tkcampaign == null)
						{
							officialPosition = null;
						}
						else
						{
							OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
							officialPosition = ((officialPositionSystem != null) ? officialPositionSystem.GetOfficialPositionByID("sg_op_biebusima") : null);
						}
						OfficialPosition officialPosition2 = officialPosition;
						bool flag3 = officialPosition2 == null;
						if (flag3)
						{
							TKLog.Official.Error(string.Format("【每日刷新】{0} 别部司马配置不存在，跳过本次官职评定", kingdom.Name));
						}
						else
						{
							Campaign campaign = Campaign.Current;
							OfficialPosition officialPosition3;
							if (campaign == null)
							{
								officialPosition3 = null;
							}
							else
							{
								PlayerPromotionIssueBehavior campaignBehavior = campaign.GetCampaignBehavior<PlayerPromotionIssueBehavior>();
								officialPosition3 = ((campaignBehavior != null) ? campaignBehavior.GetPlayerMilitaryOPToBePromoted() : null);
							}
							OfficialPosition officialPosition4 = officialPosition3;
							Clan playerClan = Clan.PlayerClan;
							bool flag4 = kingdom == ((playerClan != null) ? playerClan.Kingdom : null) && officialPosition4 != null && list.Contains(Hero.MainHero);
							if (flag4)
							{
								list.Remove(Hero.MainHero);
								TKLog.Official.Debug(string.Format("【每日刷新】{0} 玩家有晋升任务，跳过本次评定", kingdom.Name));
							}
							this.AssessMilitaryPositionsByLevel(kingdom, list, heroMilitaryOfficialPositionRecord, officialPosition2, officialPosition4);
						}
					}
				}
				catch (Exception ex)
				{
					TKLog.Official.Error(string.Format("【每日刷新】{0} 处理每日官职刷新时发生未捕获异常：{1}\n{2}", kingdom.Name, ex.Message, ex.StackTrace));
				}
			}
		}

		// Token: 0x06000E5D RID: 3677 RVA: 0x00084E4C File Offset: 0x0008304C
		private void UpdateKingdomHeroOfficialPositions(Kingdom kingdom, Dictionary<Hero, OfficialPosition> hero2OfficialPositionDict)
		{
			foreach (MobileParty mobileParty in kingdom.AllParties)
			{
				bool flag = mobileParty.IsReady && (mobileParty.IsActive || mobileParty.IsMainParty) && mobileParty.LeaderHero != null;
				if (flag)
				{
					Hero leaderHero = mobileParty.LeaderHero;
					bool flag2 = leaderHero == Hero.MainHero && Clan.PlayerClan.IsUnderMercenaryService;
					if (!flag2)
					{
						bool flag3 = !hero2OfficialPositionDict.ContainsKey(leaderHero);
						if (flag3)
						{
							OfficialPosition officialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(leaderHero);
							bool flag4 = officialPosition.ID == "sg_op_baishen";
							if (flag4)
							{
								officialPosition = TKCampaign.Current.OfficialPositionSystem.GetOfficialPositionByID("sg_op_biebusima");
								TKCampaign.Current.OfficialPositionSystem.NpcHeroJoinForceWithInitialMilitaryOp(leaderHero, kingdom.Name.ToString(), officialPosition, MBRandom.RandomInt(officialPosition.MeritNeeded / 6, officialPosition.MeritNeeded / 3));
							}
							hero2OfficialPositionDict[leaderHero] = officialPosition;
						}
					}
				}
			}
		}

		// Token: 0x06000E5E RID: 3678 RVA: 0x00084F94 File Offset: 0x00083194
		private List<Hero> RankHeroesByMerit(Kingdom kingdom, Dictionary<Hero, OfficialPosition> hero2OfficialPositionDict)
		{
			return (from heroInfo in hero2OfficialPositionDict.Keys.Select(delegate(Hero hero)
			{
				int heroTotalMerit = TKCampaign.Current.OfficialPositionSystem.GetHeroTotalMerit(kingdom.Name.ToString(), hero);
				return new
				{
					Hero = hero,
					TotalMerit = heroTotalMerit
				};
			})
			orderby heroInfo.TotalMerit descending
			select heroInfo.Hero into heroInfo
			where !heroInfo.IsKingdomLeader
			select heroInfo).ToList<Hero>();
		}

		// Token: 0x06000E5F RID: 3679 RVA: 0x0008503C File Offset: 0x0008323C
		private void AssessMilitaryPositionsByLevel(Kingdom kingdom, List<Hero> rankedHeroes, OfficialPosition zhuGongMilitaryOp, OfficialPosition bieBuSiMa, OfficialPosition playerMilitaryOpToBePromoted)
		{
			bool flag = kingdom == null;
			if (flag)
			{
				TKLog.Official.Error("【官职评定】势力对象为空，无法按等级评定军职");
			}
			else
			{
				bool flag2 = zhuGongMilitaryOp == null;
				if (flag2)
				{
					TKLog.Official.Error(string.Format("【官职评定】{0} 主公军职为空，无法按等级评定", kingdom.Name));
				}
				else
				{
					bool flag3 = bieBuSiMa == null;
					if (flag3)
					{
						TKLog.Official.Error(string.Format("【官职评定】{0} 别部司马配置为空，无法按等级评定", kingdom.Name));
					}
					else
					{
						bool flag4 = rankedHeroes == null || rankedHeroes.Count == 0;
						if (flag4)
						{
							TKLog.Official.Debug(string.Format("【官职评定】{0} 无可用英雄参与军职评定", kingdom.Name));
						}
						else
						{
							for (uint num = zhuGongMilitaryOp.Level - 1U; num >= bieBuSiMa.Level; num -= 1U)
							{
								List<OfficialPosition> list = this.GetAvailableOfficialPositionsAtLevel(kingdom, num);
								bool flag5 = list == null;
								if (flag5)
								{
									list = new List<OfficialPosition>();
								}
								list.Remove(bieBuSiMa);
								Clan playerClan = Clan.PlayerClan;
								bool flag6 = kingdom == ((playerClan != null) ? playerClan.Kingdom : null) && playerMilitaryOpToBePromoted != null;
								if (flag6)
								{
									list.Remove(playerMilitaryOpToBePromoted);
								}
								Hero mainHero = Hero.MainHero;
								bool flag7 = mainHero != null && mainHero.Clan != null;
								if (flag7)
								{
									TKCampaign tkcampaign = TKCampaign.Current;
									HeroOfficialPosition heroOfficialPosition;
									if (tkcampaign == null)
									{
										heroOfficialPosition = null;
									}
									else
									{
										OfficialPositionCoreBehavior officialPositionSystem = tkcampaign.OfficialPositionSystem;
										heroOfficialPosition = ((officialPositionSystem != null) ? officialPositionSystem.GetHeroActiveOfficialPosition(mainHero) : null);
									}
									HeroOfficialPosition heroOfficialPosition2 = heroOfficialPosition;
									OfficialPosition playerMilitaryOp = (heroOfficialPosition2 != null) ? heroOfficialPosition2.GetHeroMilitaryOP() : null;
									Kingdom kingdom2 = mainHero.Clan.Kingdom;
									bool flag8 = kingdom2 != null && kingdom2 == kingdom;
									bool flag9 = flag8 && playerMilitaryOp != null;
									if (flag9)
									{
										bool flag10 = list.RemoveAll((OfficialPosition op) => op != null && op.ID == playerMilitaryOp.ID) > 0;
										TKLog.Instance.Debug(string.Format("移除主角已任职的军职: {0}, 是否成功: {1}", playerMilitaryOp.Name, flag10));
									}
								}
								try
								{
									this.AssignHeroesToOfficialPositions(kingdom, rankedHeroes, list, playerMilitaryOpToBePromoted, num, num == bieBuSiMa.Level);
								}
								catch (Exception ex)
								{
									TKLog.Official.Error(string.Format("【官职评定】{0} 等级{1}分配官职时异常：{2}\n{3}", new object[]
									{
										kingdom.Name,
										num,
										ex.Message,
										ex.StackTrace
									}));
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000E60 RID: 3680 RVA: 0x000852C0 File Offset: 0x000834C0
		public List<OfficialPosition> GetAvailableOfficialPositionsAtLevel(Kingdom kingdom, uint level)
		{
			List<OfficialPosition> forceOfficialPositionsAtLevel = TKCampaign.Current.OfficialPositionSystem.GetForceOfficialPositionsAtLevel(kingdom, level, OfficialPositionIndex.Military);
			List<OfficialPosition> collection = (from op in forceOfficialPositionsAtLevel
			where op.UnlockCondition == UnlockCondition.Nil
			select op).ToList<OfficialPosition>();
			List<OfficialPosition> collection2 = this.RefreshOPListByTerritory(kingdom, (int)level);
			List<OfficialPosition> list = new List<OfficialPosition>();
			list.AddRange(collection);
			list.AddRange(collection2);
			return list;
		}

		// Token: 0x06000E61 RID: 3681 RVA: 0x00085334 File Offset: 0x00083534
		private void AssignHeroesToOfficialPositions(Kingdom kingdom, List<Hero> heroes, List<OfficialPosition> officialPositionsAtLevel, OfficialPosition playerMilitaryOpToBePromoted, uint opLevel, bool shouldGuaranteeBieBuSiMa = false)
		{
			bool flag = officialPositionsAtLevel == null || officialPositionsAtLevel.Count == 0;
			if (!flag)
			{
				int meritNeededForPlayer = (from op in officialPositionsAtLevel
				select op.MeritNeeded).Max();
				OfficialPosition officialPositionByID = TKCampaign.Current.OfficialPositionSystem.GetOfficialPositionByID("sg_op_biebusima");
				OfficialPosition officialPositionByID2 = TKCampaign.Current.OfficialPositionSystem.GetOfficialPositionByID("sg_op_wuguanzhonglangjiang");
				HashSet<Hero> heroesPassedAssessment = this.AssessCurrentPositionHolders(kingdom, heroes, officialPositionsAtLevel, opLevel, officialPositionByID);
				bool flag2 = opLevel >= officialPositionByID.Level && opLevel <= officialPositionByID2.Level && playerMilitaryOpToBePromoted == null && this.IsPlayerEligibleForPromotion(kingdom, meritNeededForPlayer, opLevel);
				if (flag2)
				{
					this.DemoteOneNpcToMakeRoomForPlayer(heroes, heroesPassedAssessment, officialPositionsAtLevel, opLevel);
				}
				this.FillUnassignedPositions(kingdom, heroes, officialPositionsAtLevel, opLevel, officialPositionByID);
			}
		}

		// Token: 0x06000E62 RID: 3682 RVA: 0x00085408 File Offset: 0x00083608
		private HashSet<Hero> AssessCurrentPositionHolders(Kingdom kingdom, List<Hero> heroes, List<OfficialPosition> officialPositionsAtLevel, uint opLevel, OfficialPosition bieBuSiMa)
		{
			List<Hero> list = (from hero in heroes
			where TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(hero).Level == opLevel
			select hero).ToList<Hero>();
			HashSet<Hero> hashSet = new HashSet<Hero>();
			foreach (Hero hero2 in list)
			{
				HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(hero2);
				bool flag = heroActiveOfficialPosition.GetHeroMilitaryOP() == bieBuSiMa;
				if (!flag)
				{
					bool flag2 = heroActiveOfficialPosition.Merit >= 0;
					if (flag2)
					{
						hashSet.Add(hero2);
						heroes.Remove(hero2);
						officialPositionsAtLevel.Remove(heroActiveOfficialPosition.GetHeroMilitaryOP());
						TKLog.Official.Debug(string.Format("【官职评定】{0} NPC:{1}，暂定保留原官职：{2}", kingdom.Name, hero2.Name, heroActiveOfficialPosition.GetHeroMilitaryOP().Name));
					}
					else
					{
						TKLog.Official.Debug(string.Format("【官职评定】{0} NPC:{1}，其官职重新开放为大家所争夺：{2}", kingdom.Name, hero2.Name, heroActiveOfficialPosition.GetHeroMilitaryOP().Name));
					}
				}
			}
			return hashSet;
		}

		// Token: 0x06000E63 RID: 3683 RVA: 0x00085550 File Offset: 0x00083750
		private bool IsPlayerEligibleForPromotion(Kingdom kingdom, int meritNeededForPlayer, uint opLevel)
		{
			bool flag = kingdom == Clan.PlayerClan.Kingdom && !Clan.PlayerClan.IsUnderMercenaryService && !Hero.MainHero.IsKingdomLeader;
			bool result;
			if (flag)
			{
				HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
				OfficialPosition heroMilitaryOP = heroActiveOfficialPosition.GetHeroMilitaryOP();
				result = (heroActiveOfficialPosition.Merit >= meritNeededForPlayer && heroMilitaryOP.Level == opLevel - 1U);
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000E64 RID: 3684 RVA: 0x000855C8 File Offset: 0x000837C8
		private void DemoteOneNpcToMakeRoomForPlayer(List<Hero> heroes, HashSet<Hero> heroesPassedAssessment, List<OfficialPosition> officialPositionsAtLevel, uint opLevel)
		{
			Hero randomElementInefficiently = Extensions.GetRandomElementInefficiently<Hero>(from hero in heroesPassedAssessment
			where TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(hero).Level == opLevel && TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(hero).ID != "sg_op_biebusima"
			select hero);
			bool flag = randomElementInefficiently != null;
			if (flag)
			{
				OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(randomElementInefficiently);
				heroes.Add(randomElementInefficiently);
				officialPositionsAtLevel.Add(heroActiveMilitaryOP);
				TKLog.Official.Debug(string.Format("【官职评定】{0} NPC:{1}，被剥夺官职来保证玩家可以与其他NPC正常竞争更高一阶官职：{2}", randomElementInefficiently.Clan.Kingdom.Name, randomElementInefficiently.Name, heroActiveMilitaryOP.Name));
			}
		}

		// Token: 0x06000E65 RID: 3685 RVA: 0x00085658 File Offset: 0x00083858
		private void FillUnassignedPositions(Kingdom kingdom, List<Hero> heroes, List<OfficialPosition> officialPositionsAtLevel, uint opLevel, OfficialPosition bieBuSiMa)
		{
			bool flag = kingdom == null;
			if (flag)
			{
				TKLog.Official.Error("【官职填补】势力对象为空，无法填补空缺官职");
			}
			else
			{
				bool flag2 = officialPositionsAtLevel == null || officialPositionsAtLevel.Count == 0;
				if (flag2)
				{
					TKLog.Official.Debug(string.Format("【官职填补】{0} 等级{1}无空缺官职需要填补", kingdom.Name, opLevel));
				}
				else
				{
					bool flag3 = heroes == null || heroes.Count == 0;
					if (flag3)
					{
						TKLog.Official.Debug(string.Format("【官职填补】{0} 等级{1}无可用英雄填补空缺官职", kingdom.Name, opLevel));
						this.ReportVacantPositions(kingdom, officialPositionsAtLevel);
					}
					else
					{
						List<OfficialPosition> list = (from op in officialPositionsAtLevel
						where op != null
						select op).ToList<OfficialPosition>();
						bool flag4 = list.Count == 0;
						if (flag4)
						{
							TKLog.Official.Error(string.Format("【官职填补】{0} 等级{1}有效官职列表为空", kingdom.Name, opLevel));
							this.ReportVacantPositions(kingdom, officialPositionsAtLevel);
						}
						else
						{
							int lowestMeritNeededAtLevel = (from op in list
							select op.MeritNeeded).Min();
							Hero[] array = heroes.Where(delegate(Hero hero)
							{
								if (hero != null)
								{
									TKCampaign tkcampaign = TKCampaign.Current;
									if (((tkcampaign != null) ? tkcampaign.OfficialPositionSystem : null) != null)
									{
										return TKCampaign.Current.OfficialPositionSystem.GetHeroTotalMerit(kingdom.Name.ToString(), hero) >= lowestMeritNeededAtLevel;
									}
								}
								return false;
							}).ToArray<Hero>();
							foreach (Hero hero2 in array)
							{
								bool flag5 = hero2 == null;
								if (!flag5)
								{
									bool flag6 = list.Count == 0;
									if (flag6)
									{
										break;
									}
									try
									{
										bool flag7 = hero2 == Hero.MainHero;
										if (flag7)
										{
											OfficialPosition officialPosition = this.PromotePlayerIfEligible(kingdom, list, bieBuSiMa, opLevel);
											bool flag8 = officialPosition != null;
											if (flag8)
											{
												heroes.Remove(hero2);
												list.Remove(officialPosition);
												officialPositionsAtLevel.Remove(officialPosition);
											}
										}
										else
										{
											bool flag9 = list.Count == 0;
											if (flag9)
											{
												break;
											}
											OfficialPosition randomElement = Extensions.GetRandomElement<OfficialPosition>(list);
											bool flag10 = this.PromoteOrDemoteHeroToFitPosition(hero2, randomElement, opLevel);
											if (flag10)
											{
												heroes.Remove(hero2);
												list.Remove(randomElement);
												officialPositionsAtLevel.Remove(randomElement);
											}
										}
									}
									catch (Exception ex)
									{
										TKLog.Official.Error(string.Format("【官职填补】{0} 分配官职给{1}时异常：{2}\n{3}", new object[]
										{
											kingdom.Name,
											(hero2 != null) ? hero2.Name : null,
											ex.Message,
											ex.StackTrace
										}));
									}
								}
							}
							this.ReportVacantPositions(kingdom, officialPositionsAtLevel);
							uint? num = (bieBuSiMa != null) ? new uint?(bieBuSiMa.Level) : null;
							bool flag11 = (opLevel == num.GetValueOrDefault() & num != null) && !officialPositionsAtLevel.Any<OfficialPosition>();
							if (flag11)
							{
								this.AssignRemainingHeroesToBieBuSiMa(heroes, kingdom);
							}
						}
					}
				}
			}
		}

		// Token: 0x06000E66 RID: 3686 RVA: 0x00085998 File Offset: 0x00083B98
		private OfficialPosition PromotePlayerIfEligible(Kingdom kingdom, List<OfficialPosition> officialPositionsAtLevel, OfficialPosition bieBuSiMa, uint opLevel)
		{
			OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero);
			bool flag = !Clan.PlayerClan.IsUnderMercenaryService && heroActiveMilitaryOP.Level + 1U == opLevel;
			if (flag)
			{
				int heroTotalMerit = TKCampaign.Current.OfficialPositionSystem.GetHeroTotalMerit(kingdom.Name.ToString(), Hero.MainHero);
				OfficialPosition eligiblePromotionForPlayer = this.GetEligiblePromotionForPlayer(officialPositionsAtLevel, bieBuSiMa, heroTotalMerit);
				bool flag2 = eligiblePromotionForPlayer != null;
				if (flag2)
				{
					this._playerAbleToBePromotedMilitary.Invoke(eligiblePromotionForPlayer);
					TKLog.Official.Debug(string.Format("【官职评定】{0}玩家:{1}，被预留官职：{2}", kingdom.Name, Hero.MainHero.Name, eligiblePromotionForPlayer.Name));
					return eligiblePromotionForPlayer;
				}
			}
			return null;
		}

		// Token: 0x06000E67 RID: 3687 RVA: 0x00085A58 File Offset: 0x00083C58
		private OfficialPosition GetEligiblePromotionForPlayer(List<OfficialPosition> officialPositionsAtLevel, OfficialPosition bieBuSiMa, int playerTotalMerit)
		{
			return (from op in officialPositionsAtLevel
			where op != bieBuSiMa
			orderby op.MeritNeeded descending
			select op).FirstOrDefault((OfficialPosition op) => playerTotalMerit >= op.MeritNeeded);
		}

		// Token: 0x06000E68 RID: 3688 RVA: 0x00085AC8 File Offset: 0x00083CC8
		private bool PromoteOrDemoteHeroToFitPosition(Hero hero, OfficialPosition selectedOp, uint opLevel)
		{
			bool flag = hero == null;
			bool result;
			if (flag)
			{
				TKLog.Official.Error("【官职评定】英雄对象为空，无法执行升降级操作");
				result = false;
			}
			else
			{
				bool flag2 = selectedOp == null;
				if (flag2)
				{
					TKLog.Official.Error(string.Format("【官职评定】{0} 目标官职为空，无法执行升降级操作", hero.Name));
					result = false;
				}
				else
				{
					TKCampaign tkcampaign = TKCampaign.Current;
					bool flag3 = ((tkcampaign != null) ? tkcampaign.OfficialPositionSystem : null) == null;
					if (flag3)
					{
						TKLog.Official.Error("【官职评定】官职系统实例为空");
						result = false;
					}
					else
					{
						OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(hero);
						bool flag4 = heroActiveMilitaryOP == null;
						if (flag4)
						{
							TKCampaign.Current.OfficialPositionSystem.PromoteNpcCharacter(hero, selectedOp, OfficialPositionPromoteReason.ASSESSMENT, true);
							ILogger official = TKLog.Official;
							string format = "【官职评定】{0} NPC:{1}，首次授予官职：{2}";
							Clan clan = hero.Clan;
							object obj;
							if (clan == null)
							{
								obj = null;
							}
							else
							{
								Kingdom kingdom = clan.Kingdom;
								obj = ((kingdom != null) ? kingdom.Name.ToString() : null);
							}
							official.Debug(string.Format(format, obj ?? "未知势力", hero.Name, selectedOp.Name));
							result = true;
						}
						else
						{
							try
							{
								bool flag5 = heroActiveMilitaryOP.Level <= opLevel;
								if (flag5)
								{
									TKCampaign.Current.OfficialPositionSystem.PromoteNpcCharacter(hero, selectedOp, OfficialPositionPromoteReason.ASSESSMENT, true);
									ILogger official2 = TKLog.Official;
									string format2 = "【官职评定】{0} NPC:{1}，从{2}被升迁为：{3}";
									object[] array = new object[4];
									int num = 0;
									Clan clan2 = hero.Clan;
									object obj2;
									if (clan2 == null)
									{
										obj2 = null;
									}
									else
									{
										Kingdom kingdom2 = clan2.Kingdom;
										obj2 = ((kingdom2 != null) ? kingdom2.Name.ToString() : null);
									}
									array[num] = (obj2 ?? "未知势力");
									array[1] = hero.Name;
									array[2] = heroActiveMilitaryOP.Name;
									array[3] = selectedOp.Name;
									official2.Debug(string.Format(format2, array));
									result = true;
								}
								else
								{
									TKCampaign.Current.OfficialPositionSystem.DemoteNpcCharacter(hero, selectedOp, OfficialPositionDemoteReason.ASSESSMENT);
									ILogger official3 = TKLog.Official;
									string format3 = "【官职评定】{0} NPC:{1}，从{2}被贬谪为：{3}";
									object[] array2 = new object[4];
									int num2 = 0;
									Clan clan3 = hero.Clan;
									object obj3;
									if (clan3 == null)
									{
										obj3 = null;
									}
									else
									{
										Kingdom kingdom3 = clan3.Kingdom;
										obj3 = ((kingdom3 != null) ? kingdom3.Name.ToString() : null);
									}
									array2[num2] = (obj3 ?? "未知势力");
									array2[1] = hero.Name;
									array2[2] = heroActiveMilitaryOP.Name;
									array2[3] = selectedOp.Name;
									official3.Debug(string.Format(format3, array2));
									result = false;
								}
							}
							catch (Exception ex)
							{
								TKLog.Official.Error(string.Format("【官职评定】{0} 升降级操作异常：{1}\n{2}", hero.Name, ex.Message, ex.StackTrace));
								result = false;
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000E69 RID: 3689 RVA: 0x00085D38 File Offset: 0x00083F38
		private void ReportVacantPositions(Kingdom kingdom, List<OfficialPosition> officialPositionsAtLevel)
		{
			foreach (OfficialPosition officialPosition in officialPositionsAtLevel)
			{
				TKLog.Official.Debug(string.Format("【官职评定】{0} 有武职{1} 因为势力没有足够优秀的人才而空缺", kingdom.Name, officialPosition.Name));
			}
		}

		// Token: 0x06000E6A RID: 3690 RVA: 0x00085DA8 File Offset: 0x00083FA8
		private void AssignRemainingHeroesToBieBuSiMa(List<Hero> heroes, Kingdom kingdom)
		{
			OfficialPosition officialPositionByID = TKCampaign.Current.OfficialPositionSystem.GetOfficialPositionByID("sg_op_biebusima");
			foreach (Hero hero in heroes.ToList<Hero>())
			{
				bool flag = hero != Hero.MainHero;
				if (flag)
				{
					TKCampaign.Current.OfficialPositionSystem.PromoteNpcCharacter(hero, officialPositionByID, OfficialPositionPromoteReason.ASSESSMENT, true);
				}
				heroes.Remove(hero);
			}
		}

		// Token: 0x06000E6B RID: 3691 RVA: 0x00085E3C File Offset: 0x0008403C
		private List<OfficialPosition> RefreshOPListByTerritory(Kingdom kingdom, int opLevel)
		{
			int num;
			bool flag = !this.force2MaxTerritoryRecord.TryGetValue(kingdom, out num);
			if (flag)
			{
				num = kingdom.Settlements.Count((Settlement s) => s.IsFortification);
			}
			else
			{
				int num2 = kingdom.Settlements.Count((Settlement s) => s.IsFortification);
				bool flag2 = num2 > num;
				if (flag2)
				{
					num = num2;
				}
			}
			this.force2MaxTerritoryRecord[kingdom] = num;
			float num3 = (float)num / ((float)Campaign.Current.Settlements.Count((Settlement s) => s.IsFortification) / 3f);
			num3 = Math.Max(0.39f, num3);
			List<OfficialPosition> forceOfficialPositionsAtLevel = TKCampaign.Current.OfficialPositionSystem.GetForceOfficialPositionsAtLevel(kingdom, (uint)opLevel, OfficialPositionIndex.Military);
			List<OfficialPosition> list = (from op in forceOfficialPositionsAtLevel
			where op.UnlockCondition == UnlockCondition.Territory
			select op).ToList<OfficialPosition>();
			int num4 = (int)((float)list.Count<OfficialPosition>() * num3);
			bool flag3 = num4 <= 0;
			List<OfficialPosition> result;
			if (flag3)
			{
				result = new List<OfficialPosition>();
			}
			else
			{
				List<OfficialPosition> forceUnlockedMilitaryOfficialPositionsAtLevel = this.GetForceUnlockedMilitaryOfficialPositionsAtLevel(kingdom, opLevel);
				bool flag4 = forceUnlockedMilitaryOfficialPositionsAtLevel.Count < num4;
				if (flag4)
				{
					List<OfficialPosition> list2 = list.Except(forceUnlockedMilitaryOfficialPositionsAtLevel).ToList<OfficialPosition>();
					int num5 = num4 - forceUnlockedMilitaryOfficialPositionsAtLevel.Count;
					while (num5 > 0 && list2.Count > 0)
					{
						OfficialPosition randomElement = Extensions.GetRandomElement<OfficialPosition>(list2);
						list2.Remove(randomElement);
						forceUnlockedMilitaryOfficialPositionsAtLevel.Add(randomElement);
						this.UpdateForceUnlockedMilitaryOfficialPositionRecord(kingdom, randomElement, true);
						TKLog.Official.Debug(string.Format("【官职评定】势力：{0}，解锁官职：{1}", kingdom.Name, randomElement.Name));
						num5--;
					}
				}
				result = forceUnlockedMilitaryOfficialPositionsAtLevel;
			}
			return result;
		}

		// Token: 0x06000E6C RID: 3692 RVA: 0x00086038 File Offset: 0x00084238
		public List<OfficialPosition> GetKingdomAllUnlockedOpList(Kingdom kingdom)
		{
			OfficialPosition officialPosition = TKCampaign.Current.OfficialPositionSystem.idToPositionDict["sg_op_biebusima"];
			OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(kingdom.Leader);
			List<OfficialPosition> list = new List<OfficialPosition>();
			for (uint num = officialPosition.Level; num <= heroActiveMilitaryOP.Level; num += 1U)
			{
				List<OfficialPosition> forceOfficialPositionsAtLevel = TKCampaign.Current.OfficialPositionSystem.GetForceOfficialPositionsAtLevel(kingdom, num, OfficialPositionIndex.Military);
				List<OfficialPosition> collection = (from op in forceOfficialPositionsAtLevel
				where op.IsMilitaryOP() && op.UnlockCondition == UnlockCondition.Nil
				select op).ToList<OfficialPosition>();
				List<OfficialPosition> collection2 = this.RefreshOPListByTerritory(kingdom, (int)num);
				list.AddRange(collection);
				list.AddRange(collection2);
			}
			return list;
		}

		// Token: 0x06000E6D RID: 3693 RVA: 0x00086104 File Offset: 0x00084304
		private void AssignHeroesToOfficialPositionsInit(Kingdom kingdom, List<Hero> heroes, List<OfficialPosition> officialPositionsAtLevel, bool shouldGuaranteeBieBuSiMa = false)
		{
			bool flag = kingdom == null || heroes == null || officialPositionsAtLevel == null;
			if (flag)
			{
				TKLog.Official.Error("【初始官职】初始化分配官职时核心参数为空");
			}
			else
			{
				TKCampaign tkcampaign = TKCampaign.Current;
				OfficialPositionCoreBehavior officialPositionCoreBehavior = (tkcampaign != null) ? tkcampaign.OfficialPositionSystem : null;
				bool flag2 = officialPositionCoreBehavior == null;
				if (flag2)
				{
					TKLog.Official.Error("【初始官职】官职系统实例为空，无法初始化分配");
				}
				else
				{
					for (int i = heroes.Count - 1; i >= 0; i--)
					{
						bool flag3 = heroes.Count == 0 || officialPositionsAtLevel.Count == 0;
						if (flag3)
						{
							break;
						}
						bool flag4 = i >= heroes.Count;
						if (!flag4)
						{
							Hero hero = heroes[i];
							bool flag5 = hero == null;
							if (flag5)
							{
								heroes.RemoveAt(i);
							}
							else
							{
								try
								{
									bool flag6 = officialPositionsAtLevel.Count == 0;
									if (flag6)
									{
										break;
									}
									OfficialPosition randomElement = Extensions.GetRandomElement<OfficialPosition>(officialPositionsAtLevel);
									int initialMerit = MBRandom.RandomInt(randomElement.MeritNeeded / 6, randomElement.MeritNeeded / 3);
									officialPositionCoreBehavior.NpcHeroJoinForceWithInitialMilitaryOp(hero, kingdom.Name.ToString(), randomElement, initialMerit);
									this.UpdateHeroMilitaryOfficialPositionRecord(hero, kingdom, randomElement);
									TKLog.Official.Debug(string.Format("【初始官职】{0} NPC:{1}，被授予{2}", kingdom.Name, hero.Name, randomElement.Name));
									heroes.RemoveAt(i);
									officialPositionsAtLevel.Remove(randomElement);
								}
								catch (Exception ex)
								{
									TKLog.Official.Error(string.Format("【初始官职】{0} 分配给{1}时异常：{2}\n{3}", new object[]
									{
										kingdom.Name,
										hero.Name,
										ex.Message,
										ex.StackTrace
									}));
									heroes.RemoveAt(i);
								}
							}
						}
					}
					bool flag7 = shouldGuaranteeBieBuSiMa && officialPositionsAtLevel.Count == 0;
					if (flag7)
					{
						OfficialPositionCoreBehavior officialPositionSystem = TKCampaign.Current.OfficialPositionSystem;
						OfficialPosition officialPosition = (officialPositionSystem != null) ? officialPositionSystem.GetOfficialPositionByID("sg_op_biebusima") : null;
						bool flag8 = officialPosition == null;
						if (flag8)
						{
							TKLog.Official.Error("【初始官职】别部司马官职配置不存在");
						}
						else
						{
							for (int j = heroes.Count - 1; j >= 0; j--)
							{
								bool flag9 = j >= heroes.Count;
								if (!flag9)
								{
									Hero hero2 = heroes[j];
									bool flag10 = hero2 == null;
									if (flag10)
									{
										heroes.RemoveAt(j);
									}
									else
									{
										try
										{
											int initialMerit2 = MBRandom.RandomInt(officialPosition.MeritNeeded / 6, officialPosition.MeritNeeded / 3);
											officialPositionCoreBehavior.NpcHeroJoinForceWithInitialMilitaryOp(hero2, kingdom.Name.ToString(), officialPosition, initialMerit2);
											TKLog.Official.Debug(string.Format("【初始官职】{0} NPC:{1}，被授予别部司马", kingdom.Name, hero2.Name));
											heroes.RemoveAt(j);
										}
										catch (Exception ex2)
										{
											TKLog.Official.Error(string.Format("【初始官职】{0} 分配别部司马给{1}时异常：{2}\n{3}", new object[]
											{
												kingdom.Name,
												hero2.Name,
												ex2.Message,
												ex2.StackTrace
											}));
											heroes.RemoveAt(j);
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000E6E RID: 3694 RVA: 0x00086458 File Offset: 0x00084658
		private void OnHeroKilled(Hero victim, Hero killer, KillCharacterAction.KillCharacterActionDetail detail, bool showNotification = true)
		{
			bool flag;
			if (victim != null)
			{
				Clan clan = victim.Clan;
				if (clan != null)
				{
					flag = (clan.Kingdom != null);
					goto IL_1A;
				}
			}
			flag = false;
			IL_1A:
			bool flag2 = flag;
			if (flag2)
			{
				this.RemoveHeroMilitaryOfficialPositionRecord(victim, victim.Clan.Kingdom);
			}
		}

		// Token: 0x06000E6F RID: 3695 RVA: 0x00086498 File Offset: 0x00084698
		private void OnGovernorChanged(Town fortification, Hero oldGovernor, Hero newGovernor)
		{
			bool flag = oldGovernor != null;
			if (flag)
			{
				Campaign.Current.PoliticalOPComponent().ReclaimTaiShouTitle(oldGovernor, fortification.Settlement);
			}
			bool flag2 = newGovernor != null;
			if (flag2)
			{
				Campaign.Current.PoliticalOPComponent().TryEntitleTaiShouForSettlement(newGovernor, fortification.Settlement);
			}
		}

		// Token: 0x06000E70 RID: 3696 RVA: 0x000864E8 File Offset: 0x000846E8
		private void OnKingdomCreated(Kingdom kingdom)
		{
			bool flag = Hero.MainHero.Clan.Kingdom == kingdom;
			if (flag)
			{
				this.playerKingdom = kingdom;
				InformationManager.ShowTextInquiry(new TextInquiryData("拥兵自立", "天下纷乱，州牧郡守，各怀心思，莫顾汉室。我等今起举兵，欲安天下，望主公自号何如？", true, false, "起兵！！", string.Empty, new Action<string>(this.OnPlayerSelfNamedCourtOPNameConfirmed), null, false, new Func<string, Tuple<bool, string>>(OfficialPositionMilitaryBehavior.IsPlayerSelfNamedCourtOPNameApplicable), "", ""), true, false);
			}
		}

		// Token: 0x06000E71 RID: 3697 RVA: 0x0008655C File Offset: 0x0008475C
		private void OnPlayerSelfNamedCourtOPNameConfirmed(string chosenName)
		{
			OfficialPositionCoreBehavior officialPositionSystem = TKCampaign.Current.OfficialPositionSystem;
			OfficialPosition officialPositionByID = officialPositionSystem.GetOfficialPositionByID(OfficialPositionIDs.GetRandomOfficialPositionId());
			OfficialPosition initialOp = TKCampaign.Current.OfficialPositionSystem.CreateNewCustomOfficialPosition(this.playerKingdom, (int)officialPositionByID.Level, officialPositionByID.Name.ToString(), null, officialPositionByID.PartySizeLimitBonus, officialPositionByID.CompanionNumberBonus, officialPositionByID.ArmyNumberBonus, Hero.MainHero);
			TKCampaign.Current.OfficialPositionSystem.PickOfficialPositionsForNewKingdom(this.playerKingdom);
			TKCampaign.Current.OfficialPositionSystem.UpdateOfficialPositionData();
			TKCampaign.Current.OfficialPositionSystem.ParseOfficialPositionTreeForKingdom(this.playerKingdom);
			TKCampaign.Current.OfficialPositionSystem.HeroJoinForceWithInitialMilitaryOp(Hero.MainHero, Hero.MainHero, this.playerKingdom.Name.ToString(), initialOp, 0);
			int count = Hero.MainHero.Clan.Fiefs.Count;
			string officialPositionID = (count > 4) ? "sg_op_wang" : "sg_op_gong";
			OfficialPosition officialPositionByID2 = officialPositionSystem.GetOfficialPositionByID(officialPositionID);
			Campaign.Current.NobleOPComponent().GrantWangNobleOPToHero(Hero.MainHero, Hero.MainHero.Clan.Kingdom, officialPositionByID2, new TextObject(chosenName, null), false);
		}

		// Token: 0x06000E72 RID: 3698 RVA: 0x00086688 File Offset: 0x00084888
		private int GetRandomBonus(int baseValue, int minOffset, int maxOffset)
		{
			return MBRandom.RandomInt(Math.Max(0, baseValue + minOffset), baseValue + maxOffset);
		}

		// Token: 0x06000E73 RID: 3699 RVA: 0x000866AC File Offset: 0x000848AC
		private static Tuple<bool, string> IsPlayerSelfNamedCourtOPNameApplicable(string name)
		{
			bool flag = name.Length > 1;
			Tuple<bool, string> result;
			if (flag)
			{
				result = Tuple.Create<bool, string>(true, string.Empty);
			}
			else
			{
				result = Tuple.Create<bool, string>(false, "自号名称长度至少大于一。");
			}
			return result;
		}

		// Token: 0x06000E74 RID: 3700 RVA: 0x000866E8 File Offset: 0x000848E8
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<bool>(base.GetType().Name + "_hasCompletedHeroInitialMilitaryOPsSet", ref this.hasCompletedHeroInitialMilitaryOPsSet);
			dataStore.SyncData<Dictionary<Kingdom, Dictionary<Hero, OfficialPosition>>>(base.GetType().Name + "_force2HeroOfficialPositionDict", ref this.force2HeroOfficialPositionDict);
			dataStore.SyncData<Dictionary<Kingdom, int>>(base.GetType().Name + "_force2MaxTerritoryRecord", ref this.force2MaxTerritoryRecord);
			dataStore.SyncData<Dictionary<Kingdom, Dictionary<int, List<OfficialPosition>>>>(base.GetType().Name + "_force2UnlockedMilitrayOPsDict", ref this._force2UnlockedMilitrayOPsDict);
			dataStore.SyncData<Dictionary<uint, int>>(base.GetType().Name + "_Level2SoldierBonusDict", ref this.Level2SoldierBonusDict);
			dataStore.SyncData<Dictionary<uint, int>>(base.GetType().Name + "_Level2CompanionBonusDict", ref this.Level2CompanionBonusDict);
			dataStore.SyncData<Dictionary<uint, int>>(base.GetType().Name + "_Level2ArmyBonusDict", ref this.Level2ArmyBonusDict);
		}

		// Token: 0x06000E75 RID: 3701 RVA: 0x000867E4 File Offset: 0x000849E4
		public bool IsCourtOfficialPositionUnlocked(Kingdom kingdom, OfficialPosition courtOP)
		{
			Dictionary<int, List<OfficialPosition>> dictionary;
			bool flag = this._force2UnlockedMilitrayOPsDict.TryGetValue(kingdom, out dictionary);
			if (flag)
			{
				List<OfficialPosition> list;
				bool flag2 = dictionary.TryGetValue((int)courtOP.Level, out list);
				if (flag2)
				{
					return list.Contains(courtOP);
				}
			}
			return false;
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000E76 RID: 3702 RVA: 0x0008682B File Offset: 0x00084A2B
		public static IMbEvent<OfficialPosition> OnPlayerAbleToBePromoted
		{
			get
			{
				return Campaign.Current.CampaignBehaviorManager.GetBehavior<OfficialPositionMilitaryBehavior>()._playerAbleToBePromotedMilitary;
			}
		}

		// Token: 0x04000698 RID: 1688
		public Dictionary<uint, int> Level2SoldierBonusDict = new Dictionary<uint, int>();

		// Token: 0x04000699 RID: 1689
		public Dictionary<uint, int> Level2CompanionBonusDict = new Dictionary<uint, int>();

		// Token: 0x0400069A RID: 1690
		public Dictionary<uint, int> Level2ArmyBonusDict = new Dictionary<uint, int>();

		// Token: 0x0400069B RID: 1691
		private Kingdom playerKingdom;

		// Token: 0x0400069C RID: 1692
		private bool hasCompletedHeroInitialMilitaryOPsSet;

		// Token: 0x0400069D RID: 1693
		private Dictionary<Kingdom, Dictionary<Hero, OfficialPosition>> force2HeroOfficialPositionDict = new Dictionary<Kingdom, Dictionary<Hero, OfficialPosition>>();

		// Token: 0x0400069E RID: 1694
		private Dictionary<Kingdom, int> force2MaxTerritoryRecord = new Dictionary<Kingdom, int>();

		// Token: 0x0400069F RID: 1695
		private Dictionary<Kingdom, Dictionary<int, List<OfficialPosition>>> _force2UnlockedMilitrayOPsDict = new Dictionary<Kingdom, Dictionary<int, List<OfficialPosition>>>();

		// Token: 0x040006A0 RID: 1696
		private readonly MbEvent<OfficialPosition> _playerAbleToBePromotedMilitary = new MbEvent<OfficialPosition>();
	}
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using CsvHelper;
using CsvHelper.Configuration;
using MCM.Abstractions.Base.PerSave;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Modules.Companion.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.Companion.Config;
using YiGu.ThreeKingdoms.Modules.Companion.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.Companion.MissionBahaviors
{
	// Token: 0x02000256 RID: 598
	public class CompanionBattleLogic : MissionLogic
	{
		// Token: 0x06001378 RID: 4984 RVA: 0x000B6F2C File Offset: 0x000B512C
		public CompanionBattleLogic()
		{
			this.playerCompanions = Hero.MainHero.CompanionsInParty.ToHashSet<Hero>();
			this.companionBattleEventToDialog = new Dictionary<CompanionBattleFieldEvent, TextObject>();
			this.randomSeed = new Random(DateTime.UtcNow.Millisecond);
			this._lastTalkMissionTime = 0f;
			this.LoadDialogFromCSVFile();
		}

		// Token: 0x06001379 RID: 4985 RVA: 0x000B6F98 File Offset: 0x000B5198
		private void LoadDialogFromCSVFile()
		{
			string codeDataCsvPath = PathHelper.GetCodeDataCsvPath("Companion", "亲卫战场对话");
			bool flag = File.Exists(codeDataCsvPath);
			if (flag)
			{
				try
				{
					CsvConfiguration csvConfiguration = new CsvConfiguration(CultureInfo.InvariantCulture);
					csvConfiguration.AllowComments = true;
					csvConfiguration.Comment = '#';
					csvConfiguration.Encoding = Encoding.UTF8;
					using (StreamReader streamReader = new StreamReader(codeDataCsvPath))
					{
						using (CsvReader csvReader = new CsvReader(streamReader, csvConfiguration, false))
						{
							IEnumerable<CompanionBattleFieldDialogCSVWrapper> records = csvReader.GetRecords<CompanionBattleFieldDialogCSVWrapper>();
							foreach (CompanionBattleFieldDialogCSVWrapper companionBattleFieldDialogCSVWrapper in records)
							{
								bool flag2 = string.IsNullOrEmpty(companionBattleFieldDialogCSVWrapper.TraitID) || string.IsNullOrEmpty(companionBattleFieldDialogCSVWrapper.Trending.ToString());
								if (!flag2)
								{
									foreach (string text in Enum.GetNames(typeof(BattleFieldEvent)))
									{
										CompanionBattleFieldEvent key = new CompanionBattleFieldEvent
										{
											trait = companionBattleFieldDialogCSVWrapper.TraitID,
											traitTrending = companionBattleFieldDialogCSVWrapper.Trending,
											battleFieldEvent = (BattleFieldEvent)Enum.Parse(typeof(BattleFieldEvent), text)
										};
										TextObject textObject = new TextObject(typeof(CompanionBattleFieldDialogCSVWrapper).GetProperty(text).GetValue(companionBattleFieldDialogCSVWrapper).ToString(), null);
										this.companionBattleEventToDialog[key] = textObject;
										TKLog.Companion.Debug(string.Format("TraitID={0}, Trending={1}, BattleFieldEvent={2}, Dialog={3}", new object[]
										{
											companionBattleFieldDialogCSVWrapper.TraitID,
											companionBattleFieldDialogCSVWrapper.Trending,
											text,
											textObject.ToString()
										}));
									}
								}
							}
						}
					}
				}
				catch (Exception ex)
				{
					TKLog.Companion.Debug("[同伴战场对话]加载失败：Reason=" + ex.ToString());
				}
			}
			else
			{
				TKLog.Companion.Debug("[同伴战场对话]加载失败：Reason=File_Not_Found. FilePath=" + codeDataCsvPath);
			}
		}

		// Token: 0x0600137A RID: 4986 RVA: 0x000B7220 File Offset: 0x000B5420
		public override void AfterStart()
		{
			bool flag = this.playerCompanions.Count > 0;
			if (flag)
			{
				Hero hero = this.playerCompanions.ToList<Hero>()[this.randomSeed.Next(0, this.playerCompanions.Count)];
				bool flag2 = MobileParty.MainParty.Food <= 0.001f || MobileParty.MainParty.Food / MobileParty.MainParty.FoodChange <= 2f;
				if (flag2)
				{
					CompanionBattleFieldEvent heroBattleFieldEventByPersonality = this.GetHeroBattleFieldEventByPersonality(hero, BattleFieldEvent.FOOD_SHORTAGE);
					MBInformationManager.AddQuickInformation(this.companionBattleEventToDialog[heroBattleFieldEventByPersonality], 0, hero.CharacterObject, "");
				}
			}
		}

		// Token: 0x0600137B RID: 4987 RVA: 0x000B72CE File Offset: 0x000B54CE
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow killingBlow)
		{
			this.CheckWhetherOwnSoldierWoundedOrDied(affectedAgent);
			this.CommitCompanionBattleFieldEventAndDialog(affectedAgent, affectorAgent);
		}

		// Token: 0x0600137C RID: 4988 RVA: 0x000B72E4 File Offset: 0x000B54E4
		public override void OnAgentFleeing(Agent affectedAgent)
		{
			bool flag = this.playerCompanions.Count == 0;
			if (!flag)
			{
				bool flag2 = affectedAgent == null || !affectedAgent.IsHuman || affectedAgent.Team == null;
				if (!flag2)
				{
					Hero hero = this.playerCompanions.ToList<Hero>()[this.randomSeed.Next(0, this.playerCompanions.Count)];
					bool flag3 = this.IsCompanionAllowedToTalk();
					CompanionBattleFieldEvent key = default(CompanionBattleFieldEvent);
					bool flag4 = MapEvent.PlayerMapEvent.PlayerSide == affectedAgent.Team.Side;
					if (flag4)
					{
						key = this.GetHeroBattleFieldEventByPersonality(hero, BattleFieldEvent.PARTY_BEGIN_RETREAT);
						bool flag5 = flag3;
						if (flag5)
						{
							this._lastTalkMissionTime = base.Mission.CurrentTime;
							MBInformationManager.AddQuickInformation(this.companionBattleEventToDialog[key], 0, hero.CharacterObject, "");
						}
					}
					else
					{
						key = this.GetHeroBattleFieldEventByPersonality(hero, BattleFieldEvent.ENEMY_PARTY_BEGIN_RETREAT);
						bool flag6 = flag3;
						if (flag6)
						{
							this._lastTalkMissionTime = base.Mission.CurrentTime;
							MBInformationManager.AddQuickInformation(this.companionBattleEventToDialog[key], 0, hero.CharacterObject, "");
						}
					}
				}
			}
		}

		// Token: 0x0600137D RID: 4989 RVA: 0x000B740C File Offset: 0x000B560C
		private CompanionBattleFieldEvent GetHeroBattleFieldEventByPersonality(Hero hero, BattleFieldEvent battleFieldEvent)
		{
			CharacterTraits heroTraits = hero.GetHeroTraits();
			List<TraitObject> list = new List<TraitObject>();
			bool flag = heroTraits.Mercy != 0;
			if (flag)
			{
				list.Add(DefaultTraits.Mercy);
			}
			bool flag2 = heroTraits.Valor != 0;
			if (flag2)
			{
				list.Add(DefaultTraits.Valor);
			}
			bool flag3 = heroTraits.Honor != 0;
			if (flag3)
			{
				list.Add(DefaultTraits.Honor);
			}
			bool flag4 = heroTraits.Generosity != 0;
			if (flag4)
			{
				list.Add(DefaultTraits.Generosity);
			}
			bool flag5 = heroTraits.Calculating != 0;
			if (flag5)
			{
				list.Add(DefaultTraits.Calculating);
			}
			bool flag6 = list.Count > 0;
			CompanionBattleFieldEvent result;
			if (flag6)
			{
				TraitObject traitObject = list[this.randomSeed.Next(0, list.Count)];
				CompanionBattleFieldEvent companionBattleFieldEvent = new CompanionBattleFieldEvent
				{
					trait = traitObject.StringId,
					traitTrending = ((hero.GetTraitLevel(traitObject) < 0) ? '-' : '+'),
					battleFieldEvent = battleFieldEvent
				};
				result = companionBattleFieldEvent;
			}
			else
			{
				TraitObject traitObject2 = DefaultTraits.Personality.ToList<TraitObject>()[this.randomSeed.Next(0, DefaultTraits.Personality.Count<TraitObject>())];
				CompanionBattleFieldEvent companionBattleFieldEvent = new CompanionBattleFieldEvent
				{
					trait = traitObject2.StringId,
					traitTrending = ((this.randomSeed.Next(0, 2) == 0) ? '-' : '+'),
					battleFieldEvent = battleFieldEvent
				};
				result = companionBattleFieldEvent;
			}
			return result;
		}

		// Token: 0x0600137E RID: 4990 RVA: 0x000B757C File Offset: 0x000B577C
		private void CommitCompanionBattleFieldEventAndDialog(Agent affectedAgent, Agent affectorAgent)
		{
			bool flag = this.playerCompanions.Count == 0;
			if (!flag)
			{
				bool flag2 = affectedAgent == null || !affectedAgent.IsHuman || affectedAgent.Team == null;
				if (!flag2)
				{
					bool flag3 = affectorAgent == null || !affectorAgent.IsHuman || affectorAgent.Team == null;
					if (!flag3)
					{
						bool flag4 = affectedAgent.State != 4 && affectedAgent.State != 3;
						if (!flag4)
						{
							bool flag5 = this.IsCompanionAllowedToTalk();
							CompanionBattleFieldEvent key = default(CompanionBattleFieldEvent);
							bool isHero = affectorAgent.Character.IsHero;
							if (isHero)
							{
								Hero heroObject = (affectorAgent.Character as CharacterObject).HeroObject;
								bool flag6 = heroObject == Hero.MainHero;
								if (flag6)
								{
									bool flag7 = affectedAgent.State == 4 || affectedAgent.State == 3;
									if (flag7)
									{
										Hero hero = this.playerCompanions.ToList<Hero>()[this.randomSeed.Next(0, this.playerCompanions.Count)];
										key = this.GetHeroBattleFieldEventByPersonality(hero, BattleFieldEvent.GENERAL_DEFEAT_KILL_ENEMY);
										bool flag8 = flag5;
										if (flag8)
										{
											this._lastTalkMissionTime = base.Mission.CurrentTime;
											MBInformationManager.AddQuickInformation(this.companionBattleEventToDialog[key], 0, hero.CharacterObject, "");
										}
									}
								}
								else
								{
									bool flag9 = this.playerCompanions.Contains(heroObject);
									if (flag9)
									{
										bool flag10 = affectedAgent.State == 4;
										if (flag10)
										{
											key = this.GetHeroBattleFieldEventByPersonality(heroObject, BattleFieldEvent.KILL_ENEMY);
										}
										else
										{
											bool flag11 = affectedAgent.State == 3;
											if (flag11)
											{
												key = this.GetHeroBattleFieldEventByPersonality(heroObject, BattleFieldEvent.DEFEAT_ENEMY);
											}
										}
										bool flag12 = flag5;
										if (flag12)
										{
											this._lastTalkMissionTime = base.Mission.CurrentTime;
											MBInformationManager.AddQuickInformation(this.companionBattleEventToDialog[key], 0, heroObject.CharacterObject, "");
										}
									}
								}
							}
							else
							{
								bool isHero2 = affectedAgent.Character.IsHero;
								if (isHero2)
								{
									Hero heroObject2 = (affectedAgent.Character as CharacterObject).HeroObject;
									bool flag13 = heroObject2 == Hero.MainHero;
									if (flag13)
									{
										bool flag14 = affectedAgent.State == 4;
										if (flag14)
										{
											key = this.GetHeroBattleFieldEventByPersonality(heroObject2, BattleFieldEvent.GENERAL_KILLED);
										}
										else
										{
											bool flag15 = affectedAgent.State == 3;
											if (flag15)
											{
												key = this.GetHeroBattleFieldEventByPersonality(heroObject2, BattleFieldEvent.GENERAL_DEFEATED);
											}
										}
										bool flag16 = flag5;
										if (flag16)
										{
											this._lastTalkMissionTime = base.Mission.CurrentTime;
											MBInformationManager.AddQuickInformation(this.companionBattleEventToDialog[key], 0, heroObject2.CharacterObject, "");
										}
									}
									else
									{
										bool flag17 = this.playerCompanions.Contains(heroObject2);
										if (flag17)
										{
											bool flag18 = affectedAgent.State == 4;
											if (flag18)
											{
												key = this.GetHeroBattleFieldEventByPersonality(heroObject2, BattleFieldEvent.KILLED_BY_ENEMY);
											}
											else
											{
												bool flag19 = affectedAgent.State == 3;
												if (flag19)
												{
													key = this.GetHeroBattleFieldEventByPersonality(heroObject2, BattleFieldEvent.DEFEATED_BY_ENEMY);
												}
											}
											bool flag20 = flag5;
											if (flag20)
											{
												this._lastTalkMissionTime = base.Mission.CurrentTime;
												MBInformationManager.AddQuickInformation(this.companionBattleEventToDialog[key], 0, heroObject2.CharacterObject, "");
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

		// Token: 0x0600137F RID: 4991 RVA: 0x000B78A0 File Offset: 0x000B5AA0
		private void CheckWhetherOwnSoldierWoundedOrDied(Agent affectedAgent)
		{
			bool flag = affectedAgent == null || !affectedAgent.IsHuman || affectedAgent.Origin == null;
			if (!flag)
			{
				bool flag2 = affectedAgent.State != 4 && affectedAgent.State != 3;
				if (!flag2)
				{
					PartyBase partyBase = affectedAgent.Origin.BattleCombatant as PartyBase;
					bool flag3 = partyBase != null && partyBase == PartyBase.MainParty;
					if (flag3)
					{
						bool flag4 = !this.soldierBattleLossRecord.ContainsKey(affectedAgent.Character as CharacterObject);
						if (flag4)
						{
							this.soldierBattleLossRecord[affectedAgent.Character as CharacterObject] = new SoldierBattleRecord
							{
								Died = 0,
								Wounded = 0
							};
						}
						bool flag5 = affectedAgent.State == 3 && !affectedAgent.Character.IsHero;
						if (flag5)
						{
							this.soldierBattleLossRecord[affectedAgent.Character as CharacterObject].Wounded++;
						}
						else
						{
							bool flag6 = affectedAgent.State == 4;
							if (flag6)
							{
								this.soldierBattleLossRecord[affectedAgent.Character as CharacterObject].Died++;
							}
						}
					}
				}
			}
		}

		// Token: 0x06001380 RID: 4992 RVA: 0x000B79DC File Offset: 0x000B5BDC
		public override void OnMissionResultReady(MissionResult missionResult)
		{
			TKLog.Companion.Debug("[CompanionBattleLogic | HandleOnCloseMission]");
			foreach (KeyValuePair<CharacterObject, SoldierBattleRecord> keyValuePair in this.soldierBattleLossRecord)
			{
				TKLog.Companion.Debug("[CompanionBattleLogic | HandleOnCloseMission]: " + string.Format("士兵{0}：陣亡{1}人，重傷{2}人。", keyValuePair.Key.Name, keyValuePair.Value.Died, keyValuePair.Value.Wounded));
			}
			Campaign.Current.GetCampaignBehavior<TKCompanionCoreBehavior>().FinalizeLastBattleSoldierBattleLossRecord(this.soldierBattleLossRecord);
		}

		// Token: 0x06001381 RID: 4993 RVA: 0x000B7AA0 File Offset: 0x000B5CA0
		public bool IsCompanionAllowedToTalk()
		{
			float num = base.Mission.CurrentTime - this._lastTalkMissionTime;
			float num2 = PerSaveSettings<CompanionMCMUISettings>.Instance.Companion_Talk_Cooldown * 5f;
			return num > num2;
		}

		// Token: 0x04000913 RID: 2323
		private HashSet<Hero> playerCompanions;

		// Token: 0x04000914 RID: 2324
		private Dictionary<CompanionBattleFieldEvent, TextObject> companionBattleEventToDialog;

		// Token: 0x04000915 RID: 2325
		private Random randomSeed;

		// Token: 0x04000916 RID: 2326
		private float _lastTalkMissionTime;

		// Token: 0x04000917 RID: 2327
		private Dictionary<CharacterObject, SoldierBattleRecord> soldierBattleLossRecord = new Dictionary<CharacterObject, SoldierBattleRecord>();
	}
}

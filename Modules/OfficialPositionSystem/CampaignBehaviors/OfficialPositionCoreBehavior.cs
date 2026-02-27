using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using CsvHelper;
using CsvHelper.Configuration;
using Serilog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Inventory;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.Issues.HighAuthorityIssue.Quests.PlayerPromotion;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.GameComponents;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.JunXuGuan;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors
{
	// Token: 0x020001AF RID: 431
	public class OfficialPositionCoreBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000CA8 RID: 3240 RVA: 0x00070F60 File Offset: 0x0006F160
		public override void RegisterEvents()
		{
			CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreated));
			CampaignEvents.OnNewGameCreatedPartialFollowUpEndEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreatedPartialFollowUpEnd));
			CampaignEvents.NewCompanionAdded.AddNonSerializedListener(this, new Action<Hero>(this.OnNewCompanionAdded));
			CampaignEvents.HeroesMarried.AddNonSerializedListener(this, new Action<Hero, Hero, bool>(this.OnHeroesMarried));
		}

		// Token: 0x06000CA9 RID: 3241 RVA: 0x00070FD0 File Offset: 0x0006F1D0
		private void OnHeroesMarried(Hero hero1, Hero hero2, bool showNotification)
		{
			bool flag = hero1 == null || !hero1.IsAlive || (hero2 == null || !hero2.IsAlive);
			if (!flag)
			{
				ExtendDefaultMarriageModel extendDefaultMarriageModel = Campaign.Current.Models.MarriageModel as ExtendDefaultMarriageModel;
				bool flag2 = extendDefaultMarriageModel == null;
				if (flag2)
				{
					TKLog.Instance.Error("OnHeroesMarried: 当前 MarriageModel 不是 ExtendDefaultMarriageModel");
				}
				else
				{
					Clan clanAfterMarriage = Campaign.Current.Models.MarriageModel.GetClanAfterMarriage(hero1, hero2);
					string kingdomLeaderName = OfficialPositionCoreBehavior.KingdomLeaderName(clanAfterMarriage);
					Dictionary<Hero, Clan> preMarriageClans = extendDefaultMarriageModel.GetPreMarriageClans();
					bool flag3 = preMarriageClans.ContainsKey(hero1) && preMarriageClans[hero1] != clanAfterMarriage;
					if (flag3)
					{
						this.AssignOfficialPosition(hero1, clanAfterMarriage.Leader, kingdomLeaderName);
					}
					bool flag4 = preMarriageClans.ContainsKey(hero2) && preMarriageClans[hero2] != clanAfterMarriage;
					if (flag4)
					{
						this.AssignOfficialPosition(hero2, clanAfterMarriage.Leader, kingdomLeaderName);
					}
					preMarriageClans.Remove(hero1);
					preMarriageClans.Remove(hero2);
				}
			}
		}

		// Token: 0x06000CAA RID: 3242 RVA: 0x000710D4 File Offset: 0x0006F2D4
		private void AssignOfficialPosition(Hero hero, Hero clanLeader, string kingdomLeaderName)
		{
			OfficialPosition officialPositionByID = this.GetOfficialPositionByID("sg_op_baishen");
			bool flag = officialPositionByID != null;
			if (flag)
			{
				this.HeroJoinForceWithInitialMilitaryOp(hero, clanLeader, kingdomLeaderName, officialPositionByID, MBRandom.RandomInt(100, 500));
			}
			else
			{
				TKLog.Instance.Error("OnHeroesMarried: 无法获取军事职位 BaiShen");
			}
		}

		// Token: 0x06000CAB RID: 3243 RVA: 0x00071124 File Offset: 0x0006F324
		private void OnNewCompanionAdded(Hero companion)
		{
			bool flag = companion == null || !companion.IsAlive || Clan.PlayerClan == null;
			if (!flag)
			{
				bool flag2 = !TKCampaign.Current.OfficialPositionMenuDialogues.HasOfficial;
				if (flag2)
				{
					OfficialPosition officialPositionByID = this.GetOfficialPositionByID("sg_op_baishen");
					string forceName = OfficialPositionCoreBehavior.KingdomLeaderName(Clan.PlayerClan);
					Hero leader = Clan.PlayerClan.Leader;
					this.HeroJoinForceWithInitialMilitaryOp(companion, leader, forceName, officialPositionByID, MBRandom.RandomInt(100, 500));
					TKCampaign.Current.OfficialPositionMenuDialogues.HasOfficial = false;
				}
			}
		}

		// Token: 0x06000CAC RID: 3244 RVA: 0x000711B4 File Offset: 0x0006F3B4
		private static string KingdomLeaderName(Clan clan)
		{
			Kingdom kingdom = clan.Kingdom;
			bool flag = kingdom != null && kingdom.Leader != null;
			string result;
			if (flag)
			{
				result = clan.Kingdom.Leader.ToString();
			}
			else
			{
				result = clan.Leader.ToString();
			}
			return result;
		}

		// Token: 0x06000CAD RID: 3245 RVA: 0x00071204 File Offset: 0x0006F404
		private void OnNewGameCreated(CampaignGameStarter starter)
		{
			this.Initialize();
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x0007120E File Offset: 0x0006F40E
		private void OnNewGameCreatedPartialFollowUpEnd(CampaignGameStarter starter)
		{
			TKCampaign.Current.Military.InitializeOfficialPositionsForAllHeroesNewGame();
			this.OfficialPositionTreeDelayedInitialization();
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x00071228 File Offset: 0x0006F428
		public OfficialPositionCoreBehavior()
		{
			this.BattleRecordToRemitDict = new Dictionary<BattleRemitType, int>
			{
				{
					BattleRemitType.T1,
					1
				},
				{
					BattleRemitType.T2,
					2
				},
				{
					BattleRemitType.T3,
					4
				},
				{
					BattleRemitType.T4,
					6
				},
				{
					BattleRemitType.T5,
					9
				},
				{
					BattleRemitType.T6,
					12
				},
				{
					BattleRemitType.T7,
					16
				},
				{
					BattleRemitType.T8,
					20
				},
				{
					BattleRemitType.T9,
					24
				},
				{
					BattleRemitType.T10,
					28
				},
				{
					BattleRemitType.General,
					36
				},
				{
					BattleRemitType.PlayerTroopHelpBesiege,
					30
				},
				{
					BattleRemitType.PlayerLeadBesiege,
					225
				},
				{
					BattleRemitType.CompleteTaskNormal,
					30
				},
				{
					BattleRemitType.CompleteTaskGeneral,
					40
				},
				{
					BattleRemitType.FirstHonor,
					20
				}
			};
			this.levelToPositionsDict = new Dictionary<uint, List<OfficialPosition>>();
			this.idToPositionDict = new Dictionary<string, OfficialPosition>();
			this.nameToPositionDict = new Dictionary<TextObject, OfficialPosition>();
			this.heroIDToHeroOfficialPositionDict = new Dictionary<string, HeroOfficialPosition[]>();
			this.junXuGuanItemRosterManager = new JunXuGuanItemRosterManager();
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x00071348 File Offset: 0x0006F548
		public void RefillAllDictionaries()
		{
			foreach (OfficialPosition officialPosition in this.idToPositionDict.Values)
			{
				bool flag = !string.IsNullOrEmpty(officialPosition.ID);
				if (flag)
				{
					bool flag2 = !this.levelToPositionsDict.ContainsKey(officialPosition.Level);
					if (flag2)
					{
						this.levelToPositionsDict[officialPosition.Level] = new List<OfficialPosition>();
					}
					this.levelToPositionsDict[officialPosition.Level].Add(officialPosition);
					this.nameToPositionDict[officialPosition.Name] = officialPosition;
					TKLog.Official.Information(string.Concat(new string[]
					{
						"[官職系統]：官职被加载：ID=",
						officialPosition.ID,
						", Level=",
						officialPosition.Level.ToString(),
						", MeritNeeded=",
						officialPosition.MeritNeeded.ToString(),
						", LocalizedName=",
						officialPosition.Name.ToString(),
						", 中央物资支持=",
						officialPosition.SupportWageFromForce.ToString()
					}));
				}
			}
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x000714A8 File Offset: 0x0006F6A8
		private void ParseAllOfficialPositionsFromIDsAfterLoading()
		{
			foreach (KeyValuePair<string, HeroOfficialPosition[]> keyValuePair in this.heroIDToHeroOfficialPositionDict)
			{
				TKLog.Instance.Debug("To Parse OfficialPositions for Hero: " + keyValuePair.Key);
				foreach (HeroOfficialPosition heroOfficialPosition in keyValuePair.Value)
				{
					TKLog.Instance.Debug("To Parse OfficialPositions for Hero for 勢力: " + heroOfficialPosition.Force);
					heroOfficialPosition.ParseOfficialPositionsFromIDsAfterLoading();
				}
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000CB2 RID: 3250 RVA: 0x00071558 File Offset: 0x0006F758
		public uint LowestOPLevel
		{
			get
			{
				return this.lowestOPLevel;
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000CB3 RID: 3251 RVA: 0x00071570 File Offset: 0x0006F770
		public uint HighestOPLevel
		{
			get
			{
				return this.highestOPLevel;
			}
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x00071588 File Offset: 0x0006F788
		public override void SyncData(IDataStore dataStore)
		{
			bool isSaving = dataStore.IsSaving;
			if (isSaving)
			{
				HeroOfficialPosition.StringifyAllHeroOfficialPositions();
			}
			dataStore.SyncData<Dictionary<string, OfficialPosition>>("OfficialPosition_idToPositionDict", ref this.idToPositionDict);
			TKLog.Instance.Debug(string.Concat(new string[]
			{
				"[官職系統 | ",
				base.GetType().Name,
				" | ",
				MethodBase.GetCurrentMethod().Name,
				"]: [官職系統-官職合集] Data Synced."
			}));
			dataStore.SyncData<Dictionary<BattleRemitType, int>>("OfficialPosition_battleRecordToRemitDict", ref this.BattleRecordToRemitDict);
			TKLog.Instance.Debug(string.Concat(new string[]
			{
				"[官職系統 | ",
				base.GetType().Name,
				" | ",
				MethodBase.GetCurrentMethod().Name,
				"]: [官職系統-<战场立功，功勋>] Data Synced."
			}));
			dataStore.SyncData<Dictionary<string, HeroOfficialPosition[]>>("OfficialPosition_heroIDToHeroOfficialPositionDict", ref this.heroIDToHeroOfficialPositionDict);
			TKLog.Instance.Debug(string.Concat(new string[]
			{
				"[官職系統 | ",
				base.GetType().Name,
				" | ",
				MethodBase.GetCurrentMethod().Name,
				"]: [官職系統-NPC官職合集] Data Synced."
			}));
			dataStore.SyncData<bool>("OfficialPosition_hasCompletedHeroInitialMilitaryOPsSet", ref this.hasCompletedHeroInitialMilitaryOPsSet);
			TKLog.Instance.Debug(string.Concat(new string[]
			{
				"[官職系統 | ",
				base.GetType().Name,
				" | ",
				MethodBase.GetCurrentMethod().Name,
				"]: [官職系統-NPC官職初始化完成] Data Synced."
			}));
			dataStore.SyncData<JunXuGuanItemRosterManager>("OfficialPosition_junXuGuanItemRosterManager", ref this.junXuGuanItemRosterManager);
			TKLog.Instance.Debug(string.Concat(new string[]
			{
				"[官職系統 | ",
				base.GetType().Name,
				" | ",
				MethodBase.GetCurrentMethod().Name,
				"]: [官職系統-軍需官] Data Synced."
			}));
			dataStore.SyncData<uint>("OfficialPosition_lowestOPLevel", ref this.lowestOPLevel);
			TKLog.Instance.Debug(string.Concat(new string[]
			{
				"[官職系統 | ",
				base.GetType().Name,
				" | ",
				MethodBase.GetCurrentMethod().Name,
				"]: [官職系統-最低官職等階] Data Synced."
			}));
			dataStore.SyncData<uint>("OfficialPosition_highestOPLevel", ref this.highestOPLevel);
			TKLog.Instance.Debug(string.Concat(new string[]
			{
				"[官職系統 | ",
				base.GetType().Name,
				" | ",
				MethodBase.GetCurrentMethod().Name,
				"]: [官職系統-最高官職等階] Data Synced."
			}));
			dataStore.SyncData<int>("OfficialPosition_customOfficialPositionIdSeed", ref this.customOfficialPositionIdSeed);
			TKLog.Instance.Debug(string.Concat(new string[]
			{
				"[官職系統 | ",
				base.GetType().Name,
				" | ",
				MethodBase.GetCurrentMethod().Name,
				"]: [官職系統-自定义官职Id Seed] Data Synced."
			}));
			bool isLoading = dataStore.IsLoading;
			if (isLoading)
			{
				this.RefillAllDictionaries();
				this.ParseAllOfficialPositionsFromIDsAfterLoading();
			}
		}

		// Token: 0x06000CB5 RID: 3253 RVA: 0x0007189C File Offset: 0x0006FA9C
		public bool Initialize()
		{
			TKLog.Instance.Debug(string.Concat(new string[]
			{
				"[官職系統 | ",
				base.GetType().Name,
				" | ",
				MethodBase.GetCurrentMethod().Name,
				"]：新游戲開始，初始化/加載所有官职。"
			}));
			bool flag = File.Exists(OfficialPositionCoreBehavior.OfficialPositionCSVFilePath);
			bool result;
			if (flag)
			{
				try
				{
					CsvConfiguration csvConfiguration = new CsvConfiguration(CultureInfo.InvariantCulture);
					csvConfiguration.AllowComments = true;
					csvConfiguration.Comment = '#';
					csvConfiguration.Encoding = Encoding.UTF8;
					using (StreamReader streamReader = new StreamReader(OfficialPositionCoreBehavior.OfficialPositionCSVFilePath))
					{
						using (CsvReader csvReader = new CsvReader(streamReader, csvConfiguration, false))
						{
							IEnumerable<OfficialPositionCSVWrapper> records = csvReader.GetRecords<OfficialPositionCSVWrapper>();
							foreach (OfficialPositionCSVWrapper officialPositionCSVWrapper in records)
							{
								bool flag2 = string.IsNullOrEmpty(officialPositionCSVWrapper.ID);
								if (!flag2)
								{
									bool flag3 = this.idToPositionDict.ContainsKey(officialPositionCSVWrapper.ID);
									if (flag3)
									{
										TKLog.Instance.Debug(string.Format("[官職系統]：[官职表]初始化加载：跳过官职：【{0}】, ID={1}，原因：官职ID重复。已存在【{2}】使用相同ID。", officialPositionCSVWrapper.Name, officialPositionCSVWrapper.ID, this.idToPositionDict[officialPositionCSVWrapper.ID].Name));
									}
									bool flag4 = !this.levelToPositionsDict.ContainsKey(officialPositionCSVWrapper.Level);
									if (flag4)
									{
										List<OfficialPosition> value = new List<OfficialPosition>();
										this.levelToPositionsDict[officialPositionCSVWrapper.Level] = value;
									}
									OfficialPosition officialPosition = OfficialPositionHelper.ConvertWrapper(officialPositionCSVWrapper);
									this.idToPositionDict[officialPosition.ID] = officialPosition;
									this.levelToPositionsDict[officialPosition.Level].Add(officialPosition);
									this.nameToPositionDict[officialPosition.Name] = officialPosition;
									bool flag5 = this.lowestOPLevel > officialPosition.Level;
									if (flag5)
									{
										this.lowestOPLevel = officialPosition.Level;
									}
									bool flag6 = this.highestOPLevel < officialPosition.Level;
									if (flag6)
									{
										this.highestOPLevel = officialPosition.Level;
									}
								}
							}
						}
					}
				}
				catch (Exception ex)
				{
					TKLog.Instance.Debug("[官職系統]：[官职表]初始化加载失败：Reason=" + ex.ToString());
					return false;
				}
				bool flag7 = File.Exists(OfficialPositionCoreBehavior.OfficialPositionBattleRemitCSVFilePath);
				if (flag7)
				{
					try
					{
						CsvConfiguration csvConfiguration2 = new CsvConfiguration(CultureInfo.InvariantCulture);
						csvConfiguration2.AllowComments = true;
						csvConfiguration2.Comment = '#';
						csvConfiguration2.Encoding = Encoding.UTF8;
						using (StreamReader streamReader2 = new StreamReader(OfficialPositionCoreBehavior.OfficialPositionBattleRemitCSVFilePath))
						{
							using (CsvReader csvReader2 = new CsvReader(streamReader2, csvConfiguration2, false))
							{
								IEnumerable<BattleRemit> records2 = csvReader2.GetRecords<BattleRemit>();
								foreach (BattleRemit battleRemit in records2)
								{
									this.BattleRecordToRemitDict[battleRemit.RemitType] = battleRemit.RemitReward;
								}
							}
						}
					}
					catch (Exception ex2)
					{
						TKLog.Instance.Debug("[官職系統]：[战功表]初始化加载失败：Reason=" + ex2.ToString());
						return false;
					}
					result = true;
				}
				else
				{
					TKLog.Instance.Debug("[官職系統]：[战功表]初始化加载失败：Reason=File_Not_Found. FilePath=" + OfficialPositionCoreBehavior.OfficialPositionBattleRemitCSVFilePath);
					result = false;
				}
			}
			else
			{
				TKLog.Instance.Debug("[官職系統]：[官职表]初始化加载失败：Reason=File_Not_Found. FilePath=" + OfficialPositionCoreBehavior.OfficialPositionCSVFilePath);
				result = false;
			}
			return result;
		}

		// Token: 0x06000CB6 RID: 3254 RVA: 0x00071D00 File Offset: 0x0006FF00
		public void OfficialPositionDelayedInitialization()
		{
			foreach (OfficialPosition officialPosition in this.idToPositionDict.Values)
			{
				officialPosition.DelayedInitialization();
			}
		}

		// Token: 0x06000CB7 RID: 3255 RVA: 0x00071D60 File Offset: 0x0006FF60
		public void OfficialPositionTreeDelayedInitialization()
		{
			bool flag = !this.hasCompletedHeroInitialMilitaryOPsSet;
			if (flag)
			{
				foreach (Kingdom kingdom in Kingdom.All)
				{
					this.ParseOfficialPositionTreeForKingdom(kingdom);
				}
				this.hasCompletedHeroInitialMilitaryOPsSet = true;
			}
		}

		// Token: 0x06000CB8 RID: 3256 RVA: 0x00071DD0 File Offset: 0x0006FFD0
		public void UpdateOfficialPositionData()
		{
			this._globalOpDataVersion++;
			this._kingdomTreeCache.Clear();
			TKLog.Official.Debug(string.Format("【官职系统】全局官职数据版本升级至：{0}，缓存已清空", this._globalOpDataVersion));
		}

		// Token: 0x06000CB9 RID: 3257 RVA: 0x00071E10 File Offset: 0x00070010
		public void ResetKingdomTreeCache(Kingdom kingdom = null)
		{
			bool flag = kingdom == null;
			if (flag)
			{
				this._kingdomTreeCache.Clear();
				TKLog.Official.Debug("【官职系统】所有势力的官职树缓存已重置");
			}
			else
			{
				bool flag2 = this._kingdomTreeCache.Remove(kingdom.StringId);
				if (flag2)
				{
					TKLog.Official.Debug(string.Format("【官职系统】势力{0}的官职树缓存已重置", kingdom.Name));
				}
			}
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x00071E7C File Offset: 0x0007007C
		public OfficialPosition ParseOfficialPositionTreeForKingdom(Kingdom kingdom)
		{
			bool flag = kingdom == null;
			OfficialPosition result;
			if (flag)
			{
				TKLog.Instance.Error("【官职树构建异常】势力为空，终止构建！");
				result = null;
			}
			else
			{
				string stringId = kingdom.StringId;
				ValueTuple<OfficialPosition, int> valueTuple;
				bool flag2 = this._kingdomTreeCache.TryGetValue(stringId, out valueTuple) && valueTuple.Item2 == this._globalOpDataVersion;
				if (flag2)
				{
					TKLog.Official.Debug(string.Format("【官职树构建】势力{0}使用缓存（版本：{1}），跳过重复构建", kingdom.Name, this._globalOpDataVersion));
					result = valueTuple.Item1;
				}
				else
				{
					OfficialPosition forceLeaderCourtOp = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(kingdom.Leader);
					bool flag3 = forceLeaderCourtOp == null;
					if (flag3)
					{
						ILogger instance = TKLog.Instance;
						string format = "【官职树构建异常】势力{0}的君主{1}没有朝廷任职，终止构建！";
						object name = kingdom.Name;
						Hero leader = kingdom.Leader;
						instance.Error(string.Format(format, name, (leader != null) ? leader.Name : null));
						result = null;
					}
					else
					{
						List<OfficialPosition> list = (from kvp in TKCampaign.Current.Military.GetAllUnlockedCourtOfficialPosition2HeroAsDict(kingdom)
						select kvp.Key into op
						where op != null
						orderby op.ID
						select op).ToList<OfficialPosition>();
						List<OfficialPosition> list2 = (from op in TKCampaign.Current.OfficialPositionSystem.idToPositionDict.Values
						where op != null && op.IsMilitaryOP() && op.UnlockCondition == UnlockCondition.Nil
						orderby op.ID
						select op).ToList<OfficialPosition>();
						SortedSet<OfficialPosition> sortedSet = new SortedSet<OfficialPosition>(Comparer<OfficialPosition>.Create((OfficialPosition a, OfficialPosition b) => string.Compare(a.ID, b.ID, StringComparison.Ordinal)));
						foreach (OfficialPosition item in list)
						{
							sortedSet.Add(item);
						}
						foreach (OfficialPosition item2 in list2)
						{
							sortedSet.Add(item2);
						}
						List<OfficialPosition> list3 = (from op in sortedSet
						where op != null && op.Level < forceLeaderCourtOp.Level && !op.IsLowLevelMilitaryOP() && op.ID != "sg_op_biebusima"
						orderby op.Level, op.ID
						select op).ToList<OfficialPosition>();
						foreach (OfficialPosition officialPosition in sortedSet)
						{
							bool flag4 = officialPosition == null;
							if (!flag4)
							{
								bool flag5 = officialPosition.AttachedTo.ContainsKey(kingdom);
								if (flag5)
								{
									officialPosition.AttachedTo.Remove(kingdom);
								}
								bool flag6 = officialPosition.Subordinates.ContainsKey(kingdom);
								if (flag6)
								{
									officialPosition.Subordinates.Remove(kingdom);
								}
							}
						}
						foreach (OfficialPosition officialPosition2 in list3)
						{
							bool flag7 = officialPosition2 == null;
							if (!flag7)
							{
								bool flag8 = officialPosition2.ID == "sg_op_baishen";
								if (!flag8)
								{
									bool flag9 = officialPosition2 == forceLeaderCourtOp;
									if (!flag9)
									{
										bool flag10 = string.IsNullOrEmpty(officialPosition2.InitAttachTo) && officialPosition2.IsMilitaryOP();
										if (flag10)
										{
											officialPosition2.AttachedTo[kingdom] = forceLeaderCourtOp;
											List<OfficialPosition> list4;
											bool flag11 = !forceLeaderCourtOp.Subordinates.TryGetValue(kingdom, out list4);
											if (flag11)
											{
												list4 = new List<OfficialPosition>();
												forceLeaderCourtOp.Subordinates[kingdom] = list4;
											}
											bool flag12 = !list4.Contains(officialPosition2);
											if (flag12)
											{
												list4.Add(officialPosition2);
											}
											TKLog.Official.Debug(string.Format("势力{0}，官职[{1}]{2}无指定上级，直接隶属于主公：{3}", new object[]
											{
												kingdom.Name,
												officialPosition2.ID,
												officialPosition2.Name,
												forceLeaderCourtOp.Name
											}));
										}
										else
										{
											OfficialPosition officialPositionByID = this.GetOfficialPositionByID(officialPosition2.InitAttachTo);
											bool flag13 = officialPositionByID == null;
											if (flag13)
											{
												TKLog.Official.Warning(string.Format("势力{0}，官职[{1}]{2}的初始上级ID[{3}]不存在，开始逐级上联...", new object[]
												{
													kingdom.Name,
													officialPosition2.ID,
													officialPosition2.Name,
													officialPosition2.InitAttachTo
												}));
											}
											else
											{
												bool flag14 = officialPositionByID.IsAvailableToForce(kingdom) && TKCampaign.Current.Military.IsCourtOfficialPositionUnlocked(kingdom, officialPositionByID);
												if (flag14)
												{
													bool flag15 = officialPositionByID.Level >= forceLeaderCourtOp.Level;
													if (flag15)
													{
														officialPosition2.AttachedTo[kingdom] = forceLeaderCourtOp;
														List<OfficialPosition> list5;
														bool flag16 = !forceLeaderCourtOp.Subordinates.TryGetValue(kingdom, out list5);
														if (flag16)
														{
															list5 = new List<OfficialPosition>();
															forceLeaderCourtOp.Subordinates[kingdom] = list5;
														}
														bool flag17 = !list5.Contains(officialPosition2);
														if (flag17)
														{
															list5.Add(officialPosition2);
														}
														TKLog.Official.Debug(string.Format("势力{0}，官职[{1}]{2}确定隶属于{3}，但该官职等阶高于主公官职，因此转而由主公 {4} 管辖。", new object[]
														{
															kingdom.Name,
															officialPosition2.ID,
															officialPosition2.Name,
															officialPositionByID.Name,
															forceLeaderCourtOp.Name
														}));
													}
													else
													{
														officialPosition2.AttachedTo[kingdom] = officialPositionByID;
														List<OfficialPosition> list6;
														bool flag18 = !officialPositionByID.Subordinates.TryGetValue(kingdom, out list6);
														if (flag18)
														{
															list6 = new List<OfficialPosition>();
															officialPositionByID.Subordinates[kingdom] = list6;
														}
														bool flag19 = !list6.Contains(officialPosition2);
														if (flag19)
														{
															list6.Add(officialPosition2);
														}
														TKLog.Official.Debug(string.Format("势力{0}，官职[{1}]{2}确定隶属于{3}。", new object[]
														{
															kingdom.Name,
															officialPosition2.ID,
															officialPosition2.Name,
															officialPositionByID.Name
														}));
													}
													continue;
												}
												TKLog.Official.Debug(officialPositionByID.IsAvailableToForce(kingdom) ? string.Format("势力{0}，官职[{1}]{2}初始上级官职不存在于势力内，开始逐级上联...", kingdom.Name, officialPosition2.ID, officialPosition2.Name) : string.Format("势力{0}，官职[{1}]{2}初始上级官职没有在势力内解锁，开始逐级上联...", kingdom.Name, officialPosition2.ID, officialPosition2.Name));
											}
											uint upperLevel = officialPosition2.Level + 1U;
											bool flag20 = false;
											Func<OfficialPosition, bool> <>9__9;
											while (upperLevel < forceLeaderCourtOp.Level)
											{
												TKLog.Official.Debug(string.Format("势力{0}，官职[{1}]{2}逐级上联：{3}。", new object[]
												{
													kingdom.Name,
													officialPosition2.ID,
													officialPosition2.Name,
													upperLevel
												}));
												IEnumerable<OfficialPosition> source = sortedSet;
												Func<OfficialPosition, bool> predicate;
												if ((predicate = <>9__9) == null)
												{
													predicate = (<>9__9 = ((OfficialPosition op) => op != null && op.Level == upperLevel));
												}
												List<OfficialPosition> list7 = (from op in source.Where(predicate)
												orderby op.ID
												select op).ToList<OfficialPosition>();
												bool flag21 = list7.Count > 0;
												if (flag21)
												{
													OfficialPosition officialPosition3 = list7.First<OfficialPosition>();
													officialPosition2.AttachedTo[kingdom] = officialPosition3;
													List<OfficialPosition> list8;
													bool flag22 = !officialPosition3.Subordinates.TryGetValue(kingdom, out list8);
													if (flag22)
													{
														list8 = new List<OfficialPosition>();
														officialPosition3.Subordinates[kingdom] = list8;
													}
													bool flag23 = !list8.Contains(officialPosition2);
													if (flag23)
													{
														list8.Add(officialPosition2);
													}
													TKLog.Official.Debug(string.Format("势力{0}，官职[{1}]{2}逐级上联，隶属于：{3}。", new object[]
													{
														kingdom.Name,
														officialPosition2.ID,
														officialPosition2.Name,
														officialPosition3.Name
													}));
													flag20 = true;
													break;
												}
												uint upperLevel2 = upperLevel;
												upperLevel = upperLevel2 + 1U;
											}
											bool flag24 = !flag20;
											if (flag24)
											{
												officialPosition2.AttachedTo[kingdom] = forceLeaderCourtOp;
												List<OfficialPosition> list9;
												bool flag25 = !forceLeaderCourtOp.Subordinates.TryGetValue(kingdom, out list9);
												if (flag25)
												{
													list9 = new List<OfficialPosition>();
													forceLeaderCourtOp.Subordinates[kingdom] = list9;
												}
												bool flag26 = !list9.Contains(officialPosition2);
												if (flag26)
												{
													list9.Add(officialPosition2);
												}
												TKLog.Official.Debug(string.Format("势力{0}，官职[{1}]{2}无合适上级，强制隶属于主公：{3}", new object[]
												{
													kingdom.Name,
													officialPosition2.ID,
													officialPosition2.Name,
													forceLeaderCourtOp.Name
												}));
											}
										}
									}
								}
							}
						}
						this._kingdomTreeCache[stringId] = new ValueTuple<OfficialPosition, int>(forceLeaderCourtOp, this._globalOpDataVersion);
						TKLog.Official.Debug(string.Format("【官职树构建】势力{0}构建完成，已存入缓存（版本：{1}）", kingdom.Name, this._globalOpDataVersion));
						result = forceLeaderCourtOp;
					}
				}
			}
			return result;
		}

		// Token: 0x06000CBB RID: 3259 RVA: 0x000728BC File Offset: 0x00070ABC
		public bool IsHeroCurrentInOfficialForce(Hero hero)
		{
			HeroOfficialPosition heroActiveOfficialPosition = this.GetHeroActiveOfficialPosition(hero);
			bool flag = heroActiveOfficialPosition.Force == OfficialPositionConstants.BelongToNoForce.ToString();
			return !flag;
		}

		// Token: 0x06000CBC RID: 3260 RVA: 0x000728F4 File Offset: 0x00070AF4
		public bool HasHeroServedAnyOfficialForce(Hero hero)
		{
			List<HeroOfficialPosition> heroOfficialPositionRecordsInAllForces = this.GetHeroOfficialPositionRecordsInAllForces(hero);
			foreach (HeroOfficialPosition heroOfficialPosition in heroOfficialPositionRecordsInAllForces)
			{
				bool flag = heroOfficialPosition.Force != OfficialPositionConstants.BelongToNoForce.ToString();
				if (flag)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000CBD RID: 3261 RVA: 0x00072970 File Offset: 0x00070B70
		public List<HeroOfficialPosition> GetHeroOfficialPositionRecordsInAllForces(Hero hero)
		{
			bool flag = hero == null;
			List<HeroOfficialPosition> result;
			if (flag)
			{
				result = new List<HeroOfficialPosition>();
			}
			else
			{
				bool flag2 = this.heroIDToHeroOfficialPositionDict != null && this.heroIDToHeroOfficialPositionDict.ContainsKey(hero.StringId);
				if (flag2)
				{
					result = this.heroIDToHeroOfficialPositionDict[hero.StringId].ToList<HeroOfficialPosition>();
				}
				else
				{
					result = new List<HeroOfficialPosition>();
				}
			}
			return result;
		}

		// Token: 0x06000CBE RID: 3262 RVA: 0x000729D4 File Offset: 0x00070BD4
		public HeroOfficialPosition NpcHeroJoinForceWithInitialMilitaryOp(Hero hero, string forceName, OfficialPosition initialOp, int initialMerit = 0)
		{
			Hero npcToBePromotedBy = this.GetNpcToBePromotedBy(hero);
			return this.HeroJoinForceWithInitialMilitaryOp(hero, npcToBePromotedBy, forceName, initialOp, initialMerit);
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x000729FC File Offset: 0x00070BFC
		public HeroOfficialPosition HeroJoinForceWithInitialMilitaryOp(Hero hero, Hero governedByHero, string forceName, OfficialPosition initialOp, int initialMerit = 0)
		{
			List<HeroOfficialPosition> heroOfficialPositionRecordsInAllForces = this.GetHeroOfficialPositionRecordsInAllForces(hero);
			HeroOfficialPosition heroOfficialPosition = this.SetSingleHeroOfficialPositionActive(hero, forceName);
			bool flag = heroOfficialPosition == null;
			if (flag)
			{
				bool flag2 = initialOp.IsMilitaryOP();
				if (flag2)
				{
					heroOfficialPosition = new HeroOfficialPosition(new OfficialPosition[]
					{
						initialOp
					}, initialMerit, forceName, true, governedByHero);
				}
				else
				{
					bool flag3 = initialOp.IsWartempOP();
					if (flag3)
					{
						heroOfficialPosition = new HeroOfficialPosition(new OfficialPosition[]
						{
							null,
							initialOp
						}, initialMerit, forceName, true, governedByHero);
					}
					else
					{
						bool flag4 = initialOp.IsPoliticalOP();
						if (flag4)
						{
							heroOfficialPosition = new HeroOfficialPosition(new OfficialPosition[]
							{
								null,
								null,
								initialOp
							}, initialMerit, forceName, true, governedByHero);
						}
						else
						{
							bool flag5 = initialOp.IsNobleOP();
							if (flag5)
							{
								heroOfficialPosition = new HeroOfficialPosition(new OfficialPosition[]
								{
									null,
									null,
									null,
									initialOp
								}, initialMerit, forceName, true, governedByHero);
							}
						}
					}
				}
				heroOfficialPositionRecordsInAllForces.Add(heroOfficialPosition);
			}
			else
			{
				heroOfficialPosition.SetHeroOP(initialOp, governedByHero);
				heroOfficialPositionRecordsInAllForces.Add(heroOfficialPosition);
				heroOfficialPosition.ApplyMeritChange(initialMerit);
			}
			this.heroIDToHeroOfficialPositionDict[hero.StringId] = heroOfficialPositionRecordsInAllForces.ToArray();
			initialOp.ApplyPromotionRewardsTo(hero);
			bool flag6 = governedByHero != null;
			if (flag6)
			{
				bool flag7 = governedByHero.Clan.Kingdom != null;
				if (flag7)
				{
					TKCampaign.Current.Military.UpdateHeroMilitaryOfficialPositionRecord(hero, governedByHero.Clan.Kingdom, initialOp);
				}
			}
			else
			{
				TKLog.Official.Debug(string.Format("{0}加入势力{1}，初始官职：{2}，所隶属的NPC为空。无法被正确加入官职网络。", hero.Name, forceName, initialOp.Name));
			}
			return heroOfficialPosition;
		}

		// Token: 0x06000CC0 RID: 3264 RVA: 0x00072B78 File Offset: 0x00070D78
		public void HeroJoinForce(Hero hero, string forceName)
		{
			List<HeroOfficialPosition> heroOfficialPositionRecordsInAllForces = this.GetHeroOfficialPositionRecordsInAllForces(hero);
			HeroOfficialPosition heroOfficialPosition = null;
			foreach (HeroOfficialPosition heroOfficialPosition2 in heroOfficialPositionRecordsInAllForces)
			{
				bool flag = heroOfficialPosition2.Force != forceName;
				if (flag)
				{
					heroOfficialPosition2.IsActive = false;
				}
				else
				{
					heroOfficialPosition = heroOfficialPosition2;
					heroOfficialPosition.IsActive = true;
				}
			}
			bool flag2 = heroOfficialPosition == null;
			if (flag2)
			{
				heroOfficialPosition = new HeroOfficialPosition(new OfficialPosition[0], 0, forceName, true);
				heroOfficialPositionRecordsInAllForces.Add(heroOfficialPosition);
			}
			this.heroIDToHeroOfficialPositionDict[hero.StringId] = heroOfficialPositionRecordsInAllForces.ToArray();
		}

		// Token: 0x06000CC1 RID: 3265 RVA: 0x00072C34 File Offset: 0x00070E34
		public HeroOfficialPosition SetSingleHeroOfficialPositionActive(Hero hero, string forceName)
		{
			List<HeroOfficialPosition> heroOfficialPositionRecordsInAllForces = this.GetHeroOfficialPositionRecordsInAllForces(hero);
			HeroOfficialPosition heroOfficialPosition = null;
			foreach (HeroOfficialPosition heroOfficialPosition2 in heroOfficialPositionRecordsInAllForces)
			{
				bool flag = heroOfficialPosition2.Force != forceName;
				if (flag)
				{
					heroOfficialPosition2.IsActive = false;
				}
				else
				{
					heroOfficialPosition = heroOfficialPosition2;
					heroOfficialPosition.IsActive = true;
				}
			}
			return heroOfficialPosition;
		}

		// Token: 0x06000CC2 RID: 3266 RVA: 0x00072CBC File Offset: 0x00070EBC
		public bool SetSingleHeroOfficialPositionInActive(Hero hero, string forceName)
		{
			List<HeroOfficialPosition> heroOfficialPositionRecordsInAllForces = this.GetHeroOfficialPositionRecordsInAllForces(hero);
			foreach (HeroOfficialPosition heroOfficialPosition in heroOfficialPositionRecordsInAllForces)
			{
				bool flag = heroOfficialPosition.IsActive && heroOfficialPosition.Force == forceName;
				if (flag)
				{
					heroOfficialPosition.IsActive = false;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000CC3 RID: 3267 RVA: 0x00072D40 File Offset: 0x00070F40
		public HeroOfficialPosition GetHeroOfficialPositionInForce(Hero hero, string forceName)
		{
			bool flag = string.IsNullOrEmpty(forceName) || hero == null;
			HeroOfficialPosition result;
			if (flag)
			{
				result = null;
			}
			else
			{
				bool flag2 = this.heroIDToHeroOfficialPositionDict != null && this.heroIDToHeroOfficialPositionDict.ContainsKey(hero.StringId);
				if (flag2)
				{
					foreach (HeroOfficialPosition heroOfficialPosition in this.heroIDToHeroOfficialPositionDict[hero.StringId])
					{
						bool flag3 = heroOfficialPosition.Force == forceName;
						if (flag3)
						{
							return heroOfficialPosition;
						}
					}
					result = null;
				}
				else
				{
					result = null;
				}
			}
			return result;
		}

		// Token: 0x06000CC4 RID: 3268 RVA: 0x00072DD8 File Offset: 0x00070FD8
		public void ApplyMeritChange(Hero hero, int meritChange, bool showTooltip = false)
		{
			HeroOfficialPosition heroActiveOfficialPosition = this.GetHeroActiveOfficialPosition(hero);
			bool flag = heroActiveOfficialPosition != null && heroActiveOfficialPosition.IsOfficialForce();
			if (flag)
			{
				heroActiveOfficialPosition.ApplyMeritChange(meritChange);
				if (showTooltip)
				{
					bool flag2 = meritChange > 0;
					if (flag2)
					{
						TextObject textObject = new TextObject("{=tkcore00}{HERO_NAME}获得功勋{MERIT_CHANGE}点。", null);
						textObject.SetTextVariable("MERIT_CHANGE", meritChange);
						bool flag3 = hero != Hero.MainHero;
						if (flag3)
						{
							textObject.SetTextVariable("HERO_NAME", hero.Name);
						}
						MBInformationManager.AddQuickInformation(textObject, 0, hero.CharacterObject, "");
					}
					else
					{
						bool flag4 = meritChange < 0;
						if (flag4)
						{
							TextObject textObject2 = new TextObject("{=tkcore01}{HERO_NAME}被扣除功勋{MERIT_CHANGE}点。", null);
							textObject2.SetTextVariable("MERIT_CHANGE", Math.Abs(meritChange));
							bool flag5 = hero != Hero.MainHero;
							if (flag5)
							{
								textObject2.SetTextVariable("HERO_NAME", hero.Name);
							}
							MBInformationManager.AddQuickInformation(textObject2, 0, hero.CharacterObject, "");
						}
					}
				}
			}
		}

		// Token: 0x06000CC5 RID: 3269 RVA: 0x00072EDC File Offset: 0x000710DC
		public List<OfficialPosition> FindHeroPromotableOPsFrom(Hero hero, List<OfficialPosition> officialPositions)
		{
			HeroOfficialPosition heroActiveOfficialPosition = this.GetHeroActiveOfficialPosition(hero);
			List<OfficialPosition> list = new List<OfficialPosition>();
			foreach (OfficialPosition officialPosition in officialPositions)
			{
				bool flag = heroActiveOfficialPosition.GetHeroMilitaryOP().Level + 1U == officialPosition.Level && heroActiveOfficialPosition.Merit >= officialPosition.MeritNeeded;
				if (flag)
				{
					list.Add(officialPosition);
				}
			}
			return list;
		}

		// Token: 0x06000CC6 RID: 3270 RVA: 0x00072F78 File Offset: 0x00071178
		private List<OfficialPosition> GetUpperLevelMilitaryOPsPromotable(OfficialPosition currentOfficialPosition, bool promotableByJunSiMa, bool promotableByGeneral, bool promotableByDudu, bool promotableByKingdomLeader, bool excludeBieBuSiMa = true, uint maxLevelDiff = 1U)
		{
			TKLog.Instance.Debug(" 【GetUpperLevelOfficialPositions】start");
			List<OfficialPosition> list = new List<OfficialPosition>();
			for (uint num = 1U; num <= maxLevelDiff; num += 1U)
			{
				bool flag = !this.levelToPositionsDict.ContainsKey(currentOfficialPosition.Level + num);
				if (!flag)
				{
					foreach (OfficialPosition officialPosition in this.levelToPositionsDict[currentOfficialPosition.Level + num])
					{
						bool flag2 = !officialPosition.IsMilitaryOP();
						if (!flag2)
						{
							bool flag3 = excludeBieBuSiMa && officialPosition.ID == "sg_op_biebusima";
							if (!flag3)
							{
								bool flag4 = promotableByJunSiMa && officialPosition.IsLowLevelMilitaryOP() && officialPosition.Level <= 4U;
								if (flag4)
								{
									ILogger instance = TKLog.Instance;
									string str = "找到这些职位，可以從【軍司馬】處获得晋升：";
									TextObject name = officialPosition.Name;
									instance.Debug(str + ((name != null) ? name.ToString() : null));
									list.Add(officialPosition);
								}
								else
								{
									bool flag5 = promotableByGeneral && officialPosition.IsLowLevelMilitaryOP() && officialPosition.Level > 4U;
									if (flag5)
									{
										ILogger instance2 = TKLog.Instance;
										string str2 = "找到这些职位，可以從【将军】處获得晋升：";
										TextObject name2 = officialPosition.Name;
										instance2.Debug(str2 + ((name2 != null) ? name2.ToString() : null));
										list.Add(officialPosition);
									}
								}
								bool flag6 = promotableByDudu && officialPosition.IsMediumLevelMilitaryOP();
								if (flag6)
								{
									ILogger instance3 = TKLog.Instance;
									string str3 = "找到这些职位，可以從【都督】處获得晋升：";
									TextObject name3 = officialPosition.Name;
									instance3.Debug(str3 + ((name3 != null) ? name3.ToString() : null));
									list.Add(officialPosition);
								}
								bool flag7 = promotableByKingdomLeader && officialPosition.IsHighLevelMilitaryOP();
								if (flag7)
								{
									ILogger instance4 = TKLog.Instance;
									string str4 = "找到这些职位，可以從【勢力主公】處获得晋升：";
									TextObject name4 = officialPosition.Name;
									instance4.Debug(str4 + ((name4 != null) ? name4.ToString() : null));
									list.Add(officialPosition);
								}
							}
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06000CC7 RID: 3271 RVA: 0x000731B4 File Offset: 0x000713B4
		public List<OfficialPosition> GetUpperLevelMilitaryOPsPromotableByJunSiMa(OfficialPosition currentOfficialPosition, bool excludeBieBuSiMa = true, uint maxLevelDiff = 1U)
		{
			return this.GetUpperLevelMilitaryOPsPromotable(currentOfficialPosition, true, false, false, false, excludeBieBuSiMa, maxLevelDiff);
		}

		// Token: 0x06000CC8 RID: 3272 RVA: 0x000731D4 File Offset: 0x000713D4
		public List<OfficialPosition> GetUpperLevelMilitaryOPsPromotableByGeneral(OfficialPosition currentOfficialPosition, bool excludeBieBuSiMa = true, uint maxLevelDiff = 1U)
		{
			return this.GetUpperLevelMilitaryOPsPromotable(currentOfficialPosition, false, true, false, false, excludeBieBuSiMa, maxLevelDiff);
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x000731F4 File Offset: 0x000713F4
		public List<OfficialPosition> GetUpperLevelMilitaryOPsPromotableByDuDu(OfficialPosition currentOfficialPosition, bool excludeBieBuSiMa = true, uint maxLevelDiff = 1U)
		{
			PlayerPromotionIssueBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<PlayerPromotionIssueBehavior>();
			bool flag = campaignBehavior.IsSoldierToXiaoWeiQuestTriggered();
			List<OfficialPosition> upperLevelMilitaryOPsPromotable;
			if (flag)
			{
				upperLevelMilitaryOPsPromotable = this.GetUpperLevelMilitaryOPsPromotable(currentOfficialPosition, false, true, true, false, excludeBieBuSiMa, maxLevelDiff);
			}
			else
			{
				upperLevelMilitaryOPsPromotable = this.GetUpperLevelMilitaryOPsPromotable(currentOfficialPosition, false, true, false, false, excludeBieBuSiMa, maxLevelDiff);
			}
			return upperLevelMilitaryOPsPromotable;
		}

		// Token: 0x06000CCA RID: 3274 RVA: 0x00073238 File Offset: 0x00071438
		public List<OfficialPosition> GetUpperLevelMilitaryOPsPromotableByZhuGong(OfficialPosition currentOfficialPosition, bool excludeBieBuSiMa = true, uint maxLevelDiff = 1U)
		{
			PlayerPromotionIssueBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<PlayerPromotionIssueBehavior>();
			bool flag = campaignBehavior.IsXiaoWeiToGeneralQuestTriggered();
			List<OfficialPosition> upperLevelMilitaryOPsPromotable;
			if (flag)
			{
				upperLevelMilitaryOPsPromotable = this.GetUpperLevelMilitaryOPsPromotable(currentOfficialPosition, false, true, true, true, excludeBieBuSiMa, maxLevelDiff);
			}
			else
			{
				upperLevelMilitaryOPsPromotable = this.GetUpperLevelMilitaryOPsPromotable(currentOfficialPosition, false, true, true, false, excludeBieBuSiMa, maxLevelDiff);
			}
			return upperLevelMilitaryOPsPromotable;
		}

		// Token: 0x06000CCB RID: 3275 RVA: 0x0007327C File Offset: 0x0007147C
		public List<OfficialPosition> GetLowerLevelMilitaryOPsWithDiffRange(OfficialPosition currentOfficialPosition, bool promotableByJunSiMa, bool promotableByGeneral, bool promotableByDudu, bool promotableByKingdomLeader, uint minLevelDiff = 1U, uint maxLevelDiff = 1U)
		{
			TKLog.Official.Debug("【GetLowerLevelOfficialPositions】start");
			List<OfficialPosition> list = new List<OfficialPosition>();
			for (uint num = minLevelDiff; num <= maxLevelDiff; num += 1U)
			{
				bool flag = !this.levelToPositionsDict.ContainsKey(currentOfficialPosition.Level - num);
				if (!flag)
				{
					foreach (OfficialPosition officialPosition in this.levelToPositionsDict[currentOfficialPosition.Level - num])
					{
						bool flag2 = !officialPosition.IsMilitaryOP();
						if (!flag2)
						{
							bool flag3 = promotableByJunSiMa && officialPosition.IsLowLevelMilitaryOP() && officialPosition.Level <= 4U;
							if (flag3)
							{
								ILogger official = TKLog.Official;
								string str = "找到这些职位，由【軍司馬】負責升遷貶職：";
								TextObject name = officialPosition.Name;
								official.Debug(str + ((name != null) ? name.ToString() : null));
								list.Add(officialPosition);
							}
							else
							{
								bool flag4 = promotableByGeneral && officialPosition.IsLowLevelMilitaryOP() && officialPosition.Level > 4U;
								if (flag4)
								{
									ILogger official2 = TKLog.Official;
									string str2 = "找到这些职位，由【将军】負責升遷貶職：";
									TextObject name2 = officialPosition.Name;
									official2.Debug(str2 + ((name2 != null) ? name2.ToString() : null));
									list.Add(officialPosition);
								}
							}
							bool flag5 = promotableByDudu && officialPosition.IsMediumLevelMilitaryOP();
							if (flag5)
							{
								ILogger official3 = TKLog.Official;
								string str3 = "找到这些职位，由【都督】負責升遷貶職：";
								TextObject name3 = officialPosition.Name;
								official3.Debug(str3 + ((name3 != null) ? name3.ToString() : null));
								list.Add(officialPosition);
							}
							bool flag6 = promotableByKingdomLeader && officialPosition.IsHighLevelMilitaryOP();
							if (flag6)
							{
								ILogger official4 = TKLog.Official;
								string str4 = "找到这些职位，由【勢力主公】負責升遷貶職：";
								TextObject name4 = officialPosition.Name;
								official4.Debug(str4 + ((name4 != null) ? name4.ToString() : null));
								list.Add(officialPosition);
							}
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06000CCC RID: 3276 RVA: 0x00073498 File Offset: 0x00071698
		public HashSet<OfficialPosition> GetAllPossibleUpmostMilitaryOPs(int remainingMerit, OfficialPosition currentReachableOfficialPosition)
		{
			HashSet<OfficialPosition> hashSet = new HashSet<OfficialPosition>();
			uint level = currentReachableOfficialPosition.Level;
			bool flag = this.levelToPositionsDict.ContainsKey(level + 1U);
			if (flag)
			{
				foreach (OfficialPosition officialPosition in this.levelToPositionsDict[level + 1U])
				{
					bool flag2 = !officialPosition.IsMilitaryOP();
					if (!flag2)
					{
						bool flag3 = officialPosition.MeritNeeded <= remainingMerit;
						if (flag3)
						{
							hashSet.Add(officialPosition);
							HashSet<OfficialPosition> allPossibleUpmostMilitaryOPs = this.GetAllPossibleUpmostMilitaryOPs(remainingMerit - officialPosition.MeritNeeded, officialPosition);
							bool flag4 = allPossibleUpmostMilitaryOPs != null;
							if (flag4)
							{
								foreach (OfficialPosition item in allPossibleUpmostMilitaryOPs)
								{
									hashSet.Add(item);
								}
							}
						}
					}
				}
			}
			return hashSet;
		}

		// Token: 0x06000CCD RID: 3277 RVA: 0x000735BC File Offset: 0x000717BC
		public List<OfficialPosition> GetAllPossibleXiaoWeiOrGeneralLevelOPs(Hero hero, bool isXiaoWeiLevel)
		{
			List<OfficialPosition> list = new List<OfficialPosition>();
			OfficialPosition heroActiveMilitaryOP = this.GetHeroActiveMilitaryOP(hero);
			HeroOfficialPosition heroActiveOfficialPosition = this.GetHeroActiveOfficialPosition(hero);
			bool flag = heroActiveMilitaryOP == null || heroActiveOfficialPosition == null;
			List<OfficialPosition> result;
			if (flag)
			{
				result = list;
			}
			else
			{
				foreach (OfficialPosition officialPosition in this.GetAllPossibleUpmostMilitaryOPs(heroActiveOfficialPosition.Merit, heroActiveMilitaryOP))
				{
					bool flag2 = !officialPosition.IsMilitaryOP();
					if (!flag2)
					{
						bool flag3 = isXiaoWeiLevel && officialPosition.CanPlayerControlHimself && !officialPosition.CanPlayerInPolitics;
						if (flag3)
						{
							list.Add(officialPosition);
						}
						else
						{
							bool flag4 = !isXiaoWeiLevel && officialPosition.CanPlayerControlHimself && officialPosition.CanPlayerInPolitics;
							if (flag4)
							{
								list.Add(officialPosition);
							}
						}
					}
				}
				result = list;
			}
			return result;
		}

		// Token: 0x06000CCE RID: 3278 RVA: 0x000736AC File Offset: 0x000718AC
		public List<OfficialPosition> GetAllHighLevelSoldierOPs()
		{
			List<OfficialPosition> list = new List<OfficialPosition>();
			foreach (OfficialPosition officialPosition in this.idToPositionDict.Values)
			{
				bool flag = !officialPosition.IsMilitaryOP();
				if (!flag)
				{
					bool flag2 = officialPosition.IsLowLevelMilitaryOP() && officialPosition.Level > 4U;
					if (flag2)
					{
						list.Add(officialPosition);
					}
				}
			}
			return list;
		}

		// Token: 0x06000CCF RID: 3279 RVA: 0x00073740 File Offset: 0x00071940
		public OfficialPosition GetOfficialPositionByID(string officialPositionID)
		{
			bool flag = this.idToPositionDict != null && this.idToPositionDict.ContainsKey(officialPositionID);
			OfficialPosition result;
			if (flag)
			{
				result = this.idToPositionDict[officialPositionID];
			}
			else
			{
				TKLog.Instance.Debug("[Official Position System]: No official position found by ID. Official Position ID=" + officialPositionID);
				result = null;
			}
			return result;
		}

		// Token: 0x06000CD0 RID: 3280 RVA: 0x00073794 File Offset: 0x00071994
		public OfficialPosition GetOfficialPositionByName(string officialPositionName)
		{
			return (from opName in this.nameToPositionDict.Values
			where opName.ToString() == officialPositionName
			select opName).FirstOrDefault<OfficialPosition>();
		}

		// Token: 0x06000CD1 RID: 3281 RVA: 0x000737D4 File Offset: 0x000719D4
		public Dictionary<string, OfficialPosition> GetForceAllOfficialPositions(Kingdom kingdom)
		{
			return (from opKvP in this.idToPositionDict
			where opKvP.Value.IsAvailableToForce(kingdom)
			select opKvP).ToDictionary((KeyValuePair<string, OfficialPosition> opKvP) => opKvP.Key, (KeyValuePair<string, OfficialPosition> opKvP) => opKvP.Value);
		}

		// Token: 0x06000CD2 RID: 3282 RVA: 0x00073850 File Offset: 0x00071A50
		public List<OfficialPosition> GetForceOfficialPositionsAtLevel(Kingdom force, uint level, OfficialPositionIndex opType)
		{
			List<OfficialPosition> list;
			bool flag = this.levelToPositionsDict.TryGetValue(level, out list);
			List<OfficialPosition> result;
			if (flag)
			{
				list = (from op in list
				where op.Type == opType
				select op).ToList<OfficialPosition>();
				list = (from op in list
				where op.IsAvailableToForce(force)
				select op).ToList<OfficialPosition>();
				result = list;
			}
			else
			{
				result = new List<OfficialPosition>();
			}
			return result;
		}

		// Token: 0x06000CD3 RID: 3283 RVA: 0x000738C4 File Offset: 0x00071AC4
		public int GetHeroTotalMerit(string force, Hero hero)
		{
			HeroOfficialPosition heroActiveOfficialPosition = this.GetHeroActiveOfficialPosition(hero);
			OfficialPosition heroMilitaryOP = heroActiveOfficialPosition.GetHeroMilitaryOP();
			return heroActiveOfficialPosition.Merit + heroMilitaryOP.MeritNeeded;
		}

		// Token: 0x06000CD4 RID: 3284 RVA: 0x000738F4 File Offset: 0x00071AF4
		public HeroOfficialPosition GetHeroActiveOfficialPosition(Hero hero)
		{
			bool flag = hero == null;
			HeroOfficialPosition result;
			if (flag)
			{
				result = this.CreateDefaultOfficialPosition(OfficialPositionConstants.BelongToNoForce.ToString(), true);
			}
			else
			{
				HeroOfficialPosition[] source;
				bool flag2 = this.heroIDToHeroOfficialPositionDict != null && this.heroIDToHeroOfficialPositionDict.TryGetValue(hero.StringId, out source);
				if (flag2)
				{
					HeroOfficialPosition heroOfficialPosition = source.LastOrDefault((HeroOfficialPosition pos) => pos.IsActive);
					bool flag3 = heroOfficialPosition != null;
					if (flag3)
					{
						return heroOfficialPosition;
					}
					HeroOfficialPosition heroOfficialPosition2 = source.LastOrDefault((HeroOfficialPosition pos) => pos.Force == OfficialPositionConstants.BelongToNoForce.ToString());
					bool flag4 = heroOfficialPosition2 != null;
					if (flag4)
					{
						heroOfficialPosition2.IsActive = true;
						return heroOfficialPosition2;
					}
				}
				string force = (hero.Clan == null || hero.Clan.IsMapFaction) ? OfficialPositionConstants.BelongToNoForce.ToString() : hero.Clan.Kingdom.Name.ToString();
				HeroOfficialPosition heroOfficialPosition3 = this.CreateDefaultOfficialPosition(force, true);
				bool flag5 = this.heroIDToHeroOfficialPositionDict != null;
				if (flag5)
				{
					this.heroIDToHeroOfficialPositionDict[hero.StringId] = new HeroOfficialPosition[]
					{
						heroOfficialPosition3
					};
				}
				result = heroOfficialPosition3;
			}
			return result;
		}

		// Token: 0x06000CD5 RID: 3285 RVA: 0x00073A38 File Offset: 0x00071C38
		public void UpdateHeroOfficialPosition(Hero hero, HeroOfficialPosition updatedPosition)
		{
			bool flag = hero == null || updatedPosition == null;
			if (flag)
			{
				TKLog.Instance.Error("英雄或更新的职位为空，无法更新。");
			}
			else
			{
				bool flag2 = this.heroIDToHeroOfficialPositionDict == null;
				if (flag2)
				{
					this.heroIDToHeroOfficialPositionDict = new Dictionary<string, HeroOfficialPosition[]>();
				}
				HeroOfficialPosition[] array;
				bool flag3 = this.heroIDToHeroOfficialPositionDict.TryGetValue(hero.StringId, out array);
				if (flag3)
				{
					HeroOfficialPosition heroOfficialPosition = array.FirstOrDefault((HeroOfficialPosition pos) => pos.IsActive);
					bool flag4 = heroOfficialPosition != null;
					if (flag4)
					{
						heroOfficialPosition.Merit = updatedPosition.Merit;
					}
					else
					{
						array = array.Concat(new HeroOfficialPosition[]
						{
							updatedPosition
						}).ToArray<HeroOfficialPosition>();
						this.heroIDToHeroOfficialPositionDict[hero.StringId] = array;
					}
				}
				else
				{
					this.heroIDToHeroOfficialPositionDict[hero.StringId] = new HeroOfficialPosition[]
					{
						updatedPosition
					};
				}
			}
		}

		// Token: 0x06000CD6 RID: 3286 RVA: 0x00073B2C File Offset: 0x00071D2C
		private HeroOfficialPosition CreateDefaultOfficialPosition(string force, bool isActive)
		{
			return new HeroOfficialPosition(new OfficialPosition[]
			{
				this.GetOfficialPositionByID("sg_op_baishen")
			}, 0, force, isActive);
		}

		// Token: 0x06000CD7 RID: 3287 RVA: 0x00073B5C File Offset: 0x00071D5C
		public HeroOfficialPosition GetHeroActiveOfficialPosition(Hero hero, Kingdom kingdom)
		{
			bool flag = hero == null;
			HeroOfficialPosition result;
			if (flag)
			{
				result = this.CreateDefaultHeroOfficialPosition(OfficialPositionConstants.BelongToNoForce.ToString());
			}
			else
			{
				HeroOfficialPosition[] source;
				bool flag2 = this.heroIDToHeroOfficialPositionDict != null && this.heroIDToHeroOfficialPositionDict.TryGetValue(hero.StringId, out source);
				if (flag2)
				{
					HeroOfficialPosition heroOfficialPosition = source.FirstOrDefault((HeroOfficialPosition officialposition) => officialposition.IsActive && officialposition.Force == kingdom.Name.ToString());
					bool flag3 = heroOfficialPosition != null;
					if (flag3)
					{
						return heroOfficialPosition;
					}
					HeroOfficialPosition heroOfficialPosition2 = source.FirstOrDefault((HeroOfficialPosition officialposition) => officialposition.Force == kingdom.Name.ToString());
					bool flag4 = heroOfficialPosition2 != null;
					if (flag4)
					{
						heroOfficialPosition2.IsActive = true;
						return heroOfficialPosition2;
					}
				}
				HeroOfficialPosition heroOfficialPosition3 = this.CreateDefaultHeroOfficialPosition(kingdom.Name.ToString());
				bool flag5 = this.heroIDToHeroOfficialPositionDict.ContainsKey(hero.StringId);
				if (flag5)
				{
					List<HeroOfficialPosition> list = this.heroIDToHeroOfficialPositionDict[hero.StringId].ToList<HeroOfficialPosition>();
					list.Add(heroOfficialPosition3);
					this.heroIDToHeroOfficialPositionDict[hero.StringId] = list.ToArray();
				}
				else
				{
					this.heroIDToHeroOfficialPositionDict[hero.StringId] = new HeroOfficialPosition[]
					{
						heroOfficialPosition3
					};
				}
				result = heroOfficialPosition3;
			}
			return result;
		}

		// Token: 0x06000CD8 RID: 3288 RVA: 0x00073CA8 File Offset: 0x00071EA8
		private HeroOfficialPosition CreateDefaultHeroOfficialPosition(string force)
		{
			return new HeroOfficialPosition(new OfficialPosition[]
			{
				this.GetOfficialPositionByID("sg_op_baishen")
			}, 0, force, true);
		}

		// Token: 0x06000CD9 RID: 3289 RVA: 0x00073CD8 File Offset: 0x00071ED8
		public uint GetHighestSoldierOpLevel()
		{
			return (from op in this.idToPositionDict.Values
			where op.IsLowLevelMilitaryOP()
			select op.Level).Max<uint>();
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x00073D44 File Offset: 0x00071F44
		public uint GetHighestXiaoWeiOPLevel()
		{
			return (from op in this.idToPositionDict.Values
			where op.IsMediumLevelMilitaryOP()
			select op.Level).Max<uint>();
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x00073DB0 File Offset: 0x00071FB0
		public uint GetHighestGeneralOPLevel()
		{
			return (from op in this.idToPositionDict.Values
			where op.IsHighLevelMilitaryOP()
			select op.Level).Max<uint>();
		}

		// Token: 0x06000CDC RID: 3292 RVA: 0x00073E1C File Offset: 0x0007201C
		public uint GetLowestSoldierOPLevel()
		{
			return (from op in this.idToPositionDict.Values
			where op.IsLowLevelMilitaryOP()
			select op.Level).Min<uint>();
		}

		// Token: 0x06000CDD RID: 3293 RVA: 0x00073E88 File Offset: 0x00072088
		public uint GetLowestXiaoWeiOPLevel()
		{
			return (from op in this.idToPositionDict.Values
			where op.IsMediumLevelMilitaryOP()
			select op.Level).Min<uint>();
		}

		// Token: 0x06000CDE RID: 3294 RVA: 0x00073EF4 File Offset: 0x000720F4
		public uint GetLowestGeneralOpLevel()
		{
			return (from op in this.idToPositionDict.Values
			where op.IsHighLevelMilitaryOP()
			select op.Level).Min<uint>();
		}

		// Token: 0x06000CDF RID: 3295 RVA: 0x00073F60 File Offset: 0x00072160
		public OfficialPosition GetRandomMilitaryOpAtLevel(Hero hero, uint level)
		{
			bool flag = hero.IsReady && hero.Clan != null && (hero.Clan.IsNoble || hero.Clan == Hero.MainHero.Clan) && hero.CanLeadParty() && !hero.IsChild && hero.PartyBelongedTo != null;
			OfficialPosition result;
			if (flag)
			{
				ILogger instance = TKLog.Instance;
				string str = "[Official Position System | 分配官职]: Hero Name: ";
				TextObject name = hero.Name;
				instance.Debug(str + ((name != null) ? name.ToString() : null) + ", Level=" + level.ToString());
				bool flag2 = level > this.GetHighestGeneralOPLevel();
				if (flag2)
				{
					level = this.GetHighestGeneralOPLevel();
				}
				bool flag3 = level < 1U;
				if (flag3)
				{
					level = 1U;
				}
				Random random = new Random(DateTime.UtcNow.Millisecond);
				List<OfficialPosition> list = (from op in this.levelToPositionsDict[level]
				where op.IsMilitaryOP()
				select op).ToList<OfficialPosition>();
				int index = random.Next(0, list.Count);
				result = list[index];
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x00074084 File Offset: 0x00072284
		public OfficialPosition GetRandomMilitaryOpAtLevel(Kingdom kingdom, Hero hero, uint level)
		{
			bool flag = !hero.IsReady || hero.Clan == null || (!hero.Clan.IsNoble && hero.Clan != Hero.MainHero.Clan) || !hero.CanLeadParty() || hero.IsChild || hero.PartyBelongedTo == null;
			OfficialPosition result;
			if (flag)
			{
				result = this.GetRandomMilitaryOpAtLevel(hero, level);
			}
			else
			{
				bool flag2 = kingdom != null;
				if (flag2)
				{
					OfficialPosition heroActiveMilitaryOP = this.GetHeroActiveMilitaryOP(kingdom.Leader);
					bool flag3 = heroActiveMilitaryOP != null;
					if (flag3)
					{
						level = (uint)MathF.Clamp(level, 1f, heroActiveMilitaryOP.Level - 1U);
					}
				}
				else
				{
					level = (uint)MathF.Clamp(level, 1f, this.GetHighestGeneralOPLevel());
				}
				Dictionary<OfficialPosition, Hero> allUnlockedCourtOfficialPosition2HeroAsDict = TKCampaign.Current.Military.GetAllUnlockedCourtOfficialPosition2HeroAsDict(kingdom);
				OfficialPosition officialPosition = (from kvp in allUnlockedCourtOfficialPosition2HeroAsDict
				where kvp.Key.Level == level && kvp.Value == null
				select kvp.Key).FirstOrDefault<OfficialPosition>();
				bool flag4 = officialPosition != null;
				if (flag4)
				{
					result = officialPosition;
				}
				else
				{
					List<OfficialPosition> list = (from op in this.levelToPositionsDict[level]
					where op.IsMilitaryOP() && op.IsAvailableToForce(kingdom) && TKCampaign.Current.Military.GetHeroWithMilitaryOpInForce(kingdom, op) == null
					select op).ToList<OfficialPosition>();
					bool flag5 = list.Count == 0;
					if (flag5)
					{
						result = this.GetRandomMilitaryOpAtLevel(hero, level);
					}
					else
					{
						List<OfficialPosition> lockedOfficialPosition = (from kvp in allUnlockedCourtOfficialPosition2HeroAsDict
						where kvp.Key.Level == level && kvp.Value != null
						select kvp.Key).ToList<OfficialPosition>();
						OfficialPosition officialPosition2 = list.FirstOrDefault((OfficialPosition b) => lockedOfficialPosition.All((OfficialPosition a) => a.ID != b.ID));
						bool flag6 = officialPosition2 != null;
						if (flag6)
						{
							TKLog.Instance.Debug(string.Format("玩家加入势力：随机官职：{0}", officialPosition2.Name));
						}
						result = (officialPosition2 ?? this.GetRandomMilitaryOpAtLevel(hero, level));
					}
				}
			}
			return result;
		}

		// Token: 0x06000CE1 RID: 3297 RVA: 0x000742D0 File Offset: 0x000724D0
		public OfficialPosition GetHeroActiveMilitaryOP(Hero hero)
		{
			HeroOfficialPosition heroActiveOfficialPosition = this.GetHeroActiveOfficialPosition(hero);
			return (heroActiveOfficialPosition != null) ? heroActiveOfficialPosition.GetHeroMilitaryOP() : null;
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x000742F8 File Offset: 0x000724F8
		public OfficialPosition GetHeroActiveWarTempOP(Hero hero)
		{
			HeroOfficialPosition heroActiveOfficialPosition = this.GetHeroActiveOfficialPosition(hero);
			bool flag = heroActiveOfficialPosition == null;
			OfficialPosition result;
			if (flag)
			{
				result = null;
			}
			else
			{
				result = heroActiveOfficialPosition.GetHeroWarTempOP();
			}
			return result;
		}

		// Token: 0x06000CE3 RID: 3299 RVA: 0x00074324 File Offset: 0x00072524
		public OfficialPosition GetHeroActiveNobleOP(Hero hero)
		{
			HeroOfficialPosition heroActiveOfficialPosition = this.GetHeroActiveOfficialPosition(hero);
			bool flag = heroActiveOfficialPosition == null;
			OfficialPosition result;
			if (flag)
			{
				result = null;
			}
			else
			{
				result = heroActiveOfficialPosition.GetHeroNobleOP();
			}
			return result;
		}

		// Token: 0x06000CE4 RID: 3300 RVA: 0x00074350 File Offset: 0x00072550
		public OfficialPosition GetHeroActivePoliticalOp(Hero hero)
		{
			HeroOfficialPosition heroActiveOfficialPosition = this.GetHeroActiveOfficialPosition(hero);
			bool flag = heroActiveOfficialPosition == null;
			OfficialPosition result;
			if (flag)
			{
				result = null;
			}
			else
			{
				result = heroActiveOfficialPosition.GetHeroPoliticalOP();
			}
			return result;
		}

		// Token: 0x06000CE5 RID: 3301 RVA: 0x0007437C File Offset: 0x0007257C
		public List<OfficialPosition> GetHeroActiveAllTypeOPs(Hero hero)
		{
			HeroOfficialPosition heroActiveOfficialPosition = this.GetHeroActiveOfficialPosition(hero);
			bool flag = heroActiveOfficialPosition == null;
			List<OfficialPosition> result;
			if (flag)
			{
				result = null;
			}
			else
			{
				OfficialPosition heroMilitaryOP = heroActiveOfficialPosition.GetHeroMilitaryOP();
				OfficialPosition heroWarTempOP = heroActiveOfficialPosition.GetHeroWarTempOP();
				OfficialPosition heroNobleOP = heroActiveOfficialPosition.GetHeroNobleOP();
				OfficialPosition heroPoliticalOP = heroActiveOfficialPosition.GetHeroPoliticalOP();
				List<OfficialPosition> list = new List<OfficialPosition>();
				bool flag2 = heroMilitaryOP != null;
				if (flag2)
				{
					list.Add(heroMilitaryOP);
				}
				bool flag3 = heroWarTempOP != null;
				if (flag3)
				{
					list.Add(heroWarTempOP);
				}
				bool flag4 = heroNobleOP != null;
				if (flag4)
				{
					list.Add(heroNobleOP);
				}
				bool flag5 = heroPoliticalOP != null;
				if (flag5)
				{
					list.Add(heroPoliticalOP);
				}
				result = list;
			}
			return result;
		}

		// Token: 0x06000CE6 RID: 3302 RVA: 0x0007441C File Offset: 0x0007261C
		public OfficialPosition GetHeroLastOpInForce(Hero hero, Kingdom kingdom, OfficialPositionIndex officialPositionType)
		{
			HeroOfficialPosition heroOfficialPositionInForce = this.GetHeroOfficialPositionInForce(hero, kingdom.Name.ToString());
			bool flag = heroOfficialPositionInForce == null;
			OfficialPosition result;
			if (flag)
			{
				result = null;
			}
			else
			{
				bool flag2 = officialPositionType == OfficialPositionIndex.Military;
				if (flag2)
				{
					result = heroOfficialPositionInForce.GetHeroMilitaryOP();
				}
				else
				{
					bool flag3 = officialPositionType == OfficialPositionIndex.WarTemp;
					if (flag3)
					{
						result = heroOfficialPositionInForce.GetHeroWarTempOP();
					}
					else
					{
						bool flag4 = officialPositionType == OfficialPositionIndex.Political;
						if (flag4)
						{
							result = heroOfficialPositionInForce.GetHeroPoliticalOP();
						}
						else
						{
							bool flag5 = officialPositionType == OfficialPositionIndex.Noble;
							if (flag5)
							{
								result = heroOfficialPositionInForce.GetHeroNobleOP();
							}
							else
							{
								result = null;
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000CE7 RID: 3303 RVA: 0x0007449C File Offset: 0x0007269C
		public bool TryPromoteHeroMilitaryPosition(Hero targetHero, ref bool isPromote)
		{
			bool flag = isPromote;
			bool result;
			if (flag)
			{
				ILogger instance = TKLog.Instance;
				if (instance != null)
				{
					instance.Debug(string.Format("跳过晋升 | 原因：isPromote=true | 英雄={0}", (targetHero != null) ? targetHero.Name : null));
				}
				result = false;
			}
			else
			{
				bool flag2 = targetHero == null;
				if (flag2)
				{
					ILogger instance2 = TKLog.Instance;
					if (instance2 != null)
					{
						instance2.Error("晋升失败 | 核心参数targetHero为空");
					}
					result = false;
				}
				else
				{
					try
					{
						Clan clan = targetHero.Clan;
						Kingdom kingdom = (clan != null) ? clan.Kingdom : null;
						bool flag3 = kingdom == null;
						if (flag3)
						{
							ILogger instance3 = TKLog.Instance;
							if (instance3 != null)
							{
								string format = "晋升跳过 | 英雄[{0}]无所属王国 | 氏族={1}";
								object name = targetHero.Name;
								Clan clan2 = targetHero.Clan;
								instance3.Warning(string.Format(format, name, (clan2 != null) ? clan2.Name : null));
							}
							return false;
						}
						bool flag4 = kingdom.Leader != targetHero;
						if (flag4)
						{
							ILogger instance4 = TKLog.Instance;
							if (instance4 != null)
							{
								string format2 = "晋升跳过 | 英雄[{0}]非[{1}]的君主 | 当前君主={2}";
								object name2 = targetHero.Name;
								object name3 = kingdom.Name;
								Hero leader = kingdom.Leader;
								instance4.Warning(string.Format(format2, name2, name3, (leader != null) ? leader.Name : null));
							}
							return false;
						}
						ILogger instance5 = TKLog.Instance;
						if (instance5 != null)
						{
							instance5.Debug(string.Format("开始晋升流程 | 英雄={0}（ID={1}） | 所属王国={2}", targetHero.Name, targetHero.StringId, kingdom.Name));
						}
						bool flag5 = TKCampaign.Current == null || TKCampaign.Current.OfficialPositionSystem == null;
						if (flag5)
						{
							ILogger instance6 = TKLog.Instance;
							if (instance6 != null)
							{
								instance6.Error(string.Format("晋升失败 | TKCampaign/OfficialPositionSystem未初始化 | 英雄={0}", targetHero.Name));
							}
							return false;
						}
						OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(targetHero);
						bool flag6 = heroActiveMilitaryOP == null;
						if (flag6)
						{
							ILogger instance7 = TKLog.Instance;
							if (instance7 != null)
							{
								instance7.Warning(string.Format("晋升跳过 | 英雄[{0}]无激活的军事官职 | 王国={1}", targetHero.Name, kingdom.Name));
							}
							return false;
						}
						ILogger instance8 = TKLog.Instance;
						if (instance8 != null)
						{
							instance8.Information(string.Format("当前官职 | 英雄={0} | 官职={1} | 等级={2}", targetHero.Name, heroActiveMilitaryOP.Name, heroActiveMilitaryOP.Level));
						}
						List<OfficialPosition> forceOfficialPositionsAtLevel = this.GetForceOfficialPositionsAtLevel(kingdom, heroActiveMilitaryOP.Level + 1U, OfficialPositionIndex.Military);
						bool flag7 = forceOfficialPositionsAtLevel == null || forceOfficialPositionsAtLevel.Count == 0;
						if (flag7)
						{
							ILogger instance9 = TKLog.Instance;
							if (instance9 != null)
							{
								instance9.Information(string.Format("晋升跳过 | 无可用晋升官职 | 英雄={0} | 当前等级={1}", targetHero.Name, heroActiveMilitaryOP.Level));
							}
							return false;
						}
						ILogger instance10 = TKLog.Instance;
						if (instance10 != null)
						{
							instance10.Debug(string.Format("可晋升列表 | 数量={0} | 首个目标={1}（Lv{2}）", forceOfficialPositionsAtLevel.Count, forceOfficialPositionsAtLevel[0].Name, forceOfficialPositionsAtLevel[0].Level));
						}
						this.PromoteNpcCharacter(targetHero, forceOfficialPositionsAtLevel[0], OfficialPositionPromoteReason.ASSESSMENT, false);
					}
					catch (Exception ex)
					{
						ILogger instance11 = TKLog.Instance;
						if (instance11 != null)
						{
							instance11.Fatal(string.Format("晋升逻辑未处理异常 | 英雄={0} | 错误：{1}\n堆栈：{2}", targetHero.Name, ex.Message, ex.StackTrace));
						}
						return false;
					}
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06000CE8 RID: 3304 RVA: 0x000747B8 File Offset: 0x000729B8
		public bool TryPromoteHeroMilitaryPosition(Hero targetHero)
		{
			bool flag = false;
			return this.TryPromoteHeroMilitaryPosition(targetHero, ref flag);
		}

		// Token: 0x06000CE9 RID: 3305 RVA: 0x000747D8 File Offset: 0x000729D8
		public void PromoteNpcCharacter(Hero heroToBePromoted, OfficialPosition officialPositionToPromoteTo, OfficialPositionPromoteReason promoteReason, bool showNotification = true)
		{
			Hero npcToBePromotedBy = this.GetNpcToBePromotedBy(heroToBePromoted);
			bool flag;
			if (npcToBePromotedBy != null)
			{
				Clan clan = heroToBePromoted.Clan;
				flag = (clan != null && clan.Kingdom != null);
			}
			else
			{
				flag = false;
			}
			bool flag2 = flag;
			if (flag2)
			{
				this.PromoteCharacter(heroToBePromoted, npcToBePromotedBy, heroToBePromoted.Clan.Kingdom.Name.ToString(), officialPositionToPromoteTo, promoteReason, showNotification);
			}
		}

		// Token: 0x06000CEA RID: 3306 RVA: 0x00074834 File Offset: 0x00072A34
		public void PromoteCharacter(Hero heroToBePromoted, Hero promotedBy, string force, OfficialPosition officialPositionToPromoteTo, OfficialPositionPromoteReason promoteReason, bool showNotification = true)
		{
			HeroOfficialPosition heroOfficialPosition = this.GetHeroOfficialPositionInForce(heroToBePromoted, force);
			bool flag = heroOfficialPosition == null;
			if (flag)
			{
				bool flag2 = heroToBePromoted != Hero.MainHero;
				if (flag2)
				{
					heroOfficialPosition = this.HeroJoinForceWithInitialMilitaryOp(heroToBePromoted, promotedBy, force, officialPositionToPromoteTo, MBRandom.RandomInt(officialPositionToPromoteTo.MeritNeeded / 10, officialPositionToPromoteTo.MeritNeeded / 8));
				}
				else
				{
					heroOfficialPosition = this.HeroJoinForceWithInitialMilitaryOp(heroToBePromoted, promotedBy, force, officialPositionToPromoteTo, 0);
				}
			}
			else
			{
				heroOfficialPosition.SetHeroOP(officialPositionToPromoteTo, promotedBy);
				List<HeroOfficialPosition> heroOfficialPositionRecordsInAllForces = this.GetHeroOfficialPositionRecordsInAllForces(heroToBePromoted);
				heroOfficialPositionRecordsInAllForces.Add(heroOfficialPosition);
				this.heroIDToHeroOfficialPositionDict[heroToBePromoted.StringId] = heroOfficialPositionRecordsInAllForces.ToArray();
			}
			bool flag3 = heroToBePromoted == Hero.MainHero;
			if (flag3)
			{
				TKCampaign.Current.PlayerCampSystem.AddOfficialPositionToPlayerHistory(officialPositionToPromoteTo);
				if (showNotification)
				{
					MBInformationManager.AddQuickInformation(new TextObject(string.Format("{{=!}}被晋升为{0}。", officialPositionToPromoteTo.Name), null), 0, CharacterObject.PlayerCharacter, "");
				}
				bool flag4 = officialPositionToPromoteTo.CanPlayerInPolitics && officialPositionToPromoteTo.CanPlayerControlHimself;
				if (flag4)
				{
					GameMenu.ExitToLast();
					TKCampaign.Current.PlayerCampSystem.PlayerChangeEnrolledParty(null, true);
				}
			}
			switch (promoteReason)
			{
			case OfficialPositionPromoteReason.MERIT:
			{
				heroOfficialPosition.ApplyMeritChange(-officialPositionToPromoteTo.MeritNeeded);
				bool flag5 = heroOfficialPosition.Merit <= 0;
				if (flag5)
				{
					bool flag6 = heroToBePromoted != Hero.MainHero;
					if (flag6)
					{
						heroOfficialPosition.ApplyMeritChange(MBRandom.RandomInt(officialPositionToPromoteTo.MeritNeeded / 10, officialPositionToPromoteTo.MeritNeeded / 8));
					}
				}
				break;
			}
			case OfficialPositionPromoteReason.BUY:
			{
				bool flag7 = promotedBy != null;
				if (flag7)
				{
					GiveGoldAction.ApplyBetweenCharacters(heroToBePromoted, promotedBy, officialPositionToPromoteTo.GetPriceForBribery(), heroToBePromoted == Hero.MainHero);
				}
				break;
			}
			}
			switch (officialPositionToPromoteTo.Type)
			{
			case OfficialPositionIndex.Military:
			{
				bool flag8 = promotedBy != null;
				if (flag8)
				{
					TKCampaign.Current.Military.UpdateHeroMilitaryOfficialPositionRecord(heroToBePromoted, promotedBy.Clan.Kingdom, officialPositionToPromoteTo);
				}
				else
				{
					TKLog.Official.Debug(string.Format("{0}加入势力{1}，初始官职：{2}，但所隶属的NPC为空。无法被正确加入官职网络。", heroToBePromoted.Name, force, officialPositionToPromoteTo.Name));
				}
				break;
			}
			}
			officialPositionToPromoteTo.ApplyPromotionRewardsTo(heroToBePromoted);
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x00074A7C File Offset: 0x00072C7C
		public void DemoteNpcCharacter(Hero heroToBePromoted, OfficialPosition officialPositionToPromoteTo, OfficialPositionDemoteReason demoteReason)
		{
			Hero npcToBePromotedBy = this.GetNpcToBePromotedBy(heroToBePromoted);
			bool flag;
			if (npcToBePromotedBy != null)
			{
				Clan clan = heroToBePromoted.Clan;
				flag = (clan != null && clan.Kingdom != null);
			}
			else
			{
				flag = false;
			}
			bool flag2 = flag;
			if (flag2)
			{
				this.DemoteCharacter(heroToBePromoted, npcToBePromotedBy, heroToBePromoted.Clan.Kingdom.Name.ToString(), officialPositionToPromoteTo, demoteReason, false);
			}
		}

		// Token: 0x06000CEC RID: 3308 RVA: 0x00074AD8 File Offset: 0x00072CD8
		public void DemoteCharacter(Hero heroToBeDemoted, Hero promotedBy, string force, OfficialPosition officialPositionToDemoteTo, OfficialPositionDemoteReason demoteReason, bool activateOp = false)
		{
			HeroOfficialPosition heroOfficialPosition = this.GetHeroOfficialPositionInForce(heroToBeDemoted, force);
			bool flag = heroOfficialPosition == null;
			if (flag)
			{
				heroOfficialPosition = this.HeroJoinForceWithInitialMilitaryOp(heroToBeDemoted, promotedBy, force, officialPositionToDemoteTo, 0);
			}
			else
			{
				bool flag2 = heroOfficialPosition.Merit <= 0;
				if (flag2)
				{
					heroOfficialPosition.ApplyMeritChange(MBRandom.RandomInt(officialPositionToDemoteTo.MeritNeeded / 10, officialPositionToDemoteTo.MeritNeeded / 8));
				}
				heroOfficialPosition = this.HeroJoinForceWithInitialMilitaryOp(heroToBeDemoted, promotedBy, force, officialPositionToDemoteTo, 0);
			}
			bool flag3 = heroToBeDemoted == Hero.MainHero;
			if (flag3)
			{
				if (activateOp)
				{
					TKCampaign.Current.OfficialPositionMenuDialogues.HasOfficial = true;
				}
				TKCampaign.Current.PlayerCampSystem.AddOfficialPositionToPlayerHistory(officialPositionToDemoteTo);
				bool flag4 = officialPositionToDemoteTo.IsLowLevelMilitaryOP();
				if (flag4)
				{
					TKCampaign.Current.PlayerCampSystem.RemoveFlagPlayerWith(EnrollPartyConstants.PLAYER_CAN_LEAVE_CAMP);
					TKCampaign.Current.PlayerCampSystem.PlayerChangeEnrolledParty(promotedBy.PartyBelongedTo.Party, true);
				}
			}
			List<HeroOfficialPosition> heroOfficialPositionRecordsInAllForces = this.GetHeroOfficialPositionRecordsInAllForces(heroToBeDemoted);
			heroOfficialPositionRecordsInAllForces.Add(heroOfficialPosition);
			this.heroIDToHeroOfficialPositionDict[heroToBeDemoted.StringId] = heroOfficialPositionRecordsInAllForces.ToArray();
			if (demoteReason == OfficialPositionDemoteReason.RE_ENROLL)
			{
				this.SetSingleHeroOfficialPositionActive(heroToBeDemoted, heroOfficialPosition.Force);
			}
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x00074C0C File Offset: 0x00072E0C
		public void GivePlayerPromotionReward()
		{
			ItemRoster enrollOrPromoteWeaponsArmorSet = JunXuGuanHelper.GetEnrollOrPromoteWeaponsArmorSet();
			InventoryManager.OpenScreenAsReceiveItems(enrollOrPromoteWeaponsArmorSet, new TextObject("领取晉升賞賜", null), null);
			string str = "你被授予 ";
			TextObject name = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero).Name;
			MBInformationManager.AddQuickInformation(new TextObject(str + ((name != null) ? name.ToString() : null) + " 職位", null), 0, null, "");
		}

		// Token: 0x06000CEE RID: 3310 RVA: 0x00074C7C File Offset: 0x00072E7C
		public void CompletePlayerPromotion(PartyBase promoteByGeneralBelongParty)
		{
			OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero);
			bool flag = heroActiveMilitaryOP.CanPlayerInPolitics && heroActiveMilitaryOP.CanPlayerControlHimself;
			if (flag)
			{
				GameMenu.ExitToLast();
				TKCampaign.Current.PlayerCampSystem.PlayerChangeEnrolledParty(null, true);
			}
			else
			{
				bool flag2 = TKCampaign.Current.PlayerCampSystem.IsPlayerLeadingOwnArmy() && !heroActiveMilitaryOP.CanPlayerControlHimself;
				if (flag2)
				{
					TKCampaign.Current.PlayerCampSystem.PlayerChangeEnrolledParty(promoteByGeneralBelongParty, true);
				}
			}
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x00074D08 File Offset: 0x00072F08
		public int GetHighestGeneralLevelOpLevel()
		{
			return (int)(from op in this.idToPositionDict.Values
			where op.IsHighLevelMilitaryOP()
			select op).Max((OfficialPosition op) => op.Level);
		}

		// Token: 0x06000CF0 RID: 3312 RVA: 0x00074D70 File Offset: 0x00072F70
		public int GetLowestGeneralLevelOpLevel()
		{
			return (int)(from op in this.idToPositionDict.Values
			where op.IsHighLevelMilitaryOP()
			select op).Min((OfficialPosition op) => op.Level);
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x00074DD8 File Offset: 0x00072FD8
		public bool TryPromoteNpcMilitaryOP(Hero hero)
		{
			HeroOfficialPosition heroOfficialPosition = this.GetHeroActiveOfficialPosition(hero);
			OfficialPosition heroMilitaryOP = heroOfficialPosition.GetHeroMilitaryOP();
			bool flag = heroOfficialPosition.IsOfficialForce();
			bool result;
			if (flag)
			{
				uint num = 0U;
				bool flag2 = heroMilitaryOP != null;
				if (flag2)
				{
					num = heroMilitaryOP.Level;
				}
				uint promoteToLevel = num + 1U;
				uint highestAvailableOpLevel = this.GetNpcHighestAvailableOpLevel(hero);
				List<OfficialPosition> list = (from x in this.idToPositionDict.Values
				where x.Level <= highestAvailableOpLevel && x.Level == promoteToLevel && x.IsMilitaryOP() && x.MeritNeeded <= heroOfficialPosition.Merit
				select x).ToList<OfficialPosition>();
				bool flag3 = list.Count == 0;
				if (flag3)
				{
					result = false;
				}
				else
				{
					OfficialPosition officialPosition = list[MBRandom.RandomInt(0, list.Count)];
					heroOfficialPosition.ApplyMeritChange(-officialPosition.MeritNeeded);
					bool flag4 = heroOfficialPosition.Merit < 0;
					if (flag4)
					{
						heroOfficialPosition.ApplyMeritChange(MBRandom.RandomInt(officialPosition.MeritNeeded / 10, officialPosition.MeritNeeded / 8));
					}
					heroOfficialPosition.SetHeroMilitaryOP(officialPosition);
					MBHelper.DisplayMessage(string.Format("{0}的{1}，因累计军功，被晋升为【{2}】", hero.Clan.Name, hero.Name, officialPosition.Name), new Color?(Colors.Green));
					result = true;
				}
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x00074F58 File Offset: 0x00073158
		public bool TryDemoteNpcMilitaryOP(Hero hero)
		{
			HeroOfficialPosition heroActiveOfficialPosition = this.GetHeroActiveOfficialPosition(hero);
			OfficialPosition heroMilitaryOP = heroActiveOfficialPosition.GetHeroMilitaryOP();
			bool flag = heroActiveOfficialPosition.IsOfficialForce();
			bool result;
			if (flag)
			{
				uint num = 0U;
				int num2 = 0;
				bool flag2 = heroMilitaryOP != null;
				if (flag2)
				{
					num = heroMilitaryOP.Level;
					num2 = heroMilitaryOP.MeritNeeded;
				}
				uint demoteToLevel = num - 1U;
				uint lowestAvailableOpLevel = this.GetNpcLowestAvailableOpLevel(hero);
				List<OfficialPosition> list = (from x in this.idToPositionDict.Values
				where x.Level >= lowestAvailableOpLevel && x.Level == demoteToLevel && x.IsMilitaryOP()
				select x).ToList<OfficialPosition>();
				bool flag3 = list.Count == 0;
				if (flag3)
				{
					result = false;
				}
				else
				{
					OfficialPosition officialPosition = list[MBRandom.RandomInt(0, list.Count)];
					heroActiveOfficialPosition.ApplyMeritChange(num2 - officialPosition.MeritNeeded);
					heroActiveOfficialPosition.SetHeroMilitaryOP(officialPosition);
					MBHelper.DisplayMessage(string.Format("{0}的{1}，因累次作战失利，被贬为【{2}】", hero.Clan.Name, hero.Name, officialPosition.Name), new Color?(Colors.Blue));
					result = true;
				}
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000CF3 RID: 3315 RVA: 0x0007506C File Offset: 0x0007326C
		public int CharacterToMerit(CharacterObject character, float factor = 1f)
		{
			bool isHero = character.IsHero;
			int result;
			if (isHero)
			{
				result = 35;
			}
			else
			{
				bool flag = this.BattleRecordToRemitDict.ContainsKey((BattleRemitType)character.Tier);
				if (flag)
				{
					result = (int)((float)this.BattleRecordToRemitDict[(BattleRemitType)character.Tier] * factor);
				}
				else
				{
					result = 0;
				}
			}
			return result;
		}

		// Token: 0x06000CF4 RID: 3316 RVA: 0x000750C0 File Offset: 0x000732C0
		private uint GetNpcHighestAvailableOpLevel(Hero hero)
		{
			bool flag = OfficialPositionUtilities.IsHeroZhuGong(hero);
			uint result;
			if (flag)
			{
				result = (from y in this.idToPositionDict.Values
				where y.IsHighLevelMilitaryOP()
				select y).Max((OfficialPosition x) => x.Level);
			}
			else
			{
				bool flag2 = OfficialPositionUtilities.IsHeroDuDu(hero);
				if (flag2)
				{
					result = (from y in this.idToPositionDict.Values
					where y.IsHighLevelMilitaryOP()
					select y).Max((OfficialPosition x) => x.Level) - 1U;
				}
				else
				{
					bool flag3 = OfficialPositionUtilities.IsHeroGeneral(hero);
					if (flag3)
					{
						result = (from y in this.idToPositionDict.Values
						where y.IsMediumLevelMilitaryOP()
						select y).Max((OfficialPosition x) => x.Level);
					}
					else
					{
						result = 0U;
					}
				}
			}
			return result;
		}

		// Token: 0x06000CF5 RID: 3317 RVA: 0x000751FC File Offset: 0x000733FC
		private uint GetNpcLowestAvailableOpLevel(Hero hero)
		{
			bool flag = OfficialPositionUtilities.IsHeroZhuGong(hero);
			uint result;
			if (flag)
			{
				result = (from y in this.idToPositionDict.Values
				where y.IsHighLevelMilitaryOP()
				select y).Min((OfficialPosition x) => x.Level) + 1U;
			}
			else
			{
				bool flag2 = OfficialPositionUtilities.IsHeroDuDu(hero);
				if (flag2)
				{
					result = (from y in this.idToPositionDict.Values
					where y.IsHighLevelMilitaryOP()
					select y).Min((OfficialPosition x) => x.Level);
				}
				else
				{
					bool flag3 = OfficialPositionUtilities.IsHeroGeneral(hero);
					if (flag3)
					{
						result = (from y in this.idToPositionDict.Values
						where y.IsMediumLevelMilitaryOP()
						select y).Min((OfficialPosition x) => x.Level);
					}
					else
					{
						result = (from y in this.idToPositionDict.Values
						where y.IsHighLevelMilitaryOP()
						select y).Max((OfficialPosition x) => x.Level);
					}
				}
			}
			return result;
		}

		// Token: 0x06000CF6 RID: 3318 RVA: 0x0007538C File Offset: 0x0007358C
		private Hero GetNpcToBePromotedBy(Hero heroToBePromoted)
		{
			object obj;
			if (heroToBePromoted == null)
			{
				obj = null;
			}
			else
			{
				Clan clan = heroToBePromoted.Clan;
				obj = ((clan != null) ? clan.Kingdom : null);
			}
			bool flag = obj == null;
			Hero result;
			if (flag)
			{
				result = null;
			}
			else
			{
				bool isKingdomLeader = heroToBePromoted.IsKingdomLeader;
				if (isKingdomLeader)
				{
					result = heroToBePromoted;
				}
				else
				{
					bool isClanLeader = heroToBePromoted.IsClanLeader;
					if (isClanLeader)
					{
						result = heroToBePromoted.Clan.Kingdom.Leader;
					}
					else
					{
						result = heroToBePromoted.Clan.Leader;
					}
				}
			}
			return result;
		}

		// Token: 0x06000CF7 RID: 3319 RVA: 0x000753FC File Offset: 0x000735FC
		public OfficialPosition CreateProposalNewCustomOfficialPosition(Kingdom kingdom, int opLevel, string opName, OfficialPosition governedBy, int soldierBonus, int companionBonus, int armyBonus)
		{
			bool flag = kingdom == null;
			OfficialPosition result;
			if (flag)
			{
				result = null;
			}
			else
			{
				string str = "sg_op_custom_op";
				int num = this.customOfficialPositionIdSeed;
				this.customOfficialPositionIdSeed = num + 1;
				string id = str + num.ToString();
				TextObject nameObject = new TextObject(opName, null);
				string attachedTo_InitUsage_Only = (governedBy != null) ? governedBy.ID : null;
				Dictionary<Kingdom, OfficialPosition> dictionary = new Dictionary<Kingdom, OfficialPosition>();
				dictionary.Add(kingdom, governedBy);
				OfficialPosition officialPosition = new OfficialPosition(id, (uint)opLevel, nameObject, attachedTo_InitUsage_Only, dictionary, new string[]
				{
					kingdom.Name.ToString()
				}, (from op in this.levelToPositionsDict[(uint)opLevel]
				select op.MeritNeeded).First<int>(), soldierBonus, companionBonus, armyBonus, (from op in this.levelToPositionsDict[(uint)opLevel]
				select op.DailyWage).First<int>(), (from op in this.levelToPositionsDict[(uint)opLevel]
				select op.SupportWageFromForce).First<int>(), (from op in this.levelToPositionsDict[(uint)opLevel]
				select op.SupportFoodRatioFromForce).First<float>(), (from op in this.levelToPositionsDict[(uint)opLevel]
				select op.CanPlayerControlHimself).First<bool>(), (from op in this.levelToPositionsDict[(uint)opLevel]
				select op.CanPlayerInPolitics).First<bool>(), Array.Empty<OfficialPositionAward>(), Array.Empty<OfficialPositionBuff>(), OfficialPositionIndex.Military, UnlockCondition.Nil, (governedBy != null) ? governedBy.InfluenceBuff : 0.15f)
				{
					AvailableForces = new Kingdom[]
					{
						kingdom
					}
				};
				if (governedBy != null)
				{
					governedBy.AddSubordinate(kingdom, officialPosition);
				}
				result = officialPosition;
			}
			return result;
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x00075604 File Offset: 0x00073804
		public bool PickOfficialPositionsForNewKingdom(Kingdom newKingdom)
		{
			OfficialPosition heroActiveMilitaryOP = this.GetHeroActiveMilitaryOP(newKingdom.Leader);
			OfficialPosition officialPositionByID = this.GetOfficialPositionByID("sg_op_biebusima");
			int num = 1;
			Action<OfficialPosition> <>9__0;
			Action<OfficialPosition> <>9__2;
			for (uint num2 = heroActiveMilitaryOP.Level - 1U; num2 > 0U; num2 -= 1U)
			{
				List<OfficialPosition> list;
				bool flag = this.levelToPositionsDict.TryGetValue(num2, out list);
				if (flag)
				{
					bool flag2 = officialPositionByID.Level + 1U >= num2;
					if (flag2)
					{
						List<OfficialPosition> list2 = list;
						Action<OfficialPosition> action;
						if ((action = <>9__0) == null)
						{
							action = (<>9__0 = delegate(OfficialPosition op)
							{
								List<Kingdom> list5 = op.AvailableForces.ToList<Kingdom>();
								list5.Add(newKingdom);
								op.AvailableForces = list5.ToArray();
								TKCampaign.Current.Military.UpdateForceUnlockedMilitaryOfficialPositionRecord(newKingdom, op, true);
							});
						}
						list2.ForEach(action);
					}
					else
					{
						num += MBRandom.RandomInt(0, 2);
						list = (from op in list
						where op.IsMilitaryOP() && op.InitAvailableForces.Contains("汉")
						select op).ToList<OfficialPosition>();
						bool flag3 = list.Count > 0;
						if (flag3)
						{
							int count = Math.Min(num, list.Count);
							List<OfficialPosition> list3 = this.PickRandomElements<OfficialPosition>(list, count);
							List<OfficialPosition> list4 = list3;
							Action<OfficialPosition> action2;
							if ((action2 = <>9__2) == null)
							{
								action2 = (<>9__2 = delegate(OfficialPosition op)
								{
									List<Kingdom> list5 = op.AvailableForces.ToList<Kingdom>();
									list5.Add(newKingdom);
									op.AvailableForces = list5.ToArray();
									TKCampaign.Current.Military.UpdateForceUnlockedMilitaryOfficialPositionRecord(newKingdom, op, true);
								});
							}
							list4.ForEach(action2);
						}
						else
						{
							TKLog.Instance.Warning(string.Format("opsInLevel 为空或没有符合条件的官职，level: {0}", num2));
						}
					}
				}
			}
			return true;
		}

		// Token: 0x06000CF9 RID: 3321 RVA: 0x0007577C File Offset: 0x0007397C
		private List<T> PickRandomElements<T>(List<T> list, int count)
		{
			bool flag = list == null || list.Count == 0 || count <= 0;
			List<T> result;
			if (flag)
			{
				result = new List<T>();
			}
			else
			{
				List<T> list2 = new List<T>();
				List<int> list3 = new List<int>(list.Count);
				for (int i = 0; i < list.Count; i++)
				{
					list3.Add(i);
				}
				for (int j = 0; j < count; j++)
				{
					bool flag2 = list3.Count == 0;
					if (flag2)
					{
						break;
					}
					int index = MBRandom.RandomInt(list3.Count);
					list2.Add(list[list3[index]]);
					list3.RemoveAt(index);
				}
				result = list2;
			}
			return result;
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x00075844 File Offset: 0x00073A44
		public OfficialPosition CreateNewCustomOfficialPosition(Kingdom kingdom, int opLevel, string opName, OfficialPosition governedBy, int soldierBonus, int companionBonus, int armyBonus, Hero assignTo = null)
		{
			OfficialPosition officialPosition = this.CreateProposalNewCustomOfficialPosition(kingdom, opLevel, opName, governedBy, soldierBonus, companionBonus, armyBonus);
			this.idToPositionDict[officialPosition.ID] = officialPosition;
			bool flag = assignTo != null;
			if (flag)
			{
				HeroOfficialPosition heroActiveOfficialPosition = this.GetHeroActiveOfficialPosition(assignTo);
				heroActiveOfficialPosition.SetHeroMilitaryOP(officialPosition);
				TKCampaign.Current.Military.UpdateHeroMilitaryOfficialPositionRecord(assignTo, kingdom, officialPosition);
			}
			return officialPosition;
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x000758AC File Offset: 0x00073AAC
		public OfficialPosition CreateNewCustomOfficialPosition(Kingdom kingdom, OfficialPosition customOp, Hero assignTo = null)
		{
			this.idToPositionDict[customOp.ID] = customOp;
			bool flag = assignTo != null;
			if (flag)
			{
				HeroOfficialPosition heroActiveOfficialPosition = this.GetHeroActiveOfficialPosition(assignTo);
				heroActiveOfficialPosition.SetHeroMilitaryOP(customOp);
				TKCampaign.Current.Military.UpdateHeroMilitaryOfficialPositionRecord(assignTo, kingdom, customOp);
			}
			return customOp;
		}

		// Token: 0x04000607 RID: 1543
		private Dictionary<uint, List<OfficialPosition>> levelToPositionsDict;

		// Token: 0x04000608 RID: 1544
		private uint lowestOPLevel = uint.MaxValue;

		// Token: 0x04000609 RID: 1545
		private uint highestOPLevel = 0U;

		// Token: 0x0400060A RID: 1546
		internal Dictionary<string, OfficialPosition> idToPositionDict;

		// Token: 0x0400060B RID: 1547
		private Dictionary<TextObject, OfficialPosition> nameToPositionDict;

		// Token: 0x0400060C RID: 1548
		internal Dictionary<BattleRemitType, int> BattleRecordToRemitDict;

		// Token: 0x0400060D RID: 1549
		internal Dictionary<string, HeroOfficialPosition[]> heroIDToHeroOfficialPositionDict;

		// Token: 0x0400060E RID: 1550
		private bool hasCompletedHeroInitialMilitaryOPsSet;

		// Token: 0x0400060F RID: 1551
		internal JunXuGuanItemRosterManager junXuGuanItemRosterManager;

		// Token: 0x04000610 RID: 1552
		private int customOfficialPositionIdSeed;

		// Token: 0x04000611 RID: 1553
		private static readonly string OfficialPositionCSVFilePath = PathHelper.GetCodeDataCsvPath(OfficialPositionSubModule.ModuleName, "官职系统-官职表");

		// Token: 0x04000612 RID: 1554
		private static readonly string OfficialPositionBattleRemitCSVFilePath = PathHelper.GetCodeDataCsvPath(OfficialPositionSubModule.ModuleName, "官职系统-功勋表");

		// Token: 0x04000613 RID: 1555
		[TupleElementNames(new string[]
		{
			"Op",
			"Version"
		})]
		private readonly Dictionary<string, ValueTuple<OfficialPosition, int>> _kingdomTreeCache = new Dictionary<string, ValueTuple<OfficialPosition, int>>();

		// Token: 0x04000614 RID: 1556
		private int _globalOpDataVersion = 1;
	}
}

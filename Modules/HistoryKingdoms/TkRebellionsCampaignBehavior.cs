using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using MCM.Abstractions.Base.PerSave;
using Serilog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using YiGu.ThreeKingdoms.Modules.KingdomHeroAndClanSystem.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.Config;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.HistoryKingdoms
{
	// Token: 0x02000219 RID: 537
	internal class TkRebellionsCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x060011BA RID: 4538 RVA: 0x000AB575 File Offset: 0x000A9775
		public TkRebellionsCampaignBehavior()
		{
			this._rebelClansAndDaysPassedAfterCreation = new Dictionary<Clan, int>();
			this._cultureIconIdAndFrequencies = new Dictionary<CultureObject, Dictionary<int, int>>();
			TKLog.Instance.Debug("[TkRebellionsCampaignBehavior] 叛乱行为类初始化完成");
		}

		// Token: 0x060011BB RID: 4539 RVA: 0x000AB5AC File Offset: 0x000A97AC
		public override void RegisterEvents()
		{
			CampaignEvents.DailyTickSettlementEvent.AddNonSerializedListener(this, new Action<Settlement>(this.DailyTickSettlement));
			CampaignEvents.DailyTickClanEvent.AddNonSerializedListener(this, new Action<Clan>(this.DailyTickClan));
			CampaignEvents.OnNewGameCreatedPartialFollowUpEndEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreatedPartialFollowUpEnd));
			CampaignEvents.OnGameLoadFinishedEvent.AddNonSerializedListener(this, new Action(this.OnGameLoaded));
			CampaignEvents.OnClanDestroyedEvent.AddNonSerializedListener(this, new Action<Clan>(this.OnClanDestroyed));
			CampaignEvents.OnSiegeEventStartedEvent.AddNonSerializedListener(this, new Action<SiegeEvent>(this.OnSiegeStarted));
			CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, new Action(this.DailyTick));
			TKLog.Instance.Debug("[TkRebellionsCampaignBehavior] 事件注册完成");
		}

		// Token: 0x060011BC RID: 4540 RVA: 0x000AB674 File Offset: 0x000A9874
		private void DailyTick()
		{
			bool flag = PerSaveSettings<ThreeKingdomsCountrySystemMCMUISettings>.Instance.hanshishuaiwei_debuff_time > TkRebellionsCampaignBehavior._hanshishuaiweidays;
			if (flag)
			{
				TkRebellionsCampaignBehavior._hanshishuaiweidays++;
			}
		}

		// Token: 0x060011BD RID: 4541 RVA: 0x000AB6A8 File Offset: 0x000A98A8
		private void OnSiegeStarted(SiegeEvent siegeEvent)
		{
			bool flag = siegeEvent == null || siegeEvent.BesiegedSettlement == null;
			if (flag)
			{
				TKLog.Instance.Debug("[TkRebellionsCampaignBehavior] 围城事件或被围城定居点为空，跳过叛乱状态检查");
			}
			else
			{
				bool flag2 = siegeEvent.BesiegedSettlement.IsTown || siegeEvent.BesiegedSettlement.IsCastle;
				if (flag2)
				{
					this.CheckAndSetTownRebelliousState(siegeEvent.BesiegedSettlement);
				}
			}
		}

		// Token: 0x060011BE RID: 4542 RVA: 0x000AB70C File Offset: 0x000A990C
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<Clan, int>>("_rebelClansAndDaysPassedAfterCreation", ref this._rebelClansAndDaysPassedAfterCreation);
			dataStore.SyncData<Dictionary<CultureObject, Dictionary<int, int>>>("_iconIdAndFrequency", ref this._cultureIconIdAndFrequencies);
			dataStore.SyncData<int>("_hanshishuaiweidays", ref TkRebellionsCampaignBehavior._hanshishuaiweidays);
			ILogger instance = TKLog.Instance;
			string str = "[TkRebellionsCampaignBehavior] 数据同步完成，叛乱家族记录数：";
			Dictionary<Clan, int> rebelClansAndDaysPassedAfterCreation = this._rebelClansAndDaysPassedAfterCreation;
			instance.Debug(str + ((rebelClansAndDaysPassedAfterCreation != null) ? rebelClansAndDaysPassedAfterCreation.Count : 0).ToString());
		}

		// Token: 0x060011BF RID: 4543 RVA: 0x000AB77E File Offset: 0x000A997E
		private void OnNewGameCreatedPartialFollowUpEnd(CampaignGameStarter starter)
		{
			this.InitializeIconIdAndFrequencies();
		}

		// Token: 0x060011C0 RID: 4544 RVA: 0x000AB788 File Offset: 0x000A9988
		private void OnGameLoaded()
		{
			this.InitializeIconIdAndFrequencies();
			bool flag = MBSaveLoad.IsUpdatingGameVersion && MBSaveLoad.LastLoadedGameVersion < ApplicationVersion.FromString("e1.7.3.0", 77991);
			if (flag)
			{
				foreach (Settlement settlement in Settlement.All)
				{
					bool flag2 = ((settlement != null) ? settlement.Town : null) == null;
					if (!flag2)
					{
						bool flag3 = !settlement.IsTown && !settlement.IsCastle && settlement.InRebelliousState;
						if (flag3)
						{
							settlement.Town.InRebelliousState = false;
							CampaignEventDispatcher.Instance.TownRebelliousStateChanged(settlement.Town, false);
							TKLog.Instance.Debug(string.Format("[TkRebellionsCampaignBehavior] 旧版本数据更新：重置定居点 {0} 的叛乱状态", settlement.Name));
						}
					}
				}
			}
			TKLog.Instance.Debug("[TkRebellionsCampaignBehavior] 游戏加载完成，图标频率初始化完成");
		}

		// Token: 0x060011C1 RID: 4545 RVA: 0x000AB890 File Offset: 0x000A9A90
		private void DailyTickSettlement(Settlement settlement)
		{
			bool flag = ((settlement != null) ? settlement.Town : null) == null;
			if (flag)
			{
				TKLog.Instance.Debug("[TkRebellionsCampaignBehavior] 定居点为空，跳过每日叛乱检查");
			}
			else
			{
				bool flag2 = this._rebellionEnabled && (settlement.IsTown || settlement.IsCastle) && settlement.Party.MapEvent == null && settlement.Party.SiegeEvent == null && !settlement.OwnerClan.IsRebelClan && Settlement.CurrentSettlement != settlement;
				if (flag2)
				{
					this.CheckAndSetTownRebelliousState(settlement);
					int num = Clan.All.Count((Clan s) => s.IsRebelClan);
					int rebelClan_nums = PerSaveSettings<ThreeKingdomsCountrySystemMCMUISettings>.Instance.RebelClan_nums;
					bool flag3 = num < rebelClan_nums;
					bool flag4 = MBRandom.RandomFloat < 0.25f && TkRebellionsCampaignBehavior.CheckRebellionEvent(settlement) && flag3;
					if (flag4)
					{
						this.StartRebellionEvent(settlement);
					}
				}
				bool flag5 = (settlement.IsTown || settlement.IsCastle) && settlement.OwnerClan.IsRebelClan;
				if (flag5)
				{
					bool flag6 = this._rebelClansAndDaysPassedAfterCreation.ContainsKey(settlement.OwnerClan);
					if (flag6)
					{
						float num2 = MBMath.Map((float)(this._rebelClansAndDaysPassedAfterCreation[settlement.OwnerClan] - 1), 0f, 30f, (float)Campaign.Current.Models.SettlementLoyaltyModel.LoyaltyBoostAfterRebellionStartValue, 0f);
						settlement.Town.Loyalty += num2;
						TKLog.Instance.Debug(string.Format("[TkRebellionsCampaignBehavior] 叛乱家族 {0} 定居点 {1} 忠诚度增加：{2}", settlement.OwnerClan.Name, settlement.Name, num2));
					}
				}
			}
		}

		// Token: 0x060011C2 RID: 4546 RVA: 0x000ABA4C File Offset: 0x000A9C4C
		private void CheckAndSetTownRebelliousState(Settlement settlement)
		{
			bool flag = ((settlement != null) ? settlement.Town : null) == null;
			if (flag)
			{
				TKLog.Instance.Debug("[TkRebellionsCampaignBehavior] 定居点或城镇数据为空，跳过叛乱状态检查");
			}
			else
			{
				bool inRebelliousState = settlement.Town.InRebelliousState;
				settlement.Town.InRebelliousState = (settlement.Town.Loyalty <= (float)Campaign.Current.Models.SettlementLoyaltyModel.RebelliousStateStartLoyaltyThreshold);
				bool flag2 = inRebelliousState != settlement.Town.InRebelliousState;
				if (flag2)
				{
					CampaignEventDispatcher.Instance.TownRebelliousStateChanged(settlement.Town, settlement.Town.InRebelliousState);
					TKLog.Instance.Debug(string.Format("[TkRebellionsCampaignBehavior] 定居点 {0} 叛乱状态变更：{1} → {2}，当前忠诚度：{3}", new object[]
					{
						settlement.Name,
						inRebelliousState,
						settlement.Town.InRebelliousState,
						settlement.Town.Loyalty
					}));
				}
			}
		}

		// Token: 0x060011C3 RID: 4547 RVA: 0x000ABB48 File Offset: 0x000A9D48
		private void OnClanDestroyed(Clan destroyedClan)
		{
			bool flag = destroyedClan == null;
			if (flag)
			{
				TKLog.Instance.Debug("[TkRebellionsCampaignBehavior] 被摧毁的家族为空，跳过清理逻辑");
			}
			else
			{
				bool flag2 = this._rebelClansAndDaysPassedAfterCreation.ContainsKey(destroyedClan);
				if (flag2)
				{
					this._rebelClansAndDaysPassedAfterCreation.Remove(destroyedClan);
					TKLog.Instance.Debug(string.Format("[TkRebellionsCampaignBehavior] 移除被摧毁的叛乱家族：{0}", destroyedClan.Name));
				}
				bool isRebelClan = destroyedClan.IsRebelClan;
				if (isRebelClan)
				{
					for (int i = destroyedClan.Heroes.Count - 1; i >= 0; i--)
					{
						Hero hero = destroyedClan.Heroes[i];
						bool flag3 = hero != null;
						if (flag3)
						{
							KillCharacterAction.ApplyByDeathMarkForced(hero, true);
							TKLog.Instance.Debug(string.Format("[TkRebellionsCampaignBehavior] 杀死叛乱家族 {0} 的英雄：{1}", destroyedClan.Name, hero.Name));
						}
					}
				}
			}
		}

		// Token: 0x060011C4 RID: 4548 RVA: 0x000ABC24 File Offset: 0x000A9E24
		private void DailyTickClan(Clan clan)
		{
			bool flag = clan == null;
			if (flag)
			{
				TKLog.Instance.Debug("[TkRebellionsCampaignBehavior] 家族为空，跳过每日叛乱处理");
			}
			else
			{
				bool flag2 = this._rebelClansAndDaysPassedAfterCreation.ContainsKey(clan);
				if (flag2)
				{
					int num = this._rebelClansAndDaysPassedAfterCreation[clan];
					this._rebelClansAndDaysPassedAfterCreation[clan] = num + 1;
					bool flag3 = this._rebelClansAndDaysPassedAfterCreation[clan] >= 30 && clan.Leader != null && clan.Settlements.Count > 0;
					if (flag3)
					{
						TextObject textObject = new TextObject("{=aKaGaOQx}{CLAN_LEADER.NAME}{.o} Clan", null);
						StringHelpers.SetCharacterProperties("CLAN_LEADER", clan.Leader.CharacterObject, textObject, false);
						clan.ChangeClanName(textObject, textObject);
						clan.IsRebelClan = false;
						this._rebelClansAndDaysPassedAfterCreation.Remove(clan);
						CampaignEventDispatcher.Instance.OnRebelliousClanDisbandedAtSettlement(clan.HomeSettlement, clan);
						TKLog.Instance.Debug(string.Format("[TkRebellionsCampaignBehavior] 叛乱家族 {0} 超过{1}天，恢复为正常家族", clan.Name, 30));
					}
				}
				bool flag4 = clan.IsRebelClan && clan.Settlements.Count == 0 && clan.Heroes.Count > 0 && !clan.IsEliminated;
				if (flag4)
				{
					for (int i = clan.Heroes.Count - 1; i >= 0; i--)
					{
						Hero hero = clan.Heroes[i];
						bool flag5 = hero != null && hero.IsAlive;
						if (flag5)
						{
							bool flag6 = hero.IsPrisoner && hero.PartyBelongedToAsPrisoner != null && hero.PartyBelongedToAsPrisoner != PartyBase.MainParty && hero.PartyBelongedToAsPrisoner.LeaderHero != null;
							if (flag6)
							{
								KillCharacterAction.ApplyByExecution(hero, hero.PartyBelongedToAsPrisoner.LeaderHero, true, true);
								TKLog.Instance.Debug(string.Format("[TkRebellionsCampaignBehavior] 处决叛乱家族 {0} 的俘虏英雄：{1}", clan.Name, hero.Name));
							}
							else
							{
								bool flag7 = hero.PartyBelongedTo == null;
								if (flag7)
								{
									KillCharacterAction.ApplyByRemove(hero, false, true);
									TKLog.Instance.Debug(string.Format("[TkRebellionsCampaignBehavior] 移除叛乱家族 {0} 的无所属队伍英雄：{1}", clan.Name, hero.Name));
								}
								else
								{
									bool flag8 = MBRandom.RandomInt(85, 100) > 90 && hero.PartyBelongedTo != null && hero.PartyBelongedTo.MapEvent == null;
									if (flag8)
									{
										KillCharacterAction.ApplyByRemove(hero, false, true);
										TKLog.Instance.Debug(string.Format("[TkRebellionsCampaignBehavior] 移除叛乱家族 {0} 的超时英雄：{1}", clan.Name, hero.Name));
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060011C5 RID: 4549 RVA: 0x000ABED0 File Offset: 0x000AA0D0
		private static bool CheckRebellionEvent(Settlement settlement)
		{
			bool flag = ((settlement != null) ? settlement.Town : null) == null;
			bool result;
			if (flag)
			{
				TKLog.Instance.Debug("[TkRebellionsCampaignBehavior] 定居点为空，跳过叛乱事件检查");
				result = false;
			}
			else
			{
				bool flag2 = settlement.Town.Loyalty <= (float)Campaign.Current.Models.SettlementLoyaltyModel.RebellionStartLoyaltyThreshold;
				if (flag2)
				{
					float militia = settlement.Militia;
					MobileParty garrisonParty = settlement.Town.GarrisonParty;
					float num = (garrisonParty != null) ? garrisonParty.Party.TotalStrength : 0f;
					foreach (MobileParty mobileParty in settlement.Parties)
					{
						bool flag3 = mobileParty != null && mobileParty.IsLordParty && FactionManager.IsAlliedWithFaction(mobileParty.MapFaction, settlement.MapFaction);
						if (flag3)
						{
							num += mobileParty.Party.TotalStrength;
						}
					}
					bool flag4 = militia >= num * 1.4f;
					TKLog.Instance.Debug(string.Format("[TkRebellionsCampaignBehavior] 定居点 {0} 叛乱检查：民兵{1} ≥ 总力量{2}×{3} → {4}", new object[]
					{
						settlement.Name,
						militia,
						num,
						1.4f,
						flag4
					}));
					result = flag4;
				}
				else
				{
					result = false;
				}
			}
			return result;
		}

		// Token: 0x060011C6 RID: 4550 RVA: 0x000AC04C File Offset: 0x000AA24C
		private void StartRebellionEvent(Settlement settlement)
		{
			bool flag = ((settlement != null) ? settlement.OwnerClan : null) == null;
			if (flag)
			{
				TKLog.Instance.Error("[TkRebellionsCampaignBehavior] 定居点或领主家族为空，无法启动叛乱事件");
			}
			else
			{
				Clan ownerClan = settlement.OwnerClan;
				TKLog.Instance.Debug(string.Format("[TkRebellionsCampaignBehavior] 开始为定居点 {0} 创建叛乱事件，原领主：{1}", settlement.Name, ownerClan.Name));
				this.CreateRebelPartyAndClan(settlement);
				this.ApplyRebellionConsequencesToSettlement(settlement);
				CampaignEventDispatcher.Instance.OnRebellionFinished(settlement, ownerClan);
				settlement.Town.FoodStocks = (float)settlement.Town.FoodStocksUpperLimit();
				settlement.Militia = 100f;
				TKLog.Instance.Debug(string.Format("[TkRebellionsCampaignBehavior] 定居点 {0} 叛乱事件创建完成", settlement.Name));
			}
		}

		// Token: 0x060011C7 RID: 4551 RVA: 0x000AC108 File Offset: 0x000AA308
		private void ApplyRebellionConsequencesToSettlement(Settlement settlement)
		{
			object obj;
			if (settlement == null)
			{
				obj = null;
			}
			else
			{
				Town town = settlement.Town;
				obj = ((town != null) ? town.GarrisonParty : null);
			}
			bool flag = obj == null;
			if (flag)
			{
				TKLog.Instance.Error("[TkRebellionsCampaignBehavior] 定居点/城镇/驻军队伍为空，无法处理叛乱后果");
			}
			else
			{
				Dictionary<TroopRosterElement, int> dictionary = new Dictionary<TroopRosterElement, int>();
				foreach (TroopRosterElement troopRosterElement in settlement.Town.GarrisonParty.MemberRoster.GetTroopRoster())
				{
					CharacterObject character = troopRosterElement.Character;
					bool flag2 = ((character != null) ? character.Name : null) == null;
					if (flag2)
					{
						TKLog.Instance.Debug("[TkRebellionsCampaignBehavior] 发现无效的驻军部队元素，跳过处理");
					}
					else
					{
						for (int i = 0; i < troopRosterElement.Number; i++)
						{
							bool flag3 = MBRandom.RandomFloat < 0.5f;
							if (flag3)
							{
								bool flag4 = dictionary.ContainsKey(troopRosterElement);
								if (flag4)
								{
									Dictionary<TroopRosterElement, int> dictionary2 = dictionary;
									TroopRosterElement key = troopRosterElement;
									dictionary2[key]++;
								}
								else
								{
									dictionary.Add(troopRosterElement, 1);
								}
							}
						}
					}
				}
				settlement.Town.GarrisonParty.MemberRoster.Clear();
				foreach (KeyValuePair<TroopRosterElement, int> keyValuePair in dictionary)
				{
					bool flag5 = keyValuePair.Key.Character != null;
					if (flag5)
					{
						settlement.Town.GarrisonParty.AddPrisoner(keyValuePair.Key.Character, keyValuePair.Value);
					}
				}
				CultureObject culture = settlement.Culture;
				bool flag6 = ((culture != null) ? culture.RangedMilitiaTroop : null) != null;
				if (flag6)
				{
					settlement.Town.GarrisonParty.AddElementToMemberRoster(settlement.Culture.RangedMilitiaTroop, (int)(settlement.Militia * (MBRandom.RandomFloatRanged(-0.1f, 0.1f) + 0.6f)), false);
				}
				settlement.Militia = 0f;
				MilitiaPartyComponent militiaPartyComponent = settlement.MilitiaPartyComponent;
				bool flag7 = militiaPartyComponent != null && militiaPartyComponent.MobileParty != null;
				if (flag7)
				{
					DestroyPartyAction.Apply(null, settlement.MilitiaPartyComponent.MobileParty);
				}
				Clan ownerClan = settlement.OwnerClan;
				object obj2;
				if (ownerClan == null)
				{
					obj2 = null;
				}
				else
				{
					CultureObject culture2 = ownerClan.Culture;
					obj2 = ((culture2 != null) ? culture2.BasicTroop : null);
				}
				bool flag8 = obj2 != null;
				if (flag8)
				{
					settlement.Town.GarrisonParty.MemberRoster.AddToCounts(settlement.OwnerClan.Culture.BasicTroop, 50, false, 0, 0, true, -1);
					CharacterObject characterObject = (settlement.OwnerClan.Culture.BasicTroop.UpgradeTargets.Length != 0) ? Extensions.GetRandomElement<CharacterObject>(settlement.OwnerClan.Culture.BasicTroop.UpgradeTargets) : settlement.OwnerClan.Culture.BasicTroop;
					bool flag9 = characterObject != null;
					if (flag9)
					{
						settlement.Town.GarrisonParty.MemberRoster.AddToCounts(characterObject, 25, false, 0, 0, true, -1);
					}
				}
				settlement.Town.Loyalty = 100f;
				settlement.Town.InRebelliousState = false;
				TKLog.Instance.Debug(string.Format("[TkRebellionsCampaignBehavior] 定居点 {0} 叛乱后果处理完成，驻军俘虏数：{1}", settlement.Name, dictionary.Count));
			}
		}

		// Token: 0x060011C8 RID: 4552 RVA: 0x000AC474 File Offset: 0x000AA674
		private void CreateRebelPartyAndClan(Settlement settlement)
		{
			bool flag = ((settlement != null) ? settlement.Culture : null) == null;
			if (flag)
			{
				TKLog.Instance.Error("[TkRebellionsCampaignBehavior] 定居点或文化为空，无法创建叛乱家族");
			}
			else
			{
				MBReadOnlyList<CharacterObject> rebelliousHeroTemplates = settlement.Culture.RebelliousHeroTemplates;
				List<CharacterObject> list = (from t in rebelliousHeroTemplates
				where this.IsValidCharacterTemplate(t)
				select t).ToList<CharacterObject>();
				bool flag2 = list.Count == 0;
				if (flag2)
				{
					TKLog.Instance.Error(string.Format("[TkRebellionsCampaignBehavior] 定居点 {0} 没有有效的叛乱英雄模板，取消叛乱创建", settlement.Name));
				}
				else
				{
					TKLog.Instance.Debug(string.Format("[TkRebellionsCampaignBehavior] 筛选出 {0} 个有效叛乱英雄模板", list.Count));
					List<Hero> list2 = new List<Hero>
					{
						this.CreateRebelLeader(Extensions.GetRandomElement<CharacterObject>(list), settlement),
						this.CreateRebelGovernor(Extensions.GetRandomElement<CharacterObject>(list), settlement),
						this.CreateRebelSupporterHero(Extensions.GetRandomElement<CharacterObject>(list), settlement),
						this.CreateRebelSupporterHero(Extensions.GetRandomElement<CharacterObject>(list), settlement)
					};
					list2 = (from h in list2
					where h != null
					select h).ToList<Hero>();
					bool flag3 = list2.Count == 0;
					if (flag3)
					{
						TKLog.Instance.Error("[TkRebellionsCampaignBehavior] 未能创建任何有效叛乱英雄，取消叛乱创建");
					}
					else
					{
						Hero heroleader = list2[0];
						int heroClanIconId = KingdomHeroAndClanSystemBehavior.GetHeroClanIconId(heroleader);
						Clan clan = Clan.CreateSettlementRebelClan(settlement, list2[0], heroClanIconId);
						bool flag4 = clan == null;
						if (flag4)
						{
							TKLog.Instance.Error("[TkRebellionsCampaignBehavior] 叛乱家族创建失败，取消后续操作");
						}
						else
						{
							clan.Color = clan.Leader.Culture.Color;
							clan.Color2 = clan.Leader.Culture.Color2;
							clan.IsNoble = true;
							int num = MBRandom.RandomInt(200, 300);
							clan.AddRenown((float)num, true);
							foreach (Hero hero in list2)
							{
								bool flag5 = hero != null;
								if (flag5)
								{
									hero.Clan = clan;
								}
							}
							this._rebelClansAndDaysPassedAfterCreation.Add(clan, 1);
							MobileParty mobileParty = null;
							bool flag6 = list2[0] != null;
							if (flag6)
							{
								mobileParty = MobilePartyHelper.SpawnLordParty(list2[0], settlement);
								TKLog.Instance.Debug(string.Format("[TkRebellionsCampaignBehavior] 为叛乱领袖 {0} 创建领主队伍", list2[0].Name));
							}
							bool flag7 = list2.Count > 2 && list2[2] != null;
							if (flag7)
							{
								MobilePartyHelper.SpawnLordParty(list2[2], settlement);
							}
							bool flag8 = list2.Count > 3 && list2[3] != null;
							if (flag8)
							{
								MobilePartyHelper.SpawnLordParty(list2[3], settlement);
							}
							IFaction mapFaction = settlement.MapFaction;
							DeclareWarAction.ApplyByRebellion(clan, mapFaction);
							foreach (Hero hero2 in list2)
							{
								bool flag9 = hero2 == null || ((mapFaction != null) ? mapFaction.Leader : null) == null;
								if (!flag9)
								{
									ChangeRelationAction.ApplyRelationChangeBetweenHeroes(mapFaction.Leader, hero2, MBRandom.RandomInt(-85, -75), true);
									foreach (Kingdom kingdom in Kingdom.All)
									{
										bool flag10 = !kingdom.IsEliminated && kingdom.Culture != mapFaction.Culture && kingdom.Leader != null;
										if (flag10)
										{
											int num2 = 0;
											foreach (Town town in kingdom.Fiefs)
											{
												bool flag11 = town != null;
												if (flag11)
												{
													num2 += (town.IsTown ? 2 : 1);
													num2 += (town.IsCastle ? 2 : 1);
												}
											}
											int num3 = (int)(MBRandom.RandomFloat * MBRandom.RandomFloat * 30f - (float)num2);
											int num4 = (kingdom.Culture == clan.Culture) ? (num3 + MBRandom.RandomInt(55, 65)) : num3;
											kingdom.Leader.SetPersonalRelation(hero2, num4);
										}
									}
									foreach (Hero hero3 in list2)
									{
										bool flag12 = hero2 != hero3 && hero3 != null;
										if (flag12)
										{
											ChangeRelationAction.ApplyRelationChangeBetweenHeroes(hero2, hero3, MBRandom.RandomInt(5, 15), true);
										}
									}
									hero2.ChangeState(1);
								}
							}
							bool flag13 = ((mobileParty != null) ? mobileParty.LeaderHero : null) != null;
							if (flag13)
							{
								ChangeOwnerOfSettlementAction.ApplyByRebellion(mobileParty.LeaderHero, settlement);
							}
							bool flag14 = list2.Count > 1 && list2[1] != null;
							if (flag14)
							{
								ChangeGovernorAction.Apply(settlement.Town, list2[1]);
							}
							bool flag15 = mobileParty != null;
							if (flag15)
							{
								EnterSettlementAction.ApplyForParty(mobileParty, settlement);
								mobileParty.Ai.DisableForHours(5);
							}
							bool flag16 = list2[0] != null;
							if (flag16)
							{
								list2[0].ChangeHeroGold(50000);
								TKLog.Instance.Debug(string.Format("[TkRebellionsCampaignBehavior] 为叛乱领袖 {0} 增加50000金币", list2[0].Name));
							}
							TKLog.Instance.Debug(string.Format("[TkRebellionsCampaignBehavior] 叛乱家族 {0} 创建完成，英雄数量：{1}", clan.Name, list2.Count));
						}
					}
				}
			}
		}

		// Token: 0x060011C9 RID: 4553 RVA: 0x000ACABC File Offset: 0x000AACBC
		private bool IsValidCharacterTemplate(CharacterObject character)
		{
			bool flag = character == null;
			bool result;
			if (flag)
			{
				TKLog.Instance.Debug("[TkRebellionsCampaignBehavior] CharacterObject模板为空");
				result = false;
			}
			else
			{
				bool flag2 = character.Name == null;
				if (flag2)
				{
					TKLog.Instance.Debug("[TkRebellionsCampaignBehavior] CharacterObject " + character.StringId + " 名称为空");
					result = false;
				}
				else
				{
					bool flag3 = string.IsNullOrEmpty(character.StringId);
					if (flag3)
					{
						TKLog.Instance.Debug("[TkRebellionsCampaignBehavior] CharacterObject StringId为空");
						result = false;
					}
					else
					{
						result = true;
					}
				}
			}
			return result;
		}

		// Token: 0x060011CA RID: 4554 RVA: 0x000ACB44 File Offset: 0x000AAD44
		private Hero CreateRebelLeader(CharacterObject templateCharacter, Settlement settlement)
		{
			bool flag = !this.IsValidCharacterTemplate(templateCharacter);
			Hero result;
			if (flag)
			{
				TKLog.Instance.Error("[TkRebellionsCampaignBehavior] 叛乱领袖模板无效，创建失败");
				result = null;
			}
			else
			{
				result = this.CreateRebelHeroInternal(templateCharacter, settlement, new Dictionary<SkillObject, int>
				{
					{
						DefaultSkills.Steward,
						MBRandom.RandomInt(100, 175)
					},
					{
						DefaultSkills.Leadership,
						MBRandom.RandomInt(125, 175)
					},
					{
						DefaultSkills.OneHanded,
						MBRandom.RandomInt(125, 175)
					}
				});
			}
			return result;
		}

		// Token: 0x060011CB RID: 4555 RVA: 0x000ACBD0 File Offset: 0x000AADD0
		private Hero CreateRebelGovernor(CharacterObject templateCharacter, Settlement settlement)
		{
			bool flag = !this.IsValidCharacterTemplate(templateCharacter);
			Hero result;
			if (flag)
			{
				TKLog.Instance.Error("[TkRebellionsCampaignBehavior] 叛乱治理者模板无效，创建失败");
				result = null;
			}
			else
			{
				result = this.CreateRebelHeroInternal(templateCharacter, settlement, new Dictionary<SkillObject, int>
				{
					{
						DefaultSkills.Steward,
						MBRandom.RandomInt(125, 200)
					},
					{
						DefaultSkills.Leadership,
						MBRandom.RandomInt(100, 125)
					},
					{
						DefaultSkills.OneHanded,
						MBRandom.RandomInt(60, 90)
					}
				});
			}
			return result;
		}

		// Token: 0x060011CC RID: 4556 RVA: 0x000ACC54 File Offset: 0x000AAE54
		private Hero CreateRebelSupporterHero(CharacterObject templateCharacter, Settlement settlement)
		{
			bool flag = !this.IsValidCharacterTemplate(templateCharacter);
			Hero result;
			if (flag)
			{
				TKLog.Instance.Error("[TkRebellionsCampaignBehavior] 叛乱支持者模板无效，创建失败");
				result = null;
			}
			else
			{
				result = this.CreateRebelHeroInternal(templateCharacter, settlement, new Dictionary<SkillObject, int>
				{
					{
						DefaultSkills.Steward,
						MBRandom.RandomInt(100, 175)
					},
					{
						DefaultSkills.Leadership,
						MBRandom.RandomInt(100, 175)
					},
					{
						DefaultSkills.OneHanded,
						MBRandom.RandomInt(125, 175)
					}
				});
			}
			return result;
		}

		// Token: 0x060011CD RID: 4557 RVA: 0x000ACCE0 File Offset: 0x000AAEE0
		private Hero CreateRebelHeroInternal(CharacterObject templateCharacter, Settlement settlement, Dictionary<SkillObject, int> startingSkills)
		{
			bool flag = !this.IsValidCharacterTemplate(templateCharacter) || settlement == null;
			Hero result;
			if (flag)
			{
				TKLog.Instance.Error("[TkRebellionsCampaignBehavior] 英雄模板或定居点无效，创建失败");
				result = null;
			}
			else
			{
				int num = MBRandom.RandomInt(25, 40);
				Hero hero = HeroCreator.CreateSpecialHero(templateCharacter, settlement, null, null, num);
				bool flag2 = hero == null;
				if (flag2)
				{
					TKLog.Instance.Error("[TkRebellionsCampaignBehavior] 使用模板 " + templateCharacter.StringId + " 创建英雄失败");
					result = null;
				}
				else
				{
					foreach (KeyValuePair<SkillObject, int> keyValuePair in startingSkills)
					{
						bool flag3 = keyValuePair.Key != null;
						if (flag3)
						{
							hero.HeroDeveloper.SetInitialSkillLevel(keyValuePair.Key, keyValuePair.Value);
						}
					}
					TKLog.Instance.Debug(string.Format("[TkRebellionsCampaignBehavior] 成功创建叛乱英雄：{0}，模板：{1}，年龄：{2}", hero.Name, templateCharacter.StringId, num));
					result = hero;
				}
			}
			return result;
		}

		// Token: 0x060011CE RID: 4558 RVA: 0x000ACDFC File Offset: 0x000AAFFC
		private int GetClanIdForNewRebelClan(CultureObject culture)
		{
			bool flag = culture == null;
			int result;
			if (flag)
			{
				TKLog.Instance.Error("[TkRebellionsCampaignBehavior] 文化对象为空，无法获取家族ID");
				result = -1;
			}
			else
			{
				int num = int.MaxValue;
				int num2 = int.MaxValue;
				Dictionary<int, int> dictionary;
				bool flag2 = !this._cultureIconIdAndFrequencies.TryGetValue(culture, out dictionary);
				if (flag2)
				{
					dictionary = new Dictionary<int, int>();
					this._cultureIconIdAndFrequencies.Add(culture, dictionary);
				}
				MBList<int> mblist = Extensions.ToMBList<int>(culture.PossibleClanBannerIconsIDs);
				Extensions.Shuffle<int>(mblist);
				foreach (int num3 in mblist)
				{
					int num4;
					bool flag3 = !dictionary.TryGetValue(num3, out num4);
					if (flag3)
					{
						num4 = 0;
						dictionary.Add(num3, num4);
					}
					bool flag4 = num4 < num2;
					if (flag4)
					{
						num = num3;
						num2 = num4;
					}
				}
				bool flag5 = num == int.MaxValue;
				if (flag5)
				{
					foreach (KeyValuePair<CultureObject, Dictionary<int, int>> keyValuePair in this._cultureIconIdAndFrequencies)
					{
						foreach (KeyValuePair<int, int> keyValuePair2 in keyValuePair.Value)
						{
							bool flag6 = keyValuePair2.Value < num2;
							if (flag6)
							{
								num = keyValuePair2.Key;
								num2 = keyValuePair2.Value;
							}
						}
					}
				}
				int num5 = num;
				int num6;
				bool flag7 = this._cultureIconIdAndFrequencies[culture].TryGetValue(num5, out num6);
				if (flag7)
				{
					this._cultureIconIdAndFrequencies[culture][num5] = num6 + 1;
				}
				else
				{
					this._cultureIconIdAndFrequencies[culture].Add(num5, 1);
				}
				TKLog.Instance.Debug(string.Format("[TkRebellionsCampaignBehavior] 为文化 {0} 分配家族图标ID：{1}", culture.Name, num5));
				result = num5;
			}
			return result;
		}

		// Token: 0x060011CF RID: 4559 RVA: 0x000AD024 File Offset: 0x000AB224
		private void InitializeIconIdAndFrequencies()
		{
			bool flag = this._cultureIconIdAndFrequencies == null;
			if (flag)
			{
				this._cultureIconIdAndFrequencies = new Dictionary<CultureObject, Dictionary<int, int>>();
			}
			foreach (Kingdom kingdom in Kingdom.All)
			{
				bool flag2 = kingdom != null && kingdom.Culture != null && !this._cultureIconIdAndFrequencies.ContainsKey(kingdom.Culture);
				if (flag2)
				{
					this._cultureIconIdAndFrequencies.Add(kingdom.Culture, new Dictionary<int, int>());
				}
			}
			foreach (CultureObject cultureObject in MBObjectManager.Instance.GetObjectTypeList<CultureObject>())
			{
				bool flag3 = cultureObject != null && !this._cultureIconIdAndFrequencies.ContainsKey(cultureObject);
				if (flag3)
				{
					this._cultureIconIdAndFrequencies.Add(cultureObject, new Dictionary<int, int>());
				}
			}
			foreach (CultureObject cultureObject2 in this._cultureIconIdAndFrequencies.Keys)
			{
				bool flag4 = ((cultureObject2 != null) ? cultureObject2.PossibleClanBannerIconsIDs : null) == null;
				if (!flag4)
				{
					foreach (int key in cultureObject2.PossibleClanBannerIconsIDs)
					{
						bool flag5 = !this._cultureIconIdAndFrequencies[cultureObject2].ContainsKey(key);
						if (flag5)
						{
							this._cultureIconIdAndFrequencies[cultureObject2].Add(key, 0);
						}
					}
				}
			}
			TKLog.Instance.Debug(string.Format("[TkRebellionsCampaignBehavior] 图标频率初始化完成，文化数量：{0}", this._cultureIconIdAndFrequencies.Count));
		}

		// Token: 0x040007EB RID: 2027
		private const int UpdateClanAfterDays = 30;

		// Token: 0x040007EC RID: 2028
		private const int LoyaltyAfterRebellion = 100;

		// Token: 0x040007ED RID: 2029
		private const int InitialRelationPenalty = -80;

		// Token: 0x040007EE RID: 2030
		private const int InitialRelationBoostWithOtherFactions = 10;

		// Token: 0x040007EF RID: 2031
		private const int InitialRelationBoost = 60;

		// Token: 0x040007F0 RID: 2032
		private const int InitialRelationBetweenRebelHeroes = 10;

		// Token: 0x040007F1 RID: 2033
		private const int RebelClanStartingRenownMin = 200;

		// Token: 0x040007F2 RID: 2034
		private const int RebelClanStartingRenownMax = 300;

		// Token: 0x040007F3 RID: 2035
		private const int RebelHeroAgeMin = 25;

		// Token: 0x040007F4 RID: 2036
		private const int RebelHeroAgeMax = 40;

		// Token: 0x040007F5 RID: 2037
		private const float MilitiaGarrisonRatio = 1.4f;

		// Token: 0x040007F6 RID: 2038
		private const float ThrowGarrisonTroopToPrisonPercentage = 0.5f;

		// Token: 0x040007F7 RID: 2039
		private const float ThrowMilitiaTroopToGarrisonPercentage = 0.6f;

		// Token: 0x040007F8 RID: 2040
		private const float DailyRebellionCheckChance = 0.25f;

		// Token: 0x040007F9 RID: 2041
		public static int _hanshishuaiweidays;

		// Token: 0x040007FA RID: 2042
		private Dictionary<Clan, int> _rebelClansAndDaysPassedAfterCreation;

		// Token: 0x040007FB RID: 2043
		private Dictionary<CultureObject, Dictionary<int, int>> _cultureIconIdAndFrequencies;

		// Token: 0x040007FC RID: 2044
		private readonly bool _rebellionEnabled = true;
	}
}

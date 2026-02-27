using System;
using System.Collections.Generic;
using System.Linq;
using Serilog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.Issues;
using YiGu.ThreeKingdoms.Modules.Issues.HighAuthorityIssue;
using YiGu.ThreeKingdoms.Modules.Issues.HighAuthorityIssue.Quests.PlayerPromotion.Political;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors
{
	// Token: 0x020001C5 RID: 453
	public class OfficialPositionPoliticalBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000E89 RID: 3721 RVA: 0x00087280 File Offset: 0x00085480
		public override void RegisterEvents()
		{
			CampaignEvents.OnSettlementOwnerChangedEvent.AddNonSerializedListener(this, new Action<Settlement, bool, Hero, Hero, Hero, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail>(this.OnSettlementOwnerChanged));
			CampaignEvents.HeroPrisonerTaken.AddNonSerializedListener(this, new Action<PartyBase, Hero>(this.OnHeroPrisonerTaken));
			CampaignEvents.HeroPrisonerReleased.AddNonSerializedListener(this, new Action<Hero, PartyBase, IFaction, EndCaptivityDetail>(this.OnHeroPrisonerReleased));
			TKHighAuthorityIssueManager.QuestSealed.AddNonSerializedListener(this, new Action<TKHighAuthorityQuestBase>(this.OnQuestSealed));
			CampaignEvents.OnGovernorChangedEvent.AddNonSerializedListener(this, new Action<Town, Hero, Hero>(this.OnGovernorChanged));
		}

		// Token: 0x06000E8A RID: 3722 RVA: 0x00087308 File Offset: 0x00085508
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<Hero, Settlement>>(base.GetType().Name + "_taishou2SettlementDict", ref this.taishou2SettlementDict);
			dataStore.SyncData<TaiShouPromotionQuest>(base.GetType().Name + "_activeQuest", ref this.activeTaiShouQuest);
		}

		// Token: 0x06000E8B RID: 3723 RVA: 0x0008735C File Offset: 0x0008555C
		private void OnGovernorChanged(Town fortification, Hero oldGovernor, Hero newGovernor)
		{
			string text = fortification.IsTown ? "城镇" : (fortification.IsCastle ? "堡垒" : "???");
			string text2 = (oldGovernor == null) ? "" : oldGovernor.Name.ToString();
			string text3 = (newGovernor == null) ? "" : newGovernor.Name.ToString();
			TKLog.Instance.Debug(string.Format("{0}{1}的管理者从【{2}】替换为【{3}】。", new object[]
			{
				text,
				fortification.Name,
				text2,
				text3
			}));
		}

		// Token: 0x06000E8C RID: 3724 RVA: 0x000873EA File Offset: 0x000855EA
		private void OnSettlementOwnerChanged(Settlement settlement, bool openToClaim, Hero newOwner, Hero oldOwner, Hero capturerHero, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail detail)
		{
			this.CheckPlayerTaiShouQuestTriggering(settlement, openToClaim, newOwner, oldOwner, capturerHero, detail);
			this.UpdateTaiShou(settlement, openToClaim, newOwner, oldOwner, capturerHero, detail);
		}

		// Token: 0x06000E8D RID: 3725 RVA: 0x00087410 File Offset: 0x00085610
		private void OnHeroPrisonerTaken(PartyBase capturer, Hero prisoner)
		{
			TaiShouPromotionQuest taiShouPromotionQuest = this.activeTaiShouQuest;
			bool flag = taiShouPromotionQuest != null && taiShouPromotionQuest.TKQuestState == TKQuestStates.Ongoing && prisoner == this.activeTaiShouQuest.QuestReportTo;
			if (flag)
			{
				Campaign.Current.SetTimeSpeed(0);
				InformationManager.ShowInquiry(new InquiryData(DialogConstants.QuestContextChangeTitle.ToString(), this.activeTaiShouQuest.ReportToHeroTakenPrisonerReminder.ToString(), true, false, DialogConstants.QuestContextChangeAffirmative.ToString(), string.Empty, delegate()
				{
					this.activeTaiShouQuest.AddLog(this.activeTaiShouQuest.ReportToHeroTakenPrisonerReminder, false);
					this.activeTaiShouQuest.ChangeQuestDueTime(this.activeTaiShouQuest.QuestDueTime + CampaignTime.Days(15f));
				}, null, "", 0f, null, null, null), false, false);
			}
		}

		// Token: 0x06000E8E RID: 3726 RVA: 0x000874A8 File Offset: 0x000856A8
		private void OnHeroPrisonerReleased(Hero prisoner, PartyBase party, IFaction capturerFaction, EndCaptivityDetail detail)
		{
			bool flag = this.activeTaiShouQuest != null && this.activeTaiShouQuest.TKQuestState == TKQuestStates.Ongoing && prisoner == this.activeTaiShouQuest.QuestReportTo;
			if (flag)
			{
				Campaign.Current.SetTimeSpeed(0);
				InformationManager.ShowInquiry(new InquiryData(DialogConstants.QuestContextChangeTitle.ToString(), this.activeTaiShouQuest.ReportToHeroPrisonerReleasedReminder.ToString(), true, false, DialogConstants.QuestContextChangeAffirmative.ToString(), string.Empty, delegate()
				{
					this.activeTaiShouQuest.AddLog(this.activeTaiShouQuest.ReportToHeroPrisonerReleasedReminder, false);
				}, null, "", 0f, null, null, null), false, false);
			}
		}

		// Token: 0x06000E8F RID: 3727 RVA: 0x00087544 File Offset: 0x00085744
		public void ReclaimTaiShouTitle(Hero taishou, Settlement settlementToBeReclaimed)
		{
			this.taishou2SettlementDict.Remove(taishou);
			HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(taishou);
			bool flag = heroActiveOfficialPosition != null;
			if (flag)
			{
				heroActiveOfficialPosition.SetHeroPoliticalOP(null);
			}
		}

		// Token: 0x06000E90 RID: 3728 RVA: 0x00087584 File Offset: 0x00085784
		public bool TryEntitleTaiShouForSettlement(Hero taishou, Settlement settlementToBeGoverned)
		{
			bool flag = taishou == null;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool flag2 = settlementToBeGoverned == null;
				if (flag2)
				{
					this.ReclaimTaiShouTitle(taishou, settlementToBeGoverned);
					result = false;
				}
				else
				{
					bool flag3 = this.taishou2SettlementDict.ContainsValue(settlementToBeGoverned);
					if (flag3)
					{
						Hero key = (from kvp in this.taishou2SettlementDict
						where kvp.Value == settlementToBeGoverned
						select kvp).First<KeyValuePair<Hero, Settlement>>().Key;
						bool flag4 = key != taishou;
						if (flag4)
						{
							TKLog.Official.Debug(string.Format("{0}被除去城池{1}太守职位。新任太守：{2}", key.Name, settlementToBeGoverned.Name, taishou.Name));
							this.ReclaimTaiShouTitle(key, settlementToBeGoverned);
						}
					}
					bool flag5 = this.taishou2SettlementDict.ContainsKey(taishou);
					if (flag5)
					{
						bool flag6 = this.taishou2SettlementDict[taishou] != settlementToBeGoverned;
						if (flag6)
						{
							TKLog.Official.Debug(string.Format("{0}从{1}太守迁为{2}太守。", taishou.Name, this.taishou2SettlementDict[taishou].Name, settlementToBeGoverned.Name));
						}
					}
					this.taishou2SettlementDict[taishou] = settlementToBeGoverned;
					OfficialPosition officialPositionByID = TKCampaign.Current.OfficialPositionSystem.GetOfficialPositionByID("sg_op_taishou");
					TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(taishou).SetHeroPoliticalOP(officialPositionByID);
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06000E91 RID: 3729 RVA: 0x00087710 File Offset: 0x00085910
		public Settlement GetGovernSettlement(Hero hero)
		{
			bool flag = this.taishou2SettlementDict.ContainsKey(hero);
			Settlement result;
			if (flag)
			{
				result = this.taishou2SettlementDict[hero];
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000E92 RID: 3730 RVA: 0x00087744 File Offset: 0x00085944
		private void UpdateTaiShou(Settlement settlement, bool openToClaim, Hero newOwner, Hero oldOwner, Hero capturerHero, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail detail)
		{
			bool flag = settlement == null || !settlement.IsTown || openToClaim || newOwner == null || oldOwner == null;
			if (!flag)
			{
				Settlement settlementToBeGoverned = (from s in oldOwner.Clan.Settlements.Except(new List<Settlement>
				{
					settlement
				})
				where s.IsTown && s != settlement
				orderby s.Town.Prosperity descending
				select s).FirstOrDefault<Settlement>();
				this.TryEntitleTaiShouForSettlement(oldOwner, settlementToBeGoverned);
				Settlement settlementToBeGoverned2 = (from s in newOwner.Clan.Settlements.Union(new List<Settlement>
				{
					settlement
				})
				where s.IsTown
				orderby s.Town.Prosperity descending
				select s).FirstOrDefault<Settlement>();
				this.TryEntitleTaiShouForSettlement(newOwner, settlementToBeGoverned2);
			}
		}

		// Token: 0x06000E93 RID: 3731 RVA: 0x00087874 File Offset: 0x00085A74
		private void CheckPlayerTaiShouQuestTriggering(Settlement settlement, bool openToClaim, Hero newOwner, Hero oldOwner, Hero capturerHero, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail detail)
		{
			bool flag = Hero.MainHero == null || settlement == null;
			if (flag)
			{
				ILogger instance = TKLog.Instance;
				string str = "【授予太守一职】前置校验失败：玩家/城池对象为null，城池名称：";
				Settlement settlement2 = settlement;
				instance.Error(str + (((settlement2 != null) ? settlement2.Name.ToString() : null) ?? "未知"));
			}
			else
			{
				Clan clan = Hero.MainHero.Clan;
				Kingdom kingdom = (clan != null) ? clan.Kingdom : null;
				bool flag2 = kingdom == null;
				if (flag2)
				{
					TKLog.Instance.Debug(string.Format("【授予太守一职】玩家{0}处于在野状态，跳过太守任务判定，城池：{1}", Hero.MainHero.Name, settlement.Name));
				}
				else
				{
					bool flag3 = settlement.Town == null || settlement.OwnerClan == null || settlement.OwnerClan.Kingdom == null;
					if (flag3)
					{
						TKLog.Instance.Debug(string.Format("【授予太守一职】城池{0}非可授太守类型/无所属王国，跳过判定", settlement.Name));
					}
					else
					{
						Hero leader = kingdom.Leader;
						bool flag4 = leader == null || leader.GetRelationWithPlayer() < 30f;
						if (flag4)
						{
							TKLog.Instance.Debug(string.Format("【授予太守一职】主公{0}与玩家好感度不足30/主公对象异常，跳过判定，城池：{1}", ((leader != null) ? leader.Name.ToString() : null) ?? "未知", settlement.Name));
						}
						else
						{
							bool flag5 = this.activeTaiShouQuest != null;
							if (flag5)
							{
								bool flag6 = this.activeTaiShouQuest.SettlementToBeGranted == settlement && kingdom != settlement.OwnerClan.Kingdom;
								if (flag6)
								{
									this.activeTaiShouQuest.CompleteQuestWithCancel(null);
									TKLog.Instance.Debug(string.Format("【授予太守一职】任务取消：目标城池{0}易主至其他王国，主公：{1}", settlement.Name, leader.Name));
									this.activeTaiShouQuest = null;
								}
							}
							else
							{
								bool flag7 = !openToClaim || !this.ShouldPlayerBeTaiShou(settlement);
								if (flag7)
								{
									TKLog.Instance.Debug(string.Format("【授予太守一职】城池{0}不满足太守授予条件，openToClaim：{1}", settlement.Name, openToClaim));
								}
								else
								{
									try
									{
										bool flag8 = TKCampaign.Current == null || TKCampaign.Current.OfficialPositionSystem == null;
										if (flag8)
										{
											TKLog.Instance.Error(string.Format("【授予太守一职】城池{0}触发失败：MOD官职系统核心对象为null", settlement.Name));
										}
										else
										{
											OfficialPosition officialPositionByID = TKCampaign.Current.OfficialPositionSystem.GetOfficialPositionByID("sg_op_taishou");
											bool flag9 = officialPositionByID == null;
											if (flag9)
											{
												TKLog.Instance.Error(string.Format("【授予太守一职】城池{0}触发失败：未找到太守官职配置，ID：{1}", settlement.Name, "sg_op_taishou"));
											}
											else
											{
												TKHighAuthorityIssueManager tkhighAuthorityIssueManager = Campaign.Current.TKHighAuthorityIssueManager();
												bool flag10 = tkhighAuthorityIssueManager == null;
												if (flag10)
												{
													TKLog.Instance.Error(string.Format("【授予太守一职】城池{0}触发失败：TKHighAuthorityIssueManager为null", settlement.Name));
												}
												else
												{
													this.activeTaiShouQuest = new TaiShouPromotionQuest(TKHighAuthorityQuestBase.NextQuestStringID, leader, CampaignTime.DaysFromNow(10f), (int)(officialPositionByID.Level * 3200U), settlement);
													bool flag11 = !tkhighAuthorityIssueManager.TryRegisterTKQuest(this.activeTaiShouQuest);
													if (flag11)
													{
														TKLog.Instance.Error(string.Format("【授予太守一职】城池{0}任务注册失败，主公：{1}", settlement.Name, leader.Name));
														this.activeTaiShouQuest = null;
													}
													else
													{
														MBTextManager.SetTextVariable(DialogConstants.SettlementGrant, settlement.EncyclopediaLinkWithName, false);
														MBTextManager.SetTextVariable(DialogConstants.GeneralNameWithTitle, OfficialPositionUtilities.GetGeneralNameWithTitle(leader), false);
														InformationManager.ShowInquiry(new InquiryData(DialogConstants.NewOrderTitle.ToString(), DialogConstants.NewOrderBody(leader).ToString(), true, false, DialogConstants.NewOrderAffirmative.ToString(), string.Empty, delegate()
														{
															try
															{
																bool flag12 = this.activeTaiShouQuest != null;
																if (flag12)
																{
																	this.activeTaiShouQuest.StartTKQuest();
																	TKLog.Instance.Debug(string.Format("【授予太守一职】任务发布成功！发布者：{0}，驻守城池：{1}", Hero.MainHero.Clan.Kingdom.Leader.Name, settlement.Name));
																}
															}
															catch (Exception arg2)
															{
																TKLog.Instance.Error(string.Format("【授予太守一职】任务启动失败：{0}", arg2));
															}
														}, null, "", 0f, null, null, null), true, false);
													}
												}
											}
										}
									}
									catch (Exception arg)
									{
										TKLog.Instance.Error(string.Format("【授予太守一职】城池{0}任务触发全局异常：{1}，主公：{2}", settlement.Name, arg, leader.Name));
										this.activeTaiShouQuest = null;
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000E94 RID: 3732 RVA: 0x00087CD4 File Offset: 0x00085ED4
		private bool ShouldPlayerBeTaiShou(Settlement settlement)
		{
			bool flag = Hero.MainHero.Clan.Kingdom != settlement.OwnerClan.Kingdom;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool flag2 = !settlement.Town.IsOwnerUnassigned;
				if (flag2)
				{
					result = false;
				}
				else
				{
					HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
					Settlement governSettlement = this.GetGovernSettlement(Hero.MainHero);
					bool flag3 = governSettlement != null && governSettlement.OwnerClan.Kingdom == Hero.MainHero.Clan.Kingdom;
					if (flag3)
					{
						result = false;
					}
					else
					{
						bool flag4 = heroActiveOfficialPosition == null;
						if (flag4)
						{
							result = false;
						}
						else
						{
							OfficialPosition heroMilitaryOP = heroActiveOfficialPosition.GetHeroMilitaryOP();
							bool flag5 = heroMilitaryOP == null || !heroMilitaryOP.IsHighLevelMilitaryOP();
							if (flag5)
							{
								TKLog.Quest.Debug(string.Format("城池 {0} 被本勢力奪取了，可以被授予给玩家。但玩家武职等阶不够。", settlement.Name));
								result = false;
							}
							else
							{
								OfficialPosition heroPoliticalOP = heroActiveOfficialPosition.GetHeroPoliticalOP();
								bool flag6 = heroPoliticalOP == null;
								if (flag6)
								{
									result = true;
								}
								else
								{
									bool flag7 = heroPoliticalOP.ID != "sg_op_taishou";
									if (flag7)
									{
										TKLog.Official.Debug(string.Format("玩家当前朝中官职为{0}，如果被授予{1}太守，则会去除现在的朝中官职。", heroPoliticalOP.Name, settlement.Name));
									}
									result = true;
								}
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000E95 RID: 3733 RVA: 0x00087E28 File Offset: 0x00086028
		private void OnQuestSealed(TKHighAuthorityQuestBase tkQuestBase)
		{
			bool flag = tkQuestBase == this.activeTaiShouQuest;
			if (flag)
			{
				this.activeTaiShouQuest = null;
			}
		}

		// Token: 0x040006A6 RID: 1702
		private Dictionary<Hero, Settlement> taishou2SettlementDict = new Dictionary<Hero, Settlement>();

		// Token: 0x040006A7 RID: 1703
		private TaiShouPromotionQuest activeTaiShouQuest;
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Library;
using TaleWorlds.SaveSystem;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Modules.Popup.Core;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.Issues.HighAuthorityIssue.Quests.PlayerPromotion
{
	// Token: 0x020001FC RID: 508
	public class PlayerPromotionIssueBehavior : CampaignBehaviorBase
	{
		// Token: 0x06001057 RID: 4183 RVA: 0x0009F2E4 File Offset: 0x0009D4E4
		public OfficialPosition GetPlayerMilitaryOPToBePromoted()
		{
			bool flag = this.activePlayerPromotionQuest == null;
			OfficialPosition result;
			if (flag)
			{
				result = null;
			}
			else
			{
				result = this.activePlayerPromotionQuest.ArmyOPToBePromotedTo;
			}
			return result;
		}

		// Token: 0x06001058 RID: 4184 RVA: 0x0009F314 File Offset: 0x0009D514
		public override void RegisterEvents()
		{
			CampaignEvents.OnNewGameCreatedPartialFollowUpEndEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreated));
			CampaignEvents.OnGameLoadedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnGameLoaded));
			CampaignEvents.HeroPrisonerTaken.AddNonSerializedListener(this, new Action<PartyBase, Hero>(this.OnHeroPrisonerTaken));
			CampaignEvents.HeroPrisonerReleased.AddNonSerializedListener(this, new Action<Hero, PartyBase, IFaction, EndCaptivityDetail>(this.OnHeroPrisonerReleased));
			CampaignEvents.OnClanChangedKingdomEvent.AddNonSerializedListener(this, new Action<Clan, Kingdom, Kingdom, ChangeKingdomAction.ChangeKingdomActionDetail, bool>(this.OnClanChangedKingdom));
			TKHighAuthorityIssueManager.QuestSealed.AddNonSerializedListener(this, new Action<TKHighAuthorityQuestBase>(this.OnQuestSealed));
			OfficialPositionMilitaryBehavior.OnPlayerAbleToBePromoted.AddNonSerializedListener(this, new Action<OfficialPosition>(this.OnPlayerAbleToBePromoted));
		}

		// Token: 0x06001059 RID: 4185 RVA: 0x0009F3CA File Offset: 0x0009D5CA
		private void OnNewGameCreated(CampaignGameStarter campaignGameStarter)
		{
		}

		// Token: 0x0600105A RID: 4186 RVA: 0x0009F3CD File Offset: 0x0009D5CD
		private void OnGameLoaded(CampaignGameStarter campaignGameStarter)
		{
		}

		// Token: 0x0600105B RID: 4187 RVA: 0x0009F3D0 File Offset: 0x0009D5D0
		[return: TupleElementNames(new string[]
		{
			"promoteToXiaoWeiLevelOP",
			"promoteToGeneralLevelOP"
		})]
		private ValueTuple<OfficialPosition, OfficialPosition> GetPlayerPromotableMilitaryOP()
		{
			OfficialPosition item = null;
			OfficialPosition item2 = null;
			Random random = new Random(DateTime.UtcNow.Millisecond);
			List<OfficialPosition> allPossibleXiaoWeiOrGeneralLevelOPs = TKCampaign.Current.OfficialPositionSystem.GetAllPossibleXiaoWeiOrGeneralLevelOPs(Hero.MainHero, true);
			bool flag = allPossibleXiaoWeiOrGeneralLevelOPs.Count > 0;
			if (flag)
			{
				item = allPossibleXiaoWeiOrGeneralLevelOPs[random.Next(0, allPossibleXiaoWeiOrGeneralLevelOPs.Count)];
			}
			List<OfficialPosition> allPossibleXiaoWeiOrGeneralLevelOPs2 = TKCampaign.Current.OfficialPositionSystem.GetAllPossibleXiaoWeiOrGeneralLevelOPs(Hero.MainHero, false);
			bool flag2 = allPossibleXiaoWeiOrGeneralLevelOPs2.Count > 0;
			if (flag2)
			{
				item2 = allPossibleXiaoWeiOrGeneralLevelOPs2[random.Next(0, allPossibleXiaoWeiOrGeneralLevelOPs2.Count)];
			}
			return new ValueTuple<OfficialPosition, OfficialPosition>(item, item2);
		}

		// Token: 0x0600105C RID: 4188 RVA: 0x0009F480 File Offset: 0x0009D680
		private void OnHeroPrisonerTaken(PartyBase capturer, Hero prisoner)
		{
			bool flag = this.activePlayerPromotionQuest != null && this.activePlayerPromotionQuest.TKQuestState == TKQuestStates.Ongoing && prisoner == this.activePlayerPromotionQuest.QuestReportTo;
			if (flag)
			{
				PromotionType promotionType = this.activePlayerPromotionQuest.PromotionType;
				PromotionType promotionType2 = promotionType;
				if (promotionType2 == PromotionType.SoliderToXiaoWei_ByGeneral || promotionType2 == PromotionType.XiaoWeiToGeneral_ByDuDu)
				{
					Campaign.Current.SetTimeSpeed(0);
					InformationManager.ShowInquiry(new InquiryData(DialogConstants.QuestContextChangeTitle.ToString(), this.activePlayerPromotionQuest.ReportToHeroTakenPrisonerReminder.ToString(), true, false, DialogConstants.QuestContextChangeAffirmative.ToString(), string.Empty, delegate()
					{
						this.activePlayerPromotionQuest.AddLog(this.activePlayerPromotionQuest.ReportToHeroTakenPrisonerReminder, false);
						this.activePlayerPromotionQuest.ChangeQuestDueTime(this.activePlayerPromotionQuest.QuestDueTime + CampaignTime.Days(15f));
					}, null, "", 0f, null, null, null), false, false);
				}
			}
		}

		// Token: 0x0600105D RID: 4189 RVA: 0x0009F53C File Offset: 0x0009D73C
		private void OnHeroPrisonerReleased(Hero prisoner, PartyBase party, IFaction capturerFaction, EndCaptivityDetail detail)
		{
			bool flag = this.activePlayerPromotionQuest != null && this.activePlayerPromotionQuest.TKQuestState == TKQuestStates.Ongoing && prisoner == this.activePlayerPromotionQuest.QuestReportTo;
			if (flag)
			{
				PromotionType promotionType = this.activePlayerPromotionQuest.PromotionType;
				PromotionType promotionType2 = promotionType;
				if (promotionType2 == PromotionType.SoliderToXiaoWei_ByGeneral || promotionType2 == PromotionType.XiaoWeiToGeneral_ByDuDu)
				{
					Campaign.Current.SetTimeSpeed(0);
					InformationManager.ShowInquiry(new InquiryData(DialogConstants.QuestContextChangeTitle.ToString(), this.activePlayerPromotionQuest.ReportToHeroPrisonerReleasedReminder.ToString(), true, false, DialogConstants.QuestContextChangeAffirmative.ToString(), string.Empty, delegate()
					{
						this.activePlayerPromotionQuest.AddLog(this.activePlayerPromotionQuest.ReportToHeroPrisonerReleasedReminder, false);
					}, null, "", 0f, null, null, null), false, false);
				}
			}
		}

		// Token: 0x0600105E RID: 4190 RVA: 0x0009F5F8 File Offset: 0x0009D7F8
		private void OnClanChangedKingdom(Clan clan, Kingdom oldKingdom, Kingdom newKingdom, ChangeKingdomAction.ChangeKingdomActionDetail actionDetail, bool showNotification = true)
		{
			bool flag = this.activePlayerPromotionQuest != null && clan == Clan.PlayerClan && this.activePlayerPromotionQuest.Seal == TKQuestSeal.Nil;
			if (flag)
			{
				this.activePlayerPromotionQuest.CompleteQuestWithBetrayal(null);
			}
		}

		// Token: 0x0600105F RID: 4191 RVA: 0x0009F63C File Offset: 0x0009D83C
		private void OnQuestSealed(TKHighAuthorityQuestBase tkQuestBase)
		{
			bool flag = tkQuestBase == this.activePlayerPromotionQuest;
			if (flag)
			{
				PlayerPromotionQuestBase playerPromotionQuestBase = tkQuestBase as PlayerPromotionQuestBase;
				bool flag2 = playerPromotionQuestBase.Seal == TKQuestSeal.Failed;
				if (flag2)
				{
					this.RemovePromotionQuestsTriggeredFlag(playerPromotionQuestBase.PromotionType);
				}
				this.activePlayerPromotionQuest = null;
			}
		}

		// Token: 0x06001060 RID: 4192 RVA: 0x0009F684 File Offset: 0x0009D884
		private void OnPlayerAbleToBePromoted(OfficialPosition militaryOp)
		{
			bool flag = TKCampaign.Current.OfficialPositionSystem.IsHeroCurrentInOfficialForce(Hero.MainHero);
			if (flag)
			{
				HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
				Hero governedByHero = heroActiveOfficialPosition.GovernedByHero;
				bool flag2 = governedByHero != null && governedByHero.GetRelationWithPlayer() >= militaryOp.Level * 5U;
				if (flag2)
				{
					this.CheckPlayerMilitaryQuestTriggering(militaryOp);
					this.CheckPlayerMilitaryOpPromotionWithNoQuest(militaryOp);
				}
			}
		}

		// Token: 0x06001061 RID: 4193 RVA: 0x0009F6FC File Offset: 0x0009D8FC
		private void CheckPlayerMilitaryQuestTriggering(OfficialPosition militaryOp)
		{
			bool flag = this.activePlayerPromotionQuest != null;
			if (!flag)
			{
				HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
				bool flag2 = heroActiveOfficialPosition == null;
				if (flag2)
				{
					TKLog.Official.Debug(string.Format("玩家武职可以被升迁至：{0}，但当前不从属于任何势力。", militaryOp.Name));
				}
				else
				{
					OfficialPosition heroMilitaryOP = heroActiveOfficialPosition.GetHeroMilitaryOP();
					Hero governedByHero = heroActiveOfficialPosition.GovernedByHero;
					bool flag3;
					if (heroMilitaryOP != null && governedByHero != null && (governedByHero == null || governedByHero.Clan != null))
					{
						if (governedByHero != null)
						{
							Clan clan = governedByHero.Clan;
							if (clan != null)
							{
								flag3 = (clan.Kingdom == null);
								goto IL_8F;
							}
						}
						flag3 = false;
						IL_8F:;
					}
					else
					{
						flag3 = true;
					}
					bool flag4 = flag3;
					if (flag4)
					{
						TKLog.Official.Debug(string.Format("玩家武职可以被升迁至：{0}，但升迁所需数据不足。", militaryOp.Name));
					}
					else
					{
						bool flag5 = !this.IsSoldierToXiaoWeiQuestTriggered() && heroMilitaryOP.IsLowLevelMilitaryOP() && !governedByHero.IsClanLeader && militaryOp.IsMediumLevelMilitaryOP();
						if (flag5)
						{
							this.activePlayerPromotionQuest = new SoldierPromotedToXiaoWeiByGeneralQuest(TKHighAuthorityQuestBase.NextQuestStringID, governedByHero, governedByHero.Clan.Leader, militaryOp, CampaignTime.DaysFromNow(10f), (int)(militaryOp.Level * 3200U));
							Campaign.Current.TKHighAuthorityIssueManager().TryRegisterTKQuest(this.activePlayerPromotionQuest);
							TKLog.Instance.Debug(string.Format("【軍中升遷：小卒至校尉0】任務發佈者：{0}, Clan={1}", governedByHero.Name, governedByHero.Name));
						}
						else
						{
							bool flag6 = !this.IsSoldierToXiaoWeiQuestTriggered() && heroMilitaryOP.IsLowLevelMilitaryOP() && governedByHero.IsClanLeader && !governedByHero.IsKingdomLeader && militaryOp.IsMediumLevelMilitaryOP();
							if (flag6)
							{
								this.activePlayerPromotionQuest = new SoliderPromotedToXiaoWeiByDuDuOrZhuGongQuest(TKHighAuthorityQuestBase.NextQuestStringID, governedByHero, militaryOp, CampaignTime.DaysFromNow(10f), (int)(militaryOp.Level * 3200U));
								Campaign.Current.TKHighAuthorityIssueManager().TryRegisterTKQuest(this.activePlayerPromotionQuest);
								TKLog.Instance.Debug(string.Format("【軍中升遷:小卒至校尉1】任務發佈者：{0}, Clan={1}", governedByHero.Name, governedByHero.Name));
							}
							else
							{
								bool flag7 = !this.IsXiaoWeiToGeneralQuestTriggered() && heroMilitaryOP.IsMediumLevelMilitaryOP() && !governedByHero.IsKingdomLeader && militaryOp.IsHighLevelMilitaryOP();
								if (flag7)
								{
									this.activePlayerPromotionQuest = new XiaoWeiPromotedToGeneralByDuDuQuest(TKHighAuthorityQuestBase.NextQuestStringID, governedByHero, governedByHero.Clan.Kingdom.Leader, militaryOp, CampaignTime.DaysFromNow(10f), (int)(militaryOp.Level * 3200U));
									Campaign.Current.TKHighAuthorityIssueManager().TryRegisterTKQuest(this.activePlayerPromotionQuest);
									TKLog.Instance.Debug(string.Format("【軍中升遷：校尉至将领0】任務發佈者：{0}, Clan={1}", governedByHero.Name, governedByHero.Name));
								}
								else
								{
									bool flag8 = !this.IsXiaoWeiToGeneralQuestTriggered() && heroMilitaryOP.IsMediumLevelMilitaryOP() && governedByHero.IsKingdomLeader && militaryOp.IsHighLevelMilitaryOP();
									if (flag8)
									{
										this.activePlayerPromotionQuest = new XiaoWeiPromotedToGeneralByZhuGongQuest(TKHighAuthorityQuestBase.NextQuestStringID, governedByHero, militaryOp, CampaignTime.DaysFromNow(10f), (int)(militaryOp.Level * 3200U));
										Campaign.Current.TKHighAuthorityIssueManager().TryRegisterTKQuest(this.activePlayerPromotionQuest);
										TKLog.Instance.Debug(string.Format("【軍中升遷：校尉至将领1】任務發佈者：{0}, Clan={1}", governedByHero.Name, governedByHero.Name));
									}
								}
							}
						}
						bool flag9 = this.activePlayerPromotionQuest != null;
						if (flag9)
						{
							Campaign.Current.SetTimeSpeed(0);
							InformationManager.ShowInquiry(new InquiryData(DialogConstants.NewOrderTitle.ToString(), DialogConstants.NewOrderBody(governedByHero).ToString(), true, false, DialogConstants.NewOrderAffirmative.ToString(), string.Empty, null, null, "", 0f, null, null, null), false, false);
						}
					}
				}
			}
		}

		// Token: 0x06001062 RID: 4194 RVA: 0x0009FA74 File Offset: 0x0009DC74
		private void CheckPlayerMilitaryOpPromotionWithNoQuest(OfficialPosition militaryOp)
		{
			bool flag = this.activePlayerPromotionQuest != null;
			if (!flag)
			{
				bool flag2 = Hero.MainHero.IsPrisoner || Hero.MainHero.PartyBelongedTo == null;
				if (!flag2)
				{
					HeroOfficialPosition playerOp = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
					bool flag3 = playerOp == null;
					if (flag3)
					{
						TKLog.Official.Debug(string.Format("玩家武职可以被升迁至：{0}，但当前不从属于任何势力。", militaryOp.Name));
					}
					else
					{
						OfficialPosition playerMilitaryOp = playerOp.GetHeroMilitaryOP();
						Hero governedBy = playerOp.GovernedByHero;
						bool flag4 = playerMilitaryOp == null || governedBy == null;
						if (flag4)
						{
							TKLog.Official.Debug(string.Format("玩家武职可以被升迁至：{0}，但升迁所需数据不足。", militaryOp.Name));
						}
						else
						{
							bool flag5 = playerMilitaryOp.Level + 1U == militaryOp.Level;
							if (flag5)
							{
								bool flag6 = !militaryOp.IsLowLevelMilitaryOP();
								if (flag6)
								{
									bool flag7 = TKCampaign.Current.PlayerCampSystem.PartyToFollow == null;
									if (flag7)
									{
										MapDialogPopupManager.StartMapDialogPopupSequence("officialposition_player_promoted", "", delegate(Dictionary<string, DialogPopupItemBase> dialogItems)
										{
											this.SetupPlayerPromotionDialogTexts(dialogItems, governedBy, playerMilitaryOp, militaryOp);
										}, delegate
										{
											TKCampaign.Current.OfficialPositionSystem.PromoteCharacter(Hero.MainHero, governedBy, playerOp.Force, militaryOp, OfficialPositionPromoteReason.MERIT, true);
											TKLog.Official.Debug(string.Format("玩家武职被升迁至：{0}。", militaryOp.Name));
										});
									}
									else
									{
										MapDialogPopupManager.StartMapDialogPopupSequence("officialposition_player_promoted_by_zhugong", "", delegate(Dictionary<string, DialogPopupItemBase> dialogItems)
										{
											this.SetupPlayerPromotionByZhuGongDialogTexts(dialogItems, governedBy, playerMilitaryOp, militaryOp);
										}, delegate
										{
											TKCampaign.Current.OfficialPositionSystem.PromoteCharacter(Hero.MainHero, governedBy, playerOp.Force, militaryOp, OfficialPositionPromoteReason.MERIT, true);
											GiveGoldAction.ApplyForPartyToCharacter(null, Hero.MainHero, (int)(militaryOp.Level * 2000U), false);
											TKLog.Official.Debug(string.Format("玩家武职被升迁至：{0}。", militaryOp.Name));
										});
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06001063 RID: 4195 RVA: 0x0009FC28 File Offset: 0x0009DE28
		private void SetupPlayerPromotionDialogTexts(Dictionary<string, DialogPopupItemBase> dialogItems, Hero governedByHero, OfficialPosition playerMilitaryOP, OfficialPosition playerToBePromotedTo)
		{
			foreach (DialogPopupItemBase dialogPopupItemBase in dialogItems.Values)
			{
				string token = dialogPopupItemBase.Token;
				string a = token;
				if (!(a == "intro"))
				{
					if (!(a == "wenshu"))
					{
						if (!(a == "greeting"))
						{
							if (!(a == "outro"))
							{
							}
						}
						else
						{
							dialogPopupItemBase.DialogText.SetTextVariable("GOVERNED_BY_HERO", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP_SimplifiedTitle(governedByHero));
							dialogPopupItemBase.DialogText.SetTextVariable("GOVERNED_BY_HERO_TITLE_ONLY", OfficialPositionUtilities.GetHeroSGTitle(governedByHero));
						}
					}
					else
					{
						dialogPopupItemBase.DialogText.SetTextVariable("PLAYER_NAME_WITH_OP", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP(Hero.MainHero));
						dialogPopupItemBase.DialogText.SetTextVariable("PLAYER_NEW_OP", playerToBePromotedTo.Name);
					}
				}
				else
				{
					dialogPopupItemBase.DialogText.SetTextVariable("PLAYER_NAME_WITH_OP", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP_SimplifiedTitle(Hero.MainHero));
					dialogPopupItemBase.DialogText.SetTextVariable("GOVERNED_BY_HERO", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP_SimplifiedTitle(governedByHero));
				}
			}
		}

		// Token: 0x06001064 RID: 4196 RVA: 0x0009FD64 File Offset: 0x0009DF64
		private void SetupPlayerPromotionByZhuGongDialogTexts(Dictionary<string, DialogPopupItemBase> dialogItems, Hero governedByHero, OfficialPosition playerMilitaryOP, OfficialPosition playerToBePromotedTo)
		{
			foreach (DialogPopupItemBase dialogPopupItemBase in dialogItems.Values)
			{
				string token = dialogPopupItemBase.Token;
				string a = token;
				if (!(a == "intro_0"))
				{
					if (!(a == "intro_2"))
					{
						if (a == "greeting")
						{
							dialogPopupItemBase.DialogText.SetTextVariable("ZHUGONG", OfficialPositionConstants.SG_ZHUGONG);
						}
					}
					else
					{
						dialogPopupItemBase.DialogText.SetTextVariable("PLAYER_NAME_WITH_OP", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP(Hero.MainHero));
						dialogPopupItemBase.DialogText.SetTextVariable("PLAYER_NEW_OP", playerToBePromotedTo.Name);
						dialogPopupItemBase.DialogText.SetTextVariable("GOLD_REWARD", OfficialPositionUtilities.NumToChinese((int)(playerToBePromotedTo.Level * 2000U)));
					}
				}
				else
				{
					dialogPopupItemBase.DialogText.SetTextVariable("PLAYER_NAME_WITH_OP", OfficialPositionUtilities.GetGeneralNameWithMilitaryOP_SimplifiedTitle(Hero.MainHero));
				}
			}
		}

		// Token: 0x06001065 RID: 4197 RVA: 0x0009FE80 File Offset: 0x0009E080
		public bool CanPlayerMeetWithGeneral()
		{
			Hero belongingPartyLeader = TKCampaign.Current.PlayerCampSystem.BelongingPartyLeader;
			OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero);
			bool flag = heroActiveMilitaryOP.IsLowLevelMilitaryOP();
			bool result;
			if (flag)
			{
				bool flag2 = this.activePlayerPromotionQuest == null;
				if (flag2)
				{
					result = false;
				}
				else
				{
					bool flag3 = belongingPartyLeader == this.activePlayerPromotionQuest.QuestGiver || belongingPartyLeader == this.activePlayerPromotionQuest.QuestReportTo;
					result = flag3;
				}
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06001066 RID: 4198 RVA: 0x0009FF06 File Offset: 0x0009E106
		private void AddDialogAndGameMenus(CampaignGameStarter campaignGameStarter)
		{
		}

		// Token: 0x06001067 RID: 4199 RVA: 0x0009FF0C File Offset: 0x0009E10C
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<ulong>(base.GetType().Name + "_promotionQuestsTriggeredFlags", ref this.promotionQuestsTriggeredFlags);
			dataStore.SyncData<PlayerPromotionQuestBase>(base.GetType().Name + "_currentActivePlayerPromotionQuest", ref this.activePlayerPromotionQuest);
			dataStore.SyncData<int>(base.GetType().Name + "_questIdIndex", ref this.questIdIndex);
		}

		// Token: 0x06001068 RID: 4200 RVA: 0x0009FF80 File Offset: 0x0009E180
		public bool IsSoldierToXiaoWeiQuestTriggered()
		{
			return this.IsPromotionQuestsTriggered(PromotionType.SoliderToXiaoWei_ByGeneral) || this.IsPromotionQuestsTriggered(PromotionType.SoliderToXiaoWei_ByDuDuOrZhuGong);
		}

		// Token: 0x06001069 RID: 4201 RVA: 0x0009FFA8 File Offset: 0x0009E1A8
		public bool IsXiaoWeiToGeneralQuestTriggered()
		{
			return this.IsPromotionQuestsTriggered(PromotionType.XiaoWeiToGeneral_ByDuDu) || this.IsPromotionQuestsTriggered(PromotionType.XiaoWeiToGeneral_ByZhuGong);
		}

		// Token: 0x0600106A RID: 4202 RVA: 0x0009FFD0 File Offset: 0x0009E1D0
		private bool IsPromotionQuestsTriggered(PromotionType promotionType)
		{
			return (this.promotionQuestsTriggeredFlags & (ulong)promotionType) == (ulong)promotionType;
		}

		// Token: 0x0600106B RID: 4203 RVA: 0x0009FFED File Offset: 0x0009E1ED
		public void FlagPromotionQuestsTriggered(PromotionType promotionType)
		{
			this.promotionQuestsTriggeredFlags |= (ulong)promotionType;
		}

		// Token: 0x0600106C RID: 4204 RVA: 0x0009FFFE File Offset: 0x0009E1FE
		private void RemovePromotionQuestsTriggeredFlag(PromotionType promotionType)
		{
			this.promotionQuestsTriggeredFlags &= (ulong)(~(ulong)promotionType);
		}

		// Token: 0x0400077C RID: 1916
		[SaveableField(1)]
		private ulong promotionQuestsTriggeredFlags = 0UL;

		// Token: 0x0400077D RID: 1917
		[SaveableField(4)]
		private PlayerPromotionQuestBase activePlayerPromotionQuest = null;

		// Token: 0x0400077E RID: 1918
		[SaveableField(6)]
		private int questIdIndex = 0;
	}
}

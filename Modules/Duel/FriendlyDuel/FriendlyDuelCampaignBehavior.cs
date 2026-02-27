using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Core.Extensions;
using YiGu.ThreeKingdoms.Modules.Duel.FriendlyDuel.Models;

namespace YiGu.ThreeKingdoms.Modules.Duel.FriendlyDuel
{
	// Token: 0x02000236 RID: 566
	public class FriendlyDuelCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06001260 RID: 4704 RVA: 0x000B0304 File Offset: 0x000AE504
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06001261 RID: 4705 RVA: 0x000B0307 File Offset: 0x000AE507
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			EventExpansions.GameActiveStateChangedEvent.AddNonSerializedListener(this, new Action<GameState>(this.OnGameActiveStateChangedEvent));
		}

		// Token: 0x06001262 RID: 4706 RVA: 0x000B033A File Offset: 0x000AE53A
		public void OnSessionLaunched(CampaignGameStarter campaignGameStarter)
		{
			this.AddDialogs(campaignGameStarter);
		}

		// Token: 0x06001263 RID: 4707 RVA: 0x000B0348 File Offset: 0x000AE548
		private void OnGameActiveStateChangedEvent(GameState state)
		{
			bool flag = this._startSolo && state is MapState;
			if (flag)
			{
				this._startSolo = false;
				FriendlyDuel.OpenSolo(this._enemyHero, this._noHorse, FriendlyDuelSceneLimitType.Settlement, new Action<Hero, FriendlyDuelWinnerType>(this.OnEndSolo));
			}
			else
			{
				bool flag2 = this._resultRestartTalk && this._isInMainMap;
				if (flag2)
				{
					this._resultRestartTalk = false;
					bool flag3 = this._enemyHero.CurrentSettlement != null;
					if (flag3)
					{
						EncounterManager.StartSettlementEncounter(MobileParty.MainParty, this._enemyHero.CurrentSettlement);
						PlayerEncounter.EnterSettlement();
					}
					CampaignMapConversation.OpenConversation(new ConversationCharacterData(CharacterObject.PlayerCharacter, null, false, false, false, false, false, false), new ConversationCharacterData(this._enemyHero.CharacterObject, null, false, false, false, false, false, false));
				}
				else
				{
					bool flag4 = this._resultRestartTalk && state is MapState;
					if (flag4)
					{
						this._resultRestartTalk = false;
						PlayerEncounter.LocationEncounter.CreateAndOpenMissionController(LocationComplex.Current.GetLocationWithId("lordshall"), LocationComplex.Current.GetLocationWithId("center"), this._enemyHero.CharacterObject, null);
					}
				}
			}
		}

		// Token: 0x06001264 RID: 4708 RVA: 0x000B0470 File Offset: 0x000AE670
		private void AddDialogs(CampaignGameStarter campaignGameStarter)
		{
			campaignGameStarter.AddPlayerLine("hero_solo_request_option", "lord_talk_speak_diplomacy_2", "hero_solo_request", "{=sg_friendlyduel_request_option}可否与我一同切磋武艺？", () => CharacterObject.OneToOneConversationCharacter.HeroObject.Clan != Clan.PlayerClan && !CharacterObject.OneToOneConversationCharacter.HeroObject.IsPrisoner, null, 1, null, null);
			campaignGameStarter.AddDialogLine("hero_solo_request_refuse", "hero_solo_request", "close_window", "{=sg_friendlyduel_request_refuse}公务繁忙，恕难奉陪。", null, new ConversationSentence.OnConsequenceDelegate(this.LeaveConversation), 100, null);
			campaignGameStarter.AddDialogLine("hero_solo_request_accept", "hero_solo_request", "close_window", "{=sg_friendlyduel_request_accept}乐意奉陪。", new ConversationSentence.OnConditionDelegate(this.AcceptDuelCondition), new ConversationSentence.OnConsequenceDelegate(this.SelectSoloType), 101, null);
			campaignGameStarter.AddDialogLine("hero_solo_player_won", "start", "close_window", "{=sg_friendlyduel_request_won}恭喜你获得胜利，你的实力不俗。", new ConversationSentence.OnConditionDelegate(this.PlayerWonDialogCondition), new ConversationSentence.OnConsequenceDelegate(this.ClearResultDialogState), 99999, null);
			campaignGameStarter.AddDialogLine("hero_solo_player_lose", "start", "close_window", "{=sg_friendlyduel_request_lose}承让，我赢了。", new ConversationSentence.OnConditionDelegate(this.PlayerLoseDialogCondition), new ConversationSentence.OnConsequenceDelegate(this.ClearResultDialogState), 99999, null);
		}

		// Token: 0x06001265 RID: 4709 RVA: 0x000B0590 File Offset: 0x000AE790
		private bool AcceptDuelCondition()
		{
			return Campaign.Current.ConversationManager.OneToOneConversationHero.GetRelationWithPlayer() >= 1f;
		}

		// Token: 0x06001266 RID: 4710 RVA: 0x000B05C0 File Offset: 0x000AE7C0
		private bool PlayerWonDialogCondition()
		{
			return this._showResultDialog && this._playerWon;
		}

		// Token: 0x06001267 RID: 4711 RVA: 0x000B05E4 File Offset: 0x000AE7E4
		private bool PlayerLoseDialogCondition()
		{
			return this._showResultDialog && !this._playerWon;
		}

		// Token: 0x06001268 RID: 4712 RVA: 0x000B060A File Offset: 0x000AE80A
		private void ClearResultDialogState()
		{
			this._showResultDialog = false;
		}

		// Token: 0x06001269 RID: 4713 RVA: 0x000B0614 File Offset: 0x000AE814
		private void LeaveConversation()
		{
			bool flag = PlayerEncounter.Current != null;
			if (flag)
			{
				PlayerEncounter.LeaveEncounter = true;
			}
		}

		// Token: 0x0600126A RID: 4714 RVA: 0x000B0638 File Offset: 0x000AE838
		private void SelectSoloType()
		{
			GameStateManager gameStateManager = GameStateManager.Current;
			this._isInMainMap = (((gameStateManager != null) ? gameStateManager.ActiveState : null) is MapState);
			this._enemyHero = Campaign.Current.ConversationManager.OneToOneConversationHero;
			bool isInMainMap = this._isInMainMap;
			if (isInMainMap)
			{
				PlayerEncounter.Finish(true);
			}
			Campaign.Current.ConversationManager.ConversationEndOneShot += delegate()
			{
				MBInformationManager.ShowMultiSelectionInquiry(new MultiSelectionInquiryData(new TextObject("{=sg_friendlyduel_dialog_title}比试：", null).ToString(), new TextObject("{=sg_friendlyduel_dialog_desc}请选择比试方式：", null).ToString(), new List<InquiryElement>
				{
					new InquiryElement(true, GameTexts.FindText("str_sg_friendlyduel_dialog_nohorse", null).ToString(), null),
					new InquiryElement(false, GameTexts.FindText("str_sg_friendlyduel_dialog_horse", null).ToString(), null)
				}, true, 1, 1, GameTexts.FindText("str_ok", null).ToString(), GameTexts.FindText("str_cancel", null).ToString(), new Action<List<InquiryElement>>(this.StartSolo), null, "", false), false, false);
			};
		}

		// Token: 0x0600126B RID: 4715 RVA: 0x000B06A8 File Offset: 0x000AE8A8
		private void StartSolo(List<InquiryElement> element)
		{
			bool flag = element.Count == 0;
			if (!flag)
			{
				this._noHorse = (bool)element[0].Identifier;
				bool isInMainMap = this._isInMainMap;
				if (isInMainMap)
				{
					FriendlyDuel.OpenSolo(this._enemyHero, this._noHorse, (this._enemyHero.CurrentSettlement == null) ? FriendlyDuelSceneLimitType.Field : FriendlyDuelSceneLimitType.Settlement, new Action<Hero, FriendlyDuelWinnerType>(this.OnEndSolo));
				}
				else
				{
					this._startSolo = true;
					Mission.Current.EndMission();
				}
			}
		}

		// Token: 0x0600126C RID: 4716 RVA: 0x000B0730 File Offset: 0x000AE930
		private void OnEndSolo(Hero enemy, FriendlyDuelWinnerType winner)
		{
			MBTextManager.SetTextVariable("ENEMY_NAME", enemy.Name.ToString(), false);
			bool flag = winner == FriendlyDuelWinnerType.Player;
			if (flag)
			{
				TextObject textObject = new TextObject("{=sg_friendlyduel_result_won}你赢得了与{ENEMY_NAME}的比试。", null);
				InformationManager.DisplayMessage(new InformationMessage(textObject.ToString()));
			}
			else
			{
				bool flag2 = winner == FriendlyDuelWinnerType.Enemy;
				if (flag2)
				{
					TextObject textObject2 = new TextObject("{=sg_friendlyduel_result_lose}你输掉了与{ENEMY_NAME}的比试。", null);
					InformationManager.DisplayMessage(new InformationMessage(textObject2.ToString()));
				}
			}
			this._playerWon = (winner == FriendlyDuelWinnerType.Player);
			this._showResultDialog = true;
			this._resultRestartTalk = true;
		}

		// Token: 0x0400083E RID: 2110
		private bool _isInMainMap;

		// Token: 0x0400083F RID: 2111
		private Hero _enemyHero;

		// Token: 0x04000840 RID: 2112
		private bool _showResultDialog;

		// Token: 0x04000841 RID: 2113
		private bool _resultRestartTalk;

		// Token: 0x04000842 RID: 2114
		private bool _playerWon;

		// Token: 0x04000843 RID: 2115
		private bool _startSolo;

		// Token: 0x04000844 RID: 2116
		private bool _noHorse;
	}
}

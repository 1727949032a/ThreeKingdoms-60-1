using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using JetBrains.Annotations;
using SandBox.Conversation.MissionLogics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.TournamentGames;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.TournamentMarriage
{
	// Token: 0x0200004F RID: 79
	public class TournamentMarriageCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000176 RID: 374 RVA: 0x0001424D File Offset: 0x0001244D
		public bool OnGoingGame
		{
			get
			{
				return this._current != null;
			}
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00014258 File Offset: 0x00012458
		public bool IsCurrentTournament(FightTournamentGame tournament)
		{
			Town town = tournament.Town;
			MarriageTournament current = this._current;
			return town == ((current != null) ? current.Town : null);
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00014284 File Offset: 0x00012484
		public override void RegisterEvents()
		{
			CampaignEvents.TournamentFinished.AddNonSerializedListener(this, new Action<CharacterObject, MBReadOnlyList<CharacterObject>, Town, ItemObject>(this.OnTournamentFinished));
			CampaignEvents.TournamentCancelled.AddNonSerializedListener(this, new Action<Town>(this.OnTournamentCancelled));
			CampaignEvents.SettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.OnSettlementEntered));
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			CampaignEvents.DailyTickSettlementEvent.AddNonSerializedListener(this, new Action<Settlement>(this.DailyTickSettlement));
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0001430C File Offset: 0x0001250C
		private void DailyTickSettlement(Settlement settlement)
		{
			bool flag = this._current != null && settlement.IsTown && settlement.Town == this._current.Town;
			if (flag)
			{
				bool flag2 = this._current.CreationTime.ElapsedDaysUntilNow >= (float)this._current.RemoveTournamentAfterDays - 3f;
				if (flag2)
				{
					(Campaign.Current.TournamentManager as TournamentManager).RemoveTournament(this._current);
					this.OnTournamentCancelled(settlement.Town);
				}
			}
		}

		// Token: 0x0600017A RID: 378 RVA: 0x0001439C File Offset: 0x0001259C
		private void OnSessionLaunched(CampaignGameStarter campaignGameStarter)
		{
			this.AddDialogs(campaignGameStarter);
		}

		// Token: 0x0600017B RID: 379 RVA: 0x000143A7 File Offset: 0x000125A7
		private void AddDialogs(CampaignGameStarter campaignGameStarter)
		{
		}

		// Token: 0x0600017C RID: 380 RVA: 0x000143AA File Offset: 0x000125AA
		public void dialogEnd()
		{
			Mission mission = Mission.Current;
			if (mission != null)
			{
				MissionConversationLogic missionBehavior = mission.GetMissionBehavior<MissionConversationLogic>();
				if (missionBehavior != null)
				{
					missionBehavior.DisableStartConversation(true);
				}
			}
		}

		// Token: 0x0600017D RID: 381 RVA: 0x000143CC File Offset: 0x000125CC
		private void OnSettlementEntered(MobileParty party, Settlement settlement, Hero hero)
		{
			try
			{
				bool flag = this._injected || this._current != null || party == null || !party.IsMainParty || settlement == null || !settlement.IsTown || !settlement.Town.HasTournament || !this.OnGoingGame;
				if (!flag)
				{
					GameMenu gameMenu = Campaign.Current.GameMenuManager.GetGameMenu("town_arena");
					GameMenuOption gameMenuOptionJoinTournament = gameMenu.MenuOptions.First((GameMenuOption option) => option.IdString == "join_tournament");
					GameMenuOption gameMenuOption = gameMenu.MenuOptions.First((GameMenuOption option) => option.IdString == "mno_tournament_event_watch");
					bool flag2 = this._vanillaJoinTournamentText == null;
					if (flag2)
					{
						this._vanillaJoinTournamentText = gameMenuOptionJoinTournament.Text.CopyTextObject();
					}
					gameMenuOptionJoinTournament.OnCondition = delegate(MenuCallbackArgs args)
					{
						Settlement currentSettlement = Hero.MainHero.CurrentSettlement;
						bool flag3 = ((currentSettlement != null) ? currentSettlement.Town : null) == this._current.Town;
						bool result;
						if (flag3)
						{
							bool flag4 = !this.CanPlayerJoin();
							if (flag4)
							{
								args.IsEnabled = false;
								args.Tooltip = new TextObject("举办者拒绝你参赛", null);
							}
							gameMenuOptionJoinTournament.SetText(new TextObject("参加比武招亲", null));
							result = true;
						}
						else
						{
							bool flag5 = this._vanillaJoinTournamentText != null;
							if (flag5)
							{
								gameMenuOptionJoinTournament.SetText(this._vanillaJoinTournamentText);
							}
							bool flag7;
							TextObject textObject;
							bool flag6 = Campaign.Current.Models.SettlementAccessModel.CanMainHeroDoSettlementAction(Settlement.CurrentSettlement, 3, ref flag7, ref textObject);
							args.optionLeaveType = 12;
							result = MenuHelper.SetOptionProperties(args, flag6, flag7, textObject);
						}
						return result;
					};
					gameMenuOption.OnCondition = delegate(MenuCallbackArgs args)
					{
						Settlement currentSettlement = Hero.MainHero.CurrentSettlement;
						bool flag3 = ((currentSettlement != null) ? currentSettlement.Town : null) == this._current.Town;
						bool result;
						if (flag3)
						{
							result = false;
						}
						else
						{
							bool flag5;
							TextObject textObject;
							bool flag4 = Campaign.Current.Models.SettlementAccessModel.CanMainHeroDoSettlementAction(Settlement.CurrentSettlement, 4, ref flag5, ref textObject);
							args.optionLeaveType = 1;
							result = MenuHelper.SetOptionProperties(args, flag4, flag5, textObject);
						}
						return result;
					};
					TKLog.Instance.Debug("Tournament menu injected");
					this._injected = true;
				}
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error(ex, ex.Message);
			}
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00014540 File Offset: 0x00012740
		private void OnTournamentCancelled(Town town)
		{
			MarriageTournament current = this._current;
			bool flag = town == ((current != null) ? current.Town : null);
			if (flag)
			{
				this._current = null;
			}
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00014570 File Offset: 0x00012770
		private void OnTournamentFinished(CharacterObject winner, MBReadOnlyList<CharacterObject> competitor, Town town, ItemObject prize)
		{
			bool flag = this._current == null || this._current._bride == null || town == null || town != this._current.Town || winner == null;
			if (!flag)
			{
				bool flag2 = !winner.IsHero;
				if (flag2)
				{
					MBInformationManager.AddQuickInformation(new TextObject(string.Format("在{0}为{1}举办的比武招亲结束，获胜者是{2}。可惜此人出身寒门，亦未有官职，故而双方最终未能结成姻缘。", town.Name, this._current._bride.Name, winner.Name), null), 0, null, "");
				}
				else
				{
					MarriageAction.Apply(this._current._bride, winner.HeroObject, true);
					MBInformationManager.AddQuickInformation(new TextObject(string.Format("在{0}为{1}举办的比武招亲结束，获胜者是{2}。双方最终喜结良缘，宾客尽欢。", town.Name, this._current._bride.Name, winner.Name), null), 200, winner, "");
				}
				this._current = null;
			}
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0001465C File Offset: 0x0001285C
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<MarriageTournament>(base.GetType().Name + "__current", ref this._current);
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00014684 File Offset: 0x00012884
		public void ArrangeTournament(Hero bride, List<Hero> candidates)
		{
			bool flag = candidates.Count < 16;
			if (!flag)
			{
				try
				{
					MarriageTournament marriageTournament = new MarriageTournament(bride.Clan.Fiefs.First((Town fief) => fief != null && fief.IsTown && !fief.HasTournament && !fief.IsUnderSiege), bride);
					Campaign.Current.TournamentManager.AddTournament(marriageTournament);
					this._current = marriageTournament;
					MBInformationManager.AddQuickInformation(new TextObject(string.Format("为{0}在{1}举办了一场比武招亲", bride.Name, marriageTournament.Town.Name), null), 2000, bride.CharacterObject, "");
					TKLog.Instance.Debug(string.Format("为{0}在{1}举办了一场比武招亲", bride.Name, marriageTournament.Town.Name));
				}
				catch (Exception ex)
				{
					TKLog.Instance.Error(ex, ex.Message);
				}
			}
		}

		// Token: 0x06000182 RID: 386 RVA: 0x0001477C File Offset: 0x0001297C
		private bool CanPlayerJoin()
		{
			MarriageModel marriageModel = Campaign.Current.Models.MarriageModel;
			return this._current._bride != null && Hero.MainHero.CanMarry() && !Hero.MainHero.IsFemale && marriageModel.ShouldNpcMarriageBetweenClansBeAllowed(this._current._bride.Clan, Hero.MainHero.Clan) && marriageModel.NpcCoupleMarriageChance(this._current._bride, Hero.MainHero) > 0f;
		}

		// Token: 0x040000D6 RID: 214
		[CanBeNull]
		private MarriageTournament _current;

		// Token: 0x040000D7 RID: 215
		private bool _injected;

		// Token: 0x040000D8 RID: 216
		private TextObject _vanillaJoinTournamentText;
	}
}

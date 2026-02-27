using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Helpers;

namespace YiGu.ThreeKingdoms.Modules.HeroJoin.CampaignBehaviors
{
	// Token: 0x02000221 RID: 545
	public class RecruitHeroBehavior : CampaignBehaviorBase
	{
		// Token: 0x060011E5 RID: 4581 RVA: 0x000ADDDD File Offset: 0x000ABFDD
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			CampaignEvents.ClanTierIncrease.AddNonSerializedListener(this, new Action<Clan, bool>(this.OnClanTierIncrease));
		}

		// Token: 0x060011E6 RID: 4582 RVA: 0x000ADE10 File Offset: 0x000AC010
		private void OnClanTierIncrease(Clan clan, bool shouldNotify)
		{
			bool flag = !shouldNotify || clan != Clan.PlayerClan;
			if (!flag)
			{
				this._recruitHeroNum++;
			}
		}

		// Token: 0x060011E7 RID: 4583 RVA: 0x000ADE44 File Offset: 0x000AC044
		private void OnSessionLaunched(CampaignGameStarter starter)
		{
			starter.AddPlayerLine("dialog_start_conversation", "hero_main_options", "dialog_choice", "吾心有所惑，愿闻高见", new ConversationSentence.OnConditionDelegate(this.CanAskJoin), null, 100, null, null);
			starter.AddDialogLine("dialog_choice_intro", "dialog_choice", "dialog_choice_output", "固所愿也，愿为君解疑", null, null, 100, null);
			starter.AddPlayerLine("ask_join_clan_as_companion", "dialog_choice_output", "ask_join_clan_as_companion", "阁下怀不世之才，若肯屈就，与我共举大事。则戡乱安邦，再造乾坤，指日可待。未知尊意若何？", new ConversationSentence.OnConditionDelegate(this.CanAskJoin), null, 100, null, null);
			starter.AddPlayerLine("dialog_leave", "dialog_choice_output", "dialog_leave", "诸事未竟，不敢久耽。容某先行告退!", null, null, 100, null, null);
			starter.AddDialogLine("npc_join_response", "ask_join_clan_as_companion", "hero_main_options", "能追随明主，廓清寰宇，乃某毕生之幸!", null, new ConversationSentence.OnConsequenceDelegate(this.OnJoinClanAsCompanion), 100, null);
			starter.AddDialogLine("dialog_npc_response_leave", "dialog_leave", "close_window", "若蒙不弃，他日尚有垂询，必扫榻以待，倾诚以告。", null, delegate()
			{
				bool flag = PlayerEncounter.Current != null;
				if (flag)
				{
					PlayerEncounter.Finish(true);
				}
			}, 100, null);
		}

		// Token: 0x060011E8 RID: 4584 RVA: 0x000ADF54 File Offset: 0x000AC154
		private bool CanAskJoin()
		{
			Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
			bool flag = oneToOneConversationHero == null;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool flag2 = TKCampaign.Current.PlayerCampSystem != null;
				if (flag2)
				{
					Hero playerLatestEnrolledPartyLeader = TKCampaign.Current.PlayerCampSystem.GetPlayerLatestEnrolledPartyLeader();
					bool flag3 = playerLatestEnrolledPartyLeader != null;
					if (flag3)
					{
						bool flag4 = playerLatestEnrolledPartyLeader == oneToOneConversationHero;
						if (flag4)
						{
							return false;
						}
					}
				}
				bool isKingdomLeader = oneToOneConversationHero.IsKingdomLeader;
				if (isKingdomLeader)
				{
					result = false;
				}
				else
				{
					bool flag5 = oneToOneConversationHero.Clan == Clan.PlayerClan;
					if (flag5)
					{
						result = false;
					}
					else
					{
						bool flag6;
						if (MobileParty.MainParty.Army == null)
						{
							MobileParty partyBelongedTo = oneToOneConversationHero.PartyBelongedTo;
							flag6 = (((partyBelongedTo != null) ? partyBelongedTo.Army : null) != null);
						}
						else
						{
							flag6 = true;
						}
						bool flag7 = flag6;
						if (flag7)
						{
							result = false;
						}
						else
						{
							Settlement currentSettlement = Settlement.CurrentSettlement;
							bool flag8 = currentSettlement != null && (currentSettlement.SiegeEvent != null || PlayerSiege.PlayerSiegeEvent != null);
							if (flag8)
							{
								result = false;
							}
							else
							{
								bool isPrisoner = oneToOneConversationHero.IsPrisoner;
								if (isPrisoner)
								{
									result = false;
								}
								else
								{
									Settlement currentSettlement2 = Hero.MainHero.CurrentSettlement;
									Settlement currentSettlement3 = oneToOneConversationHero.CurrentSettlement;
									bool flag9 = currentSettlement2 == null || currentSettlement3 == null || currentSettlement2 != currentSettlement3;
									if (flag9)
									{
										result = false;
									}
									else
									{
										bool flag10 = this._recruitHeroNum <= 0;
										if (flag10)
										{
											result = false;
										}
										else
										{
											bool flag11 = this.GetRemainingCompanionSlots(Clan.PlayerClan) < 1;
											result = (!flag11 && Hero.OneToOneConversationHero.GetRelationWithPlayer() > 95f);
										}
									}
								}
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x060011E9 RID: 4585 RVA: 0x000AE0D4 File Offset: 0x000AC2D4
		private int GetRemainingCompanionSlots(Clan clan)
		{
			bool flag = clan == null;
			int result;
			if (flag)
			{
				result = 0;
			}
			else
			{
				int companionLimit = Campaign.Current.Models.ClanTierModel.GetCompanionLimit(clan);
				int count = clan.Companions.Count;
				result = companionLimit - count;
			}
			return result;
		}

		// Token: 0x060011EA RID: 4586 RVA: 0x000AE118 File Offset: 0x000AC318
		private void OnJoinClanAsCompanion()
		{
			Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
			bool flag = oneToOneConversationHero == null;
			if (!flag)
			{
				bool flag2 = !oneToOneConversationHero.IsAlive || Clan.PlayerClan == null;
				if (!flag2)
				{
					bool isClanLeader = oneToOneConversationHero.IsClanLeader;
					Clan clan = oneToOneConversationHero.Clan;
					this._playerPersuadedHeroesDict[oneToOneConversationHero] = clan;
					bool flag3 = isClanLeader;
					if (flag3)
					{
						this.PickHeirForClan(clan, oneToOneConversationHero, false);
						bool flag4 = clan != null;
						if (flag4)
						{
							bool flag5 = clan.Companions.Contains(oneToOneConversationHero);
							if (flag5)
							{
								clan.Companions.Remove(oneToOneConversationHero);
							}
							bool flag6 = clan.Heroes.Contains(oneToOneConversationHero);
							if (flag6)
							{
								clan.Heroes.Remove(oneToOneConversationHero);
							}
						}
					}
					MobileParty partyBelongedTo = oneToOneConversationHero.PartyBelongedTo;
					bool flag7 = partyBelongedTo != null && partyBelongedTo != MobileParty.MainParty;
					if (flag7)
					{
						DestroyPartyAction.Apply(null, partyBelongedTo);
					}
					oneToOneConversationHero.Clan = null;
					AddCompanionAction.Apply(Clan.PlayerClan, oneToOneConversationHero);
					this.AddHeroToPlayerParty(oneToOneConversationHero);
					this._recruitHeroNum = Math.Max(0, this._recruitHeroNum - 1);
				}
			}
		}

		// Token: 0x060011EB RID: 4587 RVA: 0x000AE22C File Offset: 0x000AC42C
		private Hero PickHeirForClan(Clan clan, Hero hero, bool disableNotification = false)
		{
			Hero hero2 = (from h in clan.Heroes
			where h.IsActive && h != hero
			orderby CharacterSkillHelper.GetCharacterTotalSkillValue(hero.CharacterObject) descending
			select h).FirstOrDefault<Hero>() ?? this.CreateNewClanLeader(clan);
			ChangeClanLeaderAction.ApplyWithSelectedNewLeader(clan, hero2);
			if (disableNotification)
			{
				MBInformationManager.AddQuickInformation(new TextObject(string.Format("{0} 成为 {1} 的新领袖", hero2.Name, clan.Name), null), 200, Clan.PlayerClan.Leader.CharacterObject, "");
			}
			return hero2;
		}

		// Token: 0x060011EC RID: 4588 RVA: 0x000AE2D0 File Offset: 0x000AC4D0
		private Hero CreateNewClanLeader(Clan clan)
		{
			Hero hero = HeroCreator.CreateSpecialHero(CharacterObject.All.Find((CharacterObject obj) => obj.Culture == clan.Culture && obj.Occupation == 3), clan.Leader.HomeSettlement, null, null, -1);
			hero.ChangeState(1);
			hero.Clan = clan;
			CampaignEventDispatcher.Instance.OnHeroCreated(hero, false);
			return hero;
		}

		// Token: 0x060011ED RID: 4589 RVA: 0x000AE344 File Offset: 0x000AC544
		private void AddHeroToPlayerParty(Hero hero)
		{
			MobileParty partyBelongedTo = Hero.MainHero.PartyBelongedTo;
			bool flag = partyBelongedTo != null && partyBelongedTo.LeaderHero == Hero.MainHero;
			if (flag)
			{
				AddHeroToPartyAction.Apply(hero, partyBelongedTo, true);
			}
		}

		// Token: 0x060011EE RID: 4590 RVA: 0x000AE380 File Offset: 0x000AC580
		public bool TryGetCompanionOriginalClan(Hero companion, out Clan originalClan)
		{
			bool flag = this._playerPersuadedHeroesDict.TryGetValue(companion, out originalClan);
			bool result;
			if (flag)
			{
				this._recruitHeroNum++;
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060011EF RID: 4591 RVA: 0x000AE3B8 File Offset: 0x000AC5B8
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<int>(base.GetType().Name + "_recruitHeroNum", ref this._recruitHeroNum);
			dataStore.SyncData<Dictionary<Hero, Clan>>(base.GetType().Name + "_playerPersuadedHeroesDict", ref this._playerPersuadedHeroesDict);
		}

		// Token: 0x04000808 RID: 2056
		private int _recruitHeroNum;

		// Token: 0x04000809 RID: 2057
		private const int JoinRelation = 95;

		// Token: 0x0400080A RID: 2058
		private const string ChoiceText = "dialog_choice";

		// Token: 0x0400080B RID: 2059
		private const string ChoiceOutPutText = "dialog_choice_output";

		// Token: 0x0400080C RID: 2060
		private const string HeroMainOptionsText = "hero_main_options";

		// Token: 0x0400080D RID: 2061
		private const string DialogLeaveText = "dialog_leave";

		// Token: 0x0400080E RID: 2062
		private const string AskJoinClanCompanionText = "ask_join_clan_as_companion";

		// Token: 0x0400080F RID: 2063
		private Dictionary<Hero, Clan> _playerPersuadedHeroesDict = new Dictionary<Hero, Clan>();
	}
}

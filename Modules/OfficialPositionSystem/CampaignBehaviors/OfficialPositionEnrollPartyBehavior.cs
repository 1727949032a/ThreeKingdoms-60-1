using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Actions;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Helpers;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors
{
	// Token: 0x020001B3 RID: 435
	public class OfficialPositionEnrollPartyBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000D05 RID: 3333 RVA: 0x00075AC0 File Offset: 0x00073CC0
		public override void RegisterEvents()
		{
			CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, new Action(this.OnHourlyTick));
			CampaignEvents.HeroPrisonerTaken.AddNonSerializedListener(this, new Action<PartyBase, Hero>(this.OnHeroPrisonerTaken));
			CampaignEvents.OnClanChangedKingdomEvent.AddNonSerializedListener(this, new Action<Clan, Kingdom, Kingdom, ChangeKingdomAction.ChangeKingdomActionDetail, bool>(this.OnClanChangedKingdom));
			CampaignEvents.MobilePartyDestroyed.AddNonSerializedListener(this, new Action<MobileParty, PartyBase>(this.MobilePartyDestroyed));
			CampaignEvents.ConversationEnded.AddNonSerializedListener(this, new Action<IEnumerable<CharacterObject>>(this.ConversationEnded));
		}

		// Token: 0x06000D06 RID: 3334 RVA: 0x00075B48 File Offset: 0x00073D48
		private void OnHeroPrisonerReleased(Hero prisoner, PartyBase party, IFaction capturerFaction, EndCaptivityDetail detail)
		{
			bool flag = prisoner == this._enrollPartyGeneral;
			if (flag)
			{
				this.ProcessHeroRecovery(prisoner);
			}
		}

		// Token: 0x06000D07 RID: 3335 RVA: 0x00075B70 File Offset: 0x00073D70
		private void OnCharacterBecameFugitive(Hero hero)
		{
			bool flag = hero == this._enrollPartyGeneral;
			if (flag)
			{
				this.ProcessHeroRecovery(hero);
			}
		}

		// Token: 0x06000D08 RID: 3336 RVA: 0x00075B98 File Offset: 0x00073D98
		private void ProcessHeroRecovery(Hero hero)
		{
			bool flag = hero == null || !hero.IsAlive;
			if (!flag)
			{
				bool flag2 = !hero.IsLord;
				if (!flag2)
				{
					bool flag3 = !this.IsPartyLimitReached(hero.Clan);
					if (!flag3)
					{
						MobileParty mobileParty = this.SelectSuitablePartyForLeaderChange(hero.Clan);
						bool flag4 = mobileParty == null;
						if (!flag4)
						{
							this.AssignHeroToPartyLeadership(hero, mobileParty);
						}
					}
				}
			}
		}

		// Token: 0x06000D09 RID: 3337 RVA: 0x00075C04 File Offset: 0x00073E04
		private bool IsPartyLimitReached(Clan clan)
		{
			int count = clan.WarPartyComponents.Count;
			int partyLimitForTier = Campaign.Current.Models.ClanTierModel.GetPartyLimitForTier(clan, clan.Tier);
			return count >= partyLimitForTier;
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x00075C48 File Offset: 0x00073E48
		private MobileParty SelectSuitablePartyForLeaderChange(Clan clan)
		{
			List<MobileParty> list = (from wp in clan.WarPartyComponents
			where wp.MobileParty != null && wp.MobileParty != MobileParty.MainParty && wp.MobileParty.LeaderHero != clan.Leader
			select wp.MobileParty).ToList<MobileParty>();
			bool flag = Extensions.IsEmpty<MobileParty>(list);
			MobileParty result;
			if (flag)
			{
				result = null;
			}
			else
			{
				result = (from p in list
				orderby p.Party.TotalStrength
				select p).First<MobileParty>();
			}
			return result;
		}

		// Token: 0x06000D0B RID: 3339 RVA: 0x00075CE8 File Offset: 0x00073EE8
		private void AssignHeroToPartyLeadership(Hero hero, MobileParty targetParty)
		{
			try
			{
				Hero leaderHero = targetParty.LeaderHero;
				TeleportHeroAction.ApplyImmediateTeleportToPartyAsPartyLeader(hero, targetParty);
				bool flag = hero != null;
				if (flag)
				{
					TextObject textObject = new TextObject("{=HERO_PARTY_NAME}{HERO_NAME}的部队", null);
					textObject.SetTextVariable("HERO_NAME", hero.Name);
					targetParty.SetCustomName(textObject);
				}
				this.HandleOriginalLeader(leaderHero);
				TKLog.Instance.Debug(string.Format("{0} 已成为 {1} 的新领袖", hero.Name, targetParty.Name));
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error("分配领袖失败: " + ex.Message);
			}
		}

		// Token: 0x06000D0C RID: 3340 RVA: 0x00075D94 File Offset: 0x00073F94
		private void HandleOriginalLeader(Hero originalLeader)
		{
			bool flag = originalLeader == null;
			if (!flag)
			{
				bool flag2 = !originalLeader.IsActive;
				if (!flag2)
				{
					Clan clan = originalLeader.Clan;
					Settlement settlement = ((clan != null) ? clan.HomeSettlement : null) ?? originalLeader.HomeSettlement;
					bool flag3 = settlement != null;
					if (flag3)
					{
						originalLeader.StayingInSettlement = settlement;
					}
				}
			}
		}

		// Token: 0x06000D0D RID: 3341 RVA: 0x00075DEC File Offset: 0x00073FEC
		private void OnHourlyTick()
		{
			bool flag = !MobileParty.MainParty.IsActive && this.EnrollParty != null && MobileParty.MainParty.MapEvent == null;
			if (flag)
			{
				float num = MobileParty.MainParty.HealingRateForHeroes / 24f;
				float num2 = MobileParty.MainParty.HealingRateForRegulars / 24f;
				this.heroHealingNum += num;
				this.regularsReviveNum += num2;
				bool flag2 = this.heroHealingNum >= 1f;
				if (flag2)
				{
					this.HealHeroes(this.heroHealingNum);
				}
				else
				{
					bool flag3 = this.heroHealingNum <= -1f;
					if (flag3)
					{
						this.ReduceHpHeroes(this.heroHealingNum);
					}
				}
				bool flag4 = this.regularsReviveNum >= 1f;
				if (flag4)
				{
					this.HealRegulars(this.regularsReviveNum);
				}
				else
				{
					bool flag5 = this.regularsReviveNum <= -1f;
					if (flag5)
					{
						this.ReduceHpRegulars(this.regularsReviveNum);
					}
				}
			}
		}

		// Token: 0x06000D0E RID: 3342 RVA: 0x00075EFC File Offset: 0x000740FC
		private void HealHeroes(float heroesHealingValue)
		{
			int num = MathF.Floor(heroesHealingValue);
			this.heroHealingNum -= (float)num;
			TroopRoster memberRoster = MobileParty.MainParty.MemberRoster;
			bool flag = memberRoster.TotalHeroes > 0;
			if (flag)
			{
				for (int i = 0; i < memberRoster.Count; i++)
				{
					Hero heroObject = memberRoster.GetCharacterAtIndex(i).HeroObject;
					bool flag2 = heroObject != null && !heroObject.IsHealthFull();
					if (flag2)
					{
						heroObject.Heal(num, true);
					}
				}
			}
			TroopRoster prisonRoster = MobileParty.MainParty.PrisonRoster;
			bool flag3 = prisonRoster.TotalHeroes > 0;
			if (flag3)
			{
				for (int j = 0; j < prisonRoster.Count; j++)
				{
					Hero heroObject2 = prisonRoster.GetCharacterAtIndex(j).HeroObject;
					bool flag4 = heroObject2 != null && !heroObject2.IsHealthFull();
					if (flag4)
					{
						heroObject2.Heal(1, false);
					}
				}
			}
		}

		// Token: 0x06000D0F RID: 3343 RVA: 0x00075FF4 File Offset: 0x000741F4
		private void ReduceHpHeroes(float heroesHealingValue)
		{
			int num = MathF.Ceiling(heroesHealingValue);
			this.heroHealingNum = -(-heroesHealingValue % 1f);
			for (int i = 0; i < MobileParty.MainParty.MemberRoster.Count; i++)
			{
				Hero heroObject = MobileParty.MainParty.MemberRoster.GetCharacterAtIndex(i).HeroObject;
				bool flag = heroObject != null && heroObject.HitPoints > 0;
				if (flag)
				{
					int num2 = MathF.Min(num, heroObject.HitPoints);
					heroObject.HitPoints += num2;
				}
			}
		}

		// Token: 0x06000D10 RID: 3344 RVA: 0x00076084 File Offset: 0x00074284
		private void HealRegulars(float regularsHealingValue)
		{
			TroopRoster memberRoster = MobileParty.MainParty.MemberRoster;
			bool flag = memberRoster.TotalWoundedRegulars == 0;
			if (flag)
			{
				this.regularsReviveNum = 0f;
			}
			else
			{
				int num = MathF.Floor(regularsHealingValue);
				this.regularsReviveNum -= (float)num;
				int num2 = 0;
				float num3 = 0f;
				int num4 = MBRandom.RandomInt(memberRoster.Count);
				int num5 = 0;
				while (num5 < memberRoster.Count && num > 0)
				{
					int num6 = (num4 + num5) % memberRoster.Count;
					CharacterObject characterAtIndex = memberRoster.GetCharacterAtIndex(num6);
					bool isRegular = characterAtIndex.IsRegular;
					if (isRegular)
					{
						int num7 = MathF.Min(num, memberRoster.GetElementWoundedNumber(num6));
						bool flag2 = num7 > 0;
						if (flag2)
						{
							memberRoster.AddToCountsAtIndex(num6, 0, -num7, 0, true);
							num -= num7;
							num2 += num7;
							num3 += (float)(characterAtIndex.Tier * num7);
						}
					}
					num5++;
				}
				bool flag3 = num2 > 0;
				if (flag3)
				{
					SkillLevelingManager.OnRegularTroopHealedWhileWaiting(MobileParty.MainParty, num2, num3 / (float)num2);
				}
			}
		}

		// Token: 0x06000D11 RID: 3345 RVA: 0x00076198 File Offset: 0x00074398
		private void ReduceHpRegulars(float regularsHealingValue)
		{
			TroopRoster memberRoster = MobileParty.MainParty.MemberRoster;
			bool flag = memberRoster.TotalRegulars - memberRoster.TotalWoundedRegulars == 0;
			if (flag)
			{
				this.regularsReviveNum = 0f;
			}
			else
			{
				int num = MathF.Floor(-regularsHealingValue);
				this.regularsReviveNum = -(-regularsHealingValue % 1f);
				int num2 = MBRandom.RandomInt(memberRoster.Count);
				int num3 = 0;
				while (num3 < memberRoster.Count && num > 0)
				{
					int num4 = (num2 + num3) % memberRoster.Count;
					bool isRegular = memberRoster.GetCharacterAtIndex(num4).IsRegular;
					if (isRegular)
					{
						int num5 = MathF.Min(memberRoster.GetElementNumber(num4) - memberRoster.GetElementWoundedNumber(num4), num);
						bool flag2 = num5 > 0;
						if (flag2)
						{
							memberRoster.AddToCountsAtIndex(num4, 0, num5, 0, true);
							num -= num5;
						}
					}
					num3++;
				}
			}
		}

		// Token: 0x06000D12 RID: 3346 RVA: 0x00076278 File Offset: 0x00074478
		private void OnHeroPrisonerTaken(PartyBase capturer, Hero prisoner)
		{
			bool flag = prisoner == Hero.MainHero;
			if (flag)
			{
				this.PauseFollowPartySession(false);
				this.FlagPlayerWith(EnrollPartyConstants.PLAYER_TAKEN_PRISONER);
				this.IsInBattle = false;
			}
		}

		// Token: 0x06000D13 RID: 3347 RVA: 0x000762B0 File Offset: 0x000744B0
		private void OnClanChangedKingdom(Clan clan, Kingdom oldKingdom, Kingdom newKingdom, ChangeKingdomAction.ChangeKingdomActionDetail actionDetail, bool showNotification = true)
		{
			bool flag = clan == Clan.PlayerClan && newKingdom == null;
			if (flag)
			{
				HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
				OfficialPosition officialPosition = (heroActiveOfficialPosition != null) ? heroActiveOfficialPosition.GetHeroMilitaryOP() : null;
				bool flag2 = officialPosition == null;
				if (!flag2)
				{
					bool flag3 = officialPosition.IsLowLevelMilitaryOP();
					if (flag3)
					{
						int merit = heroActiveOfficialPosition.Merit;
						int num = merit * 10;
						bool flag4 = merit > 0;
						if (flag4)
						{
							ConversationHelper.UpdatePlayerMeetWithPartyKeyCharacters(TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty());
							MBInformationManager.AddQuickInformation(new TextObject(string.Format("久在军旅，此次离去，军中赠与钱<img src=\"General\\Icons\\Coin@2x\" extend=\"8\">{0}以为资费。", num), null), 200, TKCampaign.Current.PlayerCampSystem.EnrollPartyJunXuGuan, "");
						}
						heroActiveOfficialPosition.Merit = 0;
						GiveGoldAction.ApplyBetweenCharacters(null, Hero.MainHero, num, false);
					}
					TKCampaign.Current.OfficialPositionSystem.SetSingleHeroOfficialPositionInActive(Hero.MainHero, heroActiveOfficialPosition.Force);
					TKCampaign.Current.OfficialPositionSystem.HeroJoinForce(Hero.MainHero, OfficialPositionConstants.BelongToNoForce.ToString());
					this.PlayerChangeEnrolledParty(null, true);
					bool flag5 = PlayerEncounter.Current != null;
					if (flag5)
					{
						PlayerEncounter.Finish(true);
					}
					while (Campaign.Current.CurrentMenuContext != null)
					{
						GameMenu.ExitToLast();
					}
					MapState mapState = Game.Current.GameStateManager.ActiveState.Predecessor as MapState;
					bool flag6 = mapState != null && mapState.MenuContext != null;
					if (flag6)
					{
						mapState.ExitMenuMode();
					}
				}
			}
		}

		// Token: 0x06000D14 RID: 3348 RVA: 0x00076444 File Offset: 0x00074644
		private void MobilePartyDestroyed(MobileParty mobileParty, PartyBase destroyerParty)
		{
			Hero belongingPartyLeader = this.BelongingPartyLeader;
			bool flag = belongingPartyLeader != null && mobileParty.Owner == belongingPartyLeader;
			if (flag)
			{
				bool isAlive = belongingPartyLeader.IsAlive;
				if (isAlive)
				{
					bool flag2 = belongingPartyLeader.PartyBelongedTo != null;
					if (!flag2)
					{
						this.FlagPlayerWith(EnrollPartyConstants.PLAYER_CAN_ENROLL_TO_OTHER_GENERAL);
						this.FlagPlayerWith(EnrollPartyConstants.PLAYER_TO_WAIT_FOR_BELONGING_PARTY_REJOIN);
						TKCampaign.Current.JunSiMa.RevokePlayerVacation();
					}
				}
				else
				{
					this.FlagPlayerWith(EnrollPartyConstants.PLAYER_CAN_ENROLL_TO_OTHER_GENERAL);
					TKCampaign.Current.JunSiMa.RevokePlayerVacation();
				}
			}
		}

		// Token: 0x06000D15 RID: 3349 RVA: 0x000764D5 File Offset: 0x000746D5
		private void ConversationEnded(IEnumerable<CharacterObject> conversationCharacters)
		{
			this.RemoveFlagPlayerWith(EnrollPartyConstants.PLAYER_TALKING_WITH_JUNSIMA);
			this.RemoveFlagPlayerWith(EnrollPartyConstants.PLAYER_TALKING_WITH_JUNXUGUAN);
		}

		// Token: 0x06000D16 RID: 3350 RVA: 0x000764F0 File Offset: 0x000746F0
		public void PauseFollowPartySession_NoRemoveFlags(bool forcePlayerPartyActive)
		{
			bool flag = this.EnrollParty != null;
			if (flag)
			{
				this.PartyToFollow = null;
				if (forcePlayerPartyActive)
				{
					EnrollPartyAction.Revoke();
				}
			}
		}

		// Token: 0x06000D17 RID: 3351 RVA: 0x00076524 File Offset: 0x00074724
		public void PauseFollowPartySession(bool forcePlayerPartyActive)
		{
			bool flag = this.EnrollParty != null;
			if (flag)
			{
				this.playerCarriedFlags = 0UL;
				this.PartyToFollow = null;
				if (forcePlayerPartyActive)
				{
					EnrollPartyAction.Revoke();
				}
			}
		}

		// Token: 0x06000D18 RID: 3352 RVA: 0x00076560 File Offset: 0x00074760
		public bool IsPlayerFlaggedWith(ulong targetEnrollFlag)
		{
			return (this.playerCarriedFlags & targetEnrollFlag) == targetEnrollFlag;
		}

		// Token: 0x06000D19 RID: 3353 RVA: 0x0007657D File Offset: 0x0007477D
		public void FlagPlayerWith(ulong targetEnrollFlag)
		{
			this.playerCarriedFlags |= targetEnrollFlag;
		}

		// Token: 0x06000D1A RID: 3354 RVA: 0x0007658E File Offset: 0x0007478E
		public void RemoveFlagPlayerWith(ulong targetEnrollFlag)
		{
			this.playerCarriedFlags &= ~targetEnrollFlag;
		}

		// Token: 0x06000D1B RID: 3355 RVA: 0x000765A0 File Offset: 0x000747A0
		public void RemoveFlagPlayerWithAllOngoingFlags()
		{
			this.RemoveFlagPlayerWith(EnrollPartyConstants.PLAYER_DOING_HUNTER);
			this.RemoveFlagPlayerWith(EnrollPartyConstants.PLAYER_DOING_SENTRY);
			this.RemoveFlagPlayerWith(EnrollPartyConstants.PLAYER_DOING_CAMP_TRAINING);
			this.RemoveFlagPlayerWith(EnrollPartyConstants.PLAYER_REPAIRING_WEAPON_ARMOR);
		}

		// Token: 0x06000D1C RID: 3356 RVA: 0x000765D4 File Offset: 0x000747D4
		public bool IsPlayerLeadingOwnArmy()
		{
			return this.PartyToFollow == null;
		}

		// Token: 0x06000D1D RID: 3357 RVA: 0x000765F8 File Offset: 0x000747F8
		public bool HasPlayerCompletedEnrollParty()
		{
			return this.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_COMPLETE_ENROLL);
		}

		// Token: 0x06000D1E RID: 3358 RVA: 0x00076618 File Offset: 0x00074818
		public void PlayerChangeEnrolledParty(PartyBase newEnrollParty = null, bool toFollowNewEnrollParty = true)
		{
			bool flag = this.EnrollParty != null;
			if (flag)
			{
				this.AddPlayerEnrollmentRecord(this.EnrollParty, this._enrollPartyGeneral);
			}
			this.EnrollParty = newEnrollParty;
			this.EnrollTotalDay = 0;
			bool flag2 = newEnrollParty != null;
			if (flag2)
			{
				this._enrollPartyGeneral = newEnrollParty.LeaderHero;
				HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(Hero.MainHero);
				bool flag3 = heroActiveOfficialPosition != null;
				if (flag3)
				{
					heroActiveOfficialPosition.GovernedByHero = newEnrollParty.LeaderHero;
				}
				TKCampaign.Current.OfficialPositionSystem.junXuGuanItemRosterManager.InitializeItemRoster();
				if (toFollowNewEnrollParty)
				{
					this.PartyToFollow = newEnrollParty;
					EnrollPartyAction.Apply(newEnrollParty);
				}
			}
			else
			{
				this._enrollPartyGeneral = null;
				this.PartyToFollow = null;
				EnrollPartyAction.Revoke();
			}
		}

		// Token: 0x06000D1F RID: 3359 RVA: 0x000766DC File Offset: 0x000748DC
		private void AddPlayerEnrollmentRecord(PartyBase partyToRecord, Hero generalToRecord)
		{
			bool flag = partyToRecord != null;
			if (flag)
			{
				bool flag2 = this.prevEnrolledParties == null;
				if (flag2)
				{
					this.prevEnrolledParties = new PartyBase[]
					{
						partyToRecord
					};
				}
				else
				{
					foreach (PartyBase partyBase in this.prevEnrolledParties)
					{
						bool flag3 = partyBase == partyToRecord;
						if (flag3)
						{
							return;
						}
					}
					PartyBase[] array2 = this.prevEnrolledParties;
					this.prevEnrolledParties = new PartyBase[array2.Length + 1];
					array2.CopyTo(this.prevEnrolledParties, 0);
					this.prevEnrolledParties[array2.Length] = partyToRecord;
				}
				TKLog.Official.Debug(string.Format("【從軍隊伍記錄】：{0} 隊伍被加入記錄。", partyToRecord.Name));
			}
			bool flag4 = generalToRecord != null;
			if (flag4)
			{
				bool flag5 = this.prevEnrolledPartiesLeaders == null;
				if (flag5)
				{
					this.prevEnrolledPartiesLeaders = new Hero[]
					{
						partyToRecord.LeaderHero
					};
				}
				else
				{
					foreach (Hero hero in this.prevEnrolledPartiesLeaders)
					{
						bool flag6 = hero == generalToRecord;
						if (flag6)
						{
							return;
						}
					}
					Hero[] array4 = this.prevEnrolledPartiesLeaders;
					this.prevEnrolledPartiesLeaders = new Hero[array4.Length + 1];
					array4.CopyTo(this.prevEnrolledPartiesLeaders, 0);
					this.prevEnrolledPartiesLeaders[array4.Length] = generalToRecord;
				}
				TKLog.Official.Debug(string.Format("【從軍所屬將軍記錄】：{0} 將軍被加入記錄。", partyToRecord.Name));
			}
		}

		// Token: 0x06000D20 RID: 3360 RVA: 0x00076854 File Offset: 0x00074A54
		public PartyBase GetPlayerCurrentEnrolledParty()
		{
			bool flag = this.EnrollParty != null;
			PartyBase result;
			if (flag)
			{
				result = this.EnrollParty;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06000D21 RID: 3361 RVA: 0x00076880 File Offset: 0x00074A80
		public Hero BelongingPartyLeader
		{
			get
			{
				return this._enrollPartyGeneral;
			}
		}

		// Token: 0x06000D22 RID: 3362 RVA: 0x00076898 File Offset: 0x00074A98
		public PartyBase GetPlayerLatestEnrolledParty()
		{
			bool flag = this.GetPlayerCurrentEnrolledParty() != null;
			PartyBase result;
			if (flag)
			{
				result = this.GetPlayerCurrentEnrolledParty();
			}
			else
			{
				bool flag2 = this.prevEnrolledParties != null;
				if (flag2)
				{
					result = this.prevEnrolledParties.Last<PartyBase>();
				}
				else
				{
					result = null;
				}
			}
			return result;
		}

		// Token: 0x06000D23 RID: 3363 RVA: 0x000768DC File Offset: 0x00074ADC
		public Hero GetPlayerLatestEnrolledPartyLeader()
		{
			bool flag = this.BelongingPartyLeader != null;
			Hero result;
			if (flag)
			{
				result = this.BelongingPartyLeader;
			}
			else
			{
				Hero[] array = this.prevEnrolledPartiesLeaders;
				bool flag2 = array != null && array.Length > 0;
				if (flag2)
				{
					result = this.prevEnrolledPartiesLeaders.Last<Hero>();
				}
				else
				{
					result = null;
				}
			}
			return result;
		}

		// Token: 0x06000D24 RID: 3364 RVA: 0x0007692C File Offset: 0x00074B2C
		public void AddOfficialPositionToPlayerHistory(OfficialPosition officialPosition)
		{
			bool flag = this.allOPsPlayerOwned == null;
			if (flag)
			{
				this.allOPsPlayerOwned = new OfficialPosition[]
				{
					officialPosition
				};
			}
			else
			{
				OfficialPosition[] array = this.allOPsPlayerOwned.ToArray<OfficialPosition>();
				this.allOPsPlayerOwned = new OfficialPosition[this.allOPsPlayerOwned.Length + 1];
				Array.Copy(array, this.allOPsPlayerOwned, array.Length);
				this.allOPsPlayerOwned[this.allOPsPlayerOwned.Length - 1] = officialPosition;
			}
		}

		// Token: 0x06000D25 RID: 3365 RVA: 0x000769A0 File Offset: 0x00074BA0
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<PartyBase>("OfficialPositionEnrollParty_enrollParty", ref this.EnrollParty);
			dataStore.SyncData<Hero>("OfficialPositionEnrollParty_enrollPartyGeneral", ref this._enrollPartyGeneral);
			dataStore.SyncData<PartyBase>("OfficialPositionEnrollParty_PartyToFollow", ref this.PartyToFollow);
			dataStore.SyncData<PartyBase>("OfficialPositionEnrollParty_CurrentEncounteredParty", ref this.CurrentEncounteredParty);
			dataStore.SyncData<bool>("OfficialPositionEnrollParty_HasPlayerBeenPromotedOnce", ref this.HasPlayerBeenPromotedOnce);
			dataStore.SyncData<bool>("OfficialPositionEnrollParty_IsInBattle", ref this.IsInBattle);
			dataStore.SyncData<int>("OfficialPositionEnrollParty_EnrollTotalDay", ref this.EnrollTotalDay);
			dataStore.SyncData<ulong>("OfficialPositionEnrollParty_playerCarriedFlags", ref this.playerCarriedFlags);
			dataStore.SyncData<OfficialPosition[]>("OfficialPositionEnrollParty_allOPsPlayerOwned", ref this.allOPsPlayerOwned);
			dataStore.SyncData<PartyBase[]>("OfficialPositionEnrollParty_prevEnrolledParties", ref this.prevEnrolledParties);
			dataStore.SyncData<Hero[]>("OfficialPositionEnrollParty_prevEnrolledPartiesLeaders", ref this.prevEnrolledPartiesLeaders);
		}

		// Token: 0x0400061F RID: 1567
		private float heroHealingNum;

		// Token: 0x04000620 RID: 1568
		private float regularsReviveNum;

		// Token: 0x04000621 RID: 1569
		public PartyBase EnrollParty;

		// Token: 0x04000622 RID: 1570
		private Hero _enrollPartyGeneral;

		// Token: 0x04000623 RID: 1571
		public PartyBase PartyToFollow;

		// Token: 0x04000624 RID: 1572
		public PartyBase CurrentEncounteredParty;

		// Token: 0x04000625 RID: 1573
		public CharacterObject EnrollPartyJunSiMa;

		// Token: 0x04000626 RID: 1574
		public CharacterObject EnrollPartyJunXuGuan;

		// Token: 0x04000627 RID: 1575
		public bool HasPlayerBeenPromotedOnce;

		// Token: 0x04000628 RID: 1576
		public bool IsInBattle;

		// Token: 0x04000629 RID: 1577
		public int EnrollTotalDay;

		// Token: 0x0400062A RID: 1578
		public bool IsDoingRetirement;

		// Token: 0x0400062B RID: 1579
		private ulong playerCarriedFlags;

		// Token: 0x0400062C RID: 1580
		private OfficialPosition[] allOPsPlayerOwned;

		// Token: 0x0400062D RID: 1581
		private PartyBase[] prevEnrolledParties;

		// Token: 0x0400062E RID: 1582
		private Hero[] prevEnrolledPartiesLeaders;

		// Token: 0x0400062F RID: 1583
		public PlayerEnrollPartyType PlayerEnrollPartyType;
	}
}

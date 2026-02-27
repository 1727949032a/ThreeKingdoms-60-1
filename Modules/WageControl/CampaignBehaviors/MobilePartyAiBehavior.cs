using System;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.WageControl.CampaignBehaviors
{
	// Token: 0x02000046 RID: 70
	public class MobilePartyAiBehavior : CampaignBehaviorBase
	{
		// Token: 0x060000F3 RID: 243 RVA: 0x00011A40 File Offset: 0x0000FC40
		public override void RegisterEvents()
		{
			CampaignEvents.OnNewGameCreatedPartialFollowUpEndEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreated));
			CampaignEvents.OnGameLoadedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnGameLoaded));
			CampaignEvents.AiHourlyTickEvent.AddNonSerializedListener(this, new Action<MobileParty, PartyThinkParams>(this.AiHourlyTickEvent));
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00011A98 File Offset: 0x0000FC98
		private void AiHourlyTickEvent(MobileParty mobileParty, PartyThinkParams partyThinkParams)
		{
			bool flag = MobilePartyAiBehavior.IsPartyStuck(mobileParty);
			if (flag)
			{
				MobilePartyAiBehavior.ResetPartyAi(mobileParty);
				TKLog.Instance.Debug(string.Format("修复了卡死的部队: {0}", mobileParty.Name));
			}
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00011AD4 File Offset: 0x0000FCD4
		private void OnMapEventEnded(MapEvent mapEvent)
		{
			try
			{
				foreach (PartyBase partyBase in mapEvent.InvolvedParties)
				{
					bool flag = partyBase.MobileParty != null;
					if (flag)
					{
						bool flag2 = MobilePartyAiBehavior.IsPartyStuck(partyBase.MobileParty);
						if (flag2)
						{
							MobilePartyAiBehavior.ResetPartyAi(partyBase.MobileParty);
							TKLog.Instance.Debug(string.Format("[MobilePartyAiBehavior]修复了卡死的部队: {0}", partyBase.Name));
						}
					}
				}
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error("清理部队名册时发生异常: " + ex.Message);
			}
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00011B98 File Offset: 0x0000FD98
		private void OnDailyTickEvent()
		{
			foreach (MobileParty mobileParty in MobileParty.All)
			{
				bool flag = MobilePartyAiBehavior.IsPartyStuck(mobileParty);
				if (flag)
				{
					MobilePartyAiBehavior.ResetPartyAi(mobileParty);
					TKLog.Instance.Debug(string.Format("修复了卡死的部队: {0}", mobileParty.Name));
				}
			}
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00011C18 File Offset: 0x0000FE18
		private void OnQuarterDailyPartyTick(MobileParty mobileParty)
		{
			bool flag = ((mobileParty != null) ? mobileParty.MemberRoster : null) == null;
			if (!flag)
			{
				bool flag2 = MobilePartyAiBehavior.IsPartyStuck(mobileParty);
				if (flag2)
				{
					MobilePartyAiBehavior.ResetPartyAi(mobileParty);
					TKLog.Instance.Debug(string.Format("修复了卡死的部队: {0}", mobileParty.Name));
				}
			}
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00011C6C File Offset: 0x0000FE6C
		private static bool IsPartyStuck(MobileParty party)
		{
			bool flag = party.MapEvent != null;
			bool result;
			if (flag)
			{
				bool flag2 = party.MapEvent.IsFinished || !party.MapEvent.InvolvedParties.Any((PartyBase p) => p.MapFaction.IsAtWarWith(party.MapFaction));
				result = flag2;
			}
			else
			{
				AiBehavior defaultBehavior = party.DefaultBehavior;
				bool flag3 = defaultBehavior - 3 <= 2;
				bool flag4 = flag3;
				if (flag4)
				{
					bool flag5 = party.TargetSettlement != null && !party.MapFaction.IsAtWarWith(party.TargetSettlement.MapFaction);
					if (flag5)
					{
						return true;
					}
				}
				result = false;
			}
			return result;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00011D4C File Offset: 0x0000FF4C
		private static void ResetPartyAi(MobileParty party)
		{
			bool flag = party == null;
			if (!flag)
			{
				bool flag2 = party.BesiegerCamp != null;
				if (flag2)
				{
					party.BesiegerCamp = null;
				}
				bool flag3 = party.MapEvent != null && (party.MapEvent.IsFinished || !party.MapEvent.InvolvedParties.Any((PartyBase p) => p.MapFaction.IsAtWarWith(party.MapFaction)));
				if (flag3)
				{
					party.MapEventSide = null;
				}
				party.Ai.SetMoveModeHold();
				party.Ai.RethinkAtNextHourlyTick = true;
				bool flag4 = party.Army != null && party.Army.LeaderParty == party;
				if (flag4)
				{
					DisbandArmyAction.ApplyByUnknownReason(party.Army);
				}
				party.Party.SetVisualAsDirty();
			}
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00011E6B File Offset: 0x0001006B
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00011E6E File Offset: 0x0001006E
		private void OnNewGameCreated(CampaignGameStarter obj)
		{
			MobilePartyUtils.CleanupAllPartyRosters();
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00011E77 File Offset: 0x00010077
		private void OnGameLoaded(CampaignGameStarter starter)
		{
			MobilePartyUtils.CleanupAllPartyRosters();
		}
	}
}

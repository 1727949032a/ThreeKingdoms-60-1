using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.Issues.Rewards;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Helpers;

namespace YiGu.ThreeKingdoms.Modules.Issues
{
	// Token: 0x020001ED RID: 493
	public class TKIssueManager : CampaignBehaviorBase
	{
		// Token: 0x06000FB7 RID: 4023 RVA: 0x0009B4C6 File Offset: 0x000996C6
		public override void RegisterEvents()
		{
			CampaignEvents.OnQuarterDailyPartyTick.AddNonSerializedListener(this, new Action<MobileParty>(this.OnQuarterDailyPartyTick));
			CampaignEvents.ConversationEnded.AddNonSerializedListener(this, new Action<IEnumerable<CharacterObject>>(this.OnConversationEnded));
		}

		// Token: 0x06000FB8 RID: 4024 RVA: 0x0009B4FC File Offset: 0x000996FC
		private void OnQuarterDailyPartyTick(MobileParty mobileParty)
		{
			bool flag = this.QuestRewardQueue.Count > 0;
			if (flag)
			{
				TKQuestReward tkquestReward = this.QuestRewardQueue.First<TKQuestReward>();
				bool flag2 = tkquestReward != null && mobileParty.Party == tkquestReward.FromParty && tkquestReward.CanTrigger() && tkquestReward.FromParty == TKCampaign.Current.PlayerCampSystem.PartyToFollow;
				if (flag2)
				{
					this.questRewardDialogFlow = DialogFlow.CreateDialogFlow("start", 100);
					bool flag3 = tkquestReward.TryToGenerateQuestRewardDialogWith(this.questRewardDialogFlow);
					if (flag3)
					{
						Campaign.Current.ConversationManager.AddDialogFlow(this.questRewardDialogFlow, this);
						ConversationHelper.MeetSomeoneOfTheTargetParty(mobileParty.Party, tkquestReward.FromOfficer);
					}
					this.QuestRewardQueue.Dequeue();
				}
			}
		}

		// Token: 0x06000FB9 RID: 4025 RVA: 0x0009B5BF File Offset: 0x000997BF
		private void OnConversationEnded(IEnumerable<CharacterObject> characterTalkedTo)
		{
			Campaign.Current.ConversationManager.RemoveRelatedLines(this);
		}

		// Token: 0x06000FBA RID: 4026 RVA: 0x0009B5D3 File Offset: 0x000997D3
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<int>("TKQuestBase_StringIdIndex", ref TKQuestBase.NextQuestIndex);
			dataStore.SyncData<Queue<TKQuestReward>>("TKQuestBase_QuestRewardQueue", ref this.QuestRewardQueue);
		}

		// Token: 0x0400073B RID: 1851
		public Queue<TKQuestReward> QuestRewardQueue = new Queue<TKQuestReward>();

		// Token: 0x0400073C RID: 1852
		private DialogFlow questRewardDialogFlow;
	}
}

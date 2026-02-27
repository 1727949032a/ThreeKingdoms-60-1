using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Inventory;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.JunXuGuan;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.Issues.Rewards
{
	// Token: 0x020001F2 RID: 498
	public class TKQuestReward
	{
		// Token: 0x06000FE9 RID: 4073 RVA: 0x0009BA51 File Offset: 0x00099C51
		public TKQuestReward()
		{
			this.ItemsToReward = new ItemRoster();
			this.TroopToReward = new List<TroopRosterElement>();
			this.EarliestTriggerTime = CampaignTime.Never;
			this.FromParty = null;
			this.FromOfficer = PartyOfficer.None;
			this.Quest = null;
		}

		// Token: 0x06000FEA RID: 4074 RVA: 0x0009BA91 File Offset: 0x00099C91
		public TKQuestReward(ItemRoster itemsToReward, List<TroopRosterElement> troopReward, CampaignTime earliestTriggerTime, PartyBase getRewardFromParty, PartyOfficer getRewardFromPartyOfficer, TKQuestBase quest)
		{
			this.ItemsToReward = itemsToReward;
			this.TroopToReward = troopReward;
			this.EarliestTriggerTime = earliestTriggerTime;
			this.FromParty = getRewardFromParty;
			this.FromOfficer = getRewardFromPartyOfficer;
			this.Quest = quest;
		}

		// Token: 0x06000FEB RID: 4075 RVA: 0x0009BAC8 File Offset: 0x00099CC8
		public virtual bool CanTrigger()
		{
			return this.EarliestTriggerTime.IsPast;
		}

		// Token: 0x06000FEC RID: 4076 RVA: 0x0009BAE8 File Offset: 0x00099CE8
		public virtual bool TryToGenerateQuestRewardDialogWith(DialogFlow dialogFlow)
		{
			bool flag = this.Quest == null;
			return !flag && this.Quest.TryToGenerateQuestRewardDialogWith(this, this.FromOfficer, dialogFlow);
		}

		// Token: 0x06000FED RID: 4077 RVA: 0x0009BB20 File Offset: 0x00099D20
		public virtual void GiverReward()
		{
			bool flag = this.ItemsToReward != null;
			if (flag)
			{
				InventoryManager.OpenScreenAsReceiveItems(JunXuGuanHelper.GetEnrollOrPromoteWeaponsArmorSet(), new TextObject("领取晉升賞賜", null), null);
			}
		}

		// Token: 0x04000757 RID: 1879
		[SaveableField(1)]
		public ItemRoster ItemsToReward;

		// Token: 0x04000758 RID: 1880
		[SaveableField(2)]
		public List<TroopRosterElement> TroopToReward;

		// Token: 0x04000759 RID: 1881
		[SaveableField(3)]
		public CampaignTime EarliestTriggerTime;

		// Token: 0x0400075A RID: 1882
		[SaveableField(4)]
		public PartyBase FromParty;

		// Token: 0x0400075B RID: 1883
		[SaveableField(5)]
		public PartyOfficer FromOfficer;

		// Token: 0x0400075C RID: 1884
		[SaveableField(6)]
		public TKQuestBase Quest;
	}
}

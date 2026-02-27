using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using YiGu.ThreeKingdoms.Modules.Issues.HighAuthorityIssue;
using YiGu.ThreeKingdoms.Modules.Issues.HighAuthorityIssue.Quests.PlayerPromotion;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors
{
	// Token: 0x020001B1 RID: 433
	public class OfficialPositionDuDuBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000CFE RID: 3326 RVA: 0x00075952 File Offset: 0x00073B52
		public OfficialPositionDuDuBehavior()
		{
			this.dudu2SettlementDict = new Dictionary<Hero, Settlement>();
		}

		// Token: 0x06000CFF RID: 3327 RVA: 0x00075967 File Offset: 0x00073B67
		public override void RegisterEvents()
		{
			TKHighAuthorityIssueManager.QuestSealed.AddNonSerializedListener(this, new Action<TKHighAuthorityQuestBase>(this.OnQuestSealed));
		}

		// Token: 0x06000D00 RID: 3328 RVA: 0x00075982 File Offset: 0x00073B82
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<Hero, Settlement>>(base.GetType().Name + "_dudu2SettlementDict", ref this.dudu2SettlementDict);
		}

		// Token: 0x06000D01 RID: 3329 RVA: 0x000759A7 File Offset: 0x00073BA7
		public void UnDuDuSettlement(Hero dudu, Settlement settlementToBeGoverned)
		{
			this.dudu2SettlementDict.Remove(dudu);
		}

		// Token: 0x06000D02 RID: 3330 RVA: 0x000759B8 File Offset: 0x00073BB8
		public bool TryDuDuSettlement(Hero dudu, Settlement settlementToBeGoverned)
		{
			bool flag = dudu == null || settlementToBeGoverned == null;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool flag2 = this.dudu2SettlementDict.ContainsValue(settlementToBeGoverned);
				if (flag2)
				{
					TKLog.Official.Debug(string.Format("將城池{0}納入{1}的都督範圍失敗。Reason=Settlement already governed.", settlementToBeGoverned.Name, dudu.Name));
					result = false;
				}
				else
				{
					bool flag3 = this.dudu2SettlementDict.ContainsKey(dudu);
					if (flag3)
					{
						TKLog.Official.Debug(string.Format("將城池{0}納入{1}的管轄範圍後，城池{2}會被移除出該NPC的管轄範圍。", settlementToBeGoverned.Name, dudu.Name, this.dudu2SettlementDict[dudu].Name));
					}
					this.dudu2SettlementDict[dudu] = settlementToBeGoverned;
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06000D03 RID: 3331 RVA: 0x00075A68 File Offset: 0x00073C68
		public Settlement GetGovernSettlement(Hero hero)
		{
			bool flag = this.dudu2SettlementDict.ContainsKey(hero);
			Settlement result;
			if (flag)
			{
				result = this.dudu2SettlementDict[hero];
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x00075A9C File Offset: 0x00073C9C
		private void OnQuestSealed(TKHighAuthorityQuestBase tkQuestBase)
		{
			bool flag = tkQuestBase == this.currentActivePlayerPromotionQuest;
			if (flag)
			{
				this.currentActivePlayerPromotionQuest = null;
			}
		}

		// Token: 0x04000615 RID: 1557
		private Dictionary<Hero, Settlement> dudu2SettlementDict;

		// Token: 0x04000616 RID: 1558
		private PlayerPromotionQuestBase currentActivePlayerPromotionQuest;
	}
}

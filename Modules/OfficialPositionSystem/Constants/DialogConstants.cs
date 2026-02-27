using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Localization;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants
{
	// Token: 0x020001A5 RID: 421
	public static class DialogConstants
	{
		// Token: 0x06000C43 RID: 3139 RVA: 0x0006F584 File Offset: 0x0006D784
		public static TextObject NewOrderBody(Hero orderFromNpc)
		{
			TextObject textObject = new TextObject("{=MilitaryOrder_Body}{" + DialogConstants.NpcTitle + "}有召，可速往复命。", null);
			TextObject heroSGTitle = OfficialPositionUtilities.GetHeroSGTitle(orderFromNpc);
			textObject.SetTextVariable(DialogConstants.NpcTitle, heroSGTitle);
			return textObject;
		}

		// Token: 0x0400058B RID: 1419
		public static readonly string GeneralNameWithTitle = "GENERAL_NAME_WITH_TITLE";

		// Token: 0x0400058C RID: 1420
		public static readonly string NpcTitle = "NPC_TITLE";

		// Token: 0x0400058D RID: 1421
		public static readonly string QuestGiverWithTitle = "QUEST_GIVER_WITH_TITLE";

		// Token: 0x0400058E RID: 1422
		public static readonly string QuestReportToOnlyTitle = "REPORT_TO_GENERAL_ONLY_TITLE";

		// Token: 0x0400058F RID: 1423
		public static readonly string QuestReportToWithTitle = "REPORT_TO_GENERAL_WITH_TITLE";

		// Token: 0x04000590 RID: 1424
		public static readonly string QuestDiscussWithOnlyTitle = "DISCUSS_WITH_GENERAL_ONLY_TITLE";

		// Token: 0x04000591 RID: 1425
		public static readonly string QuestDiscussWithWithTitle = "DISCUSS_WITH_GENERAL_WITH_TITLE";

		// Token: 0x04000592 RID: 1426
		public static readonly string PromoteToOP = "PROMOTE_TO_OP";

		// Token: 0x04000593 RID: 1427
		public static readonly string SingleEnemyForce = "SINGLE_ENEMY_FORCE";

		// Token: 0x04000594 RID: 1428
		public static readonly string IssueTitle = "ISSUE_TITLE";

		// Token: 0x04000595 RID: 1429
		public static readonly string PlayerName = "PLAYER_NAME";

		// Token: 0x04000596 RID: 1430
		public static readonly string PlayerOP = "PLAYER_OP";

		// Token: 0x04000597 RID: 1431
		public static readonly string PlayerNameWithOP = "PLAYER_NAME_WITH_OP";

		// Token: 0x04000598 RID: 1432
		public static readonly string QuestTitle = "QUEST_TILLE";

		// Token: 0x04000599 RID: 1433
		public static readonly string CurrentIndex = "INDEX";

		// Token: 0x0400059A RID: 1434
		public static readonly string TotalCount = "TOTAL_COUNT";

		// Token: 0x0400059B RID: 1435
		public static readonly string MoneyReward = "MONEY_REWARD";

		// Token: 0x0400059C RID: 1436
		public static readonly string SettlementGrant = "SETTLEMENT_GRANT";

		// Token: 0x0400059D RID: 1437
		public static readonly TextObject NewOrderTitle = new TextObject("{=MilitaryOrder_Title}有军令至", null);

		// Token: 0x0400059E RID: 1438
		public static readonly TextObject NewOrderAffirmative = new TextObject("{=MilitaryOrder_Affirmative}诺", null);

		// Token: 0x0400059F RID: 1439
		public static readonly TextObject QuestContextChangeTitle = new TextObject("{=MilitaryOrder_SituationChanged_Title}情势有变", null);

		// Token: 0x040005A0 RID: 1440
		public static readonly TextObject QuestContextChangeAffirmative = new TextObject("{=MilitaryOrder_SituationChanged_Affirmative}我已知晓", null);
	}
}

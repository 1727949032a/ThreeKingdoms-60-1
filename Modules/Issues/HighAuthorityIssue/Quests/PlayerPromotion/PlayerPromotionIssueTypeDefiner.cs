using System;
using TaleWorlds.SaveSystem;
using YiGu.ThreeKingdoms.Modules.Issues.HighAuthorityIssue.Quests.PlayerPromotion.Political;

namespace YiGu.ThreeKingdoms.Modules.Issues.HighAuthorityIssue.Quests.PlayerPromotion
{
	// Token: 0x020001FD RID: 509
	public class PlayerPromotionIssueTypeDefiner : SaveableTypeDefiner
	{
		// Token: 0x06001070 RID: 4208 RVA: 0x000A0097 File Offset: 0x0009E297
		public PlayerPromotionIssueTypeDefiner() : base(20230326)
		{
		}

		// Token: 0x06001071 RID: 4209 RVA: 0x000A00A6 File Offset: 0x0009E2A6
		protected override void DefineEnumTypes()
		{
			base.AddEnumDefinition(typeof(PromotionType), 1, null);
		}

		// Token: 0x06001072 RID: 4210 RVA: 0x000A00BC File Offset: 0x0009E2BC
		protected override void DefineClassTypes()
		{
			base.AddClassDefinition(typeof(PlayerPromotionQuestBase), 2, null);
			base.AddClassDefinition(typeof(SoldierPromotedToXiaoWeiByGeneralQuest), 3, null);
			base.AddClassDefinition(typeof(SoliderPromotedToXiaoWeiByDuDuOrZhuGongQuest), 4, null);
			base.AddClassDefinition(typeof(XiaoWeiPromotedToGeneralByDuDuQuest), 5, null);
			base.AddClassDefinition(typeof(XiaoWeiPromotedToGeneralByZhuGongQuest), 6, null);
			base.AddClassDefinition(typeof(TaiShouPromotionQuest), 7, null);
		}
	}
}

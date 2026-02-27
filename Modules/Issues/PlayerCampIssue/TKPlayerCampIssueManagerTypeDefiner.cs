using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.SaveSystem;
using YiGu.ThreeKingdoms.Modules.Issues.PlayerCampIssue.Quests.JunXuGuan;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.Issues.PlayerCampIssue
{
	// Token: 0x020001F5 RID: 501
	public class TKPlayerCampIssueManagerTypeDefiner : SaveableTypeDefiner
	{
		// Token: 0x06000FFD RID: 4093 RVA: 0x0009C244 File Offset: 0x0009A444
		public TKPlayerCampIssueManagerTypeDefiner() : base(20240331)
		{
		}

		// Token: 0x06000FFE RID: 4094 RVA: 0x0009C253 File Offset: 0x0009A453
		protected override void DefineEnumTypes()
		{
			base.AddEnumDefinition(typeof(PartyOfficer), 1, null);
		}

		// Token: 0x06000FFF RID: 4095 RVA: 0x0009C269 File Offset: 0x0009A469
		protected override void DefineClassTypes()
		{
			base.AddClassDefinition(typeof(TKPlayerCampQuestBase), 2, null);
			base.AddClassDefinition(typeof(PartyNeedArmorsWeaponsQuest), 3, null);
		}

		// Token: 0x06001000 RID: 4096 RVA: 0x0009C294 File Offset: 0x0009A494
		protected override void DefineContainerDefinitions()
		{
			base.ConstructContainerDefinition(typeof(List<TKPlayerCampQuestBase>));
			base.ConstructContainerDefinition(typeof(Dictionary<PartyOfficer, List<TKPlayerCampQuestBase>>));
			base.ConstructContainerDefinition(typeof(Dictionary<ItemObject, JournalLog>));
			base.ConstructContainerDefinition(typeof(List<ItemRosterElement>));
		}
	}
}

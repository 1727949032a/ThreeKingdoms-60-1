using System;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs2;

namespace YiGu.ThreeKingdoms.Modules.BodyGuard.UIEX
{
	// Token: 0x0200026E RID: 622
	[PrefabExtension("ClanParties", "descendant::NavigatableListPanel[@Id='RoleSelectionList']//ListPanel//TextWidget")]
	internal class ClanParties_PartyRoleSelectionList_TalkButton_PrefabExtension : PrefabExtensionInsertPatch
	{
		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x0600142E RID: 5166 RVA: 0x000BEC40 File Offset: 0x000BCE40
		public override InsertType Type
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x0600142F RID: 5167 RVA: 0x000BEC43 File Offset: 0x000BCE43
		[PrefabExtensionInsertPatch.PrefabExtensionFileNameAttribute(false)]
		public string PatchFileName
		{
			get
			{
				return "PartyRoleAssigneeSelectionTalkButton";
			}
		}
	}
}

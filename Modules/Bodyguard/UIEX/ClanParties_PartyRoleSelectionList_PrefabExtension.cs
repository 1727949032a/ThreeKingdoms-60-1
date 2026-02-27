using System;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs2;

namespace YiGu.ThreeKingdoms.Modules.BodyGuard.UIEX
{
	// Token: 0x0200026D RID: 621
	[PrefabExtension("ClanParties", "descendant::NavigatableListPanel[@Id='RoleSelectionList']")]
	internal class ClanParties_PartyRoleSelectionList_PrefabExtension : PrefabExtensionInsertPatch
	{
		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x0600142B RID: 5163 RVA: 0x000BEC2D File Offset: 0x000BCE2D
		public override InsertType Type
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x0600142C RID: 5164 RVA: 0x000BEC30 File Offset: 0x000BCE30
		[PrefabExtensionInsertPatch.PrefabExtensionFileNameAttribute(true)]
		public string PatchFileName
		{
			get
			{
				return "ExtendedPartyRoleSelectionList";
			}
		}
	}
}

using System;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs2;

namespace YiGu.ThreeKingdoms.Modules.BodyGuard.UIEX
{
	// Token: 0x0200026F RID: 623
	[PrefabExtension("ClanParties", "descendant::ClanPartyRoleSelectionPopupWidget[@Id='PartyRoleSelectionWidget']")]
	internal class ClanParties_PartyRoleSelectionWidget_PrefabExtension : PrefabExtensionInsertPatch
	{
		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06001431 RID: 5169 RVA: 0x000BEC53 File Offset: 0x000BCE53
		public override InsertType Type
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06001432 RID: 5170 RVA: 0x000BEC56 File Offset: 0x000BCE56
		[PrefabExtensionInsertPatch.PrefabExtensionFileNameAttribute(false)]
		public string PatchFileName
		{
			get
			{
				return "ExtendedPartyRoleSelectionPopupWidget";
			}
		}
	}
}

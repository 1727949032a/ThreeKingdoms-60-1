using System;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs2;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.UIEX.EncyclopediaHeroPage
{
	// Token: 0x02000115 RID: 277
	[PrefabExtension("EncyclopediaHeroPage", "descendant::EncyclopediaDivider[@Id='ClanDivider']")]
	internal class EncyclopediaHeroPage_PartyRoleSelectionList_PrefabExtension : PrefabExtensionInsertPatch
	{
		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000678 RID: 1656 RVA: 0x0004DAD3 File Offset: 0x0004BCD3
		public override InsertType Type
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000679 RID: 1657 RVA: 0x0004DAD6 File Offset: 0x0004BCD6
		[PrefabExtensionInsertPatch.PrefabExtensionFileNameAttribute(true)]
		public string PatchFileName
		{
			get
			{
				return "OfficialPositionDivider";
			}
		}
	}
}

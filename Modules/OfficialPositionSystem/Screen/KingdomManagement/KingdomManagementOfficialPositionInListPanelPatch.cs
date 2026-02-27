using System;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs2;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Screen.KingdomManagement
{
	// Token: 0x02000125 RID: 293
	[PrefabExtension("KingdomManagement", "descendant::KingdomTabControlListPanel")]
	public class KingdomManagementOfficialPositionInListPanelPatch : PrefabExtensionInsertPatch
	{
		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060006A7 RID: 1703 RVA: 0x0004E88A File Offset: 0x0004CA8A
		public override InsertType Type
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060006A8 RID: 1704 RVA: 0x0004E88D File Offset: 0x0004CA8D
		[PrefabExtensionInsertPatch.PrefabExtensionFileNameAttribute(false)]
		public string PatchFileName
		{
			get
			{
				return "YiguKingdomTabControlListPanel_Replacer";
			}
		}
	}
}

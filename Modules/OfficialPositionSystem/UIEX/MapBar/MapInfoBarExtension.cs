using System;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs2;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.UIEX.MapBar
{
	// Token: 0x02000113 RID: 275
	[PrefabExtension("MapBar", "descendant::MapInfoBarWidget")]
	public class MapInfoBarExtension : PrefabExtensionInsertPatch
	{
		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x0600066A RID: 1642 RVA: 0x0004D8AC File Offset: 0x0004BAAC
		public override InsertType Type
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x0600066B RID: 1643 RVA: 0x0004D8AF File Offset: 0x0004BAAF
		[PrefabExtensionInsertPatch.PrefabExtensionFileNameAttribute(false)]
		public string PatchFileName
		{
			get
			{
				return "MapInfoBarExtender";
			}
		}
	}
}

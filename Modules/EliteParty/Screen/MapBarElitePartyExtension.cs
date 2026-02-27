using System;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs2;

namespace YiGu.ThreeKingdoms.Modules.EliteParty.Screen
{
	// Token: 0x0200022A RID: 554
	[PrefabExtension("MapBar", "descendant::ListPanel[@Id='TopInfoBar']/Children/HintWidget[@DataSource='{AvailableTroopsHint}']")]
	public class MapBarElitePartyExtension : PrefabExtensionInsertPatch
	{
		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06001221 RID: 4641 RVA: 0x000AF3C7 File Offset: 0x000AD5C7
		public override InsertType Type
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06001222 RID: 4642 RVA: 0x000AF3CA File Offset: 0x000AD5CA
		[PrefabExtensionInsertPatch.PrefabExtensionFileNameAttribute(false)]
		public string PatchFileName
		{
			get
			{
				return "MapInfoElitePartyPatch";
			}
		}
	}
}

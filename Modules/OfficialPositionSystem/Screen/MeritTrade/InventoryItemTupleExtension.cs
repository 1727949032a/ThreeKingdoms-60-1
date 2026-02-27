using System;
using System.Collections.Generic;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs2;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Screen.MeritTrade
{
	// Token: 0x02000120 RID: 288
	[PrefabExtension("InventoryItemTuple", "descendant::Widget[@Id='TransferButtonParent']/Children/InventoryTransferButtonWidget[@Id='TransferButton']")]
	public class InventoryItemTupleExtension : PrefabExtensionSetAttributePatch
	{
		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000699 RID: 1689 RVA: 0x0004E7A0 File Offset: 0x0004C9A0
		public override List<PrefabExtensionSetAttributePatch.Attribute> Attributes
		{
			get
			{
				return new List<PrefabExtensionSetAttributePatch.Attribute>
				{
					new PrefabExtensionSetAttributePatch.Attribute("IsDisabled", "@IsDisabled")
				};
			}
		}
	}
}

using System;
using System.Xml;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs2;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Screen.KingdomManagement
{
	// Token: 0x02000123 RID: 291
	[PrefabExtension("KingdomManagement", "descendant::Constant[@Name='Header.Tab.Right.Width.Scaled']")]
	public class KingdomManagementTabRightWidthPatch : PrefabExtensionInsertPatch
	{
		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060006A1 RID: 1697 RVA: 0x0004E828 File Offset: 0x0004CA28
		public override InsertType Type
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x0004E82B File Offset: 0x0004CA2B
		public KingdomManagementTabRightWidthPatch()
		{
			this._xmlDocument.LoadXml("<Constant Name = \"Header.Tab.Right.Width.Scaled\" MultiplyResult = \"0.75\" Value=\"!Header.Tab.Right.Width\" />");
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x0004E851 File Offset: 0x0004CA51
		[PrefabExtensionInsertPatch.PrefabExtensionXmlNodeAttribute(false)]
		public XmlNode GetPrefabExtension()
		{
			return this._xmlDocument;
		}

		// Token: 0x04000308 RID: 776
		private readonly XmlDocument _xmlDocument = new XmlDocument();
	}
}

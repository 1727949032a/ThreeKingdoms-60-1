using System;
using System.Xml;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs2;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Screen.KingdomManagement
{
	// Token: 0x02000122 RID: 290
	[PrefabExtension("KingdomManagement", "descendant::Constant[@Name='Header.Tab.Left.Width.Scaled']")]
	public class KingdomManagementTabLeftWidthPatch : PrefabExtensionInsertPatch
	{
		// Token: 0x17000100 RID: 256
		// (get) Token: 0x0600069E RID: 1694 RVA: 0x0004E7F7 File Offset: 0x0004C9F7
		public override InsertType Type
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x0004E7FA File Offset: 0x0004C9FA
		public KingdomManagementTabLeftWidthPatch()
		{
			this._xmlDocument.LoadXml("<Constant Name = \"Header.Tab.Left.Width.Scaled\" MultiplyResult = \"0.75\"  Value=\"!Header.Tab.Left.Width\" />");
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x0004E820 File Offset: 0x0004CA20
		[PrefabExtensionInsertPatch.PrefabExtensionXmlNodeAttribute(false)]
		public XmlNode GetPrefabExtension()
		{
			return this._xmlDocument;
		}

		// Token: 0x04000307 RID: 775
		private readonly XmlDocument _xmlDocument = new XmlDocument();
	}
}

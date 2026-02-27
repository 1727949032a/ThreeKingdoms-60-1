using System;
using System.Xml;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs2;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Screen.KingdomManagement
{
	// Token: 0x02000121 RID: 289
	[PrefabExtension("KingdomManagement", "descendant::Constant[@Name='Header.Tab.Center.Width.Scaled']")]
	public class KingdomManagementTabCenterWidthPatch : PrefabExtensionInsertPatch
	{
		// Token: 0x170000FF RID: 255
		// (get) Token: 0x0600069B RID: 1691 RVA: 0x0004E7C6 File Offset: 0x0004C9C6
		public override InsertType Type
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x0004E7C9 File Offset: 0x0004C9C9
		public KingdomManagementTabCenterWidthPatch()
		{
			this._xmlDocument.LoadXml("<Constant Name = \"Header.Tab.Center.Width.Scaled\" MultiplyResult = \"0.75\" Value = \"!Header.Tab.Center.Width\" />");
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x0004E7EF File Offset: 0x0004C9EF
		[PrefabExtensionInsertPatch.PrefabExtensionXmlNodeAttribute(false)]
		public XmlNode GetPrefabExtension()
		{
			return this._xmlDocument;
		}

		// Token: 0x04000306 RID: 774
		private readonly XmlDocument _xmlDocument = new XmlDocument();
	}
}

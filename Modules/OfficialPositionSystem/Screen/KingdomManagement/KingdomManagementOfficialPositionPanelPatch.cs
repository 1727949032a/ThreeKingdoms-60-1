using System;
using System.Xml;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs2;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Screen.KingdomManagement
{
	// Token: 0x02000124 RID: 292
	[PrefabExtension("KingdomManagement", "descendant::ClansPanel[@Id='ClansPanel']")]
	public class KingdomManagementOfficialPositionPanelPatch : PrefabExtensionInsertPatch
	{
		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060006A4 RID: 1700 RVA: 0x0004E859 File Offset: 0x0004CA59
		public override InsertType Type
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x0004E85C File Offset: 0x0004CA5C
		public KingdomManagementOfficialPositionPanelPatch()
		{
			this._xmlDocument.LoadXml("<OfficialPositionPanel Id=\"OfficialPositionPanel\" DataSource=\"{OfficialPosition}\" MarginTop=\"188\" MarginBottom=\"75\" />");
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x0004E882 File Offset: 0x0004CA82
		[PrefabExtensionInsertPatch.PrefabExtensionXmlNodeAttribute(false)]
		public XmlNode GetPrefabExtension()
		{
			return this._xmlDocument;
		}

		// Token: 0x04000309 RID: 777
		private readonly XmlDocument _xmlDocument = new XmlDocument();
	}
}

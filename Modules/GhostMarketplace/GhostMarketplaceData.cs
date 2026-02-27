using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using YiGu.ThreeKingdoms.Modules.GhostMarketplace.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.GhostMarketplace
{
	// Token: 0x02000223 RID: 547
	public static class GhostMarketplaceData
	{
		// Token: 0x06001202 RID: 4610 RVA: 0x000AE898 File Offset: 0x000ACA98
		static GhostMarketplaceData()
		{
			string codeDataXmlPath = PathHelper.GetCodeDataXmlPath("ghost_marketplace");
			bool flag = !File.Exists(codeDataXmlPath);
			if (!flag)
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.LoadXml(File.ReadAllText(codeDataXmlPath));
				XmlNode xmlNode = xmlDocument.SelectSingleNode("GhostMarketplace/Config");
				bool flag2 = xmlNode != null;
				if (flag2)
				{
					GhostMarketplaceData.Config.InquiryPrice = int.Parse(xmlNode.Attributes["InquiryPrice"].Value);
					GhostMarketplaceData.Config.DurationDay = int.Parse(xmlNode.Attributes["DurationDay"].Value);
					GhostMarketplaceData.Config.AppearHour = int.Parse(xmlNode.Attributes["AppearHour"].Value);
					GhostMarketplaceData.Config.DurationHour = int.Parse(xmlNode.Attributes["DurationHour"].Value);
				}
				foreach (object obj in xmlDocument.SelectSingleNode("GhostMarketplace/Items").ChildNodes)
				{
					XmlNode xmlNode2 = (XmlNode)obj;
					bool flag3 = xmlNode2.Name != "Item";
					if (!flag3)
					{
						GhostMarketplaceItemData ghostMarketplaceItemData = new GhostMarketplaceItemData();
						ghostMarketplaceItemData.ItemId = xmlNode2.Attributes["ItemId"].Value;
						ghostMarketplaceItemData.Amount = int.Parse(xmlNode2.Attributes["Amount"].Value);
						ghostMarketplaceItemData.MinPrice = int.Parse(xmlNode2.Attributes["MinPrice"].Value);
						ghostMarketplaceItemData.MaxPrice = int.Parse(xmlNode2.Attributes["MaxPrice"].Value);
					}
				}
			}
		}

		// Token: 0x04000815 RID: 2069
		public static GhostMarketplaceConfig Config = new GhostMarketplaceConfig();

		// Token: 0x04000816 RID: 2070
		public static List<GhostMarketplaceItemData> Items = new List<GhostMarketplaceItemData>();
	}
}

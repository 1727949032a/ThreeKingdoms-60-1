using System;
using System.Xml;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x02000032 RID: 50
	public static class TKLocalizationXmlOverrideHelper
	{
		// Token: 0x060000C3 RID: 195 RVA: 0x0000FE10 File Offset: 0x0000E010
		public static void OverrideNodeText(ref XmlNode node)
		{
			bool flag = node == null || node.Attributes == null || node.Attributes["id"] == null || node.Attributes["text"] == null;
			if (!flag)
			{
				string value = node.Attributes["id"].Value;
				string value2;
				bool flag2 = TKLocalizedTextPreloader.TKLocalizedTextDictionary.TryGetValue(value, out value2);
				if (flag2)
				{
					node.Attributes["text"].Value = value2;
				}
			}
		}
	}
}

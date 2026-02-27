using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.CustomBattle
{
	// Token: 0x0200024C RID: 588
	public static class CustomBattle
	{
		// Token: 0x0600130D RID: 4877 RVA: 0x000B5621 File Offset: 0x000B3821
		static CustomBattle()
		{
			CustomBattle.LoadData();
		}

		// Token: 0x0600130E RID: 4878 RVA: 0x000B5640 File Offset: 0x000B3840
		public static void LoadData()
		{
			CustomBattle.Cultures.Clear();
			CustomBattle.Characters.Clear();
			string codeDataXmlPath = PathHelper.GetCodeDataXmlPath("custombattle_config");
			bool flag = !File.Exists(codeDataXmlPath);
			if (!flag)
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.LoadXml(File.ReadAllText(codeDataXmlPath));
				foreach (object obj in xmlDocument.SelectSingleNode("CustomBattleConfig/Cultures").ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					bool flag2 = xmlNode.Name != "Culture";
					if (!flag2)
					{
						bool flag3 = xmlNode.Attributes["id"] != null;
						if (flag3)
						{
							CustomBattle.Cultures.Add(xmlNode.Attributes["id"].Value);
						}
					}
				}
				foreach (object obj2 in xmlDocument.SelectSingleNode("CustomBattleConfig/Characters").ChildNodes)
				{
					XmlNode xmlNode2 = (XmlNode)obj2;
					bool flag4 = xmlNode2.Name != "Character";
					if (!flag4)
					{
						bool flag5 = xmlNode2.Attributes["id"] != null;
						if (flag5)
						{
							CustomBattle.Characters.Add(xmlNode2.Attributes["id"].Value);
						}
					}
				}
			}
		}

		// Token: 0x040008B5 RID: 2229
		public static List<string> Cultures = new List<string>();

		// Token: 0x040008B6 RID: 2230
		public static List<string> Characters = new List<string>();
	}
}

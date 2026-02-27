using System;
using System.Xml;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.ObjectSystem;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x0200002C RID: 44
	[HarmonyPatch(typeof(CharacterObject))]
	public class CharacterObjectDeserialize
	{
		// Token: 0x060000AF RID: 175 RVA: 0x0000F188 File Offset: 0x0000D388
		[HarmonyPrefix]
		[HarmonyPatch("Deserialize")]
		public static void Prefix(MBObjectManager objectManager, XmlNode node)
		{
			bool flag = node.Attributes["is_hero"] != null && bool.Parse(node.Attributes["is_hero"].Value);
			string value = node.Attributes["id"].Value;
			bool flag2 = flag;
			if (flag2)
			{
				foreach (object obj in node.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					bool flag3 = xmlNode.Name == "NengLis";
					if (flag3)
					{
						HeroNengLiLoader.PreloadHeroNengLis(value, xmlNode);
					}
				}
			}
		}
	}
}

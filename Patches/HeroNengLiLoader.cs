using System;
using System.Collections.Generic;
using System.Xml;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x0200002B RID: 43
	public static class HeroNengLiLoader
	{
		// Token: 0x060000AB RID: 171 RVA: 0x0000F018 File Offset: 0x0000D218
		public static void PreloadHeroNengLis(string heroId, XmlNode heroNengLisNode)
		{
			Dictionary<HeroNengLi, int> dictionary;
			bool flag = !HeroNengLiLoader.hero2NengLisDict.TryGetValue(heroId, out dictionary);
			if (flag)
			{
				dictionary = new Dictionary<HeroNengLi, int>();
				HeroNengLiLoader.hero2NengLisDict[heroId] = dictionary;
			}
			foreach (object obj in heroNengLisNode.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				bool flag2 = xmlNode.NodeType != XmlNodeType.Comment;
				if (flag2)
				{
					XmlAttributeCollection attributes = xmlNode.Attributes;
					HeroNengLi key = (HeroNengLi)Enum.Parse(typeof(HeroNengLi), attributes["id"].Value);
					int value = int.Parse(attributes["value"].Value);
					dictionary[key] = value;
				}
			}
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000F104 File Offset: 0x0000D304
		public static bool IsHeroNengLiDefined(string heroId)
		{
			return HeroNengLiLoader.hero2NengLisDict.ContainsKey(heroId);
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0000F124 File Offset: 0x0000D324
		public static int GetHeroNengLiValue(string heroId, HeroNengLi nengLi)
		{
			Dictionary<HeroNengLi, int> dictionary;
			bool flag = !HeroNengLiLoader.hero2NengLisDict.TryGetValue(heroId, out dictionary);
			int result;
			if (flag)
			{
				result = 0;
			}
			else
			{
				bool flag2 = HeroNengLiLoader.hero2NengLisDict[heroId].ContainsKey(nengLi);
				if (flag2)
				{
					result = HeroNengLiLoader.hero2NengLisDict[heroId][nengLi];
				}
				else
				{
					result = 0;
				}
			}
			return result;
		}

		// Token: 0x040000A6 RID: 166
		private static Dictionary<string, Dictionary<HeroNengLi, int>> hero2NengLisDict = new Dictionary<string, Dictionary<HeroNengLi, int>>();
	}
}

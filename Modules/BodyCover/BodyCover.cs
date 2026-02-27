using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using TaleWorlds.Engine;
using YiGu.ThreeKingdoms.Modules.BodyCover.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.BodyCover
{
	// Token: 0x02000279 RID: 633
	public static class BodyCover
	{
		// Token: 0x0600149A RID: 5274 RVA: 0x000C08AF File Offset: 0x000BEAAF
		public static void LoadResources()
		{
			BodyCover.LoadCoverTextures();
			BodyCover.LoadCoverItems();
		}

		// Token: 0x0600149B RID: 5275 RVA: 0x000C08C0 File Offset: 0x000BEAC0
		private static XmlDocument LoadXML(string xmlName)
		{
			string codeDataXmlPath = PathHelper.GetCodeDataXmlPath(xmlName);
			bool flag = File.Exists(codeDataXmlPath);
			XmlDocument result;
			if (flag)
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.LoadXml(File.ReadAllText(codeDataXmlPath));
				result = xmlDocument;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600149C RID: 5276 RVA: 0x000C08FC File Offset: 0x000BEAFC
		private static void LoadCoverTextures()
		{
			BodyCover._coverTextures.Clear();
			XmlDocument xmlDocument = BodyCover.LoadXML("body_cover_textures");
			bool flag = xmlDocument == null;
			if (!flag)
			{
				foreach (object obj in xmlDocument.DocumentElement.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					bool flag2 = xmlNode.Name != "Item";
					if (!flag2)
					{
						string text = null;
						string male = null;
						string maleTeen = null;
						string female = null;
						string femaleTeen = null;
						bool flag3 = xmlNode.Attributes["id"] != null;
						if (flag3)
						{
							text = xmlNode.Attributes["id"].Value;
						}
						bool flag4 = xmlNode.Attributes["male"] != null;
						if (flag4)
						{
							male = xmlNode.Attributes["male"].Value;
						}
						bool flag5 = xmlNode.Attributes["male_teen"] != null;
						if (flag5)
						{
							maleTeen = xmlNode.Attributes["male_teen"].Value;
						}
						bool flag6 = xmlNode.Attributes["female"] != null;
						if (flag6)
						{
							female = xmlNode.Attributes["female"].Value;
						}
						bool flag7 = xmlNode.Attributes["female_teen"] != null;
						if (flag7)
						{
							femaleTeen = xmlNode.Attributes["female_teen"].Value;
						}
						bool flag8 = !string.IsNullOrEmpty(text) && !BodyCover._coverTextures.ContainsKey(text);
						if (flag8)
						{
							BodyCover._coverTextures.Add(text, new BodyCoverTexture(text, male, maleTeen, female, femaleTeen));
						}
					}
				}
				bool flag9 = !BodyCover._coverTextures.ContainsKey("Default");
				if (flag9)
				{
					BodyCover._coverTextures.Add("Default", new BodyCoverTexture("Default", "sg_body_male_03_d", "sg_body_male_02_d", "", ""));
				}
			}
		}

		// Token: 0x0600149D RID: 5277 RVA: 0x000C0B34 File Offset: 0x000BED34
		private static void LoadCoverItems()
		{
			BodyCover._coverItems.Clear();
			XmlDocument xmlDocument = BodyCover.LoadXML("body_cover_items");
			bool flag = xmlDocument == null;
			if (!flag)
			{
				foreach (object obj in xmlDocument.DocumentElement.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					bool flag2 = xmlNode.Name != "Item";
					if (!flag2)
					{
						BodyCoverItem bodyCoverItem = new BodyCoverItem();
						bool flag3 = xmlNode.Attributes["id"] != null;
						if (flag3)
						{
							bodyCoverItem.Id = xmlNode.Attributes["id"].Value;
						}
						bool flag4 = xmlNode.Attributes["coverId"] != null;
						if (flag4)
						{
							string value = xmlNode.Attributes["coverId"].Value;
							bool flag5 = !string.IsNullOrEmpty(value) && BodyCover._coverTextures.ContainsKey(value);
							if (flag5)
							{
								bodyCoverItem.CoverTexture = BodyCover._coverTextures[value];
							}
						}
						bool flag6 = !string.IsNullOrEmpty(bodyCoverItem.Id) && !BodyCover._coverItems.ContainsKey(bodyCoverItem.Id);
						if (flag6)
						{
							BodyCover._coverItems.Add(bodyCoverItem.Id, bodyCoverItem);
						}
					}
				}
			}
		}

		// Token: 0x0600149E RID: 5278 RVA: 0x000C0CC8 File Offset: 0x000BEEC8
		public static Texture GetItemCoverTexture(string itemId, bool isFemale, bool isTeen)
		{
			BodyCoverTexture bodyCoverTexture = null;
			bool flag = string.IsNullOrEmpty(itemId);
			if (flag)
			{
				bool flag2 = BodyCover._coverTextures.ContainsKey("Default");
				if (flag2)
				{
					bodyCoverTexture = BodyCover._coverTextures["Default"];
				}
			}
			else
			{
				bool flag3 = BodyCover._coverItems.ContainsKey(itemId);
				if (flag3)
				{
					bodyCoverTexture = BodyCover._coverItems[itemId].CoverTexture;
				}
			}
			bool flag4 = bodyCoverTexture != null;
			if (flag4)
			{
				bool flag5 = !isFemale && !isTeen;
				if (flag5)
				{
					return bodyCoverTexture.Male;
				}
				bool flag6 = !isFemale && isTeen;
				if (flag6)
				{
					return bodyCoverTexture.MaleTeen;
				}
				bool flag7 = isFemale && !isTeen;
				if (flag7)
				{
					return bodyCoverTexture.Female;
				}
				bool flag8 = isFemale && isTeen;
				if (flag8)
				{
					return bodyCoverTexture.FemaleTeen;
				}
			}
			return null;
		}

		// Token: 0x04000997 RID: 2455
		private static Dictionary<string, BodyCoverTexture> _coverTextures = new Dictionary<string, BodyCoverTexture>();

		// Token: 0x04000998 RID: 2456
		private static Dictionary<string, BodyCoverItem> _coverItems = new Dictionary<string, BodyCoverItem>();
	}
}

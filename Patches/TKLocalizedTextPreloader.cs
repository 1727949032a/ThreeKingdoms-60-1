using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x02000033 RID: 51
	public static class TKLocalizedTextPreloader
	{
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x0000FE9D File Offset: 0x0000E09D
		public static Dictionary<string, string> TKLocalizedTextDictionary
		{
			get
			{
				return TKLocalizedTextPreloader._tkLocalizedTextDictionary;
			}
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x0000FEA4 File Offset: 0x0000E0A4
		public static bool LoadThreeKingdomsLocalizationXMLs(string modulePath, string languageId)
		{
			bool flag = string.IsNullOrEmpty(modulePath);
			bool result;
			if (flag)
			{
				TKLog.Instance.Error<string>("Module path cannot be null or empty.", "modulePath");
				result = false;
			}
			else
			{
				string text;
				bool flag2 = !TKLocalizedTextPreloader.LanguageId2languageCodeDictionary.TryGetValue(languageId, out text);
				if (flag2)
				{
					TKLog.Instance.Error("languageId " + languageId + " cannot be mapped to languageCode.");
					result = false;
				}
				else
				{
					try
					{
						TKLocalizedTextPreloader._tkLocalizedTextDictionary.Clear();
						string text2 = Path.Combine(modulePath, "ModuleData", "Languages", text);
						string[] files = Directory.GetFiles(text2, "language_data.xml", SearchOption.AllDirectories);
						bool flag3 = files.Length != 1;
						if (flag3)
						{
							TKLog.Instance.Error("三国文本加载失败：找不到或找到多个文本列表文件：" + text2 + "/language_data.xml");
							result = false;
						}
						else
						{
							XmlDocument xmlDocument = new XmlDocument();
							using (StreamReader streamReader = new StreamReader(files[0], Encoding.UTF8))
							{
								xmlDocument.Load(streamReader);
							}
							List<string> matchingPaths = TKLocalizedTextPreloader.GetMatchingPaths(xmlDocument, text);
							TKLocalizedTextPreloader.LoadMatchingXMLFiles(modulePath, matchingPaths);
							result = true;
						}
					}
					catch (Exception ex)
					{
						TKLog.Instance.Error("加载本地化 XML 时发生错误：" + ex.Message);
						result = false;
					}
				}
			}
			return result;
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x0000FFFC File Offset: 0x0000E1FC
		private static List<string> GetMatchingPaths(XmlDocument doc, string languageCode)
		{
			List<string> list = new List<string>();
			XmlNodeList xmlNodeList = doc.SelectNodes("//LanguageFile");
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlAttribute xmlAttribute = xmlNode.Attributes["xml_path"];
				bool flag = xmlAttribute != null && xmlAttribute.Value.StartsWith(languageCode + "/" + TKLocalizedTextPreloader.TKLanguageDataXMLPrefix);
				if (flag)
				{
					list.Add(xmlAttribute.Value);
				}
			}
			return list;
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x000100B8 File Offset: 0x0000E2B8
		private static void LoadMatchingXMLFiles(string modulePath, List<string> matchingPaths)
		{
			foreach (string path in matchingPaths)
			{
				string text = Path.Combine(modulePath, "ModuleData", "Languages", path);
				bool flag = !File.Exists(text);
				if (flag)
				{
					TKLog.Instance.Error("目标 XML 文件不存在：" + text);
				}
				else
				{
					using (StreamReader streamReader = new StreamReader(text, Encoding.UTF8))
					{
						XDocument targetXDoc = XDocument.Load(streamReader);
						TKLocalizedTextPreloader.ExtractStringsFromXDocument(targetXDoc);
					}
				}
			}
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00010178 File Offset: 0x0000E378
		private static void ExtractStringsFromXDocument(XDocument targetXDoc)
		{
			IEnumerable<XElement> enumerable = from e in targetXDoc.Descendants("string")
			where e.Attribute("id") != null && e.Attribute("text") != null
			select e;
			foreach (XElement xelement in enumerable)
			{
				XAttribute xattribute = xelement.Attribute("id");
				string text = (xattribute != null) ? xattribute.Value : null;
				XAttribute xattribute2 = xelement.Attribute("text");
				string value = (xattribute2 != null) ? xattribute2.Value : null;
				bool flag = !string.IsNullOrEmpty(text) && !TKLocalizedTextPreloader._tkLocalizedTextDictionary.ContainsKey(text);
				if (flag)
				{
					TKLocalizedTextPreloader._tkLocalizedTextDictionary.Add(text, value);
				}
			}
		}

		// Token: 0x040000A8 RID: 168
		private static readonly Dictionary<string, string> LanguageId2languageCodeDictionary = new Dictionary<string, string>
		{
			{
				"Português (BR)",
				"BR"
			},
			{
				"简体中文",
				"CNs"
			},
			{
				"繁體中文",
				"CNt"
			},
			{
				"Deutsch",
				"DE"
			},
			{
				"Français",
				"FR"
			},
			{
				"Italiano",
				"IT"
			},
			{
				"日本語",
				"JP"
			},
			{
				"한국어",
				"KO"
			},
			{
				"Polski",
				"PL"
			},
			{
				"Русский",
				"RU"
			},
			{
				"Español (LA)",
				"SP"
			},
			{
				"Türkçe",
				"TR"
			}
		};

		// Token: 0x040000A9 RID: 169
		private static readonly string TKLanguageDataXMLPrefix = "tk_";

		// Token: 0x040000AA RID: 170
		private static readonly Dictionary<string, string> _tkLocalizedTextDictionary = new Dictionary<string, string>();
	}
}

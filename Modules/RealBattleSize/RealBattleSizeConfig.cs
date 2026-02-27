using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Xml;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.RealBattleSize
{
	// Token: 0x020000DA RID: 218
	public class RealBattleSizeConfig
	{
		// Token: 0x06000516 RID: 1302 RVA: 0x00046414 File Offset: 0x00044614
		public static MissionSpawnSettings GetMissionSpawnSettings(int reinforcementWaveCount = 0)
		{
			return new MissionSpawnSettings(0, 0, 2, (float)RealBattleSizeConfig.ReinforcementInterval, 0f, 0f, 0.5f, reinforcementWaveCount, 0f, 0f, 1f, 0.75f);
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x00046458 File Offset: 0x00044658
		public static void ReadConfig()
		{
			XmlDocument xmlDocument = new XmlDocument();
			StreamReader streamReader = new StreamReader(PathHelper.GetCodeDataXmlPath("real_battle_size_config"));
			string xml = streamReader.ReadToEnd();
			xmlDocument.LoadXml(xml);
			streamReader.Close();
			foreach (object obj in xmlDocument.GetElementsByTagName("Config")[0])
			{
				XmlNode xmlNode = (XmlNode)obj;
				bool flag = xmlNode.Name == "ReinforcementInterval";
				if (flag)
				{
					RealBattleSizeConfig.ReinforcementInterval = int.Parse(xmlNode.Attributes["value"].Value);
				}
				else
				{
					bool flag2 = xmlNode.Name == "RetreatProportion";
					if (flag2)
					{
						RealBattleSizeConfig.RetreatProportion = int.Parse(xmlNode.Attributes["value"].Value);
					}
				}
			}
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x00046560 File Offset: 0x00044760
		public static void CoverGameText()
		{
			XmlDocument xmlDocument = new XmlDocument();
			StreamReader streamReader = new StreamReader(PathHelper.GetCodeDataXmlPath("real_battle_size_global_strings"));
			string xml = streamReader.ReadToEnd();
			xmlDocument.LoadXml(xml);
			streamReader.Close();
			MethodInfo method = typeof(GameTextManager).GetMethod("LoadFromXML", AccessTools.all);
			method.Invoke(Game.Current.GameTextManager, new object[]
			{
				xmlDocument
			});
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x000465D0 File Offset: 0x000447D0
		public static void ReplaceGameText(string gametextId, string newText, string variationId = "", string tag = null)
		{
			GameText gameText = Module.CurrentModule.GlobalTextManager.GetGameText(gametextId);
			bool flag = gameText == null;
			if (flag)
			{
				gameText = Game.Current.GameTextManager.AddGameText(gametextId);
				List<GameTextManager.ChoiceTag> list = new List<GameTextManager.ChoiceTag>();
				TextObject textObject = new TextObject(newText, null);
				textObject.CacheTokens();
				gameText.AddVariationWithId(variationId, textObject, list);
			}
			else
			{
				List<GameText.GameTextVariation> list2 = (List<GameText.GameTextVariation>)gameText.Variations;
				list2.Clear();
				List<GameTextManager.ChoiceTag> list3 = new List<GameTextManager.ChoiceTag>();
				TextObject textObject2 = new TextObject(newText, null);
				textObject2.CacheTokens();
				gameText.AddVariationWithId(variationId, textObject2, list3);
			}
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x00046668 File Offset: 0x00044868
		public static void ClearOriginalText()
		{
			XmlDocument xmlDocument = new XmlDocument();
			StreamReader streamReader = new StreamReader(PathHelper.GetCodeDataXmlPath("real_battle_size_global_strings"));
			string xml = streamReader.ReadToEnd();
			xmlDocument.LoadXml(xml);
			streamReader.Close();
			for (int i = 0; i < xmlDocument.ChildNodes.Count; i++)
			{
				XmlNode xmlNode = xmlDocument.ChildNodes[i];
				bool flag = xmlNode.NodeType != XmlNodeType.Comment && xmlNode.Name == "strings" && xmlNode.ChildNodes.Count > 0;
				if (flag)
				{
					for (XmlNode xmlNode2 = xmlNode.ChildNodes[0]; xmlNode2 != null; xmlNode2 = xmlNode2.NextSibling)
					{
						bool flag2 = xmlNode2.Name == "string" && xmlNode2.NodeType != XmlNodeType.Comment;
						if (flag2)
						{
							bool flag3 = xmlNode2.Attributes == null;
							if (flag3)
							{
								throw new TWXmlLoadException("Node attributes are null.");
							}
							string[] array = xmlNode2.Attributes["id"].Value.Split(new char[]
							{
								'.'
							});
							string gametextId = array[0];
							RealBattleSizeConfig.ReplaceGameText(gametextId, xmlNode2.Attributes["text"].Value, "", null);
						}
					}
				}
			}
		}

		// Token: 0x04000265 RID: 613
		public static int ReinforcementInterval = 30;

		// Token: 0x04000266 RID: 614
		public static int RetreatProportion = 20;

		// Token: 0x04000267 RID: 615
		public static string ModuleName = PathHelper.ModuleName;
	}
}

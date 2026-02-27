using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using TaleWorlds.CampaignSystem;
using YiGu.ThreeKingdoms.Modules.Duel.FriendlyDuel.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.Duel.FriendlyDuel
{
	// Token: 0x02000235 RID: 565
	public static class FriendlyDuel
	{
		// Token: 0x06001259 RID: 4697 RVA: 0x000AFF65 File Offset: 0x000AE165
		static FriendlyDuel()
		{
			FriendlyDuel.LoadData();
		}

		// Token: 0x0600125A RID: 4698 RVA: 0x000AFF88 File Offset: 0x000AE188
		public static bool OpenSolo(Hero enemy, bool noHorse, FriendlyDuelSceneLimitType mapLimit = FriendlyDuelSceneLimitType.None, Action<Hero, FriendlyDuelWinnerType> OnEndAction = null)
		{
			bool flag = !FriendlyDuel._inSolo && enemy != null;
			if (flag)
			{
				FriendlyDuelScene randomScene = FriendlyDuel.GetRandomScene(mapLimit, noHorse);
				bool flag2 = randomScene != null;
				if (flag2)
				{
					FriendlyDuel._enemy = enemy;
					FriendlyDuel._winner = FriendlyDuelWinnerType.None;
					FriendlyDuel._onEndAction = OnEndAction;
					FriendlyDuel._inSolo = true;
					FriendlyDuelMissions.OpenFriendlyDuelMission(randomScene.ID, enemy, noHorse, "");
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600125B RID: 4699 RVA: 0x000AFFF0 File Offset: 0x000AE1F0
		private static FriendlyDuelScene GetRandomScene(FriendlyDuelSceneLimitType limit, bool noHorse)
		{
			List<FriendlyDuelScene> list = FriendlyDuel._scenes.FindAll((FriendlyDuelScene scene) => scene.Limit == limit || scene.Limit == FriendlyDuelSceneLimitType.None);
			bool flag = !noHorse;
			if (flag)
			{
				list.RemoveAll((FriendlyDuelScene scene) => scene.NoHorse);
			}
			bool flag2 = list.Count == 0;
			FriendlyDuelScene result;
			if (flag2)
			{
				result = null;
			}
			else
			{
				result = list[FriendlyDuel._random.Next(0, list.Count)];
			}
			return result;
		}

		// Token: 0x0600125C RID: 4700 RVA: 0x000B0084 File Offset: 0x000AE284
		public static Hero GetEmeny()
		{
			return FriendlyDuel._enemy;
		}

		// Token: 0x0600125D RID: 4701 RVA: 0x000B009C File Offset: 0x000AE29C
		public static FriendlyDuelWinnerType GetResult()
		{
			return FriendlyDuel._winner;
		}

		// Token: 0x0600125E RID: 4702 RVA: 0x000B00B4 File Offset: 0x000AE2B4
		internal static void OnEndSolo(FriendlyDuelWinnerType winner)
		{
			FriendlyDuel._winner = winner;
			FriendlyDuel._inSolo = false;
			bool flag = FriendlyDuel._onEndAction != null;
			if (flag)
			{
				FriendlyDuel._onEndAction(FriendlyDuel._enemy, FriendlyDuel._winner);
				FriendlyDuel._onEndAction = null;
			}
		}

		// Token: 0x0600125F RID: 4703 RVA: 0x000B00F8 File Offset: 0x000AE2F8
		private static void LoadData()
		{
			FriendlyDuel._scenes.Clear();
			string codeDataXmlPath = PathHelper.GetCodeDataXmlPath("duel_friendly_scenes");
			bool flag = !File.Exists(codeDataXmlPath);
			if (!flag)
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (StreamReader streamReader = new StreamReader(codeDataXmlPath))
				{
					xmlDocument.LoadXml(streamReader.ReadToEnd());
					foreach (object obj in xmlDocument.DocumentElement.ChildNodes)
					{
						XmlNode xmlNode = (XmlNode)obj;
						bool flag2 = xmlNode.Name != "Scene";
						if (!flag2)
						{
							FriendlyDuelScene friendlyDuelScene = new FriendlyDuelScene();
							foreach (object obj2 in xmlNode.Attributes)
							{
								XmlAttribute xmlAttribute = (XmlAttribute)obj2;
								bool flag3 = xmlAttribute.Name == "id";
								if (flag3)
								{
									friendlyDuelScene.ID = xmlAttribute.Value;
								}
								bool flag4 = xmlAttribute.Name == "limit";
								if (flag4)
								{
									FriendlyDuelSceneLimitType limit;
									bool flag5 = Enum.TryParse<FriendlyDuelSceneLimitType>(xmlAttribute.Value, out limit);
									if (flag5)
									{
										friendlyDuelScene.Limit = limit;
									}
								}
								bool flag6 = xmlAttribute.Name == "no_horse";
								if (flag6)
								{
									bool noHorse;
									bool flag7 = bool.TryParse(xmlAttribute.Value, out noHorse);
									if (flag7)
									{
										friendlyDuelScene.NoHorse = noHorse;
									}
								}
							}
							FriendlyDuel._scenes.Add(friendlyDuelScene);
						}
					}
					streamReader.Close();
				}
			}
		}

		// Token: 0x04000838 RID: 2104
		private static bool _inSolo;

		// Token: 0x04000839 RID: 2105
		private static Hero _enemy;

		// Token: 0x0400083A RID: 2106
		private static FriendlyDuelWinnerType _winner = FriendlyDuelWinnerType.None;

		// Token: 0x0400083B RID: 2107
		private static Action<Hero, FriendlyDuelWinnerType> _onEndAction;

		// Token: 0x0400083C RID: 2108
		private static List<FriendlyDuelScene> _scenes = new List<FriendlyDuelScene>();

		// Token: 0x0400083D RID: 2109
		private static Random _random = new Random();
	}
}

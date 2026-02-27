using System;
using System.Collections.Generic;
using System.Xml;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.TacticalOperations
{
	// Token: 0x020000B0 RID: 176
	public static class TacticalOperationsConfig
	{
		// Token: 0x060003CC RID: 972 RVA: 0x0003BF8C File Offset: 0x0003A18C
		static TacticalOperationsConfig()
		{
			TacticalOperationsConfig.Initialization();
		}

		// Token: 0x060003CD RID: 973 RVA: 0x0003C020 File Offset: 0x0003A220
		private static void Initialization()
		{
			TacticalOperationsConfig.FormationPrefabs = new Dictionary<BattleSideEnum, string[]>();
			string[] array = new string[10];
			string[] array2 = new string[10];
			array[0] = "Attacker_infantry";
			array[1] = "Attacker_shooter";
			array[2] = "Attacker_cavalry";
			array[3] = "Attacker_rid_shooter";
			array[4] = "Attacker_other";
			array2[0] = "defender_infantry";
			array2[1] = "defender_shooter";
			array2[2] = "defender_cavalry";
			array2[3] = "defender_rid_shooter";
			array2[4] = "defender_other";
			TacticalOperationsConfig.FormationPrefabs.Add(1, array);
			TacticalOperationsConfig.FormationPrefabs.Add(0, array2);
			string[] array3 = new string[10];
			string[] array4 = new string[10];
			array3[0] = "sp_attacker_infantry_reinforcement";
			array3[1] = "sp_attacker_archer_reinforcement";
			array3[2] = "sp_attacker_cavalry_reinforcement";
			array3[3] = "sp_attacker_horsearcher_reinforcement";
			array4[0] = "sp_defender_infantry_reinforcement";
			array4[1] = "sp_defender_archer_reinforcement";
			array4[2] = "sp_defender_cavalry_reinforcement";
			array4[3] = "sp_defender_horsearcher_reinforcement";
			TacticalOperationsConfig.ReinforcementFormationPrefabs = new Dictionary<BattleSideEnum, string[]>();
			TacticalOperationsConfig.ReinforcementFormationPrefabs.Add(1, array3);
			TacticalOperationsConfig.ReinforcementFormationPrefabs.Add(0, array4);
			TacticalOperationsConfig.LoadXml();
		}

		// Token: 0x060003CE RID: 974 RVA: 0x0003C12C File Offset: 0x0003A32C
		public static string GetRandomTacticalTerrainType(ref TerrainType terrainType)
		{
			List<string> list;
			bool flag = TacticalOperationsConfig.TacticalTerrainTypes.TryGetValue(terrainType, out list);
			if (flag)
			{
				bool flag2 = list.Count > 0;
				if (flag2)
				{
					return list[MBRandom.RandomInt(0, list.Count)];
				}
			}
			terrainType = 10;
			return TacticalOperationsConfig.DefaultTerrainTypeScene;
		}

		// Token: 0x060003CF RID: 975 RVA: 0x0003C180 File Offset: 0x0003A380
		public static void LoadXml()
		{
			TacticalOperationsConfig.TacticalTerrainTypes = new Dictionary<TerrainType, List<string>>();
			string codeDataXmlPath = PathHelper.GetCodeDataXmlPath("tactical_operations_scenes");
			XmlDocument xmlDocument = HelpTools.LoadXml(codeDataXmlPath);
			foreach (object obj in xmlDocument.GetElementsByTagName("TacticalScenes")[0])
			{
				XmlNode xmlNode = (XmlNode)obj;
				TerrainType terrainType = TacticalOperationsConfig.GetTerrainType(xmlNode.Name);
				List<string> list = new List<string>();
				foreach (object obj2 in xmlNode.ChildNodes)
				{
					XmlNode xmlNode2 = (XmlNode)obj2;
					list.Add(xmlNode2.Attributes["name"].Value);
				}
				TacticalOperationsConfig.TacticalTerrainTypes.Add(terrainType, list);
			}
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x0003C298 File Offset: 0x0003A498
		public static TerrainType GetTerrainType(string type)
		{
			TerrainType result = 10;
			uint num = <PrivateImplementationDetails>.ComputeStringHash(type);
			if (num <= 1767039609U)
			{
				if (num <= 1123884305U)
				{
					if (num != 315160912U)
					{
						if (num != 748784547U)
						{
							if (num == 1123884305U)
							{
								if (type == "Steppes")
								{
									result = 3;
								}
							}
						}
						else if (type == "Mountains")
						{
							result = 1;
						}
					}
					else if (type == "Dunes")
					{
						result = 7;
					}
				}
				else if (num <= 1496962150U)
				{
					if (num != 1440357532U)
					{
						if (num == 1496962150U)
						{
							if (type == "Rivers")
							{
								result = 9;
							}
						}
					}
					else if (type == "Plains")
					{
						result = 4;
					}
				}
				else if (num != 1680648788U)
				{
					if (num == 1767039609U)
					{
						if (type == "Bridges")
						{
							result = 8;
						}
					}
				}
				else if (type == "Swamps")
				{
					result = 6;
				}
			}
			else if (num <= 3188325327U)
			{
				if (num <= 3039646845U)
				{
					if (num != 1942057866U)
					{
						if (num == 3039646845U)
						{
							if (type == "Deserts")
							{
								result = 5;
							}
						}
					}
					else if (type == "Canyons")
					{
						result = 13;
					}
				}
				else if (num != 3178843607U)
				{
					if (num == 3188325327U)
					{
						if (type == "RuralAreas")
						{
							result = 14;
						}
					}
				}
				else if (type == "Lakes")
				{
					result = 12;
				}
			}
			else if (num <= 3782716041U)
			{
				if (num != 3281350067U)
				{
					if (num == 3782716041U)
					{
						if (type == "Forests")
						{
							result = 10;
						}
					}
				}
				else if (type == "Snows")
				{
					result = 2;
				}
			}
			else if (num != 4087245436U)
			{
				if (num == 4176975097U)
				{
					if (type == "Waters")
					{
						result = 0;
					}
				}
			}
			else if (type == "Fording")
			{
				result = 11;
			}
			return result;
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x0003C530 File Offset: 0x0003A730
		public static string GetPrefabs(BattleSideEnum side, FormationClass fClass)
		{
			string[] array;
			bool flag = TacticalOperationsConfig.FormationPrefabs.TryGetValue(side, out array);
			if (flag)
			{
				int num = fClass;
				bool flag2 = num > 3;
				if (flag2)
				{
					num = 2;
				}
				return array[num];
			}
			throw new Exception(string.Format("not found Prefabs, BattleSideEnum = {0},FormationClass = {1}", side.ToString(), fClass.ToString()));
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x0003C594 File Offset: 0x0003A794
		public static string GetReinforcementPrefabs(BattleSideEnum side, FormationClass fClass)
		{
			string[] array;
			bool flag = TacticalOperationsConfig.ReinforcementFormationPrefabs.TryGetValue(side, out array);
			if (flag)
			{
				int num = fClass;
				bool flag2 = num > 3;
				if (flag2)
				{
					num = 2;
				}
				return array[num];
			}
			throw new Exception(string.Format("not found Prefabs, BattleSideEnum = {0},FormationClass = {1}", side.ToString(), fClass.ToString()));
		}

		// Token: 0x0400019C RID: 412
		public static Dictionary<BattleSideEnum, string[]> FormationPrefabs;

		// Token: 0x0400019D RID: 413
		public static Dictionary<BattleSideEnum, string[]> ReinforcementFormationPrefabs;

		// Token: 0x0400019E RID: 414
		public static float MaxDuration = 8f;

		// Token: 0x0400019F RID: 415
		public static float AmbushPreparationTime = 1f;

		// Token: 0x040001A0 RID: 416
		public static float AdvantageProportion = 1.5f;

		// Token: 0x040001A1 RID: 417
		public static Dictionary<TerrainType, List<string>> TacticalTerrainTypes;

		// Token: 0x040001A2 RID: 418
		public static string DefaultTerrainTypeScene = "tactics_forest02";

		// Token: 0x040001A3 RID: 419
		public static float IgnoreEnemyStrengthProportion = 0.2f;

		// Token: 0x040001A4 RID: 420
		public static float MaxAmbushEnemyProportion = 1.25f;

		// Token: 0x040001A5 RID: 421
		public static float MaxLureStrengthProportion = 0.7f;

		// Token: 0x040001A6 RID: 422
		public static float LureDistanceProportion = 0.8f;

		// Token: 0x040001A7 RID: 423
		public static float PlayerExtraAmbushEnemyProportion = 0.25f;

		// Token: 0x040001A8 RID: 424
		public static float AIIgnorePlayerMinDistance = 50f;

		// Token: 0x040001A9 RID: 425
		public static long AISimulationTimeMinutes = 5L;

		// Token: 0x040001AA RID: 426
		public static float ExtraSpottingDifficulty = 8f;

		// Token: 0x040001AB RID: 427
		public static float TriggerMountainTerrainTypeRange = 5f;
	}
}

using System;
using System.Collections.Generic;
using SandBox;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Modules.MapPass.Editor;
using YiGu.ThreeKingdoms.Modules.MapPass.Models;

namespace YiGu.ThreeKingdoms.Modules.MapPass
{
	// Token: 0x020001CD RID: 461
	public static class MapPass
	{
		// Token: 0x06000ECC RID: 3788 RVA: 0x0008A530 File Offset: 0x00088730
		public static void LoadData()
		{
			MapPass.PassData.Clear();
			foreach (Settlement settlement in Settlement.All.FindAll((Settlement x) => x.StringId.StartsWith("pass_")))
			{
				GameEntity campaignEntityWithName = ((MapScene)Campaign.Current.MapSceneWrapper).Scene.GetCampaignEntityWithName(settlement.StringId);
				bool flag = campaignEntityWithName == null;
				if (!flag)
				{
					MapPassScript firstScriptOfType = campaignEntityWithName.GetFirstScriptOfType<MapPassScript>();
					bool flag2 = firstScriptOfType == null || firstScriptOfType.NavmeshID == -1;
					if (!flag2)
					{
						GameEntity firstChildEntityWithTag = MBExtensions.GetFirstChildEntityWithTag(campaignEntityWithName, "map_settlement_circle_back");
						Dictionary<string, MapPassData> passData = MapPass.PassData;
						string stringId = settlement.StringId;
						MapPassData mapPassData = new MapPassData();
						mapPassData.Settlement = settlement;
						mapPassData.NavmeshID = firstScriptOfType.NavmeshID;
						MatrixFrame globalFrame = MBExtensions.GetFirstChildEntityWithTag(campaignEntityWithName, "main_map_city_gate").GetGlobalFrame();
						mapPassData.GatePositionFront = globalFrame.origin.AsVec2;
						globalFrame = MBExtensions.GetFirstChildEntityWithTag(campaignEntityWithName, "main_map_city_gate_back").GetGlobalFrame();
						mapPassData.GatePositionBack = globalFrame.origin.AsVec2;
						mapPassData.CircleBackFrame = firstChildEntityWithTag.GetGlobalFrame();
						passData.Add(stringId, mapPassData);
						firstChildEntityWithTag.Remove(112);
					}
				}
			}
		}

		// Token: 0x06000ECD RID: 3789 RVA: 0x0008A6AC File Offset: 0x000888AC
		public static MapPassData GetPassData(Settlement settlement)
		{
			bool isCastle = settlement.IsCastle;
			if (isCastle)
			{
				bool flag = MapPass.PassData.ContainsKey(settlement.StringId);
				if (flag)
				{
					return MapPass.PassData[settlement.StringId];
				}
			}
			return null;
		}

		// Token: 0x06000ECE RID: 3790 RVA: 0x0008A6F4 File Offset: 0x000888F4
		public static int[] GetMobilePartyExcludedFaceIds(MobileParty mobileParty)
		{
			List<int> list = new List<int>();
			bool flag = !mobileParty.IsCaravan && !mobileParty.IsVillager;
			if (flag)
			{
				foreach (MapPassData mapPassData in MapPass.PassData.Values)
				{
					bool flag2 = mapPassData.NavmeshID == -1 || mobileParty.TargetSettlement == mapPassData.Settlement || !FactionManager.IsAtWarAgainstFaction(mobileParty.MapFaction, mapPassData.Settlement.MapFaction);
					if (!flag2)
					{
						list.Add(mapPassData.NavmeshID);
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x040006BA RID: 1722
		public const int RemoveEntityId = 112;

		// Token: 0x040006BB RID: 1723
		public const string PassSettlementIdPrefix = "pass_";

		// Token: 0x040006BC RID: 1724
		private const string TagMainGateFront = "main_map_city_gate";

		// Token: 0x040006BD RID: 1725
		private const string TagMainGateBack = "main_map_city_gate_back";

		// Token: 0x040006BE RID: 1726
		private const string TagCircleBack = "map_settlement_circle_back";

		// Token: 0x040006BF RID: 1727
		private const int InvalidNavmeshId = -1;

		// Token: 0x040006C0 RID: 1728
		public static readonly Dictionary<string, MapPassData> PassData = new Dictionary<string, MapPassData>();
	}
}

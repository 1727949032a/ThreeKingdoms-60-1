using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.InputSystem;
using TaleWorlds.MountAndBlade;

namespace YiGu.ThreeKingdoms.Modules.TacticalOperations
{
	// Token: 0x0200009E RID: 158
	public class PatchCampaign
	{
		// Token: 0x0600037E RID: 894 RVA: 0x00039F80 File Offset: 0x00038180
		[HarmonyPostfix]
		[HarmonyPatch("RealTick")]
		public static void RealTickPrefix()
		{
			bool flag = Input.IsKeyReleased(19) && Mission.Current == null && MobileParty.MainParty != null;
			if (flag)
			{
				bool flag2 = !TacticalOperationsConfig.TacticalTerrainTypes.ContainsKey(Campaign.Current.MapSceneWrapper.GetFaceTerrainType(MobileParty.MainParty.CurrentNavigationFace)) || Hero.MainHero == null;
				if (!flag2)
				{
					TacticalContext tacticalContext;
					TacticalContext.GetTacticalContext(Hero.MainHero, out tacticalContext);
					bool flag3 = !tacticalContext.IsStart;
					if (flag3)
					{
						TacticalContext.StartTacticalAmbush(tacticalContext, Hero.MainHero, MobileParty.MainParty.Position2D);
					}
					else
					{
						TacticalContext.FinishTacticalAmbush(tacticalContext, Hero.MainHero, true);
					}
				}
			}
		}
	}
}

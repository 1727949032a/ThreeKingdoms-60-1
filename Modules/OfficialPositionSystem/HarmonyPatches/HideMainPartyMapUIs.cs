using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.MountAndBlade.GauntletUI.Widgets.Nameplate;
using YiGu.ThreeKingdoms.Core;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.HarmonyPatches
{
	// Token: 0x02000163 RID: 355
	[HarmonyPatch(typeof(PartyNameplateWidget))]
	public class HideMainPartyMapUIs
	{
		// Token: 0x06000B69 RID: 2921 RVA: 0x0006988C File Offset: 0x00067A8C
		[HarmonyPostfix]
		[HarmonyPatch("UpdateNameplatesVisibility")]
		public static void Postfix(PartyNameplateWidget __instance, ref bool ____isMainParty, ref bool ____isVisibleOnMap, ref Widget ____mainPartyArrowWidget, ref TextWidget ____nameplateTextWidget, ref TextWidget ____nameplateFullNameTextWidget, ref TextWidget ____speedTextWidget, ref Widget ____speedIconWidget, ref Widget ____trackerFrame, ref MaskedTextureWidget ____partyBannerWidget)
		{
			bool flag = ____isMainParty && TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty() != null;
			if (flag)
			{
				____mainPartyArrowWidget.IsVisible = false;
				____nameplateTextWidget.IsVisible = false;
				____nameplateFullNameTextWidget.IsVisible = false;
				____speedTextWidget.IsVisible = false;
				____speedIconWidget.IsVisible = false;
				____trackerFrame.IsVisible = false;
				____partyBannerWidget.IsVisible = false;
				____isVisibleOnMap = false;
			}
		}

		// Token: 0x06000B6A RID: 2922 RVA: 0x00069901 File Offset: 0x00067B01
		public static void ForceMainPartyHide()
		{
			MobileParty.MainParty.Party.OnVisibilityChanged(false);
		}

		// Token: 0x06000B6B RID: 2923 RVA: 0x00069915 File Offset: 0x00067B15
		public static void ForceMainPartyShow()
		{
			MobileParty.MainParty.Party.OnVisibilityChanged(true);
			PartyBase.MainParty.SetVisualAsDirty();
		}
	}
}

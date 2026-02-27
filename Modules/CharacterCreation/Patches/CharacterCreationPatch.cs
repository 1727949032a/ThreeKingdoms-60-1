using System;
using System.Collections.Generic;
using HarmonyLib;
using SandBox;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterCreationContent;
using TaleWorlds.CampaignSystem.ViewModelCollection.CharacterCreation;
using TaleWorlds.Core;
using TaleWorlds.Library;
using YiGu.ThreeKingdoms.Modules.CharacterCreationPatches;

namespace YiGu.ThreeKingdoms.Modules.CharacterCreation.Patches
{
	// Token: 0x0200025A RID: 602
	[HarmonyPatch]
	internal class CharacterCreationPatch
	{
		// Token: 0x060013A5 RID: 5029 RVA: 0x000B9274 File Offset: 0x000B7474
		[HarmonyPostfix]
		[HarmonyPatch(typeof(CharacterCreationContentBase), "GetCultures")]
		private static void GetCulturesPatch(ref IEnumerable<CultureObject> __result)
		{
			List<string> list = new List<string>
			{
				"empire",
				"vlandia",
				"aserai",
				"battania",
				"khuzait",
				"sturgia"
			};
			MBList<CultureObject> mblist = new MBList<CultureObject>();
			foreach (CultureObject cultureObject in __result)
			{
				bool flag = !list.Contains(cultureObject.StringId);
				if (flag)
				{
					mblist.Add(cultureObject);
				}
			}
			__result = mblist;
		}

		// Token: 0x060013A6 RID: 5030 RVA: 0x000B9334 File Offset: 0x000B7534
		[HarmonyPrefix]
		[HarmonyPatch(typeof(CharacterCreationCultureStageVM), "SortCultureList", new Type[]
		{
			typeof(MBBindingList<CharacterCreationCultureVM>)
		})]
		private static bool SortCultureListPatch(MBBindingList<CharacterCreationCultureVM> listToWorkOn)
		{
			return false;
		}

		// Token: 0x060013A7 RID: 5031 RVA: 0x000B9348 File Offset: 0x000B7548
		[HarmonyPostfix]
		[HarmonyPatch(typeof(CharacterCreationCultureStageVM), "InitializePlayersFaceKeyAccordingToCultureSelection", new Type[]
		{
			typeof(CharacterCreationCultureVM)
		})]
		private static void InitializePlayersFaceKeyAccordingToCultureSelectionPatch(CharacterCreationCultureVM selectedCulture)
		{
			string text = "<BodyProperties version='4' age='22.21' weight='0.5000' build='0.5000' key='0015AC0E4000000E787787777778777777778777777777777777777778878878007776030777777700000000000000000000000000000000000000003EFC1082'/>";
			BodyProperties bodyProperties;
			bool flag = BodyProperties.FromString(text, ref bodyProperties);
			if (flag)
			{
				CharacterObject.PlayerCharacter.UpdatePlayerCharacterBodyProperties(bodyProperties, CharacterObject.PlayerCharacter.Race, CharacterObject.PlayerCharacter.IsFemale);
			}
		}

		// Token: 0x060013A8 RID: 5032 RVA: 0x000B938C File Offset: 0x000B758C
		[HarmonyPrefix]
		[HarmonyPatch(typeof(SandBoxGameManager), "LaunchSandboxCharacterCreation")]
		private static bool LaunchSandboxCharacterCreationPatch()
		{
			CharacterCreationState characterCreationState = Game.Current.GameStateManager.CreateState<CharacterCreationState>(new object[]
			{
				new CustomCharacterCreationContent()
			});
			Game.Current.GameStateManager.CleanAndPushState(characterCreationState, 0);
			return false;
		}
	}
}

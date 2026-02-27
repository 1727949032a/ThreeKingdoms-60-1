using System;
using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade.CustomBattle.CustomBattle;

namespace YiGu.ThreeKingdoms.Modules.CustomBattle.Patches
{
	// Token: 0x0200024D RID: 589
	[HarmonyPatch]
	internal class CustomBattlePatch
	{
		// Token: 0x0600130F RID: 4879 RVA: 0x000B57EC File Offset: 0x000B39EC
		[HarmonyPostfix]
		[HarmonyPatch(typeof(CustomBattleData), "Factions", 1)]
		private static IEnumerable<BasicCultureObject> FactionsPatch(IEnumerable<BasicCultureObject> values)
		{
			foreach (BasicCultureObject value in values)
			{
				bool flag = value.StringId == "empire";
				if (flag)
				{
					yield return value;
				}
				value = null;
			}
			IEnumerator<BasicCultureObject> enumerator = null;
			foreach (string culture in CustomBattle.Cultures)
			{
				yield return Game.Current.ObjectManager.GetObject<BasicCultureObject>(culture);
				culture = null;
			}
			List<string>.Enumerator enumerator2 = default(List<string>.Enumerator);
			yield break;
			yield break;
		}

		// Token: 0x06001310 RID: 4880 RVA: 0x000B57FC File Offset: 0x000B39FC
		[HarmonyPostfix]
		[HarmonyPatch(typeof(CustomBattleData), "Characters", 1)]
		private static IEnumerable<BasicCharacterObject> CharactersPatch(IEnumerable<BasicCharacterObject> values)
		{
			foreach (BasicCharacterObject value in values)
			{
				yield return value;
				value = null;
			}
			IEnumerator<BasicCharacterObject> enumerator = null;
			foreach (string character in CustomBattle.Characters)
			{
				yield return Game.Current.ObjectManager.GetObject<BasicCharacterObject>(character);
				character = null;
			}
			List<string>.Enumerator enumerator2 = default(List<string>.Enumerator);
			yield break;
			yield break;
		}
	}
}

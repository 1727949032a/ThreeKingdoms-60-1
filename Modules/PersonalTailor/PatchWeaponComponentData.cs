using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace YiGu.ThreeKingdoms.Modules.PersonalTailor
{
	// Token: 0x020000F6 RID: 246
	public class PatchWeaponComponentData
	{
		// Token: 0x06000619 RID: 1561 RVA: 0x0004ACF0 File Offset: 0x00048EF0
		[HarmonyPostfix]
		public static void Postfix(WeaponComponentData __instance)
		{
			bool isPolearm = __instance.IsPolearm;
			if (isPolearm)
			{
				PatchWeaponComponentData.ThrustSpeedInfo.SetValue(__instance, MathF.Ceiling((float)((int)PatchWeaponComponentData.ThrustSpeedInfo.GetValue(__instance)) * PatchWeaponComponentData.Factor));
			}
		}

		// Token: 0x040002EE RID: 750
		public static PropertyInfo ThrustSpeedInfo = typeof(WeaponComponentData).GetProperty("ThrustSpeed", AccessTools.all);

		// Token: 0x040002EF RID: 751
		public static PropertyInfo WeaponLengthInfo = typeof(WeaponComponentData).GetProperty("WeaponLength", AccessTools.all);

		// Token: 0x040002F0 RID: 752
		public static float Factor = 1.2f;
	}
}

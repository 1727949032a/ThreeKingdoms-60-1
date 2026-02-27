using System;

namespace YiGu.ThreeKingdoms.Modules.PersonalTailor.Patches
{
	// Token: 0x02000101 RID: 257
	public static class CombatStatCalculatorPatch
	{
		// Token: 0x0600062E RID: 1582 RVA: 0x0004B5C6 File Offset: 0x000497C6
		public static void Postfix(ref float __result, float thrustWeaponSpeed, float weaponWeight, float extraLinearSpeed, bool isThrown)
		{
			__result *= 1.1f;
		}
	}
}

using System;
using System.Reflection;
using System.Xml;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;

namespace YiGu.ThreeKingdoms.Modules.PersonalTailor.Patches
{
	// Token: 0x02000107 RID: 263
	public class HorseComponentPatch
	{
		// Token: 0x06000634 RID: 1588 RVA: 0x0004B72C File Offset: 0x0004992C
		public static void Init()
		{
			Type typeFromHandle = typeof(HorseComponent);
			HorseComponentPatch.ChargeDamageInfo = typeFromHandle.GetProperty("ChargeDamage", AccessTools.all);
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x0004B75A File Offset: 0x0004995A
		public static void Postfix(ref HorseComponent __instance, MBObjectManager objectManager, XmlNode node)
		{
			HorseComponentPatch.ChargeDamageInfo.SetValue(__instance, __instance.ChargeDamage * 3);
		}

		// Token: 0x040002F5 RID: 757
		public static PropertyInfo ChargeDamageInfo;
	}
}

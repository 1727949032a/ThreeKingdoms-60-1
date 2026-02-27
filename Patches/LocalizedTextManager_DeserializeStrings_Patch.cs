using System;
using System.Reflection;
using System.Xml;
using HarmonyLib;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x02000031 RID: 49
	[HarmonyPatch]
	public static class LocalizedTextManager_DeserializeStrings_Patch
	{
		// Token: 0x060000C0 RID: 192 RVA: 0x0000FD88 File Offset: 0x0000DF88
		private static MethodBase TargetMethod()
		{
			Type type = AccessTools.TypeByName("LocalizedTextManager");
			bool flag = type == null;
			if (flag)
			{
				throw new Exception("LocalizedTextManager type not found.");
			}
			MethodInfo methodInfo = AccessTools.Method(type, "DeserializeStrings", new Type[]
			{
				typeof(XmlNode),
				typeof(string)
			}, null);
			bool flag2 = methodInfo == null;
			if (flag2)
			{
				throw new Exception("DeserializeStrings method not found.");
			}
			return methodInfo;
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x0000FE01 File Offset: 0x0000E001
		private static void Prefix(ref XmlNode node, string languageId)
		{
			TKLocalizationXmlOverrideHelper.OverrideNodeText(ref node);
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x0000FE0B File Offset: 0x0000E00B
		private static void Postfix(XmlNode node, string languageId)
		{
		}
	}
}

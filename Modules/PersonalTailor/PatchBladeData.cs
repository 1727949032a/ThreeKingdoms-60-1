using System;
using System.Reflection;
using System.Xml;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;

namespace YiGu.ThreeKingdoms.Modules.PersonalTailor
{
	// Token: 0x020000F5 RID: 245
	public class PatchBladeData
	{
		// Token: 0x06000616 RID: 1558 RVA: 0x0004AC0C File Offset: 0x00048E0C
		[HarmonyPostfix]
		public static void Postfix(BladeData __instance, MBObjectManager objectManager, XmlNode childNode)
		{
			foreach (object obj in childNode.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				string name = xmlNode.Name;
				bool flag = name == "Thrust";
				if (flag)
				{
					XmlAttribute xmlAttribute = xmlNode.Attributes["damage_factor"];
					float num = float.Parse(xmlAttribute.Value);
					PatchBladeData.ThrustDamageFactorInfo.SetValue(__instance, num * PatchBladeData.Factor);
				}
			}
		}

		// Token: 0x040002EC RID: 748
		public static PropertyInfo ThrustDamageFactorInfo = typeof(BladeData).GetProperty("ThrustDamageFactor", AccessTools.all);

		// Token: 0x040002ED RID: 749
		public static float Factor = 1.25f;
	}
}

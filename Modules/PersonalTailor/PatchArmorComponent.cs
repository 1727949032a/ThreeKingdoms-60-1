using System;
using System.Reflection;
using System.Xml;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;

namespace YiGu.ThreeKingdoms.Modules.PersonalTailor
{
	// Token: 0x020000F4 RID: 244
	public class PatchArmorComponent
	{
		// Token: 0x06000613 RID: 1555 RVA: 0x0004AA2C File Offset: 0x00048C2C
		public static void Postfix(ArmorComponent __instance, MBObjectManager objectManager, XmlNode node)
		{
			int num = (node.Attributes["body_armor"] != null) ? int.Parse(node.Attributes["body_armor"].Value) : 0;
			int num2 = (node.Attributes["head_armor"] != null) ? int.Parse(node.Attributes["head_armor"].Value) : 0;
			int num3 = (node.Attributes["leg_armor"] != null) ? int.Parse(node.Attributes["leg_armor"].Value) : 0;
			int num4 = (node.Attributes["arm_armor"] != null) ? int.Parse(node.Attributes["arm_armor"].Value) : 0;
			PatchArmorComponent.BodyArmorInfo.SetValue(__instance, MathF.Ceiling((float)num * PatchArmorComponent.Factor));
			PatchArmorComponent.HeadArmorInfo.SetValue(__instance, MathF.Ceiling((float)num2 * PatchArmorComponent.Factor));
			PatchArmorComponent.LegArmorInfo.SetValue(__instance, MathF.Ceiling((float)num3 * PatchArmorComponent.Factor));
			PatchArmorComponent.ArmArmorInfo.SetValue(__instance, MathF.Ceiling((float)num4 * PatchArmorComponent.Factor));
		}

		// Token: 0x040002E7 RID: 743
		public static PropertyInfo BodyArmorInfo = typeof(ArmorComponent).GetProperty("BodyArmor", AccessTools.all);

		// Token: 0x040002E8 RID: 744
		public static PropertyInfo HeadArmorInfo = typeof(ArmorComponent).GetProperty("HeadArmor", AccessTools.all);

		// Token: 0x040002E9 RID: 745
		public static PropertyInfo LegArmorInfo = typeof(ArmorComponent).GetProperty("LegArmor", AccessTools.all);

		// Token: 0x040002EA RID: 746
		public static PropertyInfo ArmArmorInfo = typeof(ArmorComponent).GetProperty("ArmArmor", AccessTools.all);

		// Token: 0x040002EB RID: 747
		public static float Factor = 2f;
	}
}

using System;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;

namespace YiGu.ThreeKingdoms.Modules.BodyCover.Patches
{
	// Token: 0x0200027B RID: 635
	[HarmonyPatch]
	internal class BodyCoverPatch
	{
		// Token: 0x060014A2 RID: 5282 RVA: 0x000C0DCC File Offset: 0x000BEFCC
		[HarmonyPostfix]
		[HarmonyPatch(typeof(MBAgentVisuals), "AddMultiMesh", new Type[]
		{
			typeof(MetaMesh),
			typeof(BodyMeshTypes)
		})]
		private static void AddMultiMesh(MBAgentVisuals __instance, MetaMesh metaMesh, BodyMeshTypes bodyMeshIndex)
		{
			bool flag = bodyMeshIndex != 9;
			if (!flag)
			{
				Skeleton skeleton = __instance.GetSkeleton();
				bool flag2 = skeleton == null || skeleton.GetName() != "human_skeleton";
				if (!flag2)
				{
					string name = metaMesh.GetName();
					foreach (Mesh mesh in skeleton.GetAllMeshes())
					{
						bool flag3 = mesh.Name.StartsWith("sg_body_male_01") || mesh.Name.StartsWith("sg_body_female_01");
						if (flag3)
						{
							bool flag4 = mesh.Name.StartsWith("sg_body_female_01");
							bool flag5 = mesh.Name.StartsWith("sg_body_male_01_teen") || mesh.Name.StartsWith("sg_body_male_01_kid") || mesh.Name.StartsWith("sg_body_female_01_teen") || mesh.Name.StartsWith("sg_body_female_01_kid");
							bool flag6 = !flag4 && flag5 && mesh.Name != "sg_body_male_01_kid.1" && mesh.Name != "sg_body_male_01_teen.1";
							if (flag6)
							{
								flag5 = false;
							}
							Texture itemCoverTexture = BodyCover.GetItemCoverTexture(name, flag4, flag5);
							bool flag7 = itemCoverTexture != null;
							if (flag7)
							{
								Material material = mesh.GetMaterial().CreateCopy();
								material.SetTexture(0, itemCoverTexture);
								material.SetTexture(1, itemCoverTexture);
								mesh.SetMaterial(material);
							}
						}
					}
				}
			}
		}
	}
}

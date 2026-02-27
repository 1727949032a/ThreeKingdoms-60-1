using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;
using YiGu.ThreeKingdoms.Modules.PreloadShader.Models;

namespace YiGu.ThreeKingdoms.Modules.PreloadShader
{
	// Token: 0x020000DB RID: 219
	public class BuildShaderGameManager : EditorGameManager
	{
		// Token: 0x0600051D RID: 1309 RVA: 0x000467F5 File Offset: 0x000449F5
		public override void OnLoadFinished()
		{
			base.OnLoadFinished();
			this.LoadScene();
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x00046808 File Offset: 0x00044A08
		private void LoadScene()
		{
			base.Game.PlayerTroop = this.BuildCharacter("sg_shader_player", "{=*}玩家", default(BuildShaderEquipmentRoster));
			Mission mission = BannerlordMissions.OpenCustomBattleMission("battle_terrain_a", base.Game.PlayerTroop, this.GetPlayerParty(Game.Current.PlayerTroop), this.GetEnemyParty(), true, null, "", "summer", 6f);
			mission.AddMissionBehavior(new BuildShaderMissionLogic());
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x00046884 File Offset: 0x00044A84
		private CustomBattleCombatant GetPlayerParty(BasicCharacterObject playerCharacter)
		{
			BasicCultureObject @object = MBObjectManager.Instance.GetObject<BasicCultureObject>("yongliang");
			CustomBattleCombatant customBattleCombatant = new CustomBattleCombatant(new TextObject("{=*}我方队伍", null), @object, Banner.CreateRandomBanner());
			customBattleCombatant.Side = 0;
			customBattleCombatant.AddCharacter(playerCharacter, 1);
			customBattleCombatant.SetGeneral(playerCharacter);
			int num = 0;
			bool flag = false;
			List<ItemObject> list = MBObjectManager.Instance.GetObjectTypeList<ItemObject>().FindAll((ItemObject x) => x.StringId.StartsWith("sg_"));
			HashSet<string> useEquipments = new HashSet<string>();
			Func<ItemObject, bool> <>9__1;
			Func<ItemObject, bool> <>9__2;
			Func<ItemObject, bool> <>9__3;
			Func<ItemObject, bool> <>9__4;
			Func<ItemObject, bool> <>9__5;
			Func<ItemObject, bool> <>9__6;
			Func<ItemObject, bool> <>9__7;
			Func<ItemObject, bool> <>9__8;
			Func<ItemObject, bool> <>9__9;
			Func<ItemObject, bool> <>9__10;
			Func<ItemObject, bool> <>9__11;
			Func<ItemObject, bool> <>9__12;
			for (;;)
			{
				BuildShaderEquipmentRoster buildShaderEquipmentRoster = new BuildShaderEquipmentRoster
				{
					Items = new string[5]
				};
				string[] items = buildShaderEquipmentRoster.Items;
				int num2 = 0;
				IEnumerable<ItemObject> source = list;
				Func<ItemObject, bool> predicate;
				if ((predicate = <>9__1) == null)
				{
					predicate = (<>9__1 = ((ItemObject x) => !useEquipments.Contains(x.StringId) && (x.Type == 2 || x.Type == 3 || x.Type == 4)));
				}
				ItemObject itemObject = source.FirstOrDefault(predicate);
				items[num2] = ((itemObject != null) ? itemObject.StringId : null);
				bool flag2 = !string.IsNullOrEmpty(buildShaderEquipmentRoster.Items[0]);
				if (flag2)
				{
					useEquipments.Add(buildShaderEquipmentRoster.Items[0]);
				}
				string[] items2 = buildShaderEquipmentRoster.Items;
				int num3 = 1;
				IEnumerable<ItemObject> source2 = list;
				Func<ItemObject, bool> predicate2;
				if ((predicate2 = <>9__2) == null)
				{
					predicate2 = (<>9__2 = ((ItemObject x) => !useEquipments.Contains(x.StringId) && x.Type == 7));
				}
				ItemObject itemObject2 = source2.FirstOrDefault(predicate2);
				items2[num3] = ((itemObject2 != null) ? itemObject2.StringId : null);
				bool flag3 = !string.IsNullOrEmpty(buildShaderEquipmentRoster.Items[1]);
				if (flag3)
				{
					useEquipments.Add(buildShaderEquipmentRoster.Items[1]);
				}
				string[] items3 = buildShaderEquipmentRoster.Items;
				int num4 = 2;
				IEnumerable<ItemObject> source3 = list;
				Func<ItemObject, bool> predicate3;
				if ((predicate3 = <>9__3) == null)
				{
					predicate3 = (<>9__3 = ((ItemObject x) => !useEquipments.Contains(x.StringId) && (x.Type == 9 || x.Type == 8 || x.Type == 16 || x.Type == 17 || x.Type == 10)));
				}
				ItemObject itemObject3 = source3.FirstOrDefault(predicate3);
				items3[num4] = ((itemObject3 != null) ? itemObject3.StringId : null);
				bool flag4 = !string.IsNullOrEmpty(buildShaderEquipmentRoster.Items[2]);
				if (flag4)
				{
					useEquipments.Add(buildShaderEquipmentRoster.Items[2]);
				}
				string[] items4 = buildShaderEquipmentRoster.Items;
				int num5 = 3;
				IEnumerable<ItemObject> source4 = list;
				Func<ItemObject, bool> predicate4;
				if ((predicate4 = <>9__4) == null)
				{
					predicate4 = (<>9__4 = ((ItemObject x) => !useEquipments.Contains(x.StringId) && (x.Type == 5 || x.Type == 6 || x.Type == 18)));
				}
				ItemObject itemObject4 = source4.FirstOrDefault(predicate4);
				items4[num5] = ((itemObject4 != null) ? itemObject4.StringId : null);
				bool flag5 = !string.IsNullOrEmpty(buildShaderEquipmentRoster.Items[3]);
				if (flag5)
				{
					useEquipments.Add(buildShaderEquipmentRoster.Items[3]);
				}
				string[] items5 = buildShaderEquipmentRoster.Items;
				int num6 = 4;
				IEnumerable<ItemObject> source5 = list;
				Func<ItemObject, bool> predicate5;
				if ((predicate5 = <>9__5) == null)
				{
					predicate5 = (<>9__5 = ((ItemObject x) => !useEquipments.Contains(x.StringId) && x.Type == 24));
				}
				ItemObject itemObject5 = source5.FirstOrDefault(predicate5);
				items5[num6] = ((itemObject5 != null) ? itemObject5.StringId : null);
				bool flag6 = !string.IsNullOrEmpty(buildShaderEquipmentRoster.Items[4]);
				if (flag6)
				{
					useEquipments.Add(buildShaderEquipmentRoster.Items[4]);
				}
				IEnumerable<ItemObject> source6 = list;
				Func<ItemObject, bool> predicate6;
				if ((predicate6 = <>9__6) == null)
				{
					predicate6 = (<>9__6 = ((ItemObject x) => !useEquipments.Contains(x.StringId) && x.Type == 12));
				}
				ItemObject itemObject6 = source6.FirstOrDefault(predicate6);
				buildShaderEquipmentRoster.Head = ((itemObject6 != null) ? itemObject6.StringId : null);
				bool flag7 = !string.IsNullOrEmpty(buildShaderEquipmentRoster.Head);
				if (flag7)
				{
					useEquipments.Add(buildShaderEquipmentRoster.Head);
				}
				IEnumerable<ItemObject> source7 = list;
				Func<ItemObject, bool> predicate7;
				if ((predicate7 = <>9__7) == null)
				{
					predicate7 = (<>9__7 = ((ItemObject x) => !useEquipments.Contains(x.StringId) && x.Type == 13));
				}
				ItemObject itemObject7 = source7.FirstOrDefault(predicate7);
				buildShaderEquipmentRoster.Body = ((itemObject7 != null) ? itemObject7.StringId : null);
				bool flag8 = !string.IsNullOrEmpty(buildShaderEquipmentRoster.Body);
				if (flag8)
				{
					useEquipments.Add(buildShaderEquipmentRoster.Body);
				}
				IEnumerable<ItemObject> source8 = list;
				Func<ItemObject, bool> predicate8;
				if ((predicate8 = <>9__8) == null)
				{
					predicate8 = (<>9__8 = ((ItemObject x) => !useEquipments.Contains(x.StringId) && x.Type == 14));
				}
				ItemObject itemObject8 = source8.FirstOrDefault(predicate8);
				buildShaderEquipmentRoster.Leg = ((itemObject8 != null) ? itemObject8.StringId : null);
				bool flag9 = !string.IsNullOrEmpty(buildShaderEquipmentRoster.Leg);
				if (flag9)
				{
					useEquipments.Add(buildShaderEquipmentRoster.Leg);
				}
				IEnumerable<ItemObject> source9 = list;
				Func<ItemObject, bool> predicate9;
				if ((predicate9 = <>9__9) == null)
				{
					predicate9 = (<>9__9 = ((ItemObject x) => !useEquipments.Contains(x.StringId) && x.Type == 22));
				}
				ItemObject itemObject9 = source9.FirstOrDefault(predicate9);
				buildShaderEquipmentRoster.Cape = ((itemObject9 != null) ? itemObject9.StringId : null);
				bool flag10 = !string.IsNullOrEmpty(buildShaderEquipmentRoster.Cape);
				if (flag10)
				{
					useEquipments.Add(buildShaderEquipmentRoster.Cape);
				}
				IEnumerable<ItemObject> source10 = list;
				Func<ItemObject, bool> predicate10;
				if ((predicate10 = <>9__10) == null)
				{
					predicate10 = (<>9__10 = ((ItemObject x) => !useEquipments.Contains(x.StringId) && x.Type == 15));
				}
				ItemObject itemObject10 = source10.FirstOrDefault(predicate10);
				buildShaderEquipmentRoster.Gloves = ((itemObject10 != null) ? itemObject10.StringId : null);
				bool flag11 = !string.IsNullOrEmpty(buildShaderEquipmentRoster.Gloves);
				if (flag11)
				{
					useEquipments.Add(buildShaderEquipmentRoster.Gloves);
				}
				IEnumerable<ItemObject> source11 = list;
				Func<ItemObject, bool> predicate11;
				if ((predicate11 = <>9__11) == null)
				{
					predicate11 = (<>9__11 = ((ItemObject x) => !useEquipments.Contains(x.StringId) && x.Type == 1));
				}
				ItemObject itemObject11 = source11.FirstOrDefault(predicate11);
				buildShaderEquipmentRoster.Horse = ((itemObject11 != null) ? itemObject11.StringId : null);
				bool flag12 = !string.IsNullOrEmpty(buildShaderEquipmentRoster.Horse);
				if (flag12)
				{
					useEquipments.Add(buildShaderEquipmentRoster.Horse);
				}
				IEnumerable<ItemObject> source12 = list;
				Func<ItemObject, bool> predicate12;
				if ((predicate12 = <>9__12) == null)
				{
					predicate12 = (<>9__12 = ((ItemObject x) => !useEquipments.Contains(x.StringId) && x.Type == 23));
				}
				ItemObject itemObject12 = source12.FirstOrDefault(predicate12);
				buildShaderEquipmentRoster.HorseHarness = ((itemObject12 != null) ? itemObject12.StringId : null);
				bool flag13 = !string.IsNullOrEmpty(buildShaderEquipmentRoster.HorseHarness);
				if (flag13)
				{
					useEquipments.Add(buildShaderEquipmentRoster.HorseHarness);
				}
				bool flag14 = string.IsNullOrEmpty(buildShaderEquipmentRoster.Head) && string.IsNullOrEmpty(buildShaderEquipmentRoster.Body) && string.IsNullOrEmpty(buildShaderEquipmentRoster.Leg) && string.IsNullOrEmpty(buildShaderEquipmentRoster.Cape) && string.IsNullOrEmpty(buildShaderEquipmentRoster.Gloves) && string.IsNullOrEmpty(buildShaderEquipmentRoster.Horse) && string.IsNullOrEmpty(buildShaderEquipmentRoster.HorseHarness);
				if (flag14)
				{
					flag = (buildShaderEquipmentRoster.Items.FirstOrDefault((string item) => !string.IsNullOrEmpty(item)) == null);
				}
				bool flag15 = flag;
				if (flag15)
				{
					break;
				}
				BasicCharacterObject basicCharacterObject = this.BuildCharacter(string.Format("sg_shader_sol_{0}", num), "{=*}临时角色", buildShaderEquipmentRoster);
				customBattleCombatant.AddCharacter(basicCharacterObject, 1);
				num++;
			}
			return customBattleCombatant;
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x00046EDC File Offset: 0x000450DC
		private CustomBattleCombatant GetEnemyParty()
		{
			BasicCultureObject @object = MBObjectManager.Instance.GetObject<BasicCultureObject>("empire");
			BasicCharacterObject object2 = MBObjectManager.Instance.GetObject<BasicCharacterObject>("imperial_recruit");
			CustomBattleCombatant customBattleCombatant = new CustomBattleCombatant(new TextObject("{=*}敌方队伍", null), @object, Banner.CreateRandomBanner());
			customBattleCombatant.AddCharacter(this.BuildCharacter("sg_shader_enemy", "{=*}敌人", default(BuildShaderEquipmentRoster)), 1);
			customBattleCombatant.Side = 1;
			return customBattleCombatant;
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x00046F54 File Offset: 0x00045154
		private BasicCharacterObject BuildCharacter(string id, string name, BuildShaderEquipmentRoster equipmentRoster)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(string.Concat(new string[]
			{
				"<NPCCharacter id=\"",
				id,
				"\" default_group=\"Infantry\" level=\"6\" name=\"",
				name,
				"\" occupation=\"Soldier\" is_basic_troop=\"true\" culture=\"Culture.empire\">"
			}));
			stringBuilder.AppendLine("  <face>");
			stringBuilder.AppendLine("    <face_key_template value=\"BodyProperty.fighter_empire\" />");
			stringBuilder.AppendLine("  </face>");
			stringBuilder.AppendLine("  <skills>");
			stringBuilder.AppendLine("    <skill id=\"Athletics\" value=\"1000\" />");
			stringBuilder.AppendLine("    <skill id=\"Riding\" value=\"1000\" />");
			stringBuilder.AppendLine("    <skill id=\"OneHanded\" value=\"1000\" />");
			stringBuilder.AppendLine("    <skill id=\"TwoHanded\" value=\"1000\" />");
			stringBuilder.AppendLine("    <skill id=\"Polearm\" value=\"1000\" />");
			stringBuilder.AppendLine("    <skill id=\"Bow\" value=\"1000\" />");
			stringBuilder.AppendLine("    <skill id=\"Crossbow\" value=\"1000\" />");
			stringBuilder.AppendLine("    <skill id=\"Throwing\" value=\"1000\" />");
			stringBuilder.AppendLine("  </skills>");
			stringBuilder.AppendLine("  <upgrade_targets>");
			stringBuilder.AppendLine("    <upgrade_target id=\"NPCCharacter.imperial_infantryman\" />");
			stringBuilder.AppendLine("    <upgrade_target id=\"NPCCharacter.imperial_archer\" />");
			stringBuilder.AppendLine("  </upgrade_targets>");
			stringBuilder.AppendLine("  <Equipments>");
			stringBuilder.AppendLine("    <EquipmentRoster>");
			bool flag = equipmentRoster.Items != null;
			if (flag)
			{
				for (int i = 0; i < equipmentRoster.Items.Length; i++)
				{
					stringBuilder.AppendLine(string.Format("      <equipment slot=\"Item{0}\" id=\"Item.{1}\" />", i, equipmentRoster.Items[i]));
				}
			}
			bool flag2 = !string.IsNullOrEmpty(equipmentRoster.Head);
			if (flag2)
			{
				stringBuilder.AppendLine("      <equipment slot=\"Head\" id=\"Item." + equipmentRoster.Head + "\" />");
			}
			bool flag3 = !string.IsNullOrEmpty(equipmentRoster.Body);
			if (flag3)
			{
				stringBuilder.AppendLine("      <equipment slot=\"Body\" id=\"Item." + equipmentRoster.Body + "\" />");
			}
			bool flag4 = !string.IsNullOrEmpty(equipmentRoster.Leg);
			if (flag4)
			{
				stringBuilder.AppendLine("      <equipment slot=\"Leg\" id=\"Item." + equipmentRoster.Leg + "\" />");
			}
			bool flag5 = !string.IsNullOrEmpty(equipmentRoster.Cape);
			if (flag5)
			{
				stringBuilder.AppendLine("      <equipment slot=\"Cape\" id=\"Item." + equipmentRoster.Cape + "\" />");
			}
			bool flag6 = !string.IsNullOrEmpty(equipmentRoster.Gloves);
			if (flag6)
			{
				stringBuilder.AppendLine("      <equipment slot=\"Gloves\" id=\"Item." + equipmentRoster.Gloves + "\" />");
			}
			bool flag7 = !string.IsNullOrEmpty(equipmentRoster.Horse);
			if (flag7)
			{
				stringBuilder.AppendLine("      <equipment slot=\"Horse\" id=\"Item." + equipmentRoster.Horse + "\" />");
			}
			bool flag8 = !string.IsNullOrEmpty(equipmentRoster.HorseHarness);
			if (flag8)
			{
				stringBuilder.AppendLine("      <equipment slot=\"HorseHarness\" id=\"Item." + equipmentRoster.HorseHarness + "\" />");
			}
			stringBuilder.AppendLine("    </EquipmentRoster>");
			stringBuilder.AppendLine("    <EquipmentSet id=\"empire_troop_civilian_template_t1\" civilian=\"true\" />");
			stringBuilder.AppendLine("  </Equipments>");
			stringBuilder.AppendLine("</NPCCharacter>");
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(stringBuilder.ToString());
			BasicCharacterObject basicCharacterObject = new BasicCharacterObject();
			basicCharacterObject.Deserialize(MBObjectManager.Instance, xmlDocument.DocumentElement);
			return basicCharacterObject;
		}
	}
}

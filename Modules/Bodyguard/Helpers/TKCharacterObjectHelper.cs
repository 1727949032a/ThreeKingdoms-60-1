using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Xml;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;

namespace YiGu.ThreeKingdoms.Modules.Bodyguard.Helpers
{
	// Token: 0x02000264 RID: 612
	public static class TKCharacterObjectHelper
	{
		// Token: 0x060013C7 RID: 5063 RVA: 0x000BAFB4 File Offset: 0x000B91B4
		public static CharacterObject CreateDynamicCharacterObject(CharacterObject characterTemplate, string characterId, string characterName, Equipment battleEquipment, Equipment civilianEquipment, string xmlPath)
		{
			if (characterTemplate == null)
			{
				characterTemplate = TKCharacterObjectHelper.LoadBodyguard(xmlPath);
			}
			if (characterName == null)
			{
				characterName = characterTemplate.Name.ToString();
			}
			if (battleEquipment == null)
			{
				battleEquipment = characterTemplate.AllEquipments.FirstOrDefault((Equipment equipment) => !equipment.IsCivilian);
			}
			if (civilianEquipment == null)
			{
				civilianEquipment = characterTemplate.AllEquipments.FirstOrDefault((Equipment equipment) => equipment.IsCivilian);
			}
			characterTemplate.Serialize(characterId, characterName, battleEquipment, civilianEquipment, xmlPath);
			return TKCharacterObjectHelper.LoadBodyguard(xmlPath);
		}

		// Token: 0x060013C8 RID: 5064 RVA: 0x000BB058 File Offset: 0x000B9258
		public static void Serialize(this CharacterObject characterTemplate, string characterId, string characterName, Equipment battleEquipment, Equipment civilianEquipment, string xmlPath)
		{
			XmlDocument xmlDocument = new XmlDocument();
			XmlDeclaration newChild = xmlDocument.CreateXmlDeclaration("1.0", "utf-8", null);
			xmlDocument.AppendChild(newChild);
			XmlElement xmlElement = xmlDocument.CreateElement("NPCCharacters");
			XmlElement xmlElement2 = xmlDocument.CreateElement("NPCCharacter");
			xmlElement2.SetAttribute("id", characterId);
			xmlElement2.SetAttribute("default_group", characterTemplate.GetFormationClass().ToString());
			xmlElement2.SetAttribute("level", characterTemplate.Level.ToString());
			xmlElement2.SetAttribute("name", characterName);
			xmlElement2.SetAttribute("occupation", characterTemplate.Occupation.ToString());
			xmlElement2.SetAttribute("is_basic_troop", characterTemplate.IsBasicTroop.ToString());
			xmlElement2.SetAttribute("culture", "Culture." + characterTemplate.Culture.StringId);
			bool isFemale = characterTemplate.IsFemale;
			if (isFemale)
			{
				xmlElement2.SetAttribute("is_female", characterTemplate.IsFemale.ToString());
			}
			xmlElement2.SetAttribute("is_template", "false");
			xmlElement2.SetAttribute("is_child_template", "false");
			xmlElement2.SetAttribute("is_hidden_encyclopedia", "false");
			XmlElement xmlElement3 = xmlDocument.CreateElement("face");
			XmlElement xmlElement4 = xmlDocument.CreateElement("face_key_template");
			xmlElement4.SetAttribute("value", "BodyProperty." + characterTemplate.BodyPropertyRange.StringId);
			xmlElement3.AppendChild(xmlElement4);
			xmlElement2.AppendChild(xmlElement3);
			XmlElement xmlElement5 = xmlDocument.CreateElement("skills");
			foreach (SkillObject skillObject in Skills.All)
			{
				int skillValue = characterTemplate.GetSkillValue(skillObject);
				bool flag = skillValue > 0;
				if (flag)
				{
					XmlElement xmlElement6 = xmlDocument.CreateElement("skill");
					xmlElement6.SetAttribute("id", skillObject.StringId);
					xmlElement6.SetAttribute("value", skillValue.ToString());
					xmlElement5.AppendChild(xmlElement6);
				}
			}
			xmlElement2.AppendChild(xmlElement5);
			XmlElement xmlElement7 = xmlDocument.CreateElement("upgrade_targets");
			foreach (CharacterObject characterObject in characterTemplate.UpgradeTargets)
			{
				XmlElement xmlElement8 = xmlDocument.CreateElement("upgrade_target");
				xmlElement8.SetAttribute("id", characterObject.StringId);
				xmlElement7.AppendChild(xmlElement8);
			}
			xmlElement2.AppendChild(xmlElement7);
			XmlElement xmlElement9 = xmlDocument.CreateElement("Equipments");
			XmlElement xmlElement10 = xmlDocument.CreateElement("EquipmentRoster");
			xmlElement10.SetAttribute("civilian", "false");
			bool flag2 = battleEquipment != null;
			if (flag2)
			{
				for (int j = 0; j < 12; j++)
				{
					EquipmentElement equipmentFromSlot = battleEquipment.GetEquipmentFromSlot(j);
					bool flag3 = equipmentFromSlot.Item != null;
					if (flag3)
					{
						XmlElement xmlElement11 = xmlDocument.CreateElement("equipment");
						xmlElement11.SetAttribute("slot", TKCharacterObjectHelper.EquipmentSlotDict[j]);
						xmlElement11.SetAttribute("id", "Item." + equipmentFromSlot.Item.StringId);
						xmlElement10.AppendChild(xmlElement11);
					}
				}
			}
			xmlElement9.AppendChild(xmlElement10);
			XmlElement xmlElement12 = xmlDocument.CreateElement("EquipmentRoster");
			xmlElement12.SetAttribute("civilian", "true");
			bool flag4 = civilianEquipment != null;
			if (flag4)
			{
				for (int k = 0; k < 12; k++)
				{
					EquipmentElement equipmentFromSlot2 = civilianEquipment.GetEquipmentFromSlot(k);
					bool flag5 = equipmentFromSlot2.Item != null;
					if (flag5)
					{
						XmlElement xmlElement13 = xmlDocument.CreateElement("equipment");
						xmlElement13.SetAttribute("slot", TKCharacterObjectHelper.EquipmentSlotDict[k]);
						xmlElement13.SetAttribute("id", "Item." + equipmentFromSlot2.Item.StringId);
						xmlElement12.AppendChild(xmlElement13);
					}
				}
			}
			else
			{
				XmlElement xmlElement14 = xmlDocument.CreateElement("EquipmentSet");
				xmlElement14.SetAttribute("id", "lz_han_troops_equipment_template");
				xmlElement14.SetAttribute("civilian", "true");
				xmlElement9.AppendChild(xmlElement14);
			}
			xmlElement9.AppendChild(xmlElement12);
			xmlElement2.AppendChild(xmlElement9);
			xmlElement.AppendChild(xmlElement2);
			xmlDocument.AppendChild(xmlElement);
			xmlDocument.Save(xmlPath);
		}

		// Token: 0x060013C9 RID: 5065 RVA: 0x000BB508 File Offset: 0x000B9708
		public static CharacterObject LoadBodyguard(string bodyguardXml)
		{
			XmlDocument xmlDocument = new XmlDocument();
			try
			{
				xmlDocument.Load(bodyguardXml);
				XmlNode xmlNode = xmlDocument.SelectSingleNode("//NPCCharacter");
				bool flag = xmlNode != null;
				if (flag)
				{
					return (CharacterObject)MBObjectManager.Instance.CreateObjectFromXmlNode(xmlNode);
				}
			}
			catch
			{
			}
			XmlElement xmlElement = xmlDocument.CreateElement("NPCCharacters");
			XmlElement xmlElement2 = xmlDocument.CreateElement("NPCCharacter");
			xmlElement2.SetAttribute("id", TKCharacterObjectHelper.BodyguardCharacterId);
			xmlElement2.SetAttribute("default_group", "Infantry");
			xmlElement2.SetAttribute("level", "36");
			xmlElement2.SetAttribute("name", "亲卫");
			xmlElement2.SetAttribute("is_female", "false");
			xmlElement2.SetAttribute("is_basic_troop", "true");
			xmlElement2.SetAttribute("occupation", "Soldier");
			xmlElement2.SetAttribute("culture", "Culture.bingzhou");
			XmlElement xmlElement3 = xmlDocument.CreateElement("face");
			XmlElement xmlElement4 = xmlDocument.CreateElement("BodyProperties");
			xmlElement4.SetAttribute("version", "4");
			xmlElement4.SetAttribute("age", "25.57");
			xmlElement4.SetAttribute("weight", "0.3164");
			xmlElement4.SetAttribute("build", "0.2485");
			xmlElement4.SetAttribute("key", "0005D80E400000017877877777787777777787777777777777777777788788780044500304777777000000000000000000000000000000000000000010881080");
			xmlElement3.AppendChild(xmlElement4);
			XmlElement xmlElement5 = xmlDocument.CreateElement("BodyPropertiesMax");
			xmlElement5.SetAttribute("version", "4");
			xmlElement5.SetAttribute("age", "39");
			xmlElement5.SetAttribute("weight", "0.7223");
			xmlElement5.SetAttribute("build", "0.7052");
			xmlElement5.SetAttribute("key", "0010AC0FC000370F78778777777877777777877777777777777777777887887800B450030B777777000000000000000000000000000000000000000061801085");
			xmlElement3.AppendChild(xmlElement5);
			xmlElement2.AppendChild(xmlElement3);
			XmlElement xmlElement6 = xmlDocument.CreateElement("skills");
			ValueTuple<string, string>[] array = new ValueTuple<string, string>[]
			{
				new ValueTuple<string, string>("Athletics", "245"),
				new ValueTuple<string, string>("Riding", "35"),
				new ValueTuple<string, string>("OneHanded", "115"),
				new ValueTuple<string, string>("TwoHanded", "55"),
				new ValueTuple<string, string>("Polearm", "320"),
				new ValueTuple<string, string>("Bow", "30"),
				new ValueTuple<string, string>("Crossbow", "30"),
				new ValueTuple<string, string>("Throwing", "50")
			};
			foreach (ValueTuple<string, string> valueTuple in array)
			{
				string item = valueTuple.Item1;
				string item2 = valueTuple.Item2;
				XmlElement xmlElement7 = xmlDocument.CreateElement("skill");
				xmlElement7.SetAttribute("id", item);
				xmlElement7.SetAttribute("value", item2);
				xmlElement6.AppendChild(xmlElement7);
			}
			xmlElement2.AppendChild(xmlElement6);
			XmlElement xmlElement8 = xmlDocument.CreateElement("Equipments");
			XmlElement xmlElement9 = xmlDocument.CreateElement("EquipmentRoster");
			ValueTuple<string, string>[] array3 = new ValueTuple<string, string>[]
			{
				new ValueTuple<string, string>("Item0", "Item.lz_spear_yongliang_04"),
				new ValueTuple<string, string>("Head", "Item.sg_ar_c01_s7002_head"),
				new ValueTuple<string, string>("Cape", "Item.sg_ar_c01_s7002_shoulder"),
				new ValueTuple<string, string>("Body", "Item.sg_ar_c01_s7002_body"),
				new ValueTuple<string, string>("Gloves", "Item.sg_ar_c01_s7002_arm"),
				new ValueTuple<string, string>("Leg", "Item.sg_ar_c01_s7002_leg")
			};
			foreach (ValueTuple<string, string> valueTuple2 in array3)
			{
				string item3 = valueTuple2.Item1;
				string item4 = valueTuple2.Item2;
				XmlElement xmlElement10 = xmlDocument.CreateElement("equipment");
				xmlElement10.SetAttribute("slot", item3);
				xmlElement10.SetAttribute("id", item4);
				xmlElement9.AppendChild(xmlElement10);
			}
			xmlElement8.AppendChild(xmlElement9);
			XmlElement xmlElement11 = xmlDocument.CreateElement("EquipmentRoster");
			xmlElement11.SetAttribute("civilian", "true");
			ValueTuple<string, string>[] array5 = new ValueTuple<string, string>[]
			{
				new ValueTuple<string, string>("Item0", "Item.sg_sword_014_1h"),
				new ValueTuple<string, string>("Item1", "Item.lz_hsd_han_06"),
				new ValueTuple<string, string>("Item2", "Item.lz_ji_han_02"),
				new ValueTuple<string, string>("Item3", "Item.sg_throwing_knife_whole_001"),
				new ValueTuple<string, string>("Head", "Item.lz_yanzhou_mao_07"),
				new ValueTuple<string, string>("Body", "Item.lz_cloth_troop_01"),
				new ValueTuple<string, string>("Gloves", "Item.lz_arm_nv_01"),
				new ValueTuple<string, string>("Leg", "Item.lz_yanzhou_xie_01")
			};
			foreach (ValueTuple<string, string> valueTuple3 in array5)
			{
				string item5 = valueTuple3.Item1;
				string item6 = valueTuple3.Item2;
				XmlElement xmlElement12 = xmlDocument.CreateElement("equipment");
				xmlElement12.SetAttribute("slot", item5);
				xmlElement12.SetAttribute("id", item6);
				xmlElement11.AppendChild(xmlElement12);
			}
			xmlElement8.AppendChild(xmlElement11);
			xmlElement2.AppendChild(xmlElement8);
			xmlElement.AppendChild(xmlElement2);
			xmlDocument.AppendChild(xmlElement);
			xmlDocument.Save(bodyguardXml);
			return (CharacterObject)MBObjectManager.Instance.CreateObjectFromXmlNode(xmlElement2);
		}

		// Token: 0x060013CA RID: 5066 RVA: 0x000BBAD0 File Offset: 0x000B9CD0
		private static List<EquipmentElement> GetTroopEquipment(Equipment equipment)
		{
			List<EquipmentElement> list = new List<EquipmentElement>();
			for (int i = 0; i < 12; i++)
			{
				list.Add(equipment[i]);
			}
			return list;
		}

		// Token: 0x060013CB RID: 5067 RVA: 0x000BBB0C File Offset: 0x000B9D0C
		public static string GenerateSixUniqueCode(string saveName)
		{
			string result;
			using (SHA256 sha = SHA256.Create())
			{
				byte[] inArray = sha.ComputeHash(Encoding.UTF8.GetBytes(saveName));
				string text = Convert.ToBase64String(inArray);
				text = text.Replace('/', 'A').Replace('\\', 'B').Replace('+', 'C');
				string text2 = text.Substring(0, 6);
				result = text2;
			}
			return result;
		}

		// Token: 0x0400095A RID: 2394
		public static readonly string BodyguardCharacterId = "tk_player_bodyguard_00";

		// Token: 0x0400095B RID: 2395
		private static readonly Dictionary<EquipmentIndex, string> EquipmentSlotDict = new Dictionary<EquipmentIndex, string>
		{
			{
				0,
				"Item0"
			},
			{
				1,
				"Item1"
			},
			{
				2,
				"Item2"
			},
			{
				3,
				"Item3"
			},
			{
				4,
				"Banner"
			},
			{
				5,
				"Head"
			},
			{
				6,
				"Body"
			},
			{
				7,
				"Leg"
			},
			{
				8,
				"Gloves"
			},
			{
				9,
				"Cape"
			},
			{
				10,
				"Horse"
			},
			{
				11,
				"HorseHarness"
			}
		};
	}
}

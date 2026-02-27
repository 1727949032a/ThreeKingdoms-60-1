using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using Serilog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem
{
	// Token: 0x02000110 RID: 272
	public static class OfficialPositionHelper
	{
		// Token: 0x06000647 RID: 1607 RVA: 0x0004BF4C File Offset: 0x0004A14C
		public static OfficialPosition ConvertWrapper(OfficialPositionCSVWrapper wrapper)
		{
			HashSet<string> source = OfficialPositionHelper.ParseAvailableForces(wrapper.AvailableForces);
			int supportWageFromForce = OfficialPositionHelper.ParseSupportWageFromForce(wrapper.SupportWageFromForce);
			TextObject nameObject = new TextObject("{=" + wrapper.ID + "}" + wrapper.Name, null);
			OfficialPositionAward[] awardsForPromotion = OfficialPositionHelper.ParseAwardForPromotion(wrapper.AwardsForPromotion);
			OfficialPositionBuff[] buffsOfPromotion = OfficialPositionHelper.ParseBuffForPromotion(wrapper.BuffsOfThisPosition);
			return new OfficialPosition(wrapper.ID, wrapper.Level, nameObject, wrapper.AttachedTo, new Dictionary<Kingdom, OfficialPosition>(), source.ToArray<string>(), wrapper.MeritNeeded, wrapper.PartySizeLimitBonus, wrapper.CompanionNumberBonus, wrapper.ArmyNumberBonus, wrapper.DailyWage, supportWageFromForce, wrapper.SupportFoodRatioFromForce, wrapper.CanPlayerControlHimself, wrapper.CanPlayerInPolitics, awardsForPromotion, buffsOfPromotion, wrapper.Type, wrapper.UnlockCondition, wrapper.InfluenceBuff);
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x0004C020 File Offset: 0x0004A220
		private static HashSet<string> ParseAvailableForces(string availableForcesStr)
		{
			string[] array = availableForcesStr.Split(new char[]
			{
				'|'
			});
			HashSet<string> hashSet = new HashSet<string>();
			foreach (string text in array)
			{
				bool flag = !string.IsNullOrEmpty(text);
				if (flag)
				{
					hashSet.Add(text);
				}
			}
			return hashSet;
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x0004C080 File Offset: 0x0004A280
		private static int ParseSupportWageFromForce(string wageFromForceStr)
		{
			bool flag = wageFromForceStr == "所有士兵的俸禄";
			int result;
			if (flag)
			{
				result = -1;
			}
			else
			{
				int num = 0;
				while (wageFromForceStr.Length > 0)
				{
					int num2;
					int.TryParse(wageFromForceStr.Substring(0, wageFromForceStr.IndexOf('{')), out num2);
					int level;
					int.TryParse(wageFromForceStr.Substring(wageFromForceStr.IndexOf('{') + 1, wageFromForceStr.IndexOf('}') - wageFromForceStr.IndexOf('{') - 1), out level);
					num += num2 * OfficialPositionHelper.GetTroopWageAtLevelOfCertainKingdom(Clan.PlayerClan.Kingdom, level);
					TKLog.Instance.Debug("NumberOfSoldier=" + wageFromForceStr.Substring(0, wageFromForceStr.IndexOf('{')) + ", TierOfSoldier=" + wageFromForceStr.Substring(wageFromForceStr.IndexOf('{') + 1, wageFromForceStr.IndexOf('}') - wageFromForceStr.IndexOf('{') - 1));
					try
					{
						wageFromForceStr = wageFromForceStr.Substring(wageFromForceStr.IndexOf('}') + 1);
					}
					catch (IndexOutOfRangeException)
					{
						break;
					}
				}
				result = num;
			}
			return result;
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x0004C194 File Offset: 0x0004A394
		private static int GetTroopWageAtLevelOfCertainKingdom(Kingdom kingdom, int level)
		{
			bool flag = kingdom == null;
			int result;
			if (flag)
			{
				result = 0;
			}
			else
			{
				CharacterObject basicTroop = kingdom.BasicTroop;
				bool flag2 = basicTroop.Level == level;
				if (flag2)
				{
					result = basicTroop.TroopWage;
				}
				else
				{
					CharacterObject[] array = basicTroop.UpgradeTargets;
					while (array != null && array.Length > 0)
					{
						List<CharacterObject> list = new List<CharacterObject>();
						foreach (CharacterObject characterObject in array)
						{
							bool flag3 = characterObject.Level == level;
							if (flag3)
							{
								return characterObject.TroopWage;
							}
							CharacterObject[] upgradeTargets = characterObject.UpgradeTargets;
							bool flag4 = upgradeTargets != null && upgradeTargets.Length > 0;
							if (flag4)
							{
								list.AddRange(characterObject.UpgradeTargets);
							}
						}
						bool flag5 = list.Count > 0;
						if (!flag5)
						{
							return 0;
						}
						array = list.ToArray();
					}
					result = 0;
				}
			}
			return result;
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x0004C290 File Offset: 0x0004A490
		private static OfficialPositionAward[] ParseAwardForPromotion(string awardForPromotionStr)
		{
			string[] array = awardForPromotionStr.Split(new char[]
			{
				'|'
			});
			List<OfficialPositionAward> list = new List<OfficialPositionAward>();
			for (int i = 0; i < array.Length; i++)
			{
				bool flag = !string.IsNullOrEmpty(array[i]) && array[i].IndexOf('{') != -1 && array[i].IndexOf('}') != -1;
				if (flag)
				{
					string text = array[i].Substring(0, array[i].IndexOf('{'));
					string text2 = text;
					string a = text2;
					if (!(a == "影响力"))
					{
						if (!(a == "钱"))
						{
							TKLog.Instance.Debug("Unknown award category=" + text);
						}
						else
						{
							OfficialPositionAward item = new OfficialPositionAward
							{
								AwardCategory = OfficialPositionAwardCategory.Gold
							};
							int awardValue;
							int.TryParse(array[i].Substring(array[i].IndexOf('{') + 1, array[i].IndexOf('}') - array[i].IndexOf('{') - 1), out awardValue);
							item.AwardValue = awardValue;
							list.Add(item);
							TKLog.Instance.Debug("AwardCategory=" + text + ", AwardValue=" + awardValue.ToString());
						}
					}
					else
					{
						OfficialPositionAward item = new OfficialPositionAward
						{
							AwardCategory = OfficialPositionAwardCategory.Influence
						};
						int awardValue;
						int.TryParse(array[i].Substring(array[i].IndexOf('{') + 1, array[i].IndexOf('}') - array[i].IndexOf('{') - 1), out awardValue);
						item.AwardValue = awardValue;
						list.Add(item);
						TKLog.Instance.Debug("AwardCategory=" + text + ", AwardValue=" + awardValue.ToString());
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x0004C46C File Offset: 0x0004A66C
		private static OfficialPositionBuff[] ParseBuffForPromotion(string buffOfPositionStr)
		{
			string[] array = buffOfPositionStr.Split(new char[]
			{
				'|'
			});
			List<OfficialPositionBuff> list = new List<OfficialPositionBuff>();
			for (int i = 0; i < array.Length; i++)
			{
				bool flag = !string.IsNullOrEmpty(array[i]) && array[i].IndexOf('：') != -1 && array[i].IndexOf('{') != -1 && array[i].IndexOf('}') != -1;
				if (flag)
				{
					string text = array[i].Substring(0, array[i].IndexOf('{'));
					bool flag2 = text.StartsWith("属性") && text.Split(new char[]
					{
						'：'
					}).Length == 2;
					if (flag2)
					{
						string text2 = text.Split(new char[]
						{
							'：'
						})[1];
						string text3 = text2;
						string a = text3;
						if (a == "统率")
						{
							OfficialPositionBuff item = new OfficialPositionBuff
							{
								BuffCategory = "属性",
								BuffSubCategory = "统率"
							};
							int num;
							int.TryParse(array[i].Substring(array[i].IndexOf('{') + 1, array[i].IndexOf('}') - array[i].IndexOf('{') - 1), out num);
							item.BuffValue = num;
							list.Add(item);
							TKLog.Instance.Debug("BuffCategory=" + text + ", BuffValue=" + num.ToString());
						}
					}
					else
					{
						TKLog.Instance.Debug("Unknown buff category=" + text);
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x0004C62C File Offset: 0x0004A82C
		public static List<ItemModifier> ConvertWrapper(ItemModifierCSVWrapper wrapper)
		{
			bool flag = string.IsNullOrEmpty(wrapper.ID);
			List<ItemModifier> result;
			if (flag)
			{
				result = null;
			}
			else
			{
				List<ItemModifier> list = new List<ItemModifier>();
				string[] array = wrapper.ItemModifierGroup.Split(new char[]
				{
					'|'
				});
				foreach (string text in array)
				{
					ItemModifier itemModifier = new ItemModifier();
					wrapper.ID = wrapper.ID + "_" + text;
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.LoadXml(OfficialPositionHelper.FormIntoItemModifierXML(wrapper));
					XmlNode documentElement = xmlDocument.DocumentElement;
					XmlAttributeCollection xmlAttributeCollection = (documentElement != null) ? documentElement.Attributes : null;
					bool flag2 = xmlAttributeCollection != null;
					if (flag2)
					{
						string innerText = xmlAttributeCollection["id"].InnerText;
						bool flag3 = !string.IsNullOrEmpty(innerText);
						if (flag3)
						{
							itemModifier.Deserialize(Game.Current.ObjectManager, documentElement);
							MBObjectManager.Instance.RegisterObject<ItemModifier>(itemModifier);
							itemModifier.AfterInitialized();
						}
						XmlDocument xmlDocument2 = new XmlDocument();
						xmlDocument2.LoadXml(OfficialPositionHelper.FormIntoItemModifierGroupXML(wrapper, text));
						ItemModifierGroup @object = Game.Current.ObjectManager.GetObject<ItemModifierGroup>(text);
						@object.Deserialize(Game.Current.ObjectManager, xmlDocument2.DocumentElement);
						TKLog.Instance.Debug(string.Format("[官职系统|装备前缀进入Group] GroupID={0}", @object.Id));
						List<ItemModifier> list2 = @object.ItemModifiers.ToList<ItemModifier>();
						foreach (ItemModifier itemModifier2 in list2)
						{
							TKLog.Instance.Debug(string.Format("[官职系统|装备前缀进入Group]：GroupID={0} ItemModifierID={1} ItemModifierStringID={2} ItemModifierName={3}", new object[]
							{
								@object.Id,
								itemModifier2.Id,
								itemModifier2.StringId,
								itemModifier2.Name
							}));
						}
						@object.AfterInitialized();
						list.Add(itemModifier);
					}
				}
				result = list;
			}
			return result;
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x0004C858 File Offset: 0x0004AA58
		private static string FormIntoItemModifierXML(ItemModifierCSVWrapper wrapper)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<ItemModifier id=\"" + wrapper.ID + "\" ");
			bool flag = !string.IsNullOrEmpty(wrapper.Name);
			if (flag)
			{
				stringBuilder.Append(string.Concat(new string[]
				{
					"name=\"{=sg_item_modifier_",
					wrapper.ID,
					"}",
					wrapper.Name,
					"{ITEMNAME}\" "
				}));
			}
			bool flag2 = !string.IsNullOrEmpty(wrapper.Damage);
			if (flag2)
			{
				stringBuilder.Append("damage=\"" + wrapper.Damage + "\" ");
			}
			bool flag3 = !string.IsNullOrEmpty(wrapper.Speed);
			if (flag3)
			{
				stringBuilder.Append("speed=\"" + wrapper.Speed + "\" ");
			}
			bool flag4 = !string.IsNullOrEmpty(wrapper.MissileSpeed);
			if (flag4)
			{
				stringBuilder.Append("missile_speed=\"" + wrapper.MissileSpeed + "\" ");
			}
			bool flag5 = !string.IsNullOrEmpty(wrapper.Armor);
			if (flag5)
			{
				stringBuilder.Append("armor=\"" + wrapper.Armor + "\" ");
			}
			bool flag6 = !string.IsNullOrEmpty(wrapper.HorseSpeed);
			if (flag6)
			{
				stringBuilder.Append("horse_speed=\"" + wrapper.HorseSpeed + "\" ");
			}
			bool flag7 = !string.IsNullOrEmpty(wrapper.Maneuver);
			if (flag7)
			{
				stringBuilder.Append("maneuver=\"" + wrapper.Maneuver + "\" ");
			}
			bool flag8 = !string.IsNullOrEmpty(wrapper.ChargeDamage);
			if (flag8)
			{
				stringBuilder.Append("charge_damage=\"" + wrapper.ChargeDamage + "\" ");
			}
			bool flag9 = !string.IsNullOrEmpty(wrapper.MountHitPoints);
			if (flag9)
			{
				stringBuilder.Append("horse_hit_points=\"" + wrapper.MountHitPoints + "\" ");
			}
			bool flag10 = !string.IsNullOrEmpty(wrapper.HitPoints);
			if (flag10)
			{
				stringBuilder.Append("hit_points=\"" + wrapper.HitPoints + "\" ");
			}
			bool flag11 = !string.IsNullOrEmpty(wrapper.PriceMultiplier);
			if (flag11)
			{
				stringBuilder.Append("price_factor=\"" + wrapper.PriceMultiplier + "\" ");
			}
			stringBuilder.Append("/>");
			ILogger instance = TKLog.Instance;
			string str = "[官职系统|装备前缀]：加载解析：";
			StringBuilder stringBuilder2 = stringBuilder;
			instance.Debug(str + ((stringBuilder2 != null) ? stringBuilder2.ToString() : null));
			return stringBuilder.ToString();
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x0004CAEC File Offset: 0x0004ACEC
		private static string FormIntoItemModifierGroupXML(ItemModifierCSVWrapper wrapper, string itemModifierGroupStr)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("<ItemModifierGroup id=\"" + itemModifierGroupStr + "\">");
			stringBuilder.Append("<ItemModifier id=\"" + wrapper.ID + "\" ");
			stringBuilder.Append(string.Format("probability=\"{0}\" ", wrapper.Probability));
			stringBuilder.Append("/>");
			stringBuilder.AppendLine("</ItemModifierGroup>");
			ILogger instance = TKLog.Instance;
			string str = "[官职系统|装备前缀分组]：加载解析：";
			StringBuilder stringBuilder2 = stringBuilder;
			instance.Debug(str + ((stringBuilder2 != null) ? stringBuilder2.ToString() : null));
			return stringBuilder.ToString();
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x0004CB94 File Offset: 0x0004AD94
		private static void GetItemModifierGroup()
		{
			foreach (ItemModifierGroup itemModifierGroup in Campaign.Current.ItemModifierGroups)
			{
				TKLog.Instance.Debug(string.Format("[裝備前缀反序列化]: ItemModifierGroup: StringID={0} ID={1}", itemModifierGroup.StringId, itemModifierGroup.Id));
			}
		}
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.Core;
using TaleWorlds.Library;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.CharacterCreationPatches.Models
{
	// Token: 0x0200025C RID: 604
	public class CharacterCreationConfig
	{
		// Token: 0x060013B0 RID: 5040 RVA: 0x000B9DBC File Offset: 0x000B7FBC
		public CharacterCreationConfig()
		{
			this.SpawnPoints = new List<CharacterCreationConfigSpawnPoint>();
			this.OtherTexts = new Dictionary<string, string>();
			this.BackStoryStageTexts = new List<CharacterCreationConfigBackStoryStageText>();
			this.BackStoryOccupations = new List<CharacterCreationConfigBackStoryOccupation>();
			this.BackStoryOptions = new List<CharacterCreationConfigBackStoryOption>();
		}

		// Token: 0x060013B1 RID: 5041 RVA: 0x000B9E08 File Offset: 0x000B8008
		public void LoadConfig()
		{
			string codeDataXmlPath = PathHelper.GetCodeDataXmlPath("character_creation_config");
			bool flag = !File.Exists(codeDataXmlPath);
			if (!flag)
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.LoadXml(File.ReadAllText(codeDataXmlPath));
				this.SpawnPoints.Clear();
				this.OtherTexts.Clear();
				this.BackStoryStageTexts.Clear();
				this.BackStoryOccupations.Clear();
				this.BackStoryOptions.Clear();
				foreach (object obj in xmlDocument.SelectSingleNode("CharacterCreationConfig/SpawnPoints").ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					bool flag2 = xmlNode.Name != "SpawnPoint";
					if (!flag2)
					{
						bool flag3 = xmlNode.Attributes["ConditionCulture"] != null && xmlNode.Attributes["PosX"] != null && xmlNode.Attributes["PosY"] != null;
						if (flag3)
						{
							float num;
							float num2;
							bool flag4 = float.TryParse(xmlNode.Attributes["PosX"].Value, out num) && float.TryParse(xmlNode.Attributes["PosY"].Value, out num2);
							if (flag4)
							{
								this.SpawnPoints.Add(new CharacterCreationConfigSpawnPoint
								{
									Culture = xmlNode.Attributes["ConditionCulture"].Value,
									Position2D = new Vec2(num, num2)
								});
								TKLog.Instance.Debug(string.Format("出生点 {0}, {1},{2}", xmlNode.Attributes["ConditionCulture"].Value, num, num2));
							}
						}
					}
				}
				foreach (object obj2 in xmlDocument.SelectSingleNode("CharacterCreationConfig/OtherTexts").ChildNodes)
				{
					XmlNode xmlNode2 = (XmlNode)obj2;
					bool flag5 = xmlNode2.Name != "OtherText";
					if (!flag5)
					{
						bool flag6 = xmlNode2.Attributes["Id"] != null && xmlNode2.Attributes["Text"] != null;
						if (flag6)
						{
							string value = xmlNode2.Attributes["Id"].Value;
							string value2 = xmlNode2.Attributes["Text"].Value;
							bool flag7 = !this.OtherTexts.ContainsKey(value);
							if (flag7)
							{
								this.OtherTexts.Add(value, value2);
							}
						}
					}
				}
				foreach (object obj3 in xmlDocument.SelectSingleNode("CharacterCreationConfig/BackStoryStageTexts").ChildNodes)
				{
					XmlNode xmlNode3 = (XmlNode)obj3;
					bool flag8 = xmlNode3.Name != "StageText";
					if (!flag8)
					{
						bool flag9 = xmlNode3.Attributes["Stage"] != null && xmlNode3.Attributes["Title"] != null && xmlNode3.Attributes["Description"] != null;
						if (flag9)
						{
							CharacterCreationConfigBackStoryStageText characterCreationConfigBackStoryStageText = new CharacterCreationConfigBackStoryStageText
							{
								Stage = this.GetNodeAttribute<CharacterCreationConfigStageType>(xmlNode3.Attributes, "Stage"),
								Title = xmlNode3.Attributes["Title"].Value,
								Description = xmlNode3.Attributes["Description"].Value
							};
							characterCreationConfigBackStoryStageText.Condition = new CharacterCreationConfigBackStoryCondition
							{
								Culture = this.GetNodeAttribute<string[]>(xmlNode3.Attributes, "ConditionCulture"),
								FamilyType = this.GetNodeAttribute<string>(xmlNode3.Attributes, "ConditionFamily"),
								EconomyType = this.GetNodeAttribute<string>(xmlNode3.Attributes, "ConditionEconomy"),
								Occupation = this.GetNodeAttribute<string[]>(xmlNode3.Attributes, "ConditionOccupation"),
								Gender = this.GetNodeAttribute<string>(xmlNode3.Attributes, "ConditionGender")
							};
							this.BackStoryStageTexts.Add(characterCreationConfigBackStoryStageText);
						}
					}
				}
				foreach (object obj4 in xmlDocument.SelectSingleNode("CharacterCreationConfig/BackStoryOccupations").ChildNodes)
				{
					XmlNode xmlNode4 = (XmlNode)obj4;
					bool flag10 = xmlNode4.Name != "Occupation";
					if (!flag10)
					{
						bool flag11 = xmlNode4.Attributes["Id"] != null && xmlNode4.Attributes["Urban"] != null && xmlNode4.Attributes["Rich"] != null;
						if (flag11)
						{
							this.BackStoryOccupations.Add(new CharacterCreationConfigBackStoryOccupation
							{
								Id = xmlNode4.Attributes["Id"].Value,
								Urban = this.GetNodeAttribute<bool>(xmlNode4.Attributes, "Urban"),
								Rich = this.GetNodeAttribute<bool>(xmlNode4.Attributes, "Rich")
							});
						}
					}
				}
				foreach (object obj5 in xmlDocument.SelectSingleNode("CharacterCreationConfig/BackStoryOptions").ChildNodes)
				{
					XmlNode xmlNode5 = (XmlNode)obj5;
					bool flag12 = xmlNode5.Name != "Option";
					if (!flag12)
					{
						CharacterCreationConfigBackStoryOption characterCreationConfigBackStoryOption = new CharacterCreationConfigBackStoryOption();
						characterCreationConfigBackStoryOption.Text = this.GetNodeAttribute<string>(xmlNode5.Attributes, "Text");
						characterCreationConfigBackStoryOption.Description = this.GetNodeAttribute<string>(xmlNode5.Attributes, "Description");
						characterCreationConfigBackStoryOption.Stage = this.GetNodeAttribute<CharacterCreationConfigStageType>(xmlNode5.Attributes, "Stage");
						characterCreationConfigBackStoryOption.Condition = new CharacterCreationConfigBackStoryCondition
						{
							Culture = this.GetNodeAttribute<string[]>(xmlNode5.Attributes, "ConditionCulture"),
							FamilyType = this.GetNodeAttribute<string>(xmlNode5.Attributes, "ConditionFamily"),
							EconomyType = this.GetNodeAttribute<string>(xmlNode5.Attributes, "ConditionEconomy"),
							Occupation = this.GetNodeAttribute<string[]>(xmlNode5.Attributes, "ConditionOccupation"),
							Gender = this.GetNodeAttribute<string>(xmlNode5.Attributes, "ConditionGender")
						};
						characterCreationConfigBackStoryOption.Skills = new List<SkillObject>();
						string[] nodeAttribute = this.GetNodeAttribute<string[]>(xmlNode5.Attributes, "Skills");
						string[] array = nodeAttribute;
						for (int i = 0; i < array.Length; i++)
						{
							string skillId = array[i];
							bool flag13 = string.IsNullOrEmpty(skillId);
							if (!flag13)
							{
								SkillObject skillObject = Skills.All.FirstOrDefault((SkillObject x) => x.StringId == skillId);
								bool flag14 = skillObject != null;
								if (flag14)
								{
									characterCreationConfigBackStoryOption.Skills.Add(skillObject);
								}
							}
						}
						string nodeAttribute2 = this.GetNodeAttribute<string>(xmlNode5.Attributes, "Attribute");
						bool flag15 = !string.IsNullOrEmpty(nodeAttribute2);
						if (flag15)
						{
							string text = nodeAttribute2;
							string a = text;
							if (!(a == "Vigor"))
							{
								if (!(a == "Control"))
								{
									if (!(a == "Endurance"))
									{
										if (!(a == "Cunning"))
										{
											if (!(a == "Social"))
											{
												if (a == "Intelligence")
												{
													characterCreationConfigBackStoryOption.Attribute = DefaultCharacterAttributes.Intelligence;
												}
											}
											else
											{
												characterCreationConfigBackStoryOption.Attribute = DefaultCharacterAttributes.Social;
											}
										}
										else
										{
											characterCreationConfigBackStoryOption.Attribute = DefaultCharacterAttributes.Cunning;
										}
									}
									else
									{
										characterCreationConfigBackStoryOption.Attribute = DefaultCharacterAttributes.Endurance;
									}
								}
								else
								{
									characterCreationConfigBackStoryOption.Attribute = DefaultCharacterAttributes.Control;
								}
							}
							else
							{
								characterCreationConfigBackStoryOption.Attribute = DefaultCharacterAttributes.Vigor;
							}
						}
						characterCreationConfigBackStoryOption.Traits = new List<TraitObject>();
						string[] nodeAttribute3 = this.GetNodeAttribute<string[]>(xmlNode5.Attributes, "Traits");
						string[] array2 = nodeAttribute3;
						for (int j = 0; j < array2.Length; j++)
						{
							string traitId = array2[j];
							bool flag16 = string.IsNullOrEmpty(traitId);
							if (!flag16)
							{
								TraitObject traitObject = TraitObject.All.FirstOrDefault((TraitObject x) => x.StringId == traitId);
								bool flag17 = traitObject != null;
								if (flag17)
								{
									characterCreationConfigBackStoryOption.Traits.Add(traitObject);
								}
							}
						}
						characterCreationConfigBackStoryOption.Renown = this.GetNodeAttribute<int>(xmlNode5.Attributes, "Renown");
						characterCreationConfigBackStoryOption.ParentType = this.GetNodeAttribute<int>(xmlNode5.Attributes, "ParentType");
						characterCreationConfigBackStoryOption.OccupationType = this.GetNodeAttribute<string>(xmlNode5.Attributes, "OccupationType");
						characterCreationConfigBackStoryOption.Animation = this.GetNodeAttribute<string>(xmlNode5.Attributes, "Animation");
						characterCreationConfigBackStoryOption.AnimationItem = this.GetNodeAttribute<string>(xmlNode5.Attributes, "AnimationItem");
						characterCreationConfigBackStoryOption.TitleType = this.GetNodeAttribute<int>(xmlNode5.Attributes, "TitleType");
						this.BackStoryOptions.Add(characterCreationConfigBackStoryOption);
					}
				}
			}
		}

		// Token: 0x060013B2 RID: 5042 RVA: 0x000BA800 File Offset: 0x000B8A00
		private T GetNodeAttribute<T>(XmlAttributeCollection Attributes, string AttributeName)
		{
			bool flag = Attributes[AttributeName] != null;
			if (flag)
			{
				string value = Attributes[AttributeName].Value;
				bool flag2 = typeof(T) == typeof(string);
				if (flag2)
				{
					return (T)((object)Convert.ChangeType(value, typeof(T)));
				}
				bool flag3 = typeof(T) == typeof(int);
				if (flag3)
				{
					int num = 0;
					bool flag4 = int.TryParse(value, out num);
					if (flag4)
					{
						return (T)((object)Convert.ChangeType(num, typeof(T)));
					}
				}
				else
				{
					bool flag5 = typeof(T) == typeof(string[]);
					if (flag5)
					{
						return (T)((object)Convert.ChangeType(value.Split(new char[]
						{
							','
						}), typeof(T)));
					}
					bool isEnum = typeof(T).IsEnum;
					if (isEnum)
					{
						return (T)((object)Convert.ChangeType(Enum.Parse(typeof(T), value), typeof(T)));
					}
					bool flag6 = typeof(T) == typeof(bool);
					if (flag6)
					{
						bool flag7 = false;
						bool flag8 = value.ToLower() == "true";
						if (flag8)
						{
							flag7 = true;
						}
						return (T)((object)Convert.ChangeType(flag7, typeof(T)));
					}
				}
			}
			bool flag9 = typeof(T) == typeof(string[]);
			T result;
			if (flag9)
			{
				result = (T)((object)Convert.ChangeType(new string[0], typeof(T)));
			}
			else
			{
				result = default(T);
			}
			return result;
		}

		// Token: 0x060013B3 RID: 5043 RVA: 0x000BA9F0 File Offset: 0x000B8BF0
		public List<Vec2> GetSpawnPoints(string cultureId)
		{
			return (from spawnPoint in this.SpawnPoints
			where spawnPoint.Culture == cultureId
			select spawnPoint.Position2D).ToList<Vec2>();
		}

		// Token: 0x060013B4 RID: 5044 RVA: 0x000BAA50 File Offset: 0x000B8C50
		public string GetOtherText(string id, string fallbackText)
		{
			bool flag = this.OtherTexts.ContainsKey(id);
			string result;
			if (flag)
			{
				result = this.OtherTexts[id];
			}
			else
			{
				result = fallbackText;
			}
			return result;
		}

		// Token: 0x060013B5 RID: 5045 RVA: 0x000BAA84 File Offset: 0x000B8C84
		public List<CharacterCreationConfigBackStoryStageText> GetBackStoryStageText(CharacterCreationConfigStageType stage)
		{
			return this.BackStoryStageTexts.FindAll((CharacterCreationConfigBackStoryStageText x) => x.Stage == stage);
		}

		// Token: 0x060013B6 RID: 5046 RVA: 0x000BAABC File Offset: 0x000B8CBC
		public List<CharacterCreationConfigBackStoryOption> GetBackStoryOptions(CharacterCreationConfigStageType stage)
		{
			return this.BackStoryOptions.FindAll((CharacterCreationConfigBackStoryOption x) => x.Stage == stage);
		}

		// Token: 0x060013B7 RID: 5047 RVA: 0x000BAAF4 File Offset: 0x000B8CF4
		public CharacterCreationConfigBackStoryOccupation GetOccupation(string id)
		{
			return this.BackStoryOccupations.FirstOrDefault((CharacterCreationConfigBackStoryOccupation x) => x.Id == id);
		}

		// Token: 0x0400092E RID: 2350
		public List<CharacterCreationConfigSpawnPoint> SpawnPoints;

		// Token: 0x0400092F RID: 2351
		public Dictionary<string, string> OtherTexts;

		// Token: 0x04000930 RID: 2352
		public List<CharacterCreationConfigBackStoryStageText> BackStoryStageTexts;

		// Token: 0x04000931 RID: 2353
		public List<CharacterCreationConfigBackStoryOccupation> BackStoryOccupations;

		// Token: 0x04000932 RID: 2354
		public List<CharacterCreationConfigBackStoryOption> BackStoryOptions;
	}
}

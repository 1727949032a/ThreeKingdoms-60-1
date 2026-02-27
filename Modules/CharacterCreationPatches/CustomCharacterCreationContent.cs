using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterCreationContent;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using YiGu.ThreeKingdoms.Modules.CharacterCreationPatches.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.CharacterCreationPatches
{
	// Token: 0x0200025B RID: 603
	public class CustomCharacterCreationContent : SandboxCharacterCreationContent
	{
		// Token: 0x170003BD RID: 957
		// (get) Token: 0x060013AA RID: 5034 RVA: 0x000B93D8 File Offset: 0x000B75D8
		public override TextObject ReviewPageDescription
		{
			get
			{
				return new TextObject("{=!}{REVIEW_PAGE_DESCRIPTION}", null);
			}
		}

		// Token: 0x060013AB RID: 5035 RVA: 0x000B93F5 File Offset: 0x000B75F5
		public CustomCharacterCreationContent()
		{
			this.CharacterCreationConfig = new CharacterCreationConfig();
			this.CharacterCreationConfig.LoadConfig();
		}

		// Token: 0x060013AC RID: 5036 RVA: 0x000B9416 File Offset: 0x000B7616
		protected override void OnInitialized(CharacterCreation characterCreation)
		{
			this.ReviewPageDescription.Value = this.CharacterCreationConfig.GetOtherText("ReviewPageDescription", "{=W6pKpEoT}你准备开始你在卡拉迪亚大陆上的伟大冒险了！这是你的角色，如果准备好了请继续，或是返回之前的选项进行更改。");
			this.AddMenus(characterCreation);
			base.AddAgeSelectionMenu(characterCreation);
			this.ChangeAgeSelectionMenuText(characterCreation);
		}

		// Token: 0x060013AD RID: 5037 RVA: 0x000B9454 File Offset: 0x000B7654
		private void AddMenus(CharacterCreation characterCreation)
		{
			MBTextManager.SetTextVariable("EXP_VALUE", this.SkillLevelToAdd);
			Dictionary<CharacterCreationConfigStageType, CharacterCreationMenu> dictionary = new Dictionary<CharacterCreationConfigStageType, CharacterCreationMenu>
			{
				{
					CharacterCreationConfigStageType.Parents,
					new CharacterCreationMenu(new TextObject("{=b4lDDcli}Family", null), new TextObject("{=XgFU1pCx}You were born into a family of...", null), new CharacterCreationOnInit(base.ParentsOnInit), 0)
				},
				{
					CharacterCreationConfigStageType.Childhood,
					new CharacterCreationMenu(new TextObject("{=8Yiwt1z6}Early Childhood", null), new TextObject("{=character_creation_content_16}As a child you were noted for...", null), new CharacterCreationOnInit(base.ChildhoodOnInit), 0)
				},
				{
					CharacterCreationConfigStageType.Education,
					new CharacterCreationMenu(new TextObject("{=rcoueCmk}Adolescence", null), this._educationIntroductoryText, new CharacterCreationOnInit(base.EducationOnInit), 0)
				},
				{
					CharacterCreationConfigStageType.Youth,
					new CharacterCreationMenu(new TextObject("{=ok8lSW6M}Youth", null), this._youthIntroductoryText, new CharacterCreationOnInit(base.YouthOnInit), 0)
				},
				{
					CharacterCreationConfigStageType.Adulthood,
					new CharacterCreationMenu(new TextObject("{=MafIe9yI}Young Adulthood", null), new TextObject("{=4WYY0X59}Before you set out for a life of adventure, your biggest achievement was...", null), new CharacterCreationOnInit(base.AccomplishmentOnInit), 0)
				}
			};
			CharacterCreationApplyFinalEffects <>9__3;
			CharacterCreationApplyFinalEffects <>9__5;
			CharacterCreationApplyFinalEffects <>9__7;
			CharacterCreationApplyFinalEffects <>9__9;
			CharacterCreationApplyFinalEffects <>9__11;
			foreach (KeyValuePair<CharacterCreationConfigStageType, CharacterCreationMenu> keyValuePair in dictionary)
			{
				List<CharacterCreationConfigBackStoryStageText> backStoryStageText = this.CharacterCreationConfig.GetBackStoryStageText(keyValuePair.Key);
				foreach (CharacterCreationConfigBackStoryStageText characterCreationConfigBackStoryStageText in backStoryStageText)
				{
					CharacterCreationMenu value = keyValuePair.Value;
					bool flag = keyValuePair.Key == CharacterCreationConfigStageType.Parents;
					if (flag)
					{
						value.Title.Value = characterCreationConfigBackStoryStageText.Title;
						value.Text.Value = characterCreationConfigBackStoryStageText.Description;
						break;
					}
					CharacterCreationConfigBackStoryCondition condition = characterCreationConfigBackStoryStageText.Condition;
					CultureObject selectedCulture = base.GetSelectedCulture();
					bool flag2 = condition.Check((selectedCulture != null) ? selectedCulture.StringId : null, this._occupationType, CharacterObject.PlayerCharacter.IsFemale);
					if (flag2)
					{
						value.Title.Value = characterCreationConfigBackStoryStageText.Title;
						value.Text.Value = characterCreationConfigBackStoryStageText.Description;
					}
				}
				foreach (CultureObject cultureObject in MBObjectManager.Instance.GetObjectTypeList<CultureObject>())
				{
					bool flag3 = !cultureObject.IsMainCulture;
					if (!flag3)
					{
						string culture = cultureObject.StringId;
						CharacterCreationCategory characterCreationCategory = keyValuePair.Value.AddMenuCategory(() => this.GetSelectedCulture().StringId == culture);
						using (List<CharacterCreationConfigBackStoryOption>.Enumerator enumerator4 = this.CharacterCreationConfig.GetBackStoryOptions(keyValuePair.Key).GetEnumerator())
						{
							while (enumerator4.MoveNext())
							{
								CharacterCreationConfigBackStoryOption option = enumerator4.Current;
								CharacterCreationOnSelect characterCreationOnSelect = null;
								CharacterCreationApplyFinalEffects characterCreationApplyFinalEffects = null;
								CharacterCreationOnCondition characterCreationOnCondition = () => option.Condition.Check(culture, this._occupationType, CharacterObject.PlayerCharacter.IsFemale);
								switch (option.Stage)
								{
								case CharacterCreationConfigStageType.Parents:
								{
									characterCreationOnSelect = delegate(CharacterCreation cc)
									{
										this.SelectedParentType = option.ParentType;
										this._occupationType = this.CharacterCreationConfig.GetOccupation(option.OccupationType);
										characterCreation.ChangeFaceGenChars(new List<FaceGenChar>
										{
											this.MotherFacegenCharacter,
											this.FatherFacegenCharacter
										});
										this.ChangeParentsAnimation(characterCreation);
										this.ChangeParentsOutfit(characterCreation, "", "", true, true);
									};
									CharacterCreationApplyFinalEffects characterCreationApplyFinalEffects2;
									if ((characterCreationApplyFinalEffects2 = <>9__3) == null)
									{
										characterCreationApplyFinalEffects2 = (<>9__3 = delegate(CharacterCreation cc)
										{
											this.FinalizeParents();
										});
									}
									characterCreationApplyFinalEffects = characterCreationApplyFinalEffects2;
									break;
								}
								case CharacterCreationConfigStageType.Childhood:
								{
									characterCreationOnSelect = delegate(CharacterCreation cc)
									{
										characterCreation.ChangeCharsAnimation(new List<string>
										{
											option.Animation
										});
									};
									CharacterCreationApplyFinalEffects characterCreationApplyFinalEffects3;
									if ((characterCreationApplyFinalEffects3 = <>9__5) == null)
									{
										characterCreationApplyFinalEffects3 = (<>9__5 = delegate(CharacterCreation cc)
										{
											this.FinalizeParents();
										});
									}
									characterCreationApplyFinalEffects = characterCreationApplyFinalEffects3;
									break;
								}
								case CharacterCreationConfigStageType.Education:
								{
									characterCreationOnSelect = delegate(CharacterCreation cc)
									{
										characterCreation.ChangeCharsAnimation(new List<string>
										{
											option.Animation
										});
										this.RefreshPropsAndClothing(characterCreation, false, option.AnimationItem ?? "", true, "");
									};
									CharacterCreationApplyFinalEffects characterCreationApplyFinalEffects4;
									if ((characterCreationApplyFinalEffects4 = <>9__7) == null)
									{
										characterCreationApplyFinalEffects4 = (<>9__7 = delegate(CharacterCreation cc)
										{
											this.FinalizeParents();
										});
									}
									characterCreationApplyFinalEffects = characterCreationApplyFinalEffects4;
									break;
								}
								case CharacterCreationConfigStageType.Youth:
								{
									characterCreationOnSelect = delegate(CharacterCreation cc)
									{
										this.SelectedTitleType = option.TitleType;
										this.RefreshPlayerAppearance(characterCreation);
										characterCreation.ChangeCharsAnimation(new List<string>
										{
											option.Animation
										});
									};
									CharacterCreationApplyFinalEffects characterCreationApplyFinalEffects5;
									if ((characterCreationApplyFinalEffects5 = <>9__9) == null)
									{
										characterCreationApplyFinalEffects5 = (<>9__9 = delegate(CharacterCreation cc)
										{
											this.FinalizeParents();
										});
									}
									characterCreationApplyFinalEffects = characterCreationApplyFinalEffects5;
									break;
								}
								case CharacterCreationConfigStageType.Adulthood:
								{
									characterCreationOnSelect = delegate(CharacterCreation cc)
									{
										characterCreation.ChangeCharsAnimation(new List<string>
										{
											option.Animation
										});
									};
									CharacterCreationApplyFinalEffects characterCreationApplyFinalEffects6;
									if ((characterCreationApplyFinalEffects6 = <>9__11) == null)
									{
										characterCreationApplyFinalEffects6 = (<>9__11 = delegate(CharacterCreation cc)
										{
											this.FinalizeParents();
										});
									}
									characterCreationApplyFinalEffects = characterCreationApplyFinalEffects6;
									break;
								}
								}
								characterCreationCategory.AddCategoryOption(new TextObject(option.Text, null), Extensions.ToMBList<SkillObject>(option.Skills), option.Attribute, base.FocusToAdd, base.SkillLevelToAdd, base.AttributeLevelToAdd, characterCreationOnCondition, characterCreationOnSelect, characterCreationApplyFinalEffects, new TextObject(option.Description, null), null, 0, 0, 0, 0, 0);
							}
						}
					}
				}
				characterCreation.AddNewMenu(keyValuePair.Value);
			}
		}

		// Token: 0x060013AE RID: 5038 RVA: 0x000B9A54 File Offset: 0x000B7C54
		private void ChangeAgeSelectionMenuText(CharacterCreation characterCreation)
		{
			CharacterCreationMenu characterCreationMenu = characterCreation.CharacterCreationMenus.FirstOrDefault((CharacterCreationMenu x) => x.Title.GetID() == "HDFEAYDk");
			bool flag = characterCreationMenu != null;
			if (flag)
			{
				characterCreationMenu.Title.Value = this.CharacterCreationConfig.GetOtherText("AgeSelectionTitle", characterCreationMenu.Title.Value);
				characterCreationMenu.Text.Value = this.CharacterCreationConfig.GetOtherText("AgeSelectionDescription", characterCreationMenu.Text.Value);
				foreach (CharacterCreationCategory characterCreationCategory in characterCreationMenu.CharacterCreationCategories)
				{
					foreach (CharacterCreationOption characterCreationOption in characterCreationCategory.CharacterCreationOptions)
					{
						string id = characterCreationOption.DescriptionText.GetID();
						string a = id;
						if (!(a == "2k7adlh7"))
						{
							if (!(a == "NUlVFRtK"))
							{
								if (!(a == "5MxTYApM"))
								{
									if (a == "ePD5Afvy")
									{
										characterCreationOption.DescriptionText.Value = this.CharacterCreationConfig.GetOtherText("AgeSelectionElder", characterCreationOption.DescriptionText.Value);
									}
								}
								else
								{
									characterCreationOption.DescriptionText.Value = this.CharacterCreationConfig.GetOtherText("AgeSelectionMiddleAged", characterCreationOption.DescriptionText.Value);
								}
							}
							else
							{
								characterCreationOption.DescriptionText.Value = this.CharacterCreationConfig.GetOtherText("AgeSelectionAdult", characterCreationOption.DescriptionText.Value);
							}
						}
						else
						{
							characterCreationOption.DescriptionText.Value = this.CharacterCreationConfig.GetOtherText("AgeSelectionYoungAdult", characterCreationOption.DescriptionText.Value);
						}
					}
				}
			}
		}

		// Token: 0x060013AF RID: 5039 RVA: 0x000B9C88 File Offset: 0x000B7E88
		public override void OnCharacterCreationFinalized()
		{
			CultureObject culture = CharacterObject.PlayerCharacter.Culture;
			Vec2 position2D;
			bool flag = this._startingPoints.TryGetValue(culture.StringId, out position2D);
			if (flag)
			{
				MobileParty.MainParty.Position2D = position2D;
			}
			else
			{
				List<Vec2> spawnPoints = this.CharacterCreationConfig.GetSpawnPoints(culture.StringId);
				TKLog.Instance.Debug("出生文化：" + culture.StringId + " | 出生点: " + JsonConvert.SerializeObject(spawnPoints));
				bool flag2 = spawnPoints.Count == 0;
				if (flag2)
				{
					TKLog.Instance.Debug("默认出生");
					MobileParty.MainParty.Position2D = new Vec2(1556.87f, 1280.49f);
				}
				else
				{
					TKLog.Instance.Debug("出生点出生");
					MobileParty.MainParty.Position2D = spawnPoints[MBRandom.RandomInt(0, spawnPoints.Count - 1)];
				}
			}
			MapState mapState;
			bool flag3 = (mapState = (GameStateManager.Current.ActiveState as MapState)) != null;
			if (flag3)
			{
				mapState.Handler.ResetCamera(true, true);
				mapState.Handler.TeleportCameraToMainParty();
			}
			base.SetHeroAge(this._startingAge);
		}

		// Token: 0x0400092C RID: 2348
		public CharacterCreationConfig CharacterCreationConfig;

		// Token: 0x0400092D RID: 2349
		private CharacterCreationConfigBackStoryOccupation _occupationType;
	}
}

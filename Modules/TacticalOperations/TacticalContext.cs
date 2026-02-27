using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;

namespace YiGu.ThreeKingdoms.Modules.TacticalOperations
{
	// Token: 0x020000AD RID: 173
	public struct TacticalContext
	{
		// Token: 0x060003BB RID: 955 RVA: 0x0003B9F6 File Offset: 0x00039BF6
		public TacticalContext(float ambushRange)
		{
			this = default(TacticalContext);
			this.AmbushRange = ambushRange;
		}

		// Token: 0x060003BC RID: 956 RVA: 0x0003BA08 File Offset: 0x00039C08
		public static void SetIsStart(ref TacticalContext tacticalContext, Hero hero, bool value)
		{
			bool flag = value == tacticalContext.IsStart;
			if (!flag)
			{
				tacticalContext.IsStart = value;
			}
		}

		// Token: 0x060003BD RID: 957 RVA: 0x0003BA2C File Offset: 0x00039C2C
		public static bool SetAmbushRange(ref TacticalContext tacticalContext, Hero hero, float value)
		{
			bool flag = tacticalContext.AmbushRange == value;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				tacticalContext.AmbushRange = value;
				result = true;
			}
			return result;
		}

		// Token: 0x060003BE RID: 958 RVA: 0x0003BA58 File Offset: 0x00039C58
		public static void Update(TacticalContext tacticalContext, Hero hero)
		{
			TacticalBehavior.AllTacticalContext[hero] = tacticalContext;
		}

		// Token: 0x060003BF RID: 959 RVA: 0x0003BA68 File Offset: 0x00039C68
		public static void GetTacticalContext(Hero hero, out TacticalContext context)
		{
			bool flag = TacticalBehavior.AllTacticalContext.TryGetValue(hero, out context);
			if (flag)
			{
				return;
			}
			throw new Exception(string.Format("not found Tactical Context by Hero {0}", hero.StringId));
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x0003BAA0 File Offset: 0x00039CA0
		public static void CreateTacticalContext(Hero hero)
		{
			int skillValue = hero.GetSkillValue(DefaultSkills.Tactics);
			int skillValue2 = hero.GetSkillValue(DefaultSkills.Leadership);
			float ambushRange = DefaultTacticalModel.CalculationAmbushRange(skillValue, skillValue2);
			TacticalBehavior.AllTacticalContext.Add(hero, new TacticalContext(ambushRange));
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x0003BAE0 File Offset: 0x00039CE0
		internal static void StartTacticalLure(TacticalContext context, Hero hero, MobileParty mobileParty)
		{
			TacticalContext.SetIsStart(ref context, hero, true);
			context.State = TacticalState.Ready;
			context.Duration = 0f;
			context.TacticalType = TacticalType.Lure;
			context.TargetParty = mobileParty;
			TacticalContext.Update(context, hero);
			TacticalBehavior.LuringHero.Add(hero, context);
			Vec2 lurePoint = DefaultTacticalModel.GetLurePoint(mobileParty, mobileParty);
			hero.PartyBelongedTo.Ai.SetMoveGoToPoint(lurePoint);
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x0003BB4C File Offset: 0x00039D4C
		internal static void FinishTacticalLure(TacticalContext context, Hero hero)
		{
			TacticalContext.SetIsStart(ref context, hero, false);
			context.State = TacticalState.None;
			context.TacticalType = TacticalType.Unknow;
			context.Duration = 0f;
			context.TargetParty = null;
			TacticalContext.Update(context, hero);
			TacticalBehavior.LuringHero.Remove(hero);
			bool flag = hero.MapFaction == Hero.MainHero.MapFaction || Game.Current.CheatMode;
			if (flag)
			{
				TextObject textObject = GameTexts.FindText("str_stop_lure", null);
				textObject.SetTextVariable("ATTACKER", hero.Name.ToString());
				InformationManager.DisplayMessage(new InformationMessage(textObject.ToString()));
			}
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x0003BBF8 File Offset: 0x00039DF8
		internal static void FinishTactical(Hero hero)
		{
			TacticalContext tacticalContext;
			TacticalContext.GetTacticalContext(hero, out tacticalContext);
			bool isStart = tacticalContext.IsStart;
			if (isStart)
			{
				TacticalType tacticalType = tacticalContext.TacticalType;
				TacticalType tacticalType2 = tacticalType;
				if (tacticalType2 != TacticalType.Ambush)
				{
					if (tacticalType2 == TacticalType.Lure)
					{
						TacticalContext.FinishTacticalLure(tacticalContext, hero);
					}
				}
				else
				{
					TacticalContext.FinishTacticalAmbush(tacticalContext, hero, false);
				}
			}
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x0003BC48 File Offset: 0x00039E48
		public static void StartTacticalAmbush(TacticalContext context, Hero hero, Vec2 point)
		{
			TacticalContext.SetIsStart(ref context, hero, true);
			context.State = TacticalState.Prepare;
			context.Duration = 0f;
			context.TargetPoint = point;
			context.TacticalType = TacticalType.Ambush;
			context.TerrainType = TacticalContext.SetTacticalTerrainType(Campaign.Current.MapSceneWrapper.GetFaceTerrainType(hero.PartyBelongedTo.CurrentNavigationFace), point);
			TacticalContext.Update(context, hero);
			TacticalBehavior.AmbushingHero.Add(hero, context);
			hero.PartyBelongedTo.Ai.SetMoveModeHold();
			bool flag = hero.MapFaction == Hero.MainHero.MapFaction || Game.Current.CheatMode;
			if (flag)
			{
				bool flag2 = hero == Hero.MainHero;
				if (flag2)
				{
					Campaign.Current.TimeControlMode = 4;
				}
				TextObject textObject = GameTexts.FindText("str_start_ambush", null);
				textObject.SetTextVariable("ATTACKER", hero.Name.ToString());
				InformationManager.DisplayMessage(new InformationMessage(textObject.ToString()));
			}
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x0003BD44 File Offset: 0x00039F44
		private static TerrainType SetTacticalTerrainType(TerrainType terrainType, Vec2 point)
		{
			bool flag = !TacticalOperationsConfig.TacticalTerrainTypes.ContainsKey(1);
			TerrainType result;
			if (flag)
			{
				result = terrainType;
			}
			else
			{
				bool flag2 = Campaign.Current.MapSceneWrapper.GetFaceTerrainType(Campaign.Current.MapSceneWrapper.GetFaceIndex(point + TacticalOperationsConfig.TriggerMountainTerrainTypeRange * Vec2.Side)) != 1;
				if (flag2)
				{
					bool flag3 = Campaign.Current.MapSceneWrapper.GetFaceTerrainType(Campaign.Current.MapSceneWrapper.GetFaceIndex(point - TacticalOperationsConfig.TriggerMountainTerrainTypeRange * Vec2.Side)) != 1;
					if (flag3)
					{
						bool flag4 = Campaign.Current.MapSceneWrapper.GetFaceTerrainType(Campaign.Current.MapSceneWrapper.GetFaceIndex(point + TacticalOperationsConfig.TriggerMountainTerrainTypeRange * Vec2.Forward)) != 1;
						if (flag4)
						{
							bool flag5 = Campaign.Current.MapSceneWrapper.GetFaceTerrainType(Campaign.Current.MapSceneWrapper.GetFaceIndex(point - TacticalOperationsConfig.TriggerMountainTerrainTypeRange * Vec2.Forward)) != 1;
							if (flag5)
							{
								return terrainType;
							}
						}
					}
				}
				result = 1;
			}
			return result;
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x0003BE74 File Offset: 0x0003A074
		public static void FinishTacticalAmbush(TacticalContext context, Hero hero, bool Disorganized = true)
		{
			TacticalContext.SetIsStart(ref context, hero, false);
			context.State = TacticalState.None;
			context.TacticalType = TacticalType.Unknow;
			context.TargetPoint = default(Vec2);
			context.Duration = 0f;
			TacticalContext.Update(context, hero);
			TacticalBehavior.AmbushingHero.Remove(hero);
			bool flag = hero == Hero.MainHero;
			if (flag)
			{
				TacticalContext.IsMainHeroAmbush = false;
			}
			if (Disorganized)
			{
				hero.PartyBelongedTo.SetDisorganized(true);
			}
			bool flag2 = hero.MapFaction == Hero.MainHero.MapFaction || Game.Current.CheatMode;
			if (flag2)
			{
				TextObject textObject = GameTexts.FindText("str_stop_ambush", null);
				textObject.SetTextVariable("ATTACKER", hero.Name.ToString());
				InformationManager.DisplayMessage(new InformationMessage(textObject.ToString()));
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060003C7 RID: 967 RVA: 0x0003BF48 File Offset: 0x0003A148
		public bool IsAmbushing
		{
			get
			{
				return this.TacticalType == TacticalType.Ambush && this.Duration > TacticalOperationsConfig.AmbushPreparationTime;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060003C8 RID: 968 RVA: 0x0003BF63 File Offset: 0x0003A163
		public bool IsLuring
		{
			get
			{
				return this.TacticalType == TacticalType.Lure;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x0003BF6E File Offset: 0x0003A16E
		public bool IsVisible
		{
			get
			{
				return !this.IsAmbushing;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060003CA RID: 970 RVA: 0x0003BF79 File Offset: 0x0003A179
		// (set) Token: 0x060003CB RID: 971 RVA: 0x0003BF81 File Offset: 0x0003A181
		[SaveableProperty(1)]
		public float AmbushRange { readonly get; private set; }

		// Token: 0x0400018B RID: 395
		public bool IsStart;

		// Token: 0x0400018C RID: 396
		public static bool IsMainHeroAmbush;

		// Token: 0x0400018D RID: 397
		public TacticalState State;

		// Token: 0x0400018E RID: 398
		public TerrainType TerrainType;

		// Token: 0x0400018F RID: 399
		public Vec2 TargetPoint;

		// Token: 0x04000190 RID: 400
		public MobileParty TargetParty;

		// Token: 0x04000191 RID: 401
		public TacticalType TacticalType;

		// Token: 0x04000192 RID: 402
		public float Duration;

		// Token: 0x04000193 RID: 403
		public static bool IsTacticalBattle;
	}
}

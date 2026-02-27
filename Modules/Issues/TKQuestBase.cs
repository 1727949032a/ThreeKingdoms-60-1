using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;
using YiGu.ThreeKingdoms.Modules.Issues.Rewards;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.Issues
{
	// Token: 0x020001F1 RID: 497
	public abstract class TKQuestBase : QuestBase, IEqualityComparer<TKQuestBase>
	{
		// Token: 0x06000FC0 RID: 4032 RVA: 0x0009B6A4 File Offset: 0x000998A4
		protected TKQuestBase(string questId, Hero questGiver, Hero questReportTo, CampaignTime duration, int rewardGold) : base(questId, questGiver, duration, rewardGold)
		{
			this.QuestReportTo = questReportTo;
			this.TKQuestState = TKQuestStates.NotStarted;
			this.Seal = TKQuestSeal.Nil;
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000FC1 RID: 4033 RVA: 0x0009B6CB File Offset: 0x000998CB
		public override TextObject Title
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000FC2 RID: 4034 RVA: 0x0009B6CE File Offset: 0x000998CE
		public override bool IsRemainingTimeHidden
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000FC3 RID: 4035 RVA: 0x0009B6D1 File Offset: 0x000998D1
		protected override void HourlyTick()
		{
		}

		// Token: 0x06000FC4 RID: 4036 RVA: 0x0009B6D4 File Offset: 0x000998D4
		protected override void InitializeQuestOnGameLoad()
		{
		}

		// Token: 0x06000FC5 RID: 4037 RVA: 0x0009B6D7 File Offset: 0x000998D7
		protected override void SetDialogs()
		{
		}

		// Token: 0x06000FC6 RID: 4038 RVA: 0x0009B6DA File Offset: 0x000998DA
		public virtual void StartTKQuest()
		{
			base.StartQuest();
		}

		// Token: 0x06000FC7 RID: 4039 RVA: 0x0009B6E4 File Offset: 0x000998E4
		protected virtual void SealQuest(TKQuestStates questState, TKQuestSeal seal)
		{
			this.TKQuestState = questState;
			this.Seal = seal;
		}

		// Token: 0x06000FC8 RID: 4040 RVA: 0x0009B6F8 File Offset: 0x000998F8
		protected override void OnStartQuest()
		{
			bool flag = this.StartsQuestLogText != null;
			if (flag)
			{
				base.AddLog(this.StartsQuestLogText, false);
			}
			this.TKQuestState = TKQuestStates.Ongoing;
			base.OnStartQuest();
		}

		// Token: 0x06000FC9 RID: 4041 RVA: 0x0009B734 File Offset: 0x00099934
		protected override void OnTimedOut()
		{
			bool flag = this.QuestTimeoutLog != null;
			if (flag)
			{
				base.AddLog(this.QuestTimeoutLog, false);
			}
			this.TKQuestState = TKQuestStates.TimedOut;
			base.OnTimedOut();
		}

		// Token: 0x06000FCA RID: 4042 RVA: 0x0009B770 File Offset: 0x00099970
		public override void OnFailed()
		{
			bool flag = this.QuestFailedLog != null;
			if (flag)
			{
				base.AddLog(this.QuestFailedLog, false);
			}
			this.TKQuestState = TKQuestStates.Failed;
			base.OnFailed();
		}

		// Token: 0x06000FCB RID: 4043 RVA: 0x0009B7AC File Offset: 0x000999AC
		protected override void OnBetrayal()
		{
			bool flag = this.QuestBetrayalLog != null;
			if (flag)
			{
				base.AddLog(this.QuestBetrayalLog, false);
			}
			this.TKQuestState = TKQuestStates.Betrayed;
			base.OnFailed();
		}

		// Token: 0x06000FCC RID: 4044 RVA: 0x0009B7E8 File Offset: 0x000999E8
		public override void OnCanceled()
		{
			bool flag = this.QuestCanceledLog != null;
			if (flag)
			{
				base.AddLog(this.QuestCanceledLog, false);
			}
			this.TKQuestState = TKQuestStates.Canceled;
			base.OnFailed();
		}

		// Token: 0x06000FCD RID: 4045 RVA: 0x0009B824 File Offset: 0x00099A24
		protected override void OnCompleteWithSuccess()
		{
			bool flag = this.SuccessQuestLogText != null;
			if (flag)
			{
				base.AddLog(this.SuccessQuestLogText, false);
			}
			this.TKQuestState = TKQuestStates.Completed;
			base.OnCompleteWithSuccess();
		}

		// Token: 0x06000FCE RID: 4046 RVA: 0x0009B85E File Offset: 0x00099A5E
		protected override void OnFinalize()
		{
			base.OnFinalize();
		}

		// Token: 0x06000FCF RID: 4047 RVA: 0x0009B868 File Offset: 0x00099A68
		public virtual bool TryToGenerateDiscussionDialogWithHero(Hero discussWithHero, DialogFlow dialogFlow = null)
		{
			return false;
		}

		// Token: 0x06000FD0 RID: 4048 RVA: 0x0009B87B File Offset: 0x00099A7B
		public virtual void SetupQuestDiscussTextVariableConversationOnCondition(Hero discussWithHero)
		{
		}

		// Token: 0x06000FD1 RID: 4049 RVA: 0x0009B880 File Offset: 0x00099A80
		public virtual TKQuestReward GetQuestReward()
		{
			return new TKQuestReward();
		}

		// Token: 0x06000FD2 RID: 4050 RVA: 0x0009B898 File Offset: 0x00099A98
		public virtual bool TryToGenerateQuestRewardDialogWith(TKQuestReward reward, PartyOfficer partyOfficer, DialogFlow dialogFlow)
		{
			return false;
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000FD3 RID: 4051 RVA: 0x0009B8AB File Offset: 0x00099AAB
		public override bool IsSpecialQuest
		{
			get
			{
				return this.IsSpecialQuestLogic();
			}
		}

		// Token: 0x06000FD4 RID: 4052 RVA: 0x0009B8B4 File Offset: 0x00099AB4
		private bool IsSpecialQuestLogic()
		{
			StackTrace stackTrace = new StackTrace();
			StackFrame[] frames = stackTrace.GetFrames();
			StackFrame stackFrame = frames[2];
			bool flag = stackFrame.GetMethod() is MethodInfo;
			if (flag)
			{
				MethodInfo methodInfo = (MethodInfo)stackFrame.GetMethod();
				TKLog.Quest.Debug(methodInfo.Name);
				TKLog.Quest.Debug(methodInfo.DeclaringType.Name);
				bool flag2 = methodInfo.DeclaringType == typeof(QuestManager) && methodInfo.Name == "OnGameLoaded";
				if (flag2)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000FD5 RID: 4053 RVA: 0x0009B95C File Offset: 0x00099B5C
		public bool Equals(TKQuestBase x, TKQuestBase y)
		{
			return x.StringId == y.StringId;
		}

		// Token: 0x06000FD6 RID: 4054 RVA: 0x0009B980 File Offset: 0x00099B80
		public int GetHashCode(TKQuestBase obj)
		{
			return obj.StringId.GetHashCode();
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000FD7 RID: 4055 RVA: 0x0009B9A0 File Offset: 0x00099BA0
		public static string NextQuestStringID
		{
			get
			{
				return "tk_quest_" + TKQuestBase.NextQuestIndex++.ToString();
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000FD8 RID: 4056 RVA: 0x0009B9CC File Offset: 0x00099BCC
		protected virtual TextObject StartsQuestLogText { get; }

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000FD9 RID: 4057 RVA: 0x0009B9D4 File Offset: 0x00099BD4
		protected virtual TextObject SuccessQuestLogText { get; }

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000FDA RID: 4058 RVA: 0x0009B9DC File Offset: 0x00099BDC
		protected virtual TextObject QuestTimeoutLog { get; }

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000FDB RID: 4059 RVA: 0x0009B9E4 File Offset: 0x00099BE4
		protected virtual TextObject QuestFailedLog { get; }

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000FDC RID: 4060 RVA: 0x0009B9EC File Offset: 0x00099BEC
		protected virtual TextObject QuestBetrayalLog { get; }

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000FDD RID: 4061 RVA: 0x0009B9F4 File Offset: 0x00099BF4
		protected virtual TextObject QuestCanceledLog { get; }

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000FDE RID: 4062
		protected abstract string TextObjectLocalizationPrefix { get; }

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000FDF RID: 4063 RVA: 0x0009B9FC File Offset: 0x00099BFC
		// (set) Token: 0x06000FE0 RID: 4064 RVA: 0x0009BA04 File Offset: 0x00099C04
		[SaveableProperty(1)]
		public Hero QuestReportTo { get; protected set; }

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000FE1 RID: 4065 RVA: 0x0009BA0D File Offset: 0x00099C0D
		// (set) Token: 0x06000FE2 RID: 4066 RVA: 0x0009BA15 File Offset: 0x00099C15
		[SaveableProperty(2)]
		public int RelationshipChangeWithQuestReportTo { get; protected set; }

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06000FE3 RID: 4067 RVA: 0x0009BA1E File Offset: 0x00099C1E
		// (set) Token: 0x06000FE4 RID: 4068 RVA: 0x0009BA26 File Offset: 0x00099C26
		[SaveableProperty(3)]
		public float RenownReward { get; protected set; }

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000FE5 RID: 4069 RVA: 0x0009BA2F File Offset: 0x00099C2F
		// (set) Token: 0x06000FE6 RID: 4070 RVA: 0x0009BA37 File Offset: 0x00099C37
		[SaveableProperty(4)]
		public float InfluenceReward { get; protected set; }

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000FE7 RID: 4071 RVA: 0x0009BA40 File Offset: 0x00099C40
		// (set) Token: 0x06000FE8 RID: 4072 RVA: 0x0009BA48 File Offset: 0x00099C48
		[SaveableProperty(5)]
		public TKQuestStates TKQuestState { get; protected set; }

		// Token: 0x04000749 RID: 1865
		public static int NextQuestIndex;

		// Token: 0x04000755 RID: 1877
		[SaveableField(6)]
		public TKQuestSeal Seal;

		// Token: 0x04000756 RID: 1878
		[SaveableField(7)]
		protected ulong DiscussionFlag;
	}
}

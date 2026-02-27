using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace YiGu.ThreeKingdoms.Modules.History.MissionBehaviors
{
	// Token: 0x02000214 RID: 532
	public sealed class ResponsiveSoldiersMBehavior : MissionBehavior
	{
		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06001192 RID: 4498 RVA: 0x000A8EC5 File Offset: 0x000A70C5
		public override MissionBehaviorType BehaviorType
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06001193 RID: 4499 RVA: 0x000A8EC8 File Offset: 0x000A70C8
		private bool IsEnabled
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001194 RID: 4500 RVA: 0x000A8ECC File Offset: 0x000A70CC
		public override void AfterStart()
		{
			base.AfterStart();
			bool flag = Mission.Current.PlayerTeam != null;
			if (flag)
			{
				Mission.Current.PlayerTeam.PlayerOrderController.OnOrderIssued += new OnOrderIssuedDelegate(this.OnPlayerOrderIssued);
			}
		}

		// Token: 0x06001195 RID: 4501 RVA: 0x000A8F18 File Offset: 0x000A7118
		public override void OnRemoveBehavior()
		{
			base.OnRemoveBehavior();
			bool flag = Mission.Current.PlayerTeam != null;
			if (flag)
			{
				Mission.Current.PlayerTeam.PlayerOrderController.OnOrderIssued -= new OnOrderIssuedDelegate(this.OnPlayerOrderIssued);
			}
		}

		// Token: 0x06001196 RID: 4502 RVA: 0x000A8F64 File Offset: 0x000A7164
		private void OnPlayerOrderIssued(OrderType orderType, MBReadOnlyList<Formation> appliedFormations, OrderController orderController, params object[] delegateParams)
		{
			bool flag = !this.IsEnabled || appliedFormations.Count == 0;
			if (!flag)
			{
				if (!true)
				{
				}
				SkinVoiceManager.SkinVoiceType skinVoiceType;
				if (orderType <= 4)
				{
					if (orderType == 1)
					{
						skinVoiceType = SkinVoiceManager.VoiceType.Charge;
						goto IL_7D;
					}
					if (orderType == 4)
					{
						skinVoiceType = SkinVoiceManager.VoiceType.Yell;
						goto IL_7D;
					}
				}
				else
				{
					if (orderType == 13)
					{
						skinVoiceType = SkinVoiceManager.VoiceType.HorseRally;
						goto IL_7D;
					}
					if (orderType == 32)
					{
						skinVoiceType = SkinVoiceManager.VoiceType.HoldFire;
						goto IL_7D;
					}
					if (orderType == 36)
					{
						skinVoiceType = SkinVoiceManager.VoiceType.Dismount;
						goto IL_7D;
					}
				}
				skinVoiceType = SkinVoiceManager.VoiceType.HorseRally;
				IL_7D:
				if (!true)
				{
				}
				SkinVoiceManager.SkinVoiceType skinVoiceType2 = skinVoiceType;
				double toSeconds = MissionTime.Now.ToSeconds;
				int num = 0;
				foreach (Formation formation in appliedFormations)
				{
					for (int i = 0; i < formation.CountOfUnits; i++)
					{
						Agent unitWithIndex = formation.GetUnitWithIndex(i);
						bool flag2 = unitWithIndex == null || unitWithIndex.IsMount || !unitWithIndex.IsActive();
						if (!flag2)
						{
							float num2;
							bool flag3 = this._lastBark.TryGetValue(unitWithIndex, out num2) && toSeconds - (double)num2 < 0.5199999809265137;
							if (!flag3)
							{
								bool flag4 = num == this._buffer.Length;
								if (flag4)
								{
									this.ResizeBuffer();
								}
								this._buffer[num++] = unitWithIndex;
							}
						}
					}
				}
				for (int j = 0; j < num; j++)
				{
					Agent agent = this._buffer[j];
					bool flag5 = MBRandom.RandomFloat < 0.72f;
					if (flag5)
					{
						agent.MakeVoice(skinVoiceType2, 2);
						this._lastBark[agent] = (float)toSeconds;
					}
				}
			}
		}

		// Token: 0x06001197 RID: 4503 RVA: 0x000A9140 File Offset: 0x000A7340
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void ResizeBuffer()
		{
			Agent[] array = new Agent[this._buffer.Length * 2];
			MemoryExtensions.AsSpan<Agent>(this._buffer).CopyTo(array);
			this._buffer = array;
		}

		// Token: 0x040007D2 RID: 2002
		private const float Pct = 0.72f;

		// Token: 0x040007D3 RID: 2003
		private const float CoolDown = 0.52f;

		// Token: 0x040007D4 RID: 2004
		private Agent[] _buffer = new Agent[256];

		// Token: 0x040007D5 RID: 2005
		private readonly Dictionary<Agent, float> _lastBark = new Dictionary<Agent, float>(256);
	}
}

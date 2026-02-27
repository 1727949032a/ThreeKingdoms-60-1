using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Merit
{
	// Token: 0x0200015A RID: 346
	public class SGTransferCommandResult
	{
		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000B3E RID: 2878 RVA: 0x000676C8 File Offset: 0x000658C8
		// (set) Token: 0x06000B3F RID: 2879 RVA: 0x000676D0 File Offset: 0x000658D0
		public CharacterObject TransferCharacter { get; private set; }

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000B40 RID: 2880 RVA: 0x000676D9 File Offset: 0x000658D9
		// (set) Token: 0x06000B41 RID: 2881 RVA: 0x000676E1 File Offset: 0x000658E1
		public bool IsCivilianEquipment { get; private set; }

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000B42 RID: 2882 RVA: 0x000676EC File Offset: 0x000658EC
		public Equipment TransferEquipment
		{
			get
			{
				bool flag = !this.IsCivilianEquipment;
				Equipment result;
				if (flag)
				{
					CharacterObject transferCharacter = this.TransferCharacter;
					bool flag2 = transferCharacter == null;
					if (flag2)
					{
						result = null;
					}
					else
					{
						result = transferCharacter.FirstBattleEquipment;
					}
				}
				else
				{
					CharacterObject transferCharacter2 = this.TransferCharacter;
					bool flag3 = transferCharacter2 == null;
					if (flag3)
					{
						result = null;
					}
					else
					{
						result = transferCharacter2.FirstCivilianEquipment;
					}
				}
				return result;
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000B43 RID: 2883 RVA: 0x00067749 File Offset: 0x00065949
		// (set) Token: 0x06000B44 RID: 2884 RVA: 0x00067751 File Offset: 0x00065951
		public MeritTradeLogic.InventorySide ResultSide { get; private set; }

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000B45 RID: 2885 RVA: 0x0006775A File Offset: 0x0006595A
		// (set) Token: 0x06000B46 RID: 2886 RVA: 0x00067762 File Offset: 0x00065962
		public ItemRosterElement EffectedItemRosterElement { get; private set; }

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000B47 RID: 2887 RVA: 0x0006776B File Offset: 0x0006596B
		// (set) Token: 0x06000B48 RID: 2888 RVA: 0x00067773 File Offset: 0x00065973
		public int EffectedNumber { get; private set; }

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000B49 RID: 2889 RVA: 0x0006777C File Offset: 0x0006597C
		// (set) Token: 0x06000B4A RID: 2890 RVA: 0x00067784 File Offset: 0x00065984
		public int FinalNumber { get; private set; }

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000B4B RID: 2891 RVA: 0x0006778D File Offset: 0x0006598D
		// (set) Token: 0x06000B4C RID: 2892 RVA: 0x00067795 File Offset: 0x00065995
		public EquipmentIndex EffectedEquipmentIndex { get; private set; }

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000B4D RID: 2893 RVA: 0x0006779E File Offset: 0x0006599E
		// (set) Token: 0x06000B4E RID: 2894 RVA: 0x000677A6 File Offset: 0x000659A6
		public bool ToDisableFurtherTransfer { get; private set; }

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000B4F RID: 2895 RVA: 0x000677AF File Offset: 0x000659AF
		// (set) Token: 0x06000B50 RID: 2896 RVA: 0x000677B7 File Offset: 0x000659B7
		public bool IsTransferAllFromOther { get; private set; }

		// Token: 0x06000B51 RID: 2897 RVA: 0x000677C0 File Offset: 0x000659C0
		public SGTransferCommandResult()
		{
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x000677CC File Offset: 0x000659CC
		public SGTransferCommandResult(MeritTradeLogic.InventorySide resultSide, ItemRosterElement effectedItemRosterElement, int effectedNumber, int finalNumber, EquipmentIndex effectedEquipmentIndex, CharacterObject transferCharacter, bool isCivilianEquipment, bool isTransferAllFromOther = false, bool toDisableFurtherTransfer = false)
		{
			this.ResultSide = resultSide;
			this.EffectedItemRosterElement = effectedItemRosterElement;
			this.EffectedNumber = effectedNumber;
			this.FinalNumber = finalNumber;
			this.EffectedEquipmentIndex = effectedEquipmentIndex;
			this.TransferCharacter = transferCharacter;
			this.IsCivilianEquipment = isCivilianEquipment;
			this.IsTransferAllFromOther = isTransferAllFromOther;
			this.ToDisableFurtherTransfer = toDisableFurtherTransfer;
		}
	}
}

using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Merit
{
	// Token: 0x02000159 RID: 345
	public struct SGTransferCommand
	{
		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000B2A RID: 2858 RVA: 0x0006755C File Offset: 0x0006575C
		// (set) Token: 0x06000B2B RID: 2859 RVA: 0x00067564 File Offset: 0x00065764
		public SGTransferCommand.CommandType TypeOfCommand { readonly get; private set; }

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000B2C RID: 2860 RVA: 0x00067570 File Offset: 0x00065770
		public Equipment CharacterEquipment
		{
			get
			{
				bool flag = !this.IsCivilianEquipment;
				Equipment result;
				if (flag)
				{
					CharacterObject character = this.Character;
					bool flag2 = character == null;
					if (flag2)
					{
						result = null;
					}
					else
					{
						result = character.FirstBattleEquipment;
					}
				}
				else
				{
					CharacterObject character2 = this.Character;
					bool flag3 = character2 == null;
					if (flag3)
					{
						result = null;
					}
					else
					{
						result = character2.FirstCivilianEquipment;
					}
				}
				return result;
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000B2D RID: 2861 RVA: 0x000675CD File Offset: 0x000657CD
		// (set) Token: 0x06000B2E RID: 2862 RVA: 0x000675D5 File Offset: 0x000657D5
		public MeritTradeLogic.InventorySide FromSide { readonly get; private set; }

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000B2F RID: 2863 RVA: 0x000675DE File Offset: 0x000657DE
		// (set) Token: 0x06000B30 RID: 2864 RVA: 0x000675E6 File Offset: 0x000657E6
		public MeritTradeLogic.InventorySide ToSide { readonly get; private set; }

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000B31 RID: 2865 RVA: 0x000675EF File Offset: 0x000657EF
		// (set) Token: 0x06000B32 RID: 2866 RVA: 0x000675F7 File Offset: 0x000657F7
		public EquipmentIndex FromEquipmentIndex { readonly get; private set; }

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000B33 RID: 2867 RVA: 0x00067600 File Offset: 0x00065800
		// (set) Token: 0x06000B34 RID: 2868 RVA: 0x00067608 File Offset: 0x00065808
		public EquipmentIndex ToEquipmentIndex { readonly get; private set; }

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000B35 RID: 2869 RVA: 0x00067611 File Offset: 0x00065811
		// (set) Token: 0x06000B36 RID: 2870 RVA: 0x00067619 File Offset: 0x00065819
		public int Amount { readonly get; private set; }

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000B37 RID: 2871 RVA: 0x00067622 File Offset: 0x00065822
		// (set) Token: 0x06000B38 RID: 2872 RVA: 0x0006762A File Offset: 0x0006582A
		public ItemRosterElement ElementToTransfer { readonly get; private set; }

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000B39 RID: 2873 RVA: 0x00067633 File Offset: 0x00065833
		// (set) Token: 0x06000B3A RID: 2874 RVA: 0x0006763B File Offset: 0x0006583B
		public CharacterObject Character { readonly get; private set; }

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000B3B RID: 2875 RVA: 0x00067644 File Offset: 0x00065844
		// (set) Token: 0x06000B3C RID: 2876 RVA: 0x0006764C File Offset: 0x0006584C
		public bool IsCivilianEquipment { readonly get; private set; }

		// Token: 0x06000B3D RID: 2877 RVA: 0x00067658 File Offset: 0x00065858
		public static SGTransferCommand Transfer(int amount, MeritTradeLogic.InventorySide fromSide, MeritTradeLogic.InventorySide toSide, ItemRosterElement elementToTransfer, EquipmentIndex fromEquipmentIndex, EquipmentIndex toEquipmentIndex, CharacterObject character, bool civilianEquipment)
		{
			return new SGTransferCommand
			{
				TypeOfCommand = SGTransferCommand.CommandType.Transfer,
				FromSide = fromSide,
				ToSide = toSide,
				ElementToTransfer = elementToTransfer,
				FromEquipmentIndex = fromEquipmentIndex,
				ToEquipmentIndex = toEquipmentIndex,
				Character = character,
				Amount = amount,
				IsCivilianEquipment = civilianEquipment
			};
		}

		// Token: 0x02000331 RID: 817
		public enum CommandType
		{
			// Token: 0x04000B7A RID: 2938
			Transfer
		}
	}
}

using System;

namespace YiGu.ThreeKingdoms.Modules.SceneDebug.SiegeSceneDebug
{
	// Token: 0x020000D2 RID: 210
	[Flags]
	public enum WallCheckerCheckResult
	{
		// Token: 0x0400023B RID: 571
		Success = 0,
		// Token: 0x0400023C RID: 572
		Error_Wall_Missing = 1,
		// Token: 0x0400023D RID: 573
		Error_ProperGroundOutsideNavmeshID_NotSet = 2,
		// Token: 0x0400023E RID: 574
		Error_ProperGroundInsideNavmeshID_NotSet = 4,
		// Token: 0x0400023F RID: 575
		Error_UnderDebrisOutsideNavmeshID_NotSet = 8,
		// Token: 0x04000240 RID: 576
		Error_UnderDebrisInsideNavmeshID_NotSet = 16,
		// Token: 0x04000241 RID: 577
		Error_OverDebrisOutsideNavmeshID_NotSet = 32,
		// Token: 0x04000242 RID: 578
		Error_OverDebrisInsideNavmeshID_NotSet = 64,
		// Token: 0x04000243 RID: 579
		Error_UnderDebrisGenericNavmeshID_NotSet = 128,
		// Token: 0x04000244 RID: 580
		Error_OverDebrisGenericNavmeshID_NotSet = 256,
		// Token: 0x04000245 RID: 581
		Error_OnSolidWallGenericNavmeshID_NotSet = 512,
		// Token: 0x04000246 RID: 582
		Error_ProperGroundOutsideNavmeshID_Missing = 1024,
		// Token: 0x04000247 RID: 583
		Error_ProperGroundInsideNavmeshID_Missing = 2048,
		// Token: 0x04000248 RID: 584
		Error_UnderDebrisOutsideNavmeshID_Missing = 4096,
		// Token: 0x04000249 RID: 585
		Error_UnderDebrisInsideNavmeshID_Missing = 8192,
		// Token: 0x0400024A RID: 586
		Error_OverDebrisOutsideNavmeshID_Missing = 16384,
		// Token: 0x0400024B RID: 587
		Error_OverDebrisInsideNavmeshID_Missing = 32768,
		// Token: 0x0400024C RID: 588
		Error_UnderDebrisGenericNavmeshID_Missing = 65536,
		// Token: 0x0400024D RID: 589
		Error_OverDebrisGenericNavmeshID_Missing = 131072,
		// Token: 0x0400024E RID: 590
		Error_OnSolidWallGenericNavmeshID_Missing = 262144,
		// Token: 0x0400024F RID: 591
		Error_SolidWall_Missing = 524288,
		// Token: 0x04000250 RID: 592
		Error_SolidWall_Script_Missing = 1048576,
		// Token: 0x04000251 RID: 593
		Error_SolidWall_MiddlePos_Missing = 2097152,
		// Token: 0x04000252 RID: 594
		Error_SolidWall_MiddlePos_TacticalPosition_Missing = 4194304,
		// Token: 0x04000253 RID: 595
		Error_SolidWall_WaitPos_Missing = 8388608,
		// Token: 0x04000254 RID: 596
		Error_SolidWall_WaitPos_TacticalPosition_Missing = 16777216,
		// Token: 0x04000255 RID: 597
		Error_BrokenWall_Missing = 33554432,
		// Token: 0x04000256 RID: 598
		Error_BrokenWall_Script_Missing = 67108864,
		// Token: 0x04000257 RID: 599
		Error_BrokenWall_MiddlePos_Missing = 134217728,
		// Token: 0x04000258 RID: 600
		Error_BrokenWall_MiddlePos_TacticalPosition_Missing = 268435456,
		// Token: 0x04000259 RID: 601
		Error_BrokenWall_WaitPos_Missing = 536870912,
		// Token: 0x0400025A RID: 602
		Error_BrokenWall_WaitPos_TacticalPosition_Missing = 1073741824,
		// Token: 0x0400025B RID: 603
		Error_BrokenWall_MiddlePos_AttackerWaitPos_Missing = -2147483648,
		// Token: 0x0400025C RID: 604
		Error_BrokenWall_MiddlePos_AttackerWaitPos_TacticalPosition_Missing = 1
	}
}

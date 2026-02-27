using System;

namespace YiGu.ThreeKingdoms.Modules.PersonalTailor.Patches
{
	// Token: 0x020000FC RID: 252
	[CompilerGenerated]
	[Embedded]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Interface | AttributeTargets.Delegate, AllowMultiple = false, Inherited = false)]
	internal sealed class NullableContextAttribute : Attribute
	{
		// Token: 0x0600062A RID: 1578 RVA: 0x0004B599 File Offset: 0x00049799
		public NullableContextAttribute(byte A_1)
		{
			this.Flag = A_1;
		}

		// Token: 0x040002F4 RID: 756
		public readonly byte Flag;
	}
}

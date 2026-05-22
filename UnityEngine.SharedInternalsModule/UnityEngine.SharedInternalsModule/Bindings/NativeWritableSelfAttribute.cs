using System;
using System.Runtime.CompilerServices;

namespace UnityEngine.Bindings
{
	// Token: 0x0200000D RID: 13
	[AttributeUsage(AttributeTargets.Method)]
	[VisibleToOtherModules]
	internal sealed class NativeWritableSelfAttribute : Attribute
	{
		// Token: 0x17000007 RID: 7
		// (set) Token: 0x06000014 RID: 20 RVA: 0x000021CB File Offset: 0x000003CB
		public bool WritableSelf
		{
			[CompilerGenerated]
			set
			{
				this.<WritableSelf>k__BackingField = value;
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000021D4 File Offset: 0x000003D4
		public NativeWritableSelfAttribute()
		{
			this.WritableSelf = true;
		}
	}
}

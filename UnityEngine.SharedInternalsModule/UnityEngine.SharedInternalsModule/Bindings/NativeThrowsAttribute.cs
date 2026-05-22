using System;
using System.Runtime.CompilerServices;

namespace UnityEngine.Bindings
{
	// Token: 0x0200001A RID: 26
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property)]
	[VisibleToOtherModules]
	internal class NativeThrowsAttribute : Attribute
	{
		// Token: 0x17000014 RID: 20
		// (set) Token: 0x06000037 RID: 55 RVA: 0x00002414 File Offset: 0x00000614
		public bool ThrowsException
		{
			[CompilerGenerated]
			set
			{
				this.<ThrowsException>k__BackingField = value;
			}
		}

		// Token: 0x06000038 RID: 56 RVA: 0x0000241D File Offset: 0x0000061D
		public NativeThrowsAttribute()
		{
			this.ThrowsException = true;
		}
	}
}

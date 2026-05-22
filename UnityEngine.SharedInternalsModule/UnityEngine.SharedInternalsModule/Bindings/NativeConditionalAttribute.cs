using System;
using System.Runtime.CompilerServices;

namespace UnityEngine.Bindings
{
	// Token: 0x0200000A RID: 10
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Property)]
	[VisibleToOtherModules]
	internal class NativeConditionalAttribute : Attribute
	{
		// Token: 0x17000003 RID: 3
		// (set) Token: 0x0600000D RID: 13 RVA: 0x000020EF File Offset: 0x000002EF
		public string Condition
		{
			[CompilerGenerated]
			set
			{
				this.<Condition>k__BackingField = value;
			}
		}

		// Token: 0x17000004 RID: 4
		// (set) Token: 0x0600000E RID: 14 RVA: 0x000020F8 File Offset: 0x000002F8
		public bool Enabled
		{
			[CompilerGenerated]
			set
			{
				this.<Enabled>k__BackingField = value;
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002101 File Offset: 0x00000301
		public NativeConditionalAttribute(string condition)
		{
			this.Condition = condition;
			this.Enabled = true;
		}
	}
}

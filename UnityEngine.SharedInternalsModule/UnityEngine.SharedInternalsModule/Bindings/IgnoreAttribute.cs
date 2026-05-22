using System;
using System.Runtime.CompilerServices;

namespace UnityEngine.Bindings
{
	// Token: 0x0200001B RID: 27
	[VisibleToOtherModules]
	[AttributeUsage(AttributeTargets.Field)]
	internal class IgnoreAttribute : Attribute
	{
		// Token: 0x17000015 RID: 21
		// (set) Token: 0x06000039 RID: 57 RVA: 0x0000242F File Offset: 0x0000062F
		public bool DoesNotContributeToSize
		{
			[CompilerGenerated]
			set
			{
				this.<DoesNotContributeToSize>k__BackingField = value;
			}
		}
	}
}

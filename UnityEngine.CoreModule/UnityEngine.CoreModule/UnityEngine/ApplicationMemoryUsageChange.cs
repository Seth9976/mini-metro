using System;
using System.Runtime.CompilerServices;

namespace UnityEngine
{
	// Token: 0x02000070 RID: 112
	public struct ApplicationMemoryUsageChange
	{
		// Token: 0x17000030 RID: 48
		// (set) Token: 0x06000113 RID: 275 RVA: 0x000039AF File Offset: 0x00001BAF
		private ApplicationMemoryUsage memoryUsage
		{
			[CompilerGenerated]
			set
			{
				this.<memoryUsage>k__BackingField = value;
			}
		}

		// Token: 0x06000114 RID: 276 RVA: 0x000039B8 File Offset: 0x00001BB8
		public ApplicationMemoryUsageChange(ApplicationMemoryUsage usage)
		{
			this.memoryUsage = usage;
		}
	}
}

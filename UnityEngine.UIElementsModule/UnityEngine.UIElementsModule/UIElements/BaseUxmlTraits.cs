using System;
using System.Runtime.CompilerServices;

namespace UnityEngine.UIElements
{
	// Token: 0x0200034E RID: 846
	public abstract class BaseUxmlTraits
	{
		// Token: 0x06001787 RID: 6023 RVA: 0x000639E5 File Offset: 0x00061BE5
		protected BaseUxmlTraits()
		{
			this.canHaveAnyAttribute = true;
		}

		// Token: 0x1700058A RID: 1418
		// (set) Token: 0x06001788 RID: 6024 RVA: 0x000639F7 File Offset: 0x00061BF7
		protected bool canHaveAnyAttribute
		{
			[CompilerGenerated]
			set
			{
				this.<canHaveAnyAttribute>k__BackingField = value;
			}
		}
	}
}

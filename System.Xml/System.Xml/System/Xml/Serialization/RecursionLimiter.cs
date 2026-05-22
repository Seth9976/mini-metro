using System;

namespace System.Xml.Serialization
{
	// Token: 0x02000163 RID: 355
	internal class RecursionLimiter
	{
		// Token: 0x060011F2 RID: 4594 RVA: 0x00053129 File Offset: 0x00051329
		internal RecursionLimiter()
		{
			this.depth = 0;
			this.maxDepth = (DiagnosticsSwitches.NonRecursiveTypeLoading.Enabled ? 1 : int.MaxValue);
		}

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x060011F3 RID: 4595 RVA: 0x00053152 File Offset: 0x00051352
		internal bool IsExceededLimit
		{
			get
			{
				return this.depth > this.maxDepth;
			}
		}

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x060011F4 RID: 4596 RVA: 0x00053162 File Offset: 0x00051362
		// (set) Token: 0x060011F5 RID: 4597 RVA: 0x0005316A File Offset: 0x0005136A
		internal int Depth
		{
			get
			{
				return this.depth;
			}
			set
			{
				this.depth = value;
			}
		}

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x060011F6 RID: 4598 RVA: 0x00053173 File Offset: 0x00051373
		internal WorkItems DeferredWorkItems
		{
			get
			{
				if (this.deferredWorkItems == null)
				{
					this.deferredWorkItems = new WorkItems();
				}
				return this.deferredWorkItems;
			}
		}

		// Token: 0x04000736 RID: 1846
		private int maxDepth;

		// Token: 0x04000737 RID: 1847
		private int depth;

		// Token: 0x04000738 RID: 1848
		private WorkItems deferredWorkItems;
	}
}

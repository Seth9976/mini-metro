using System;

namespace System.Diagnostics
{
	// Token: 0x0200019B RID: 411
	internal class FilterElement : TypedElement
	{
		// Token: 0x060009A6 RID: 2470 RVA: 0x000305F0 File Offset: 0x0002E7F0
		public FilterElement()
			: base(typeof(TraceFilter))
		{
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x00030602 File Offset: 0x0002E802
		public TraceFilter GetRuntimeObject()
		{
			TraceFilter traceFilter = (TraceFilter)base.BaseGetRuntimeObject();
			traceFilter.initializeData = base.InitData;
			return traceFilter;
		}
	}
}

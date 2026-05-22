using System;

namespace UnityEngine
{
	// Token: 0x0200011E RID: 286
	[AttributeUsage(AttributeTargets.Enum)]
	public sealed class InspectorOrderAttribute : PropertyAttribute
	{
		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000621 RID: 1569 RVA: 0x0000F66E File Offset: 0x0000D86E
		internal InspectorSort m_inspectorSort { get; }

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000622 RID: 1570 RVA: 0x0000F676 File Offset: 0x0000D876
		internal InspectorSortDirection m_sortDirection { get; }
	}
}

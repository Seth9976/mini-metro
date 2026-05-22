using System;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000107 RID: 263
	[AttributeUsage(AttributeTargets.Class)]
	[UsedByNativeCode]
	public class DefaultExecutionOrder : Attribute
	{
		// Token: 0x060005B9 RID: 1465 RVA: 0x0000E611 File Offset: 0x0000C811
		public DefaultExecutionOrder(int order)
		{
			this.m_Order = order;
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060005BA RID: 1466 RVA: 0x0000E624 File Offset: 0x0000C824
		public int order
		{
			get
			{
				return this.m_Order;
			}
		}

		// Token: 0x040004A1 RID: 1185
		private int m_Order;
	}
}

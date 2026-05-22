using System;
using System.Collections.Generic;

namespace System.Threading
{
	// Token: 0x0200023F RID: 575
	internal sealed class SystemThreading_ThreadLocalDebugView<T>
	{
		// Token: 0x060014C3 RID: 5315 RVA: 0x00054138 File Offset: 0x00052338
		public SystemThreading_ThreadLocalDebugView(ThreadLocal<T> tlocal)
		{
			this.m_tlocal = tlocal;
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x060014C4 RID: 5316 RVA: 0x00054147 File Offset: 0x00052347
		public bool IsValueCreated
		{
			get
			{
				return this.m_tlocal.IsValueCreated;
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x060014C5 RID: 5317 RVA: 0x00054154 File Offset: 0x00052354
		public T Value
		{
			get
			{
				return this.m_tlocal.ValueForDebugDisplay;
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x060014C6 RID: 5318 RVA: 0x00054161 File Offset: 0x00052361
		public List<T> Values
		{
			get
			{
				return this.m_tlocal.ValuesForDebugDisplay;
			}
		}

		// Token: 0x04000AC4 RID: 2756
		private readonly ThreadLocal<T> m_tlocal;
	}
}

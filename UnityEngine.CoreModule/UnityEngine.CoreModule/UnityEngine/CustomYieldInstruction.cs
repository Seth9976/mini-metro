using System;
using System.Collections;

namespace UnityEngine
{
	// Token: 0x02000113 RID: 275
	public abstract class CustomYieldInstruction : IEnumerator
	{
		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060005E7 RID: 1511
		public abstract bool keepWaiting { get; }

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x0000EBD4 File Offset: 0x0000CDD4
		public object Current
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x0000EBE8 File Offset: 0x0000CDE8
		public bool MoveNext()
		{
			return this.keepWaiting;
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x00002D65 File Offset: 0x00000F65
		public virtual void Reset()
		{
		}
	}
}

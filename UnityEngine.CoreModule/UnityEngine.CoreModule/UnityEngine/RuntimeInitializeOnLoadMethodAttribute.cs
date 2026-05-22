using System;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000128 RID: 296
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
	[RequiredByNativeCode]
	public class RuntimeInitializeOnLoadMethodAttribute : PreserveAttribute
	{
		// Token: 0x06000651 RID: 1617 RVA: 0x0000FB48 File Offset: 0x0000DD48
		public RuntimeInitializeOnLoadMethodAttribute(RuntimeInitializeLoadType loadType)
		{
			this.loadType = loadType;
		}

		// Token: 0x17000124 RID: 292
		// (set) Token: 0x06000652 RID: 1618 RVA: 0x0000FB5A File Offset: 0x0000DD5A
		private RuntimeInitializeLoadType loadType
		{
			set
			{
				this.m_LoadType = value;
			}
		}

		// Token: 0x040004D9 RID: 1241
		private RuntimeInitializeLoadType m_LoadType;
	}
}

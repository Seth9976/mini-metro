using System;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200013D RID: 317
	[RequiredByNativeCode]
	[StructLayout(0)]
	public sealed class WaitForSeconds : YieldInstruction
	{
		// Token: 0x060006A3 RID: 1699 RVA: 0x00010A2C File Offset: 0x0000EC2C
		public WaitForSeconds(float seconds)
		{
			this.m_Seconds = seconds;
		}

		// Token: 0x040004F9 RID: 1273
		internal float m_Seconds;
	}
}

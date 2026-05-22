using System;
using UnityEngine.Scripting;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x020002A4 RID: 676
	[RequiredByNativeCode]
	internal class ScriptableRuntimeReflectionSystemWrapper
	{
		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x060009CC RID: 2508 RVA: 0x0001701F File Offset: 0x0001521F
		// (set) Token: 0x060009CD RID: 2509 RVA: 0x00017027 File Offset: 0x00015227
		internal IScriptableRuntimeReflectionSystem implementation { get; set; }

		// Token: 0x060009CE RID: 2510 RVA: 0x00017030 File Offset: 0x00015230
		[RequiredByNativeCode]
		private void Internal_ScriptableRuntimeReflectionSystemWrapper_TickRealtimeProbes(out bool result)
		{
			result = this.implementation != null && this.implementation.TickRealtimeProbes();
		}
	}
}

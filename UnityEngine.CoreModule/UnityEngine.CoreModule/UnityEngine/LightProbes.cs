using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200009F RID: 159
	[NativeHeader("Runtime/Export/Graphics/Graphics.bindings.h")]
	[StructLayout(0)]
	public sealed class LightProbes : Object
	{
		// Token: 0x06000254 RID: 596 RVA: 0x000068D4 File Offset: 0x00004AD4
		[RequiredByNativeCode]
		private static void Internal_CallLightProbesUpdatedFunction()
		{
			bool flag = LightProbes.lightProbesUpdated != null;
			if (flag)
			{
				LightProbes.lightProbesUpdated();
			}
		}

		// Token: 0x06000255 RID: 597 RVA: 0x000068FC File Offset: 0x00004AFC
		[RequiredByNativeCode]
		private static void Internal_CallTetrahedralizationCompletedFunction()
		{
			bool flag = LightProbes.tetrahedralizationCompleted != null;
			if (flag)
			{
				LightProbes.tetrahedralizationCompleted();
			}
		}

		// Token: 0x06000256 RID: 598 RVA: 0x00006924 File Offset: 0x00004B24
		[RequiredByNativeCode]
		private static void Internal_CallNeedsRetetrahedralizationFunction()
		{
			bool flag = LightProbes.needsRetetrahedralization != null;
			if (flag)
			{
				LightProbes.needsRetetrahedralization();
			}
		}

		// Token: 0x040001C5 RID: 453
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private static Action lightProbesUpdated;

		// Token: 0x040001C6 RID: 454
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private static Action tetrahedralizationCompleted;

		// Token: 0x040001C7 RID: 455
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static Action needsRetetrahedralization;
	}
}

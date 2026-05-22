using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200007F RID: 127
	[NativeHeader("Runtime/Camera/ReflectionProbes.h")]
	public sealed class ReflectionProbe : Behaviour
	{
		// Token: 0x0600014D RID: 333 RVA: 0x00003C2C File Offset: 0x00001E2C
		[RequiredByNativeCode]
		private static void CallReflectionProbeEvent(ReflectionProbe probe, ReflectionProbe.ReflectionProbeEvent probeEvent)
		{
			Action<ReflectionProbe, ReflectionProbe.ReflectionProbeEvent> action = ReflectionProbe.reflectionProbeChanged;
			bool flag = action != null;
			if (flag)
			{
				action(probe, probeEvent);
			}
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00003C54 File Offset: 0x00001E54
		[RequiredByNativeCode]
		private static void CallSetDefaultReflection(Texture defaultReflectionCubemap)
		{
			foreach (Action<Texture> action in ReflectionProbe.registeredDefaultReflectionTextureActions)
			{
				action(defaultReflectionCubemap);
			}
		}

		// Token: 0x04000176 RID: 374
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static Action<ReflectionProbe, ReflectionProbe.ReflectionProbeEvent> reflectionProbeChanged;

		// Token: 0x04000177 RID: 375
		private static Dictionary<int, Action<Texture>> registeredDefaultReflectionSetActions = new Dictionary<int, Action<Texture>>();

		// Token: 0x04000178 RID: 376
		private static List<Action<Texture>> registeredDefaultReflectionTextureActions = new List<Action<Texture>>();

		// Token: 0x02000080 RID: 128
		public enum ReflectionProbeEvent
		{
			// Token: 0x0400017A RID: 378
			ReflectionProbeAdded,
			// Token: 0x0400017B RID: 379
			ReflectionProbeRemoved
		}
	}
}

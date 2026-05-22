using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.VFX
{
	// Token: 0x0200000B RID: 11
	[UsedByNativeCode]
	[NativeHeader("Modules/VFX/Public/VisualEffectAsset.h")]
	[NativeHeader("VFXScriptingClasses.h")]
	public class VisualEffectAsset : VisualEffectObject
	{
		// Token: 0x04000017 RID: 23
		public static readonly int PlayEventID = Shader.PropertyToID("OnPlay");

		// Token: 0x04000018 RID: 24
		public static readonly int StopEventID = Shader.PropertyToID("OnStop");
	}
}

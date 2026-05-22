using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Networking
{
	// Token: 0x0200000C RID: 12
	[UsedByNativeCode]
	[NativeHeader("UnityWebRequestScriptingClasses.h")]
	[NativeHeader("Modules/UnityWebRequest/Public/UnityWebRequestAsyncOperation.h")]
	[StructLayout(0)]
	public class UnityWebRequestAsyncOperation : AsyncOperation
	{
		// Token: 0x17000011 RID: 17
		// (set) Token: 0x0600004B RID: 75 RVA: 0x00002F74 File Offset: 0x00001174
		internal UnityWebRequest webRequest
		{
			[CompilerGenerated]
			set
			{
				this.<webRequest>k__BackingField = value;
			}
		}
	}
}

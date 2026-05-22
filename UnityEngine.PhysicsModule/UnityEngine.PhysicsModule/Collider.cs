using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200000A RID: 10
	[NativeHeader("Modules/Physics/Collider.h")]
	[RequireComponent(typeof(Transform))]
	[RequiredByNativeCode]
	public class Collider : Component
	{
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600003E RID: 62
		public extern Rigidbody attachedRigidbody
		{
			[NativeMethod("GetRigidbody")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}
	}
}

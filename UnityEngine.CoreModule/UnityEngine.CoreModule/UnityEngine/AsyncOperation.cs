using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000FC RID: 252
	[RequiredByNativeCode]
	[NativeHeader("Runtime/Export/Scripting/AsyncOperation.bindings.h")]
	[NativeHeader("Runtime/Misc/AsyncOperation.h")]
	[StructLayout(0)]
	public class AsyncOperation : YieldInstruction
	{
		// Token: 0x060005A2 RID: 1442
		[StaticAccessor("AsyncOperationBindings", StaticAccessorType.DoubleColon)]
		[NativeMethod(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void InternalDestroy(IntPtr ptr);

		// Token: 0x1700010E RID: 270
		// (set) Token: 0x060005A3 RID: 1443
		public extern bool allowSceneActivation
		{
			[NativeMethod("SetAllowSceneActivation")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x0000E244 File Offset: 0x0000C444
		~AsyncOperation()
		{
			AsyncOperation.InternalDestroy(this.m_Ptr);
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x0000E27C File Offset: 0x0000C47C
		[RequiredByNativeCode]
		internal void InvokeCompletionEvent()
		{
			bool flag = this.m_completeCallback != null;
			if (flag)
			{
				this.m_completeCallback(this);
				this.m_completeCallback = null;
			}
		}

		// Token: 0x04000494 RID: 1172
		internal IntPtr m_Ptr;

		// Token: 0x04000495 RID: 1173
		private Action<AsyncOperation> m_completeCallback;
	}
}

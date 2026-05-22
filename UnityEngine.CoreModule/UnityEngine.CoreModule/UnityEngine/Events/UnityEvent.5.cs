using System;
using System.Reflection;
using UnityEngine.Scripting;

namespace UnityEngine.Events
{
	// Token: 0x0200019F RID: 415
	[Serializable]
	public class UnityEvent<T0, T1, T2, T3> : UnityEventBase
	{
		// Token: 0x0600085E RID: 2142 RVA: 0x00013AA9 File Offset: 0x00011CA9
		[RequiredByNativeCode]
		public UnityEvent()
		{
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x00013ABC File Offset: 0x00011CBC
		protected override MethodInfo FindMethod_Impl(string name, Type targetObjType)
		{
			return UnityEventBase.GetValidMethodInfo(targetObjType, name, new Type[]
			{
				typeof(T0),
				typeof(T1),
				typeof(T2),
				typeof(T3)
			});
		}

		// Token: 0x06000860 RID: 2144 RVA: 0x00013B10 File Offset: 0x00011D10
		internal override BaseInvokableCall GetDelegate(object target, MethodInfo theFunction)
		{
			return new InvokableCall<T0, T1, T2, T3>(target, theFunction);
		}

		// Token: 0x040005CE RID: 1486
		private object[] m_InvokeArray = null;
	}
}

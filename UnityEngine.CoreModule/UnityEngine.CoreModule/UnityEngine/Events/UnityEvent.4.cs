using System;
using System.Reflection;
using UnityEngine.Scripting;

namespace UnityEngine.Events
{
	// Token: 0x0200019D RID: 413
	[Serializable]
	public class UnityEvent<T0, T1, T2> : UnityEventBase
	{
		// Token: 0x06000859 RID: 2137 RVA: 0x00013A35 File Offset: 0x00011C35
		[RequiredByNativeCode]
		public UnityEvent()
		{
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x00013A48 File Offset: 0x00011C48
		protected override MethodInfo FindMethod_Impl(string name, Type targetObjType)
		{
			return UnityEventBase.GetValidMethodInfo(targetObjType, name, new Type[]
			{
				typeof(T0),
				typeof(T1),
				typeof(T2)
			});
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x00013A90 File Offset: 0x00011C90
		internal override BaseInvokableCall GetDelegate(object target, MethodInfo theFunction)
		{
			return new InvokableCall<T0, T1, T2>(target, theFunction);
		}

		// Token: 0x040005CD RID: 1485
		private object[] m_InvokeArray = null;
	}
}

using System;
using System.Reflection;
using UnityEngine.Scripting;

namespace UnityEngine.Events
{
	// Token: 0x0200019B RID: 411
	[Serializable]
	public class UnityEvent<T0, T1> : UnityEventBase
	{
		// Token: 0x06000854 RID: 2132 RVA: 0x000139CE File Offset: 0x00011BCE
		[RequiredByNativeCode]
		public UnityEvent()
		{
		}

		// Token: 0x06000855 RID: 2133 RVA: 0x000139E0 File Offset: 0x00011BE0
		protected override MethodInfo FindMethod_Impl(string name, Type targetObjType)
		{
			return UnityEventBase.GetValidMethodInfo(targetObjType, name, new Type[]
			{
				typeof(T0),
				typeof(T1)
			});
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x00013A1C File Offset: 0x00011C1C
		internal override BaseInvokableCall GetDelegate(object target, MethodInfo theFunction)
		{
			return new InvokableCall<T0, T1>(target, theFunction);
		}

		// Token: 0x040005CC RID: 1484
		private object[] m_InvokeArray = null;
	}
}

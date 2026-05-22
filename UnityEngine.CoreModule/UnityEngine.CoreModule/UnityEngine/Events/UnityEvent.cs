using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine.Scripting;

namespace UnityEngine.Events
{
	// Token: 0x02000197 RID: 407
	[Serializable]
	public class UnityEvent : UnityEventBase
	{
		// Token: 0x06000843 RID: 2115 RVA: 0x0001375D File Offset: 0x0001195D
		[RequiredByNativeCode]
		public UnityEvent()
		{
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x0001376E File Offset: 0x0001196E
		public void AddListener(UnityAction call)
		{
			base.AddCall(UnityEvent.GetDelegate(call));
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x00013780 File Offset: 0x00011980
		protected override MethodInfo FindMethod_Impl(string name, Type targetObjType)
		{
			return UnityEventBase.GetValidMethodInfo(targetObjType, name, new Type[0]);
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x000137A0 File Offset: 0x000119A0
		internal override BaseInvokableCall GetDelegate(object target, MethodInfo theFunction)
		{
			return new InvokableCall(target, theFunction);
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x000137BC File Offset: 0x000119BC
		private static BaseInvokableCall GetDelegate(UnityAction action)
		{
			return new InvokableCall(action);
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x000137D4 File Offset: 0x000119D4
		public void Invoke()
		{
			List<BaseInvokableCall> list = base.PrepareInvoke();
			for (int i = 0; i < list.Count; i++)
			{
				InvokableCall invokableCall = list[i] as InvokableCall;
				bool flag = invokableCall != null;
				if (flag)
				{
					invokableCall.Invoke();
				}
				else
				{
					InvokableCall invokableCall2 = list[i] as InvokableCall;
					bool flag2 = invokableCall2 != null;
					if (flag2)
					{
						invokableCall2.Invoke();
					}
					else
					{
						BaseInvokableCall baseInvokableCall = list[i];
						bool flag3 = this.m_InvokeArray == null;
						if (flag3)
						{
							this.m_InvokeArray = new object[0];
						}
						baseInvokableCall.Invoke(this.m_InvokeArray);
					}
				}
			}
		}

		// Token: 0x040005CA RID: 1482
		private object[] m_InvokeArray = null;
	}
}

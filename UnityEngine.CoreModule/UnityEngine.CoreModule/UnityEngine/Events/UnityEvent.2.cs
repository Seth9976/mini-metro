using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine.Scripting;

namespace UnityEngine.Events
{
	// Token: 0x02000199 RID: 409
	[Serializable]
	public class UnityEvent<T0> : UnityEventBase
	{
		// Token: 0x0600084B RID: 2123 RVA: 0x0001387C File Offset: 0x00011A7C
		[RequiredByNativeCode]
		public UnityEvent()
		{
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x0001388D File Offset: 0x00011A8D
		public void AddListener(UnityAction<T0> call)
		{
			base.AddCall(UnityEvent<T0>.GetDelegate(call));
		}

		// Token: 0x0600084D RID: 2125 RVA: 0x0001389D File Offset: 0x00011A9D
		public void RemoveListener(UnityAction<T0> call)
		{
			base.RemoveListener(call.Target, call.Method);
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x000138B4 File Offset: 0x00011AB4
		protected override MethodInfo FindMethod_Impl(string name, Type targetObjType)
		{
			return UnityEventBase.GetValidMethodInfo(targetObjType, name, new Type[] { typeof(T0) });
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x000138E0 File Offset: 0x00011AE0
		internal override BaseInvokableCall GetDelegate(object target, MethodInfo theFunction)
		{
			return new InvokableCall<T0>(target, theFunction);
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x000138FC File Offset: 0x00011AFC
		private static BaseInvokableCall GetDelegate(UnityAction<T0> action)
		{
			return new InvokableCall<T0>(action);
		}

		// Token: 0x06000851 RID: 2129 RVA: 0x00013914 File Offset: 0x00011B14
		public void Invoke(T0 arg0)
		{
			List<BaseInvokableCall> list = base.PrepareInvoke();
			for (int i = 0; i < list.Count; i++)
			{
				InvokableCall<T0> invokableCall = list[i] as InvokableCall<T0>;
				bool flag = invokableCall != null;
				if (flag)
				{
					invokableCall.Invoke(arg0);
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
							this.m_InvokeArray = new object[1];
						}
						this.m_InvokeArray[0] = arg0;
						baseInvokableCall.Invoke(this.m_InvokeArray);
					}
				}
			}
		}

		// Token: 0x040005CB RID: 1483
		private object[] m_InvokeArray = null;
	}
}

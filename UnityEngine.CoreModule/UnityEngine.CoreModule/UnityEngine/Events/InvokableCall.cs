using System;
using System.Diagnostics;
using System.Reflection;

namespace UnityEngine.Events
{
	// Token: 0x0200018B RID: 395
	internal class InvokableCall : BaseInvokableCall
	{
		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000806 RID: 2054 RVA: 0x00012984 File Offset: 0x00010B84
		// (remove) Token: 0x06000807 RID: 2055 RVA: 0x000129BC File Offset: 0x00010BBC
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private event UnityAction Delegate;

		// Token: 0x06000808 RID: 2056 RVA: 0x000129F1 File Offset: 0x00010BF1
		public InvokableCall(object target, MethodInfo theFunction)
			: base(target, theFunction)
		{
			this.Delegate += (UnityAction)global::System.Delegate.CreateDelegate(typeof(UnityAction), target, theFunction);
		}

		// Token: 0x06000809 RID: 2057 RVA: 0x00012A1A File Offset: 0x00010C1A
		public InvokableCall(UnityAction action)
		{
			this.Delegate += action;
		}

		// Token: 0x0600080A RID: 2058 RVA: 0x00012A2C File Offset: 0x00010C2C
		public override void Invoke(object[] args)
		{
			bool flag = BaseInvokableCall.AllowInvoke(this.Delegate);
			if (flag)
			{
				this.Delegate();
			}
		}

		// Token: 0x0600080B RID: 2059 RVA: 0x00012A58 File Offset: 0x00010C58
		public void Invoke()
		{
			bool flag = BaseInvokableCall.AllowInvoke(this.Delegate);
			if (flag)
			{
				this.Delegate();
			}
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x00012A84 File Offset: 0x00010C84
		public override bool Find(object targetObj, MethodInfo method)
		{
			return this.Delegate.Target == targetObj && this.Delegate.Method.Equals(method);
		}
	}
}

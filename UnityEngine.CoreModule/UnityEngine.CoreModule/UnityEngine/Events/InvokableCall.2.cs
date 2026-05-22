using System;
using System.Diagnostics;
using System.Reflection;

namespace UnityEngine.Events
{
	// Token: 0x0200018C RID: 396
	internal class InvokableCall<T1> : BaseInvokableCall
	{
		// Token: 0x14000006 RID: 6
		// (add) Token: 0x0600080D RID: 2061 RVA: 0x00012AB8 File Offset: 0x00010CB8
		// (remove) Token: 0x0600080E RID: 2062 RVA: 0x00012AF0 File Offset: 0x00010CF0
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		protected event UnityAction<T1> Delegate;

		// Token: 0x0600080F RID: 2063 RVA: 0x00012B25 File Offset: 0x00010D25
		public InvokableCall(object target, MethodInfo theFunction)
			: base(target, theFunction)
		{
			this.Delegate += (UnityAction<T1>)global::System.Delegate.CreateDelegate(typeof(UnityAction<T1>), target, theFunction);
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x00012B4E File Offset: 0x00010D4E
		public InvokableCall(UnityAction<T1> action)
		{
			this.Delegate += action;
		}

		// Token: 0x06000811 RID: 2065 RVA: 0x00012B60 File Offset: 0x00010D60
		public override void Invoke(object[] args)
		{
			bool flag = args.Length != 1;
			if (flag)
			{
				throw new ArgumentException("Passed argument 'args' is invalid size. Expected size is 1");
			}
			BaseInvokableCall.ThrowOnInvalidArg<T1>(args[0]);
			bool flag2 = BaseInvokableCall.AllowInvoke(this.Delegate);
			if (flag2)
			{
				this.Delegate((T1)((object)args[0]));
			}
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x00012BB4 File Offset: 0x00010DB4
		public virtual void Invoke(T1 args0)
		{
			bool flag = BaseInvokableCall.AllowInvoke(this.Delegate);
			if (flag)
			{
				this.Delegate(args0);
			}
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x00012BE0 File Offset: 0x00010DE0
		public override bool Find(object targetObj, MethodInfo method)
		{
			return this.Delegate.Target == targetObj && this.Delegate.Method.Equals(method);
		}
	}
}

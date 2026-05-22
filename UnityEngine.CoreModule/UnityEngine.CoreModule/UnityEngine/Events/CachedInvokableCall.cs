using System;
using System.Reflection;

namespace UnityEngine.Events
{
	// Token: 0x02000190 RID: 400
	internal class CachedInvokableCall<T> : InvokableCall<T>
	{
		// Token: 0x0600081D RID: 2077 RVA: 0x00012E88 File Offset: 0x00011088
		public CachedInvokableCall(Object target, MethodInfo theFunction, T argument)
			: base(target, theFunction)
		{
			this.m_Arg1 = argument;
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x00012E9B File Offset: 0x0001109B
		public override void Invoke(object[] args)
		{
			base.Invoke(this.m_Arg1);
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x00012E9B File Offset: 0x0001109B
		public override void Invoke(T arg0)
		{
			base.Invoke(this.m_Arg1);
		}

		// Token: 0x040005B7 RID: 1463
		private readonly T m_Arg1;
	}
}

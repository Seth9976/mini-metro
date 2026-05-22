using System;

namespace System.Threading
{
	// Token: 0x020001FB RID: 507
	public sealed class AsyncLocal<T> : IAsyncLocal
	{
		// Token: 0x06001351 RID: 4945 RVA: 0x00003C4D File Offset: 0x00001E4D
		public AsyncLocal()
		{
		}

		// Token: 0x06001352 RID: 4946 RVA: 0x0004F411 File Offset: 0x0004D611
		public AsyncLocal(Action<AsyncLocalValueChangedArgs<T>> valueChangedHandler)
		{
			this.m_valueChangedHandler = valueChangedHandler;
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06001353 RID: 4947 RVA: 0x0004F420 File Offset: 0x0004D620
		// (set) Token: 0x06001354 RID: 4948 RVA: 0x0004F447 File Offset: 0x0004D647
		public T Value
		{
			get
			{
				object localValue = ExecutionContext.GetLocalValue(this);
				if (localValue != null)
				{
					return (T)((object)localValue);
				}
				return default(T);
			}
			set
			{
				ExecutionContext.SetLocalValue(this, value, this.m_valueChangedHandler != null);
			}
		}

		// Token: 0x06001355 RID: 4949 RVA: 0x0004F460 File Offset: 0x0004D660
		void IAsyncLocal.OnValueChanged(object previousValueObj, object currentValueObj, bool contextChanged)
		{
			T t = ((previousValueObj == null) ? default(T) : ((T)((object)previousValueObj)));
			T t2 = ((currentValueObj == null) ? default(T) : ((T)((object)currentValueObj)));
			this.m_valueChangedHandler(new AsyncLocalValueChangedArgs<T>(t, t2, contextChanged));
		}

		// Token: 0x040009FB RID: 2555
		private readonly Action<AsyncLocalValueChangedArgs<T>> m_valueChangedHandler;
	}
}

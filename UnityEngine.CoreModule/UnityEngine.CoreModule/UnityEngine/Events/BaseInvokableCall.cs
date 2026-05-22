using System;
using System.Reflection;

namespace UnityEngine.Events
{
	// Token: 0x0200018A RID: 394
	internal abstract class BaseInvokableCall
	{
		// Token: 0x06000800 RID: 2048 RVA: 0x0000E0C8 File Offset: 0x0000C2C8
		protected BaseInvokableCall()
		{
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x0001288C File Offset: 0x00010A8C
		protected BaseInvokableCall(object target, MethodInfo function)
		{
			bool flag = function == null;
			if (flag)
			{
				throw new ArgumentNullException("function");
			}
			bool isStatic = function.IsStatic;
			if (isStatic)
			{
				bool flag2 = target != null;
				if (flag2)
				{
					throw new ArgumentException("target must be null");
				}
			}
			else
			{
				bool flag3 = target == null;
				if (flag3)
				{
					throw new ArgumentNullException("target");
				}
			}
		}

		// Token: 0x06000802 RID: 2050
		public abstract void Invoke(object[] args);

		// Token: 0x06000803 RID: 2051 RVA: 0x000128F0 File Offset: 0x00010AF0
		protected static void ThrowOnInvalidArg<T>(object arg)
		{
			bool flag = arg != null && !(arg is T);
			if (flag)
			{
				throw new ArgumentException(UnityString.Format("Passed argument 'args[0]' is of the wrong type. Type:{0} Expected:{1}", new object[]
				{
					arg.GetType(),
					typeof(T)
				}));
			}
		}

		// Token: 0x06000804 RID: 2052 RVA: 0x00012940 File Offset: 0x00010B40
		protected static bool AllowInvoke(Delegate @delegate)
		{
			object target = @delegate.Target;
			bool flag = target == null;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				Object @object = target as Object;
				bool flag3 = @object != null;
				flag2 = !flag3 || @object != null;
			}
			return flag2;
		}

		// Token: 0x06000805 RID: 2053
		public abstract bool Find(object targetObj, MethodInfo method);
	}
}

using System;

namespace Unity.Properties
{
	// Token: 0x02000024 RID: 36
	public static class TypeTraits
	{
		// Token: 0x06000058 RID: 88 RVA: 0x000028CC File Offset: 0x00000ACC
		public static bool IsContainer(Type type)
		{
			bool flag = null == type;
			if (flag)
			{
				throw new ArgumentNullException("type");
			}
			return !type.IsPrimitive && !type.IsPointer && !type.IsEnum && !(type == typeof(string));
		}
	}
}

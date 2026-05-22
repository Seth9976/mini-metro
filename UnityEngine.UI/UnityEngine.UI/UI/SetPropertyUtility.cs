using System;
using System.Collections.Generic;

namespace UnityEngine.UI
{
	// Token: 0x0200005F RID: 95
	internal static class SetPropertyUtility
	{
		// Token: 0x0600042C RID: 1068 RVA: 0x00012FE8 File Offset: 0x000111E8
		public static bool SetColor(ref Color currentValue, Color newValue)
		{
			if (currentValue.r == newValue.r && currentValue.g == newValue.g && currentValue.b == newValue.b && currentValue.a == newValue.a)
			{
				return false;
			}
			currentValue = newValue;
			return true;
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x00013037 File Offset: 0x00011237
		public static bool SetStruct<T>(ref T currentValue, T newValue) where T : struct
		{
			if (EqualityComparer<T>.Default.Equals(currentValue, newValue))
			{
				return false;
			}
			currentValue = newValue;
			return true;
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x00013058 File Offset: 0x00011258
		public static bool SetClass<T>(ref T currentValue, T newValue) where T : class
		{
			if ((currentValue == null && newValue == null) || (currentValue != null && currentValue.Equals(newValue)))
			{
				return false;
			}
			currentValue = newValue;
			return true;
		}
	}
}

using System;

namespace System.Collections.Generic
{
	// Token: 0x02000759 RID: 1881
	internal static class IntrospectiveSortUtilities
	{
		// Token: 0x06003CE8 RID: 15592 RVA: 0x000E8818 File Offset: 0x000E6A18
		internal static int FloorLog2PlusOne(int n)
		{
			int num = 0;
			while (n >= 1)
			{
				num++;
				n /= 2;
			}
			return num;
		}

		// Token: 0x06003CE9 RID: 15593 RVA: 0x000E8837 File Offset: 0x000E6A37
		internal static void ThrowOrIgnoreBadComparer(object comparer)
		{
			throw new ArgumentException(SR.Format("Unable to sort because the IComparer.Compare() method returns inconsistent results. Either a value does not compare equal to itself, or one value repeatedly compared to another value yields different results. IComparer: '{0}'.", comparer));
		}
	}
}

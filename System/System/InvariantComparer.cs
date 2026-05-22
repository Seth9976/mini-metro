using System;
using System.Collections;
using System.Globalization;

namespace System
{
	// Token: 0x020000FC RID: 252
	[Serializable]
	internal class InvariantComparer : IComparer
	{
		// Token: 0x060004A2 RID: 1186 RVA: 0x000123DA File Offset: 0x000105DA
		internal InvariantComparer()
		{
			this.m_compareInfo = CultureInfo.InvariantCulture.CompareInfo;
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x000123F4 File Offset: 0x000105F4
		public int Compare(object a, object b)
		{
			string text = a as string;
			string text2 = b as string;
			if (text != null && text2 != null)
			{
				return this.m_compareInfo.Compare(text, text2);
			}
			return Comparer.Default.Compare(a, b);
		}

		// Token: 0x040003F2 RID: 1010
		private CompareInfo m_compareInfo;

		// Token: 0x040003F3 RID: 1011
		internal static readonly InvariantComparer Default = new InvariantComparer();
	}
}

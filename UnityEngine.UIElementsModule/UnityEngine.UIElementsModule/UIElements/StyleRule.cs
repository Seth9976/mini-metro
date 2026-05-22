using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020002EE RID: 750
	[Serializable]
	internal class StyleRule
	{
		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x0600152C RID: 5420 RVA: 0x0005B420 File Offset: 0x00059620
		public StyleProperty[] properties
		{
			get
			{
				return this.m_Properties;
			}
		}

		// Token: 0x04000A6D RID: 2669
		[SerializeField]
		private StyleProperty[] m_Properties;

		// Token: 0x04000A6E RID: 2670
		[SerializeField]
		internal int line;

		// Token: 0x04000A6F RID: 2671
		[NonSerialized]
		internal int customPropertiesCount;
	}
}

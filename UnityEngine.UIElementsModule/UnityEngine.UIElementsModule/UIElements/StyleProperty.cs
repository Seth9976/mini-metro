using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020002ED RID: 749
	[Serializable]
	internal class StyleProperty
	{
		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x06001529 RID: 5417 RVA: 0x0005B3F0 File Offset: 0x000595F0
		public string name
		{
			get
			{
				return this.m_Name;
			}
		}

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x0600152A RID: 5418 RVA: 0x0005B408 File Offset: 0x00059608
		public StyleValueHandle[] values
		{
			get
			{
				return this.m_Values;
			}
		}

		// Token: 0x04000A68 RID: 2664
		[SerializeField]
		private string m_Name;

		// Token: 0x04000A69 RID: 2665
		[SerializeField]
		private int m_Line;

		// Token: 0x04000A6A RID: 2666
		[SerializeField]
		private StyleValueHandle[] m_Values;

		// Token: 0x04000A6B RID: 2667
		[NonSerialized]
		internal bool isCustomProperty;

		// Token: 0x04000A6C RID: 2668
		[NonSerialized]
		internal bool requireVariableResolve;
	}
}

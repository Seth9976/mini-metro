using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000332 RID: 818
	[Serializable]
	internal class TemplateAsset : VisualElementAsset
	{
		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x0600172B RID: 5931 RVA: 0x00062AF8 File Offset: 0x00060CF8
		public List<TemplateAsset.AttributeOverride> attributeOverrides
		{
			get
			{
				return (this.m_AttributeOverrides == null) ? (this.m_AttributeOverrides = new List<TemplateAsset.AttributeOverride>()) : this.m_AttributeOverrides;
			}
		}

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x0600172C RID: 5932 RVA: 0x00062B28 File Offset: 0x00060D28
		internal List<VisualTreeAsset.SlotUsageEntry> slotUsages
		{
			get
			{
				return this.m_SlotUsages;
			}
		}

		// Token: 0x04000B61 RID: 2913
		[SerializeField]
		private string m_TemplateAlias;

		// Token: 0x04000B62 RID: 2914
		[SerializeField]
		private List<TemplateAsset.AttributeOverride> m_AttributeOverrides;

		// Token: 0x04000B63 RID: 2915
		[SerializeField]
		private List<VisualTreeAsset.SlotUsageEntry> m_SlotUsages;

		// Token: 0x02000333 RID: 819
		[Serializable]
		public struct AttributeOverride
		{
			// Token: 0x04000B64 RID: 2916
			public string m_ElementName;

			// Token: 0x04000B65 RID: 2917
			public string m_AttributeName;

			// Token: 0x04000B66 RID: 2918
			public string m_Value;
		}
	}
}

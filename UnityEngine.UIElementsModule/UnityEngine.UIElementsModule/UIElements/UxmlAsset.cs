using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000359 RID: 857
	[Serializable]
	internal class UxmlAsset : IUxmlAttributes
	{
		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x0600179D RID: 6045 RVA: 0x00063B2B File Offset: 0x00061D2B
		public string fullTypeName
		{
			get
			{
				return this.m_FullTypeName;
			}
		}

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x0600179E RID: 6046 RVA: 0x00063B33 File Offset: 0x00061D33
		public int id
		{
			get
			{
				return this.m_Id;
			}
		}

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x0600179F RID: 6047 RVA: 0x00063B3B File Offset: 0x00061D3B
		public int orderInDocument
		{
			get
			{
				return this.m_OrderInDocument;
			}
		}

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x060017A0 RID: 6048 RVA: 0x00063B43 File Offset: 0x00061D43
		public int parentId
		{
			get
			{
				return this.m_ParentId;
			}
		}

		// Token: 0x060017A1 RID: 6049 RVA: 0x00063B4C File Offset: 0x00061D4C
		public bool TryGetAttributeValue(string propertyName, out string value)
		{
			bool flag = this.m_Properties == null;
			bool flag2;
			if (flag)
			{
				value = null;
				flag2 = false;
			}
			else
			{
				for (int i = 0; i < this.m_Properties.Count - 1; i += 2)
				{
					bool flag3 = this.m_Properties[i] == propertyName;
					if (flag3)
					{
						value = this.m_Properties[i + 1];
						return true;
					}
				}
				value = null;
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x060017A2 RID: 6050 RVA: 0x00063BC2 File Offset: 0x00061DC2
		public void SetAttribute(string name, string value)
		{
			this.SetOrAddProperty(name, value);
		}

		// Token: 0x060017A3 RID: 6051 RVA: 0x00063BD0 File Offset: 0x00061DD0
		private void SetOrAddProperty(string propertyName, string propertyValue)
		{
			bool flag = this.m_Properties == null;
			if (flag)
			{
				this.m_Properties = new List<string>();
			}
			for (int i = 0; i < this.m_Properties.Count - 1; i += 2)
			{
				bool flag2 = this.m_Properties[i] == propertyName;
				if (flag2)
				{
					this.m_Properties[i + 1] = propertyValue;
					return;
				}
			}
			this.m_Properties.Add(propertyName);
			this.m_Properties.Add(propertyValue);
		}

		// Token: 0x04000B8D RID: 2957
		[SerializeField]
		private string m_FullTypeName;

		// Token: 0x04000B8E RID: 2958
		[SerializeField]
		private int m_Id;

		// Token: 0x04000B8F RID: 2959
		[SerializeField]
		private int m_OrderInDocument;

		// Token: 0x04000B90 RID: 2960
		[SerializeField]
		private int m_ParentId;

		// Token: 0x04000B91 RID: 2961
		[SerializeField]
		protected List<string> m_Properties;
	}
}

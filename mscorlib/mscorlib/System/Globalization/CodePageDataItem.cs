using System;

namespace System.Globalization
{
	// Token: 0x020006C6 RID: 1734
	[Serializable]
	internal class CodePageDataItem
	{
		// Token: 0x0600381C RID: 14364 RVA: 0x000D4DD6 File Offset: 0x000D2FD6
		internal CodePageDataItem(int dataIndex)
		{
			this.m_dataIndex = dataIndex;
			this.m_uiFamilyCodePage = (int)EncodingTable.codePageDataPtr[dataIndex].uiFamilyCodePage;
			this.m_flags = EncodingTable.codePageDataPtr[dataIndex].flags;
		}

		// Token: 0x0600381D RID: 14365 RVA: 0x000D4E11 File Offset: 0x000D3011
		internal static string CreateString(string pStrings, uint index)
		{
			if (pStrings[0] == '|')
			{
				return pStrings.Split(CodePageDataItem.sep, StringSplitOptions.RemoveEmptyEntries)[(int)index];
			}
			return pStrings;
		}

		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x0600381E RID: 14366 RVA: 0x000D4E2E File Offset: 0x000D302E
		public string WebName
		{
			get
			{
				if (this.m_webName == null)
				{
					this.m_webName = CodePageDataItem.CreateString(EncodingTable.codePageDataPtr[this.m_dataIndex].Names, 0U);
				}
				return this.m_webName;
			}
		}

		// Token: 0x04001EAA RID: 7850
		internal int m_dataIndex;

		// Token: 0x04001EAB RID: 7851
		internal int m_uiFamilyCodePage;

		// Token: 0x04001EAC RID: 7852
		internal string m_webName;

		// Token: 0x04001EAD RID: 7853
		internal string m_headerName;

		// Token: 0x04001EAE RID: 7854
		internal string m_bodyName;

		// Token: 0x04001EAF RID: 7855
		internal uint m_flags;

		// Token: 0x04001EB0 RID: 7856
		private static readonly char[] sep = new char[] { '|' };
	}
}

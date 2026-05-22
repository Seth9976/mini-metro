using System;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x0200000F RID: 15
	internal struct LinkInfo
	{
		// Token: 0x06000094 RID: 148 RVA: 0x00006274 File Offset: 0x00004474
		internal void SetLinkId(char[] text, int startIndex, int length)
		{
			bool flag = this.linkId == null || this.linkId.Length < length;
			if (flag)
			{
				this.linkId = new char[length];
			}
			for (int i = 0; i < length; i++)
			{
				this.linkId[i] = text[startIndex + i];
			}
			this.linkIdLength = length;
			this.m_LinkIdString = null;
			this.m_LinkTextString = null;
		}

		// Token: 0x06000095 RID: 149 RVA: 0x000062DC File Offset: 0x000044DC
		public string GetLinkText(TextInfo textInfo)
		{
			bool flag = string.IsNullOrEmpty(this.m_LinkTextString);
			if (flag)
			{
				for (int i = this.linkTextfirstCharacterIndex; i < this.linkTextfirstCharacterIndex + this.linkTextLength; i++)
				{
					this.m_LinkTextString += textInfo.textElementInfo[i].character.ToString();
				}
			}
			return this.m_LinkTextString;
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000634C File Offset: 0x0000454C
		public string GetLinkId()
		{
			bool flag = string.IsNullOrEmpty(this.m_LinkIdString);
			if (flag)
			{
				this.m_LinkIdString = new string(this.linkId, 0, this.linkIdLength);
			}
			return this.m_LinkIdString;
		}

		// Token: 0x04000089 RID: 137
		public int hashCode;

		// Token: 0x0400008A RID: 138
		public int linkIdFirstCharacterIndex;

		// Token: 0x0400008B RID: 139
		public int linkIdLength;

		// Token: 0x0400008C RID: 140
		public int linkTextfirstCharacterIndex;

		// Token: 0x0400008D RID: 141
		public int linkTextLength;

		// Token: 0x0400008E RID: 142
		internal char[] linkId;

		// Token: 0x0400008F RID: 143
		private string m_LinkIdString;

		// Token: 0x04000090 RID: 144
		private string m_LinkTextString;
	}
}

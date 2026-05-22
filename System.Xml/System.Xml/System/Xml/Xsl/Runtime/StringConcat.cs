using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020001AA RID: 426
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct StringConcat
	{
		// Token: 0x06001685 RID: 5765 RVA: 0x00081CD0 File Offset: 0x0007FED0
		public void Clear()
		{
			this.idxStr = 0;
			this.delimiter = null;
		}

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x06001686 RID: 5766 RVA: 0x00081CE0 File Offset: 0x0007FEE0
		internal int Count
		{
			get
			{
				return this.idxStr;
			}
		}

		// Token: 0x06001687 RID: 5767 RVA: 0x00081CE8 File Offset: 0x0007FEE8
		public string GetResult()
		{
			switch (this.idxStr)
			{
			case 0:
				return string.Empty;
			case 1:
				return this.s1;
			case 2:
				return this.s1 + this.s2;
			case 3:
				return this.s1 + this.s2 + this.s3;
			case 4:
				return this.s1 + this.s2 + this.s3 + this.s4;
			default:
				return string.Concat(this.strList.ToArray());
			}
		}

		// Token: 0x06001688 RID: 5768 RVA: 0x00081D80 File Offset: 0x0007FF80
		internal void ConcatNoDelimiter(string s)
		{
			switch (this.idxStr)
			{
			case 0:
				this.s1 = s;
				goto IL_00A8;
			case 1:
				this.s2 = s;
				goto IL_00A8;
			case 2:
				this.s3 = s;
				goto IL_00A8;
			case 3:
				this.s4 = s;
				goto IL_00A8;
			case 4:
			{
				int num = ((this.strList == null) ? 8 : this.strList.Count);
				List<string> list = (this.strList = new List<string>(num));
				list.Add(this.s1);
				list.Add(this.s2);
				list.Add(this.s3);
				list.Add(this.s4);
				break;
			}
			}
			this.strList.Add(s);
			IL_00A8:
			this.idxStr++;
		}

		// Token: 0x0400089D RID: 2205
		private string s1;

		// Token: 0x0400089E RID: 2206
		private string s2;

		// Token: 0x0400089F RID: 2207
		private string s3;

		// Token: 0x040008A0 RID: 2208
		private string s4;

		// Token: 0x040008A1 RID: 2209
		private string delimiter;

		// Token: 0x040008A2 RID: 2210
		private List<string> strList;

		// Token: 0x040008A3 RID: 2211
		private int idxStr;
	}
}

using System;
using System.Text;

namespace System.Net
{
	// Token: 0x02000492 RID: 1170
	internal class HostHeaderString
	{
		// Token: 0x06001E17 RID: 7703 RVA: 0x00078292 File Offset: 0x00076492
		internal HostHeaderString()
		{
			this.Init(null);
		}

		// Token: 0x06001E18 RID: 7704 RVA: 0x000782A1 File Offset: 0x000764A1
		internal HostHeaderString(string s)
		{
			this.Init(s);
		}

		// Token: 0x06001E19 RID: 7705 RVA: 0x000782B0 File Offset: 0x000764B0
		private void Init(string s)
		{
			this.m_String = s;
			this.m_Converted = false;
			this.m_Bytes = null;
		}

		// Token: 0x06001E1A RID: 7706 RVA: 0x000782C8 File Offset: 0x000764C8
		private void Convert()
		{
			if (this.m_String != null && !this.m_Converted)
			{
				this.m_Bytes = Encoding.Default.GetBytes(this.m_String);
				string @string = Encoding.Default.GetString(this.m_Bytes);
				if (string.Compare(this.m_String, @string, StringComparison.Ordinal) != 0)
				{
					this.m_Bytes = Encoding.UTF8.GetBytes(this.m_String);
				}
			}
		}

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x06001E1B RID: 7707 RVA: 0x00078331 File Offset: 0x00076531
		// (set) Token: 0x06001E1C RID: 7708 RVA: 0x00078339 File Offset: 0x00076539
		internal string String
		{
			get
			{
				return this.m_String;
			}
			set
			{
				this.Init(value);
			}
		}

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x06001E1D RID: 7709 RVA: 0x00078342 File Offset: 0x00076542
		internal int ByteCount
		{
			get
			{
				this.Convert();
				return this.m_Bytes.Length;
			}
		}

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x06001E1E RID: 7710 RVA: 0x00078352 File Offset: 0x00076552
		internal byte[] Bytes
		{
			get
			{
				this.Convert();
				return this.m_Bytes;
			}
		}

		// Token: 0x06001E1F RID: 7711 RVA: 0x00078360 File Offset: 0x00076560
		internal void Copy(byte[] destBytes, int destByteIndex)
		{
			this.Convert();
			Array.Copy(this.m_Bytes, 0, destBytes, destByteIndex, this.m_Bytes.Length);
		}

		// Token: 0x0400132A RID: 4906
		private bool m_Converted;

		// Token: 0x0400132B RID: 4907
		private string m_String;

		// Token: 0x0400132C RID: 4908
		private byte[] m_Bytes;
	}
}

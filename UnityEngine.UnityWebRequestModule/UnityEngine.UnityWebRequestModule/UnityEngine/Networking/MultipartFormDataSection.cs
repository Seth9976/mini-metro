using System;
using System.Text;

namespace UnityEngine.Networking
{
	// Token: 0x0200000A RID: 10
	public class MultipartFormDataSection : IMultipartFormSection
	{
		// Token: 0x0600003D RID: 61 RVA: 0x00002D80 File Offset: 0x00000F80
		public MultipartFormDataSection(string name, string data, Encoding encoding, string contentType)
		{
			bool flag = string.IsNullOrEmpty(data);
			if (flag)
			{
				throw new ArgumentException("Cannot create a multipart form data section without body data");
			}
			byte[] bytes = encoding.GetBytes(data);
			this.name = name;
			this.data = bytes;
			bool flag2 = contentType != null && !contentType.Contains("encoding=");
			if (flag2)
			{
				contentType = contentType.Trim() + "; encoding=" + encoding.WebName;
			}
			this.content = contentType;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002DFE File Offset: 0x00000FFE
		public MultipartFormDataSection(string name, string data, string contentType)
			: this(name, data, Encoding.UTF8, contentType)
		{
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002E10 File Offset: 0x00001010
		public MultipartFormDataSection(string name, string data)
			: this(name, data, "text/plain")
		{
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000040 RID: 64 RVA: 0x00002E24 File Offset: 0x00001024
		public string sectionName
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000041 RID: 65 RVA: 0x00002E3C File Offset: 0x0000103C
		public byte[] sectionData
		{
			get
			{
				return this.data;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00002E54 File Offset: 0x00001054
		public string fileName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000043 RID: 67 RVA: 0x00002E68 File Offset: 0x00001068
		public string contentType
		{
			get
			{
				return this.content;
			}
		}

		// Token: 0x04000016 RID: 22
		private string name;

		// Token: 0x04000017 RID: 23
		private byte[] data;

		// Token: 0x04000018 RID: 24
		private string content;
	}
}

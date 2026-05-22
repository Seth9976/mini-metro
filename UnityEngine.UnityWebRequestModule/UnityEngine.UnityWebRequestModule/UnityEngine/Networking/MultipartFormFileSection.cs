using System;

namespace UnityEngine.Networking
{
	// Token: 0x0200000B RID: 11
	public class MultipartFormFileSection : IMultipartFormSection
	{
		// Token: 0x06000044 RID: 68 RVA: 0x00002E80 File Offset: 0x00001080
		private void Init(string name, byte[] data, string fileName, string contentType)
		{
			this.name = name;
			this.data = data;
			this.file = fileName;
			this.content = contentType;
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002EA0 File Offset: 0x000010A0
		public MultipartFormFileSection(string name, byte[] data, string fileName, string contentType)
		{
			bool flag = data == null || data.Length < 1;
			if (flag)
			{
				throw new ArgumentException("Cannot create a multipart form file section without body data");
			}
			bool flag2 = string.IsNullOrEmpty(fileName);
			if (flag2)
			{
				fileName = "file.dat";
			}
			bool flag3 = string.IsNullOrEmpty(contentType);
			if (flag3)
			{
				contentType = "application/octet-stream";
			}
			this.Init(name, data, fileName, contentType);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002F04 File Offset: 0x00001104
		public MultipartFormFileSection(string fileName, byte[] data)
			: this(null, data, fileName, null)
		{
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00002F14 File Offset: 0x00001114
		public string sectionName
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000048 RID: 72 RVA: 0x00002F2C File Offset: 0x0000112C
		public byte[] sectionData
		{
			get
			{
				return this.data;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00002F44 File Offset: 0x00001144
		public string fileName
		{
			get
			{
				return this.file;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00002F5C File Offset: 0x0000115C
		public string contentType
		{
			get
			{
				return this.content;
			}
		}

		// Token: 0x04000019 RID: 25
		private string name;

		// Token: 0x0400001A RID: 26
		private byte[] data;

		// Token: 0x0400001B RID: 27
		private string file;

		// Token: 0x0400001C RID: 28
		private string content;
	}
}

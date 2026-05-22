using System;
using System.IO;

namespace System.Xml
{
	// Token: 0x020000C8 RID: 200
	internal class XmlCachedStream : MemoryStream
	{
		// Token: 0x06000BB3 RID: 2995 RVA: 0x00035A00 File Offset: 0x00033C00
		internal XmlCachedStream(Uri uri, Stream stream)
		{
			this.uri = uri;
			try
			{
				byte[] array = new byte[4096];
				int num;
				while ((num = stream.Read(array, 0, 4096)) > 0)
				{
					this.Write(array, 0, num);
				}
				base.Position = 0L;
			}
			finally
			{
				stream.Close();
			}
		}

		// Token: 0x040004EF RID: 1263
		private Uri uri;
	}
}

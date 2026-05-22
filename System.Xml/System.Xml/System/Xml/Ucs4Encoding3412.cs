using System;

namespace System.Xml
{
	// Token: 0x020000CF RID: 207
	internal class Ucs4Encoding3412 : Ucs4Encoding
	{
		// Token: 0x06000BD6 RID: 3030 RVA: 0x00035E84 File Offset: 0x00034084
		public Ucs4Encoding3412()
		{
			this.ucs4Decoder = new Ucs4Decoder3412();
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000BD7 RID: 3031 RVA: 0x00035E97 File Offset: 0x00034097
		public override string EncodingName
		{
			get
			{
				return "ucs-4 (order 3412)";
			}
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x00035E9E File Offset: 0x0003409E
		public override byte[] GetPreamble()
		{
			byte[] array = new byte[4];
			array[0] = 254;
			array[1] = byte.MaxValue;
			return array;
		}
	}
}

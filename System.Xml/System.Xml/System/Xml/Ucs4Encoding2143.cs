using System;

namespace System.Xml
{
	// Token: 0x020000CE RID: 206
	internal class Ucs4Encoding2143 : Ucs4Encoding
	{
		// Token: 0x06000BD3 RID: 3027 RVA: 0x00035E52 File Offset: 0x00034052
		public Ucs4Encoding2143()
		{
			this.ucs4Decoder = new Ucs4Decoder2143();
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06000BD4 RID: 3028 RVA: 0x00035E65 File Offset: 0x00034065
		public override string EncodingName
		{
			get
			{
				return "ucs-4 (order 2143)";
			}
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x00035E6C File Offset: 0x0003406C
		public override byte[] GetPreamble()
		{
			return new byte[] { 0, 0, byte.MaxValue, 254 };
		}
	}
}

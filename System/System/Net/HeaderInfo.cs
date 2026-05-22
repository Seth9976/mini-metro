using System;

namespace System.Net
{
	// Token: 0x020004AC RID: 1196
	internal class HeaderInfo
	{
		// Token: 0x06001ED7 RID: 7895 RVA: 0x0007B7E5 File Offset: 0x000799E5
		internal HeaderInfo(string name, bool requestRestricted, bool responseRestricted, bool multi, HeaderParser p)
		{
			this.HeaderName = name;
			this.IsRequestRestricted = requestRestricted;
			this.IsResponseRestricted = responseRestricted;
			this.Parser = p;
			this.AllowMultiValues = multi;
		}

		// Token: 0x040013B8 RID: 5048
		internal readonly bool IsRequestRestricted;

		// Token: 0x040013B9 RID: 5049
		internal readonly bool IsResponseRestricted;

		// Token: 0x040013BA RID: 5050
		internal readonly HeaderParser Parser;

		// Token: 0x040013BB RID: 5051
		internal readonly string HeaderName;

		// Token: 0x040013BC RID: 5052
		internal readonly bool AllowMultiValues;
	}
}

using System;

namespace System.Reflection
{
	/// <summary>Defines the attributes that can be associated with a parameter. These are defined in CorHdr.h.</summary>
	// Token: 0x02000608 RID: 1544
	[Flags]
	public enum ParameterAttributes
	{
		/// <summary>Specifies that there is no parameter attribute.</summary>
		// Token: 0x04001826 RID: 6182
		None = 0,
		/// <summary>Specifies that the parameter is an input parameter.</summary>
		// Token: 0x04001827 RID: 6183
		In = 1,
		/// <summary>Specifies that the parameter is an output parameter.</summary>
		// Token: 0x04001828 RID: 6184
		Out = 2,
		/// <summary>Specifies that the parameter is a locale identifier (lcid).</summary>
		// Token: 0x04001829 RID: 6185
		Lcid = 4,
		/// <summary>Specifies that the parameter is a return value.</summary>
		// Token: 0x0400182A RID: 6186
		Retval = 8,
		/// <summary>Specifies that the parameter is optional.</summary>
		// Token: 0x0400182B RID: 6187
		Optional = 16,
		/// <summary>Specifies that the parameter has a default value.</summary>
		// Token: 0x0400182C RID: 6188
		HasDefault = 4096,
		/// <summary>Specifies that the parameter has field marshaling information.</summary>
		// Token: 0x0400182D RID: 6189
		HasFieldMarshal = 8192,
		/// <summary>Reserved.</summary>
		// Token: 0x0400182E RID: 6190
		Reserved3 = 16384,
		/// <summary>Reserved.</summary>
		// Token: 0x0400182F RID: 6191
		Reserved4 = 32768,
		/// <summary>Specifies that the parameter is reserved.</summary>
		// Token: 0x04001830 RID: 6192
		ReservedMask = 61440
	}
}

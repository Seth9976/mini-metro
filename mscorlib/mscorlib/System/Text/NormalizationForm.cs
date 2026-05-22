using System;

namespace System.Text
{
	/// <summary>Defines the type of normalization to perform.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020002E3 RID: 739
	public enum NormalizationForm
	{
		/// <summary>Indicates that a Unicode string is normalized using full canonical decomposition, followed by the replacement of sequences with their primary composites, if possible.</summary>
		// Token: 0x04000CB6 RID: 3254
		FormC = 1,
		/// <summary>Indicates that a Unicode string is normalized using full canonical decomposition.</summary>
		// Token: 0x04000CB7 RID: 3255
		FormD,
		/// <summary>Indicates that a Unicode string is normalized using full compatibility decomposition, followed by the replacement of sequences with their primary composites, if possible.</summary>
		// Token: 0x04000CB8 RID: 3256
		FormKC = 5,
		/// <summary>Indicates that a Unicode string is normalized using full compatibility decomposition.</summary>
		// Token: 0x04000CB9 RID: 3257
		FormKD
	}
}

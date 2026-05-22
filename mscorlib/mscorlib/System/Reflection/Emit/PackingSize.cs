using System;

namespace System.Reflection.Emit
{
	/// <summary>Specifies one of two factors that determine the memory alignment of fields when a type is marshaled.</summary>
	// Token: 0x02000645 RID: 1605
	public enum PackingSize
	{
		/// <summary>The packing size is not specified.</summary>
		// Token: 0x0400197B RID: 6523
		Unspecified,
		/// <summary>The packing size is 1 byte.</summary>
		// Token: 0x0400197C RID: 6524
		Size1,
		/// <summary>The packing size is 2 bytes.</summary>
		// Token: 0x0400197D RID: 6525
		Size2,
		/// <summary>The packing size is 4 bytes.</summary>
		// Token: 0x0400197E RID: 6526
		Size4 = 4,
		/// <summary>The packing size is 8 bytes.</summary>
		// Token: 0x0400197F RID: 6527
		Size8 = 8,
		/// <summary>The packing size is 16 bytes.</summary>
		// Token: 0x04001980 RID: 6528
		Size16 = 16,
		/// <summary>The packing size is 32 bytes.</summary>
		// Token: 0x04001981 RID: 6529
		Size32 = 32,
		/// <summary>The packing size is 64 bytes.</summary>
		// Token: 0x04001982 RID: 6530
		Size64 = 64,
		/// <summary>The packing size is 128 bytes.</summary>
		// Token: 0x04001983 RID: 6531
		Size128 = 128
	}
}

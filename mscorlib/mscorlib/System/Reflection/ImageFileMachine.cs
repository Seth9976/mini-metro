using System;

namespace System.Reflection
{
	/// <summary>Identifies the platform targeted by an executable.</summary>
	// Token: 0x020005FA RID: 1530
	public enum ImageFileMachine
	{
		/// <summary>Targets a 32-bit Intel processor.</summary>
		// Token: 0x040017E5 RID: 6117
		I386 = 332,
		/// <summary>Targets a 64-bit Intel processor.</summary>
		// Token: 0x040017E6 RID: 6118
		IA64 = 512,
		/// <summary>Targets a 64-bit AMD processor.</summary>
		// Token: 0x040017E7 RID: 6119
		AMD64 = 34404,
		/// <summary>Targets an ARM processor.</summary>
		// Token: 0x040017E8 RID: 6120
		ARM = 452
	}
}

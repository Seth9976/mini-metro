using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020001CF RID: 463
	[Serializable]
	public struct SteamNetworkingConfigValue_t
	{
		// Token: 0x04000B67 RID: 2919
		public ESteamNetworkingConfigValue m_eValue;

		// Token: 0x04000B68 RID: 2920
		public ESteamNetworkingConfigDataType m_eDataType;

		// Token: 0x04000B69 RID: 2921
		public SteamNetworkingConfigValue_t.OptionValue m_val;

		// Token: 0x020001D0 RID: 464
		[StructLayout(2)]
		public struct OptionValue
		{
			// Token: 0x04000B6A RID: 2922
			[FieldOffset(0)]
			public int m_int32;

			// Token: 0x04000B6B RID: 2923
			[FieldOffset(0)]
			public long m_int64;

			// Token: 0x04000B6C RID: 2924
			[FieldOffset(0)]
			public float m_float;

			// Token: 0x04000B6D RID: 2925
			[FieldOffset(0)]
			public IntPtr m_string;

			// Token: 0x04000B6E RID: 2926
			[FieldOffset(0)]
			public IntPtr m_functionPtr;
		}
	}
}

using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020001D2 RID: 466
	[Serializable]
	[StructLayout(0, Pack = 1)]
	public struct SteamNetworkingIdentity : IEquatable<SteamNetworkingIdentity>
	{
		// Token: 0x06000AEE RID: 2798 RVA: 0x0000FA3A File Offset: 0x0000DC3A
		public void Clear()
		{
			NativeMethods.SteamAPI_SteamNetworkingIdentity_Clear(ref this);
		}

		// Token: 0x06000AEF RID: 2799 RVA: 0x0000FA42 File Offset: 0x0000DC42
		public bool IsInvalid()
		{
			return NativeMethods.SteamAPI_SteamNetworkingIdentity_IsInvalid(ref this);
		}

		// Token: 0x06000AF0 RID: 2800 RVA: 0x0000FA4A File Offset: 0x0000DC4A
		public void SetSteamID(CSteamID steamID)
		{
			NativeMethods.SteamAPI_SteamNetworkingIdentity_SetSteamID(ref this, (ulong)steamID);
		}

		// Token: 0x06000AF1 RID: 2801 RVA: 0x0000FA58 File Offset: 0x0000DC58
		public CSteamID GetSteamID()
		{
			return (CSteamID)NativeMethods.SteamAPI_SteamNetworkingIdentity_GetSteamID(ref this);
		}

		// Token: 0x06000AF2 RID: 2802 RVA: 0x0000FA65 File Offset: 0x0000DC65
		public void SetSteamID64(ulong steamID)
		{
			NativeMethods.SteamAPI_SteamNetworkingIdentity_SetSteamID64(ref this, steamID);
		}

		// Token: 0x06000AF3 RID: 2803 RVA: 0x0000FA6E File Offset: 0x0000DC6E
		public ulong GetSteamID64()
		{
			return NativeMethods.SteamAPI_SteamNetworkingIdentity_GetSteamID64(ref this);
		}

		// Token: 0x06000AF4 RID: 2804 RVA: 0x0000FA76 File Offset: 0x0000DC76
		public void SetIPAddr(SteamNetworkingIPAddr addr)
		{
			NativeMethods.SteamAPI_SteamNetworkingIdentity_SetIPAddr(ref this, ref addr);
		}

		// Token: 0x06000AF5 RID: 2805 RVA: 0x0000FA81 File Offset: 0x0000DC81
		public SteamNetworkingIPAddr GetIPAddr()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x0000FA88 File Offset: 0x0000DC88
		public void SetLocalHost()
		{
			NativeMethods.SteamAPI_SteamNetworkingIdentity_SetLocalHost(ref this);
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x0000FA90 File Offset: 0x0000DC90
		public bool IsLocalHost()
		{
			return NativeMethods.SteamAPI_SteamNetworkingIdentity_IsLocalHost(ref this);
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x0000FA98 File Offset: 0x0000DC98
		public bool SetGenericString(string pszString)
		{
			bool flag;
			using (InteropHelp.UTF8StringHandle utf8StringHandle = new InteropHelp.UTF8StringHandle(pszString))
			{
				flag = NativeMethods.SteamAPI_SteamNetworkingIdentity_SetGenericString(ref this, utf8StringHandle);
			}
			return flag;
		}

		// Token: 0x06000AF9 RID: 2809 RVA: 0x0000FAD4 File Offset: 0x0000DCD4
		public string GetGenericString()
		{
			return InteropHelp.PtrToStringUTF8(NativeMethods.SteamAPI_SteamNetworkingIdentity_GetGenericString(ref this));
		}

		// Token: 0x06000AFA RID: 2810 RVA: 0x0000FAE1 File Offset: 0x0000DCE1
		public bool SetGenericBytes(byte[] data, uint cbLen)
		{
			return NativeMethods.SteamAPI_SteamNetworkingIdentity_SetGenericBytes(ref this, data, cbLen);
		}

		// Token: 0x06000AFB RID: 2811 RVA: 0x0000FA81 File Offset: 0x0000DC81
		public byte[] GetGenericBytes(out int cbLen)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000AFC RID: 2812 RVA: 0x0000FAEB File Offset: 0x0000DCEB
		public bool Equals(SteamNetworkingIdentity x)
		{
			return NativeMethods.SteamAPI_SteamNetworkingIdentity_IsEqualTo(ref this, ref x);
		}

		// Token: 0x06000AFD RID: 2813 RVA: 0x0000FAF8 File Offset: 0x0000DCF8
		public void ToString(out string buf)
		{
			IntPtr intPtr = Marshal.AllocHGlobal(128);
			NativeMethods.SteamNetworkingIdentity_ToString(ref this, intPtr, 128U);
			buf = InteropHelp.PtrToStringUTF8(intPtr);
			Marshal.FreeHGlobal(intPtr);
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x0000FB2C File Offset: 0x0000DD2C
		public bool ParseString(string pszStr)
		{
			bool flag;
			using (InteropHelp.UTF8StringHandle utf8StringHandle = new InteropHelp.UTF8StringHandle(pszStr))
			{
				flag = NativeMethods.SteamNetworkingIdentity_ParseString(ref this, utf8StringHandle);
			}
			return flag;
		}

		// Token: 0x04000B70 RID: 2928
		public ESteamNetworkingIdentityType m_eType;

		// Token: 0x04000B71 RID: 2929
		private int m_cbSize;

		// Token: 0x04000B72 RID: 2930
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
		private uint[] m_reserved;

		// Token: 0x04000B73 RID: 2931
		public const int k_cchMaxString = 128;

		// Token: 0x04000B74 RID: 2932
		public const int k_cchMaxGenericString = 32;

		// Token: 0x04000B75 RID: 2933
		public const int k_cbMaxGenericBytes = 32;
	}
}

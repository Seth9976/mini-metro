using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Steamworks
{
	// Token: 0x020001A8 RID: 424
	[Serializable]
	[StructLayout(0, Pack = 4, Size = 372)]
	public class gameserveritem_t
	{
		// Token: 0x06000983 RID: 2435 RVA: 0x0000E424 File Offset: 0x0000C624
		public string GetGameDir()
		{
			return Encoding.UTF8.GetString(this.m_szGameDir, 0, Array.IndexOf<byte>(this.m_szGameDir, 0));
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x0000E443 File Offset: 0x0000C643
		public void SetGameDir(string dir)
		{
			this.m_szGameDir = Encoding.UTF8.GetBytes(dir + "\0");
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x0000E460 File Offset: 0x0000C660
		public string GetMap()
		{
			return Encoding.UTF8.GetString(this.m_szMap, 0, Array.IndexOf<byte>(this.m_szMap, 0));
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x0000E47F File Offset: 0x0000C67F
		public void SetMap(string map)
		{
			this.m_szMap = Encoding.UTF8.GetBytes(map + "\0");
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x0000E49C File Offset: 0x0000C69C
		public string GetGameDescription()
		{
			return Encoding.UTF8.GetString(this.m_szGameDescription, 0, Array.IndexOf<byte>(this.m_szGameDescription, 0));
		}

		// Token: 0x06000988 RID: 2440 RVA: 0x0000E4BB File Offset: 0x0000C6BB
		public void SetGameDescription(string desc)
		{
			this.m_szGameDescription = Encoding.UTF8.GetBytes(desc + "\0");
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x0000E4D8 File Offset: 0x0000C6D8
		public string GetServerName()
		{
			if (this.m_szServerName[0] == 0)
			{
				return this.m_NetAdr.GetConnectionAddressString();
			}
			return Encoding.UTF8.GetString(this.m_szServerName, 0, Array.IndexOf<byte>(this.m_szServerName, 0));
		}

		// Token: 0x0600098A RID: 2442 RVA: 0x0000E50D File Offset: 0x0000C70D
		public void SetServerName(string name)
		{
			this.m_szServerName = Encoding.UTF8.GetBytes(name + "\0");
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x0000E52A File Offset: 0x0000C72A
		public string GetGameTags()
		{
			return Encoding.UTF8.GetString(this.m_szGameTags, 0, Array.IndexOf<byte>(this.m_szGameTags, 0));
		}

		// Token: 0x0600098C RID: 2444 RVA: 0x0000E549 File Offset: 0x0000C749
		public void SetGameTags(string tags)
		{
			this.m_szGameTags = Encoding.UTF8.GetBytes(tags + "\0");
		}

		// Token: 0x04000B0B RID: 2827
		public servernetadr_t m_NetAdr;

		// Token: 0x04000B0C RID: 2828
		public int m_nPing;

		// Token: 0x04000B0D RID: 2829
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bHadSuccessfulResponse;

		// Token: 0x04000B0E RID: 2830
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bDoNotRefresh;

		// Token: 0x04000B0F RID: 2831
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
		private byte[] m_szGameDir;

		// Token: 0x04000B10 RID: 2832
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
		private byte[] m_szMap;

		// Token: 0x04000B11 RID: 2833
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		private byte[] m_szGameDescription;

		// Token: 0x04000B12 RID: 2834
		public uint m_nAppID;

		// Token: 0x04000B13 RID: 2835
		public int m_nPlayers;

		// Token: 0x04000B14 RID: 2836
		public int m_nMaxPlayers;

		// Token: 0x04000B15 RID: 2837
		public int m_nBotPlayers;

		// Token: 0x04000B16 RID: 2838
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bPassword;

		// Token: 0x04000B17 RID: 2839
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bSecure;

		// Token: 0x04000B18 RID: 2840
		public uint m_ulTimeLastPlayed;

		// Token: 0x04000B19 RID: 2841
		public int m_nServerVersion;

		// Token: 0x04000B1A RID: 2842
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		private byte[] m_szServerName;

		// Token: 0x04000B1B RID: 2843
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		private byte[] m_szGameTags;

		// Token: 0x04000B1C RID: 2844
		public CSteamID m_steamID;
	}
}

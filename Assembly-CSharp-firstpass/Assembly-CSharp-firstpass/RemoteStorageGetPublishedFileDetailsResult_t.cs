using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000B7 RID: 183
	[CallbackIdentity(1318)]
	[StructLayout(0, Pack = 8)]
	public struct RemoteStorageGetPublishedFileDetailsResult_t
	{
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000859 RID: 2137 RVA: 0x0000C077 File Offset: 0x0000A277
		// (set) Token: 0x0600085A RID: 2138 RVA: 0x0000C084 File Offset: 0x0000A284
		public string m_rgchTitle
		{
			get
			{
				return InteropHelp.ByteArrayToStringUTF8(this.m_rgchTitle_);
			}
			set
			{
				InteropHelp.StringToByteArrayUTF8(value, this.m_rgchTitle_, 129);
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600085B RID: 2139 RVA: 0x0000C097 File Offset: 0x0000A297
		// (set) Token: 0x0600085C RID: 2140 RVA: 0x0000C0A4 File Offset: 0x0000A2A4
		public string m_rgchDescription
		{
			get
			{
				return InteropHelp.ByteArrayToStringUTF8(this.m_rgchDescription_);
			}
			set
			{
				InteropHelp.StringToByteArrayUTF8(value, this.m_rgchDescription_, 8000);
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600085D RID: 2141 RVA: 0x0000C0B7 File Offset: 0x0000A2B7
		// (set) Token: 0x0600085E RID: 2142 RVA: 0x0000C0C4 File Offset: 0x0000A2C4
		public string m_rgchTags
		{
			get
			{
				return InteropHelp.ByteArrayToStringUTF8(this.m_rgchTags_);
			}
			set
			{
				InteropHelp.StringToByteArrayUTF8(value, this.m_rgchTags_, 1025);
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600085F RID: 2143 RVA: 0x0000C0D7 File Offset: 0x0000A2D7
		// (set) Token: 0x06000860 RID: 2144 RVA: 0x0000C0E4 File Offset: 0x0000A2E4
		public string m_pchFileName
		{
			get
			{
				return InteropHelp.ByteArrayToStringUTF8(this.m_pchFileName_);
			}
			set
			{
				InteropHelp.StringToByteArrayUTF8(value, this.m_pchFileName_, 260);
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000861 RID: 2145 RVA: 0x0000C0F7 File Offset: 0x0000A2F7
		// (set) Token: 0x06000862 RID: 2146 RVA: 0x0000C104 File Offset: 0x0000A304
		public string m_rgchURL
		{
			get
			{
				return InteropHelp.ByteArrayToStringUTF8(this.m_rgchURL_);
			}
			set
			{
				InteropHelp.StringToByteArrayUTF8(value, this.m_rgchURL_, 256);
			}
		}

		// Token: 0x040001F4 RID: 500
		public const int k_iCallback = 1318;

		// Token: 0x040001F5 RID: 501
		public EResult m_eResult;

		// Token: 0x040001F6 RID: 502
		public PublishedFileId_t m_nPublishedFileId;

		// Token: 0x040001F7 RID: 503
		public AppId_t m_nCreatorAppID;

		// Token: 0x040001F8 RID: 504
		public AppId_t m_nConsumerAppID;

		// Token: 0x040001F9 RID: 505
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 129)]
		private byte[] m_rgchTitle_;

		// Token: 0x040001FA RID: 506
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8000)]
		private byte[] m_rgchDescription_;

		// Token: 0x040001FB RID: 507
		public UGCHandle_t m_hFile;

		// Token: 0x040001FC RID: 508
		public UGCHandle_t m_hPreviewFile;

		// Token: 0x040001FD RID: 509
		public ulong m_ulSteamIDOwner;

		// Token: 0x040001FE RID: 510
		public uint m_rtimeCreated;

		// Token: 0x040001FF RID: 511
		public uint m_rtimeUpdated;

		// Token: 0x04000200 RID: 512
		public ERemoteStoragePublishedFileVisibility m_eVisibility;

		// Token: 0x04000201 RID: 513
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bBanned;

		// Token: 0x04000202 RID: 514
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1025)]
		private byte[] m_rgchTags_;

		// Token: 0x04000203 RID: 515
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bTagsTruncated;

		// Token: 0x04000204 RID: 516
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 260)]
		private byte[] m_pchFileName_;

		// Token: 0x04000205 RID: 517
		public int m_nFileSize;

		// Token: 0x04000206 RID: 518
		public int m_nPreviewFileSize;

		// Token: 0x04000207 RID: 519
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		private byte[] m_rgchURL_;

		// Token: 0x04000208 RID: 520
		public EWorkshopFileType m_eFileType;

		// Token: 0x04000209 RID: 521
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bAcceptedForUse;
	}
}

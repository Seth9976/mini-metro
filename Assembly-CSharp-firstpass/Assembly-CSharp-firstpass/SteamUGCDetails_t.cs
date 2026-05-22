using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200016C RID: 364
	[StructLayout(0, Pack = 8)]
	public struct SteamUGCDetails_t
	{
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600086F RID: 2159 RVA: 0x0000C1D7 File Offset: 0x0000A3D7
		// (set) Token: 0x06000870 RID: 2160 RVA: 0x0000C1E4 File Offset: 0x0000A3E4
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

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000871 RID: 2161 RVA: 0x0000C1F7 File Offset: 0x0000A3F7
		// (set) Token: 0x06000872 RID: 2162 RVA: 0x0000C204 File Offset: 0x0000A404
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

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000873 RID: 2163 RVA: 0x0000C217 File Offset: 0x0000A417
		// (set) Token: 0x06000874 RID: 2164 RVA: 0x0000C224 File Offset: 0x0000A424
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

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000875 RID: 2165 RVA: 0x0000C237 File Offset: 0x0000A437
		// (set) Token: 0x06000876 RID: 2166 RVA: 0x0000C244 File Offset: 0x0000A444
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

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000877 RID: 2167 RVA: 0x0000C257 File Offset: 0x0000A457
		// (set) Token: 0x06000878 RID: 2168 RVA: 0x0000C264 File Offset: 0x0000A464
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

		// Token: 0x04000A5E RID: 2654
		public PublishedFileId_t m_nPublishedFileId;

		// Token: 0x04000A5F RID: 2655
		public EResult m_eResult;

		// Token: 0x04000A60 RID: 2656
		public EWorkshopFileType m_eFileType;

		// Token: 0x04000A61 RID: 2657
		public AppId_t m_nCreatorAppID;

		// Token: 0x04000A62 RID: 2658
		public AppId_t m_nConsumerAppID;

		// Token: 0x04000A63 RID: 2659
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 129)]
		private byte[] m_rgchTitle_;

		// Token: 0x04000A64 RID: 2660
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8000)]
		private byte[] m_rgchDescription_;

		// Token: 0x04000A65 RID: 2661
		public ulong m_ulSteamIDOwner;

		// Token: 0x04000A66 RID: 2662
		public uint m_rtimeCreated;

		// Token: 0x04000A67 RID: 2663
		public uint m_rtimeUpdated;

		// Token: 0x04000A68 RID: 2664
		public uint m_rtimeAddedToUserList;

		// Token: 0x04000A69 RID: 2665
		public ERemoteStoragePublishedFileVisibility m_eVisibility;

		// Token: 0x04000A6A RID: 2666
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bBanned;

		// Token: 0x04000A6B RID: 2667
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bAcceptedForUse;

		// Token: 0x04000A6C RID: 2668
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bTagsTruncated;

		// Token: 0x04000A6D RID: 2669
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1025)]
		private byte[] m_rgchTags_;

		// Token: 0x04000A6E RID: 2670
		public UGCHandle_t m_hFile;

		// Token: 0x04000A6F RID: 2671
		public UGCHandle_t m_hPreviewFile;

		// Token: 0x04000A70 RID: 2672
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 260)]
		private byte[] m_pchFileName_;

		// Token: 0x04000A71 RID: 2673
		public int m_nFileSize;

		// Token: 0x04000A72 RID: 2674
		public int m_nPreviewFileSize;

		// Token: 0x04000A73 RID: 2675
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		private byte[] m_rgchURL_;

		// Token: 0x04000A74 RID: 2676
		public uint m_unVotesUp;

		// Token: 0x04000A75 RID: 2677
		public uint m_unVotesDown;

		// Token: 0x04000A76 RID: 2678
		public float m_flScore;

		// Token: 0x04000A77 RID: 2679
		public uint m_unNumChildren;
	}
}

using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Collections;
using UnityEngine.Bindings;

namespace UnityEngine.Networking
{
	// Token: 0x02000008 RID: 8
	[NativeHeader("Modules/UnityWebRequest/Public/DownloadHandler/DownloadHandlerVFS.h")]
	[StructLayout(0)]
	public sealed class DownloadHandlerFile : DownloadHandler
	{
		// Token: 0x06000032 RID: 50
		[NativeThrows]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern IntPtr Create(DownloadHandlerFile obj, string path, bool append);

		// Token: 0x06000033 RID: 51 RVA: 0x00002D1C File Offset: 0x00000F1C
		private void InternalCreateVFS(string path, bool append)
		{
			string directoryName = Path.GetDirectoryName(path);
			bool flag = !Directory.Exists(directoryName);
			if (flag)
			{
				Directory.CreateDirectory(directoryName);
			}
			this.m_Ptr = DownloadHandlerFile.Create(this, path, append);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002D53 File Offset: 0x00000F53
		public DownloadHandlerFile(string path)
		{
			this.InternalCreateVFS(path, false);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002D66 File Offset: 0x00000F66
		protected override NativeArray<byte> GetNativeData()
		{
			throw new NotSupportedException("Raw data access is not supported");
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002D66 File Offset: 0x00000F66
		protected override byte[] GetData()
		{
			throw new NotSupportedException("Raw data access is not supported");
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002D73 File Offset: 0x00000F73
		protected override string GetText()
		{
			throw new NotSupportedException("String access is not supported");
		}

		// Token: 0x17000004 RID: 4
		// (set) Token: 0x06000038 RID: 56
		public extern bool removeFileOnAbort
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}
	}
}

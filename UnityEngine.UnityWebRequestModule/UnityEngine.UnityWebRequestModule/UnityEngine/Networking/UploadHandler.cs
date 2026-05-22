using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;

namespace UnityEngine.Networking
{
	// Token: 0x02000011 RID: 17
	[NativeHeader("Modules/UnityWebRequest/Public/UploadHandler/UploadHandler.h")]
	[StructLayout(0)]
	public class UploadHandler : IDisposable
	{
		// Token: 0x0600008A RID: 138
		[NativeMethod(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void Release();

		// Token: 0x0600008B RID: 139 RVA: 0x00002982 File Offset: 0x00000B82
		internal UploadHandler()
		{
		}

		// Token: 0x0600008C RID: 140 RVA: 0x000039B8 File Offset: 0x00001BB8
		~UploadHandler()
		{
			this.Dispose();
		}

		// Token: 0x0600008D RID: 141 RVA: 0x000039E8 File Offset: 0x00001BE8
		public virtual void Dispose()
		{
			bool flag = this.m_Ptr != IntPtr.Zero;
			if (flag)
			{
				this.Release();
				this.m_Ptr = IntPtr.Zero;
			}
		}

		// Token: 0x17000021 RID: 33
		// (set) Token: 0x0600008E RID: 142 RVA: 0x00003A1E File Offset: 0x00001C1E
		public string contentType
		{
			set
			{
				this.SetContentType(value);
			}
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00003A29 File Offset: 0x00001C29
		internal virtual void SetContentType(string newContentType)
		{
			this.InternalSetContentType(newContentType);
		}

		// Token: 0x06000090 RID: 144
		[NativeMethod("SetContentType")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void InternalSetContentType(string newContentType);

		// Token: 0x04000062 RID: 98
		[NonSerialized]
		internal IntPtr m_Ptr;
	}
}

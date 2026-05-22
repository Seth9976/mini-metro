using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Networking
{
	// Token: 0x02000005 RID: 5
	[NativeHeader("Modules/UnityWebRequest/Public/CertificateHandler/CertificateHandlerScript.h")]
	[StructLayout(0)]
	public class CertificateHandler : IDisposable
	{
		// Token: 0x06000011 RID: 17
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern IntPtr Create(CertificateHandler obj);

		// Token: 0x06000012 RID: 18
		[NativeMethod(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void Release();

		// Token: 0x06000013 RID: 19 RVA: 0x000028D3 File Offset: 0x00000AD3
		protected CertificateHandler()
		{
			this.m_Ptr = CertificateHandler.Create(this);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000028EC File Offset: 0x00000AEC
		~CertificateHandler()
		{
			this.Dispose();
		}

		// Token: 0x06000015 RID: 21 RVA: 0x0000291C File Offset: 0x00000B1C
		protected virtual bool ValidateCertificate(byte[] certificateData)
		{
			return false;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002930 File Offset: 0x00000B30
		[RequiredByNativeCode]
		internal bool ValidateCertificateNative(byte[] certificateData)
		{
			return this.ValidateCertificate(certificateData);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x0000294C File Offset: 0x00000B4C
		public void Dispose()
		{
			bool flag = this.m_Ptr != IntPtr.Zero;
			if (flag)
			{
				this.Release();
				this.m_Ptr = IntPtr.Zero;
			}
		}

		// Token: 0x04000013 RID: 19
		[NonSerialized]
		internal IntPtr m_Ptr;
	}
}

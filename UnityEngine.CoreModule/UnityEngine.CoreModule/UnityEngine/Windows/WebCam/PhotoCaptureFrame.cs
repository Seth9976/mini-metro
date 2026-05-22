using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Windows.WebCam
{
	// Token: 0x0200017D RID: 381
	[NativeHeader("PlatformDependent/Win/Webcam/PhotoCaptureFrame.h")]
	[NativeConditional("(PLATFORM_WIN || PLATFORM_WINRT) && !PLATFORM_XBOXONE")]
	[MovedFrom("UnityEngine.XR.WSA.WebCam")]
	public sealed class PhotoCaptureFrame : IDisposable
	{
		// Token: 0x1700017A RID: 378
		// (get) Token: 0x060007D5 RID: 2005 RVA: 0x000124AC File Offset: 0x000106AC
		// (set) Token: 0x060007D6 RID: 2006 RVA: 0x000124B4 File Offset: 0x000106B4
		public int dataLength { get; private set; }

		// Token: 0x1700017B RID: 379
		// (set) Token: 0x060007D7 RID: 2007 RVA: 0x000124BD File Offset: 0x000106BD
		private bool hasLocationData
		{
			[CompilerGenerated]
			set
			{
				this.<hasLocationData>k__BackingField = value;
			}
		}

		// Token: 0x1700017C RID: 380
		// (set) Token: 0x060007D8 RID: 2008 RVA: 0x000124C6 File Offset: 0x000106C6
		private CapturePixelFormat pixelFormat
		{
			[CompilerGenerated]
			set
			{
				this.<pixelFormat>k__BackingField = value;
			}
		}

		// Token: 0x060007D9 RID: 2009
		[ThreadAndSerializationSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern int GetDataLength();

		// Token: 0x060007DA RID: 2010
		[ThreadAndSerializationSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern bool GetHasLocationData();

		// Token: 0x060007DB RID: 2011
		[ThreadAndSerializationSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern CapturePixelFormat GetCapturePixelFormat();

		// Token: 0x060007DC RID: 2012 RVA: 0x000124D0 File Offset: 0x000106D0
		internal PhotoCaptureFrame(IntPtr nativePtr)
		{
			this.m_NativePtr = nativePtr;
			this.dataLength = this.GetDataLength();
			this.hasLocationData = this.GetHasLocationData();
			this.pixelFormat = this.GetCapturePixelFormat();
			GC.AddMemoryPressure((long)this.dataLength);
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x00012520 File Offset: 0x00010720
		private void Cleanup()
		{
			bool flag = this.m_NativePtr != IntPtr.Zero;
			if (flag)
			{
				GC.RemoveMemoryPressure((long)this.dataLength);
				this.Dispose_Internal();
				this.m_NativePtr = IntPtr.Zero;
			}
		}

		// Token: 0x060007DE RID: 2014
		[ThreadAndSerializationSafe]
		[NativeConditional("(PLATFORM_WIN || PLATFORM_WINRT) && !PLATFORM_XBOXONE")]
		[NativeName("Dispose")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void Dispose_Internal();

		// Token: 0x060007DF RID: 2015 RVA: 0x00012563 File Offset: 0x00010763
		public void Dispose()
		{
			this.Cleanup();
			GC.SuppressFinalize(this);
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x00012574 File Offset: 0x00010774
		~PhotoCaptureFrame()
		{
			this.Cleanup();
		}

		// Token: 0x04000594 RID: 1428
		private IntPtr m_NativePtr;
	}
}

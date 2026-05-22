using System;
using System.Runtime.InteropServices;

namespace Mono
{
	// Token: 0x02000019 RID: 25
	internal class CFObject : IDisposable
	{
		// Token: 0x06000025 RID: 37
		[DllImport("/usr/lib/libSystem.dylib")]
		public static extern IntPtr dlopen(string path, int mode);

		// Token: 0x06000026 RID: 38
		[DllImport("/usr/lib/libSystem.dylib")]
		private static extern IntPtr dlsym(IntPtr handle, string symbol);

		// Token: 0x06000027 RID: 39
		[DllImport("/usr/lib/libSystem.dylib")]
		public static extern void dlclose(IntPtr handle);

		// Token: 0x06000028 RID: 40 RVA: 0x0000229D File Offset: 0x0000049D
		public static IntPtr GetIndirect(IntPtr handle, string symbol)
		{
			return CFObject.dlsym(handle, symbol);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000022A8 File Offset: 0x000004A8
		public static IntPtr GetCFObjectHandle(IntPtr handle, string symbol)
		{
			IntPtr intPtr = CFObject.dlsym(handle, symbol);
			if (intPtr == IntPtr.Zero)
			{
				return IntPtr.Zero;
			}
			return Marshal.ReadIntPtr(intPtr);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x000022D6 File Offset: 0x000004D6
		public CFObject(IntPtr handle, bool own)
		{
			this.Handle = handle;
			if (!own)
			{
				this.Retain();
			}
		}

		// Token: 0x0600002B RID: 43 RVA: 0x000022F0 File Offset: 0x000004F0
		~CFObject()
		{
			this.Dispose(false);
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002320 File Offset: 0x00000520
		// (set) Token: 0x0600002D RID: 45 RVA: 0x00002328 File Offset: 0x00000528
		public IntPtr Handle { get; private set; }

		// Token: 0x0600002E RID: 46
		[DllImport("/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation")]
		internal static extern IntPtr CFRetain(IntPtr handle);

		// Token: 0x0600002F RID: 47 RVA: 0x00002331 File Offset: 0x00000531
		private void Retain()
		{
			CFObject.CFRetain(this.Handle);
		}

		// Token: 0x06000030 RID: 48
		[DllImport("/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation")]
		internal static extern void CFRelease(IntPtr handle);

		// Token: 0x06000031 RID: 49 RVA: 0x0000233F File Offset: 0x0000053F
		private void Release()
		{
			CFObject.CFRelease(this.Handle);
		}

		// Token: 0x06000032 RID: 50 RVA: 0x0000234C File Offset: 0x0000054C
		protected virtual void Dispose(bool disposing)
		{
			if (this.Handle != IntPtr.Zero)
			{
				this.Release();
				this.Handle = IntPtr.Zero;
			}
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002371 File Offset: 0x00000571
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}
	}
}

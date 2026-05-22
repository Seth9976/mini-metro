using System;
using System.Runtime.InteropServices;

namespace Mono.Net
{
	// Token: 0x02000062 RID: 98
	internal class CFRunLoop : CFObject
	{
		// Token: 0x060000F5 RID: 245
		[DllImport("/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation")]
		private static extern void CFRunLoopAddSource(IntPtr rl, IntPtr source, IntPtr mode);

		// Token: 0x060000F6 RID: 246
		[DllImport("/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation")]
		private static extern void CFRunLoopRemoveSource(IntPtr rl, IntPtr source, IntPtr mode);

		// Token: 0x060000F7 RID: 247
		[DllImport("/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation")]
		private static extern int CFRunLoopRunInMode(IntPtr mode, double seconds, bool returnAfterSourceHandled);

		// Token: 0x060000F8 RID: 248
		[DllImport("/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation")]
		private static extern IntPtr CFRunLoopGetCurrent();

		// Token: 0x060000F9 RID: 249
		[DllImport("/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation")]
		private static extern void CFRunLoopStop(IntPtr rl);

		// Token: 0x060000FA RID: 250 RVA: 0x00002380 File Offset: 0x00000580
		public CFRunLoop(IntPtr handle, bool own)
			: base(handle, own)
		{
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000FB RID: 251 RVA: 0x000042E4 File Offset: 0x000024E4
		public static CFRunLoop CurrentRunLoop
		{
			get
			{
				return new CFRunLoop(CFRunLoop.CFRunLoopGetCurrent(), false);
			}
		}

		// Token: 0x060000FC RID: 252 RVA: 0x000042F1 File Offset: 0x000024F1
		public void AddSource(IntPtr source, CFString mode)
		{
			CFRunLoop.CFRunLoopAddSource(base.Handle, source, mode.Handle);
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00004305 File Offset: 0x00002505
		public void RemoveSource(IntPtr source, CFString mode)
		{
			CFRunLoop.CFRunLoopRemoveSource(base.Handle, source, mode.Handle);
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00004319 File Offset: 0x00002519
		public int RunInMode(CFString mode, double seconds, bool returnAfterSourceHandled)
		{
			return CFRunLoop.CFRunLoopRunInMode(mode.Handle, seconds, returnAfterSourceHandled);
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00004328 File Offset: 0x00002528
		public void Stop()
		{
			CFRunLoop.CFRunLoopStop(base.Handle);
		}
	}
}

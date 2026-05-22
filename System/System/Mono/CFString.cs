using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Mono
{
	// Token: 0x0200001D RID: 29
	internal class CFString : CFObject
	{
		// Token: 0x0600003D RID: 61 RVA: 0x00002380 File Offset: 0x00000580
		public CFString(IntPtr handle, bool own)
			: base(handle, own)
		{
		}

		// Token: 0x0600003E RID: 62
		[DllImport("/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation")]
		private static extern IntPtr CFStringCreateWithCharacters(IntPtr alloc, IntPtr chars, IntPtr length);

		// Token: 0x0600003F RID: 63 RVA: 0x00002450 File Offset: 0x00000650
		public unsafe static CFString Create(string value)
		{
			IntPtr intPtr;
			fixed (string text = value)
			{
				char* ptr = text;
				if (ptr != null)
				{
					ptr += RuntimeHelpers.OffsetToStringData / 2;
				}
				intPtr = CFString.CFStringCreateWithCharacters(IntPtr.Zero, (IntPtr)((void*)ptr), (IntPtr)value.Length);
			}
			if (intPtr == IntPtr.Zero)
			{
				return null;
			}
			return new CFString(intPtr, true);
		}

		// Token: 0x06000040 RID: 64
		[DllImport("/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation")]
		private static extern IntPtr CFStringGetLength(IntPtr handle);

		// Token: 0x06000041 RID: 65
		[DllImport("/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation")]
		private static extern int CFStringCompare(IntPtr theString1, IntPtr theString2, int compareOptions);

		// Token: 0x06000042 RID: 66 RVA: 0x000024A1 File Offset: 0x000006A1
		public static int Compare(IntPtr string1, IntPtr string2, int compareOptions = 0)
		{
			return CFString.CFStringCompare(string1, string2, compareOptions);
		}

		// Token: 0x06000043 RID: 67
		[DllImport("/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation")]
		private static extern IntPtr CFStringGetCharactersPtr(IntPtr handle);

		// Token: 0x06000044 RID: 68
		[DllImport("/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation")]
		private static extern IntPtr CFStringGetCharacters(IntPtr handle, CFRange range, IntPtr buffer);

		// Token: 0x06000045 RID: 69 RVA: 0x000024AC File Offset: 0x000006AC
		public unsafe static string AsString(IntPtr handle)
		{
			if (handle == IntPtr.Zero)
			{
				return null;
			}
			int num = (int)CFString.CFStringGetLength(handle);
			if (num == 0)
			{
				return string.Empty;
			}
			IntPtr intPtr = CFString.CFStringGetCharactersPtr(handle);
			IntPtr intPtr2 = IntPtr.Zero;
			if (intPtr == IntPtr.Zero)
			{
				CFRange cfrange = new CFRange(0, num);
				intPtr2 = Marshal.AllocHGlobal(num * 2);
				CFString.CFStringGetCharacters(handle, cfrange, intPtr2);
				intPtr = intPtr2;
			}
			string text = new string((char*)(void*)intPtr, 0, num);
			if (intPtr2 != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(intPtr2);
			}
			return text;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002534 File Offset: 0x00000734
		public override string ToString()
		{
			if (this.str == null)
			{
				this.str = CFString.AsString(base.Handle);
			}
			return this.str;
		}

		// Token: 0x040000A9 RID: 169
		private string str;
	}
}

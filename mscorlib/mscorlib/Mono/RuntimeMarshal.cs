using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace Mono
{
	// Token: 0x02000037 RID: 55
	internal static class RuntimeMarshal
	{
		// Token: 0x06000078 RID: 120 RVA: 0x000029D4 File Offset: 0x00000BD4
		internal unsafe static string PtrToUtf8String(IntPtr ptr)
		{
			if (ptr == IntPtr.Zero)
			{
				return string.Empty;
			}
			byte* ptr2 = (byte*)(void*)ptr;
			int num = 0;
			try
			{
				while (*(ptr2++) != 0)
				{
					num++;
				}
			}
			catch (NullReferenceException)
			{
				throw new ArgumentOutOfRangeException("ptr", "Value does not refer to a valid string.");
			}
			return new string((sbyte*)(void*)ptr, 0, num, Encoding.UTF8);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00002A40 File Offset: 0x00000C40
		internal static SafeStringMarshal MarshalString(string str)
		{
			return new SafeStringMarshal(str);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00002A48 File Offset: 0x00000C48
		private unsafe static int DecodeBlobSize(IntPtr in_ptr, out IntPtr out_ptr)
		{
			byte* ptr = (byte*)(void*)in_ptr;
			uint num;
			if ((*ptr & 128) == 0)
			{
				num = (uint)(*ptr & 127);
				ptr++;
			}
			else if ((*ptr & 64) == 0)
			{
				num = (uint)(((int)(*ptr & 63) << 8) + (int)ptr[1]);
				ptr += 2;
			}
			else
			{
				num = (uint)(((int)(*ptr & 31) << 24) + ((int)ptr[1] << 16) + ((int)ptr[2] << 8) + (int)ptr[3]);
				ptr += 4;
			}
			out_ptr = (IntPtr)((void*)ptr);
			return (int)num;
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00002AB8 File Offset: 0x00000CB8
		internal static byte[] DecodeBlobArray(IntPtr ptr)
		{
			IntPtr intPtr;
			int num = RuntimeMarshal.DecodeBlobSize(ptr, out intPtr);
			byte[] array = new byte[num];
			Marshal.Copy(intPtr, array, 0, num);
			return array;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00002ADF File Offset: 0x00000CDF
		internal static int AsciHexDigitValue(int c)
		{
			if (c >= 48 && c <= 57)
			{
				return c - 48;
			}
			if (c >= 97 && c <= 102)
			{
				return c - 97 + 10;
			}
			return c - 65 + 10;
		}

		// Token: 0x0600007D RID: 125
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern void FreeAssemblyName(ref MonoAssemblyName name, bool freeStruct);
	}
}

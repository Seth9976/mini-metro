using System;
using System.Security.Cryptography;

namespace Internal.Cryptography
{
	// Token: 0x02000097 RID: 151
	internal static class Helpers
	{
		// Token: 0x060002E0 RID: 736 RVA: 0x00011318 File Offset: 0x0000F518
		public static byte[] CloneByteArray(this byte[] src)
		{
			if (src == null)
			{
				return null;
			}
			return (byte[])src.Clone();
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x0001132C File Offset: 0x0000F52C
		public static byte[] GenerateRandom(int count)
		{
			byte[] array = new byte[count];
			using (RandomNumberGenerator randomNumberGenerator = RandomNumberGenerator.Create())
			{
				randomNumberGenerator.GetBytes(array);
			}
			return array;
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x0001136C File Offset: 0x0000F56C
		public static void WriteInt(uint i, byte[] arr, int offset)
		{
			arr[offset] = (byte)(i >> 24);
			arr[offset + 1] = (byte)(i >> 16);
			arr[offset + 2] = (byte)(i >> 8);
			arr[offset + 3] = (byte)i;
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x00011390 File Offset: 0x0000F590
		public static char[] ToHexArrayUpper(this byte[] bytes)
		{
			char[] array = new char[bytes.Length * 2];
			int num = 0;
			foreach (byte b in bytes)
			{
				array[num++] = Helpers.NibbleToHex((byte)(b >> 4));
				array[num++] = Helpers.NibbleToHex(b & 15);
			}
			return array;
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x000113E3 File Offset: 0x0000F5E3
		public static string ToHexStringUpper(this byte[] bytes)
		{
			return new string(bytes.ToHexArrayUpper());
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x000113F0 File Offset: 0x0000F5F0
		private static char NibbleToHex(byte b)
		{
			return (char)((b >= 0 && b <= 9) ? (48 + b) : (65 + (b - 10)));
		}
	}
}

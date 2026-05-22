using System;

namespace Unity.Cloud.UserReporting
{
	// Token: 0x0200034F RID: 847
	public static class PngHelper
	{
		// Token: 0x06002333 RID: 9011 RVA: 0x000DE933 File Offset: 0x000DCB33
		public static int GetPngHeightFromBase64Data(string data)
		{
			if (data == null || data.Length < 32)
			{
				return 0;
			}
			byte[] array = PngHelper.Slice(Convert.FromBase64String(data.Substring(0, 32)), 20, 24);
			Array.Reverse<byte>(array);
			return BitConverter.ToInt32(array, 0);
		}

		// Token: 0x06002334 RID: 9012 RVA: 0x000DE967 File Offset: 0x000DCB67
		public static int GetPngWidthFromBase64Data(string data)
		{
			if (data == null || data.Length < 32)
			{
				return 0;
			}
			byte[] array = PngHelper.Slice(Convert.FromBase64String(data.Substring(0, 32)), 16, 20);
			Array.Reverse<byte>(array);
			return BitConverter.ToInt32(array, 0);
		}

		// Token: 0x06002335 RID: 9013 RVA: 0x000DE99C File Offset: 0x000DCB9C
		private static byte[] Slice(byte[] source, int start, int end)
		{
			if (end < 0)
			{
				end = source.Length + end;
			}
			int num = end - start;
			byte[] array = new byte[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = source[i + start];
			}
			return array;
		}
	}
}

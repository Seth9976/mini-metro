using System;
using System.IO;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000004 RID: 4
	[VisibleToOtherModules(new string[] { "UnityEngine.UnityWebRequestWWWModule" })]
	internal class WWWTranscoder
	{
		// Token: 0x06000008 RID: 8 RVA: 0x00002510 File Offset: 0x00000710
		private static byte Hex2Byte(byte[] b, int offset)
		{
			byte b2 = 0;
			for (int i = offset; i < offset + 2; i++)
			{
				b2 *= 16;
				int num = (int)b[i];
				bool flag = num >= 48 && num <= 57;
				if (flag)
				{
					num -= 48;
				}
				else
				{
					bool flag2 = num >= 65 && num <= 75;
					if (flag2)
					{
						num -= 55;
					}
					else
					{
						bool flag3 = num >= 97 && num <= 102;
						if (flag3)
						{
							num -= 87;
						}
					}
				}
				bool flag4 = num > 15;
				if (flag4)
				{
					return 63;
				}
				b2 += (byte)num;
			}
			return b2;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000025B5 File Offset: 0x000007B5
		private static void Byte2Hex(byte b, byte[] hexChars, out byte byte0, out byte byte1)
		{
			byte0 = hexChars[b >> 4];
			byte1 = hexChars[(int)(b & 15)];
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000025C8 File Offset: 0x000007C8
		public static byte[] URLEncode(byte[] toEncode)
		{
			return WWWTranscoder.Encode(toEncode, WWWTranscoder.urlEscapeChar, WWWTranscoder.urlSpace, WWWTranscoder.urlForbidden, false);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000025F0 File Offset: 0x000007F0
		public static byte[] Encode(byte[] input, byte escapeChar, byte[] space, byte[] forbidden, bool uppercase)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream(input.Length * 2))
			{
				for (int i = 0; i < input.Length; i++)
				{
					bool flag = input[i] == 32;
					if (flag)
					{
						memoryStream.Write(space, 0, space.Length);
					}
					else
					{
						bool flag2 = input[i] < 32 || input[i] > 126 || WWWTranscoder.ByteArrayContains(forbidden, input[i]);
						if (flag2)
						{
							memoryStream.WriteByte(escapeChar);
							byte b;
							byte b2;
							WWWTranscoder.Byte2Hex(input[i], uppercase ? WWWTranscoder.ucHexChars : WWWTranscoder.lcHexChars, out b, out b2);
							memoryStream.WriteByte(b);
							memoryStream.WriteByte(b2);
						}
						else
						{
							memoryStream.WriteByte(input[i]);
						}
					}
				}
				array = memoryStream.ToArray();
			}
			return array;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000026D0 File Offset: 0x000008D0
		private static bool ByteArrayContains(byte[] array, byte b)
		{
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				bool flag = array[i] == b;
				if (flag)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600000D RID: 13 RVA: 0x0000270C File Offset: 0x0000090C
		public static byte[] URLDecode(byte[] toEncode)
		{
			return WWWTranscoder.Decode(toEncode, WWWTranscoder.urlEscapeChar, WWWTranscoder.urlSpace);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002730 File Offset: 0x00000930
		private static bool ByteSubArrayEquals(byte[] array, int index, byte[] comperand)
		{
			bool flag = array.Length - index < comperand.Length;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				for (int i = 0; i < comperand.Length; i++)
				{
					bool flag3 = array[index + i] != comperand[i];
					if (flag3)
					{
						return false;
					}
				}
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002780 File Offset: 0x00000980
		public static byte[] Decode(byte[] input, byte escapeChar, byte[] space)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream(input.Length))
			{
				for (int i = 0; i < input.Length; i++)
				{
					bool flag = WWWTranscoder.ByteSubArrayEquals(input, i, space);
					if (flag)
					{
						i += space.Length - 1;
						memoryStream.WriteByte(32);
					}
					else
					{
						bool flag2 = input[i] == escapeChar && i + 2 < input.Length;
						if (flag2)
						{
							i++;
							memoryStream.WriteByte(WWWTranscoder.Hex2Byte(input, i++));
						}
						else
						{
							memoryStream.WriteByte(input[i]);
						}
					}
				}
				array = memoryStream.ToArray();
			}
			return array;
		}

		// Token: 0x0400000A RID: 10
		private static byte[] ucHexChars = WWWForm.DefaultEncoding.GetBytes("0123456789ABCDEF");

		// Token: 0x0400000B RID: 11
		private static byte[] lcHexChars = WWWForm.DefaultEncoding.GetBytes("0123456789abcdef");

		// Token: 0x0400000C RID: 12
		private static byte urlEscapeChar = 37;

		// Token: 0x0400000D RID: 13
		private static byte[] urlSpace = new byte[] { 43 };

		// Token: 0x0400000E RID: 14
		private static byte[] dataSpace = WWWForm.DefaultEncoding.GetBytes("%20");

		// Token: 0x0400000F RID: 15
		private static byte[] urlForbidden = WWWForm.DefaultEncoding.GetBytes("@&;:<>=?\"'/\\!#%+$,{}|^[]`");

		// Token: 0x04000010 RID: 16
		private static byte qpEscapeChar = 61;

		// Token: 0x04000011 RID: 17
		private static byte[] qpSpace = new byte[] { 95 };

		// Token: 0x04000012 RID: 18
		private static byte[] qpForbidden = WWWForm.DefaultEncoding.GetBytes("&;=?\"'%+_");
	}
}

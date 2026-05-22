using System;

namespace GAudio
{
	// Token: 0x0200044F RID: 1103
	public static class GATWavHelper
	{
		// Token: 0x06002C44 RID: 11332 RVA: 0x001058D8 File Offset: 0x00103AD8
		public static byte[] GetHeader(int numChannels, int sampleRate, int numBytes)
		{
			byte[] array = new byte[44];
			Buffer.BlockCopy(GATWavHelper.__canonicalHeader, 0, array, 0, 44);
			int num = 4;
			Buffer.BlockCopy(BitConverter.GetBytes(numBytes - 8), 0, array, num, 4);
			num = 16;
			Buffer.BlockCopy(BitConverter.GetBytes(16), 0, array, num, 4);
			num = 20;
			Buffer.BlockCopy(BitConverter.GetBytes((short)1), 0, array, num, 2);
			num = 22;
			Buffer.BlockCopy(BitConverter.GetBytes((short)numChannels), 0, array, num, 2);
			num = 24;
			Buffer.BlockCopy(BitConverter.GetBytes(sampleRate), 0, array, num, 4);
			num = 28;
			Buffer.BlockCopy(BitConverter.GetBytes(sampleRate * numChannels * 16 / 8), 0, array, num, 4);
			num = 32;
			Buffer.BlockCopy(BitConverter.GetBytes((short)(numChannels * 2)), 0, array, num, 2);
			num = 34;
			Buffer.BlockCopy(BitConverter.GetBytes((short)16), 0, array, num, 2);
			num = 40;
			Buffer.BlockCopy(BitConverter.GetBytes(numBytes - GATWavHelper.headerSize), 0, array, num, 4);
			return array;
		}

		// Token: 0x06002C45 RID: 11333 RVA: 0x001059B8 File Offset: 0x00103BB8
		public static bool IsEqualTo(this byte[] bytes, byte[] comparand)
		{
			if (bytes.Length != comparand.Length)
			{
				throw new GATException("Lengths don't match!");
			}
			for (int i = 0; i < bytes.Length; i++)
			{
				if (bytes[i] != comparand[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x04001DEC RID: 7660
		public static readonly byte[] riffBytes = new byte[] { 82, 73, 70, 70 };

		// Token: 0x04001DED RID: 7661
		public static readonly byte[] waveBytes = new byte[] { 87, 65, 86, 69 };

		// Token: 0x04001DEE RID: 7662
		public static readonly byte[] fmtBytes = new byte[] { 102, 109, 116, 32 };

		// Token: 0x04001DEF RID: 7663
		public static readonly byte[] dataBytes = new byte[] { 100, 97, 116, 97 };

		// Token: 0x04001DF0 RID: 7664
		public static readonly int headerSize = 44;

		// Token: 0x04001DF1 RID: 7665
		public static readonly int floatToInt16RescaleFactor = 32767;

		// Token: 0x04001DF2 RID: 7666
		public static readonly float int16ToFloatRescaleFactor = 3.051851E-05f;

		// Token: 0x04001DF3 RID: 7667
		private static readonly byte[] __canonicalHeader = new byte[]
		{
			82, 73, 70, 70, 0, 0, 0, 0, 87, 65,
			86, 69, 102, 109, 116, 32, 0, 0, 0, 16,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 100, 97, 116, 97,
			0, 0, 0, 0
		};
	}
}

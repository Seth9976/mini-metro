using System;

namespace NVorbis.Ogg
{
	// Token: 0x020004BA RID: 1210
	internal class Crc
	{
		// Token: 0x06002FCB RID: 12235 RVA: 0x001125F4 File Offset: 0x001107F4
		static Crc()
		{
			for (uint num = 0U; num < 256U; num += 1U)
			{
				uint num2 = num << 24;
				for (int i = 0; i < 8; i++)
				{
					num2 = (num2 << 1) ^ ((num2 >= 2147483648U) ? 79764919U : 0U);
				}
				Crc.crcTable[(int)num] = num2;
			}
		}

		// Token: 0x06002FCC RID: 12236 RVA: 0x0011264E File Offset: 0x0011084E
		public Crc()
		{
			this.Reset();
		}

		// Token: 0x06002FCD RID: 12237 RVA: 0x0011265C File Offset: 0x0011085C
		public void Reset()
		{
			this._crc = 0U;
		}

		// Token: 0x06002FCE RID: 12238 RVA: 0x00112665 File Offset: 0x00110865
		public void Update(int nextVal)
		{
			checked
			{
				this._crc = (this._crc << 8) ^ Crc.crcTable[(int)((IntPtr)(unchecked((long)nextVal ^ (long)((ulong)(this._crc >> 24)))))];
			}
		}

		// Token: 0x06002FCF RID: 12239 RVA: 0x0011268A File Offset: 0x0011088A
		public bool Test(uint checkCrc)
		{
			return this._crc == checkCrc;
		}

		// Token: 0x04001FB7 RID: 8119
		private const uint CRC32_POLY = 79764919U;

		// Token: 0x04001FB8 RID: 8120
		private static uint[] crcTable = new uint[256];

		// Token: 0x04001FB9 RID: 8121
		private uint _crc;
	}
}

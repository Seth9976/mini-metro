using System;
using System.IO;
using System.Text;

namespace System
{
	// Token: 0x020001D6 RID: 470
	internal class TermInfoReader
	{
		// Token: 0x06001228 RID: 4648 RVA: 0x0004AF48 File Offset: 0x00049148
		public TermInfoReader(string term, string filename)
		{
			using (FileStream fileStream = File.OpenRead(filename))
			{
				long length = fileStream.Length;
				if (length > 4096L)
				{
					throw new Exception("File must be smaller than 4K");
				}
				this.buffer = new byte[(int)length];
				if (fileStream.Read(this.buffer, 0, this.buffer.Length) != this.buffer.Length)
				{
					throw new Exception("Short read");
				}
				this.ReadHeader(this.buffer, ref this.booleansOffset);
				this.ReadNames(this.buffer, ref this.booleansOffset);
			}
		}

		// Token: 0x06001229 RID: 4649 RVA: 0x0004AFF4 File Offset: 0x000491F4
		public TermInfoReader(string term, byte[] buffer)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			this.buffer = buffer;
			this.ReadHeader(buffer, ref this.booleansOffset);
			this.ReadNames(buffer, ref this.booleansOffset);
		}

		// Token: 0x0600122A RID: 4650 RVA: 0x0004B02B File Offset: 0x0004922B
		private void DetermineVersion(short magic)
		{
			if (magic == 282)
			{
				this.intOffset = 2;
				return;
			}
			if (magic == 542)
			{
				this.intOffset = 4;
				return;
			}
			throw new Exception(string.Format("Magic number is unexpected: {0}", magic));
		}

		// Token: 0x0600122B RID: 4651 RVA: 0x0004B064 File Offset: 0x00049264
		private void ReadHeader(byte[] buffer, ref int position)
		{
			short @int = this.GetInt16(buffer, position);
			position += 2;
			this.DetermineVersion(@int);
			this.GetInt16(buffer, position);
			position += 2;
			this.boolSize = (int)this.GetInt16(buffer, position);
			position += 2;
			this.numSize = (int)this.GetInt16(buffer, position);
			position += 2;
			this.strOffsets = (int)this.GetInt16(buffer, position);
			position += 2;
			this.GetInt16(buffer, position);
			position += 2;
		}

		// Token: 0x0600122C RID: 4652 RVA: 0x0004B0E8 File Offset: 0x000492E8
		private void ReadNames(byte[] buffer, ref int position)
		{
			string @string = this.GetString(buffer, position);
			position += @string.Length + 1;
		}

		// Token: 0x0600122D RID: 4653 RVA: 0x0004B10C File Offset: 0x0004930C
		public int Get(TermInfoNumbers number)
		{
			if (number < TermInfoNumbers.Columns || number >= TermInfoNumbers.Last || number > (TermInfoNumbers)this.numSize)
			{
				return -1;
			}
			int num = this.booleansOffset + this.boolSize;
			if (num % 2 == 1)
			{
				num++;
			}
			num = (int)(num + number * (TermInfoNumbers)this.intOffset);
			return (int)this.GetInt16(this.buffer, num);
		}

		// Token: 0x0600122E RID: 4654 RVA: 0x0004B160 File Offset: 0x00049360
		public string Get(TermInfoStrings tstr)
		{
			if (tstr < TermInfoStrings.BackTab || tstr >= TermInfoStrings.Last || tstr > (TermInfoStrings)this.strOffsets)
			{
				return null;
			}
			int num = this.booleansOffset + this.boolSize;
			if (num % 2 == 1)
			{
				num++;
			}
			num += this.numSize * this.intOffset;
			int @int = (int)this.GetInt16(this.buffer, (int)(num + tstr * TermInfoStrings.CarriageReturn));
			if (@int == -1)
			{
				return null;
			}
			return this.GetString(this.buffer, num + this.strOffsets * 2 + @int);
		}

		// Token: 0x0600122F RID: 4655 RVA: 0x0004B1E0 File Offset: 0x000493E0
		public byte[] GetStringBytes(TermInfoStrings tstr)
		{
			if (tstr < TermInfoStrings.BackTab || tstr >= TermInfoStrings.Last || tstr > (TermInfoStrings)this.strOffsets)
			{
				return null;
			}
			int num = this.booleansOffset + this.boolSize;
			if (num % 2 == 1)
			{
				num++;
			}
			num += this.numSize * this.intOffset;
			int @int = (int)this.GetInt16(this.buffer, (int)(num + tstr * TermInfoStrings.CarriageReturn));
			if (@int == -1)
			{
				return null;
			}
			return this.GetStringBytes(this.buffer, num + this.strOffsets * 2 + @int);
		}

		// Token: 0x06001230 RID: 4656 RVA: 0x0004B260 File Offset: 0x00049460
		private short GetInt16(byte[] buffer, int offset)
		{
			int num = (int)buffer[offset];
			int num2 = (int)buffer[offset + 1];
			if (num == 255 && num2 == 255)
			{
				return -1;
			}
			return (short)(num + num2 * 256);
		}

		// Token: 0x06001231 RID: 4657 RVA: 0x0004B294 File Offset: 0x00049494
		private string GetString(byte[] buffer, int offset)
		{
			int num = 0;
			int num2 = offset;
			while (buffer[num2++] != 0)
			{
				num++;
			}
			return Encoding.ASCII.GetString(buffer, offset, num);
		}

		// Token: 0x06001232 RID: 4658 RVA: 0x0004B2C4 File Offset: 0x000494C4
		private byte[] GetStringBytes(byte[] buffer, int offset)
		{
			int num = 0;
			int num2 = offset;
			while (buffer[num2++] != 0)
			{
				num++;
			}
			byte[] array = new byte[num];
			Buffer.InternalBlockCopy(buffer, offset, array, 0, num);
			return array;
		}

		// Token: 0x040007EE RID: 2030
		private int boolSize;

		// Token: 0x040007EF RID: 2031
		private int numSize;

		// Token: 0x040007F0 RID: 2032
		private int strOffsets;

		// Token: 0x040007F1 RID: 2033
		private byte[] buffer;

		// Token: 0x040007F2 RID: 2034
		private int booleansOffset;

		// Token: 0x040007F3 RID: 2035
		private int intOffset;
	}
}

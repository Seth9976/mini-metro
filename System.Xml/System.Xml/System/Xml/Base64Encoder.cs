using System;

namespace System.Xml
{
	// Token: 0x02000009 RID: 9
	internal abstract class Base64Encoder
	{
		// Token: 0x06000018 RID: 24 RVA: 0x000024AB File Offset: 0x000006AB
		internal Base64Encoder()
		{
			this.charsLine = new char[76];
		}

		// Token: 0x06000019 RID: 25
		internal abstract void WriteChars(char[] chars, int index, int count);

		// Token: 0x0600001A RID: 26 RVA: 0x000024C0 File Offset: 0x000006C0
		internal void Encode(byte[] buffer, int index, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (count > buffer.Length - index)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (this.leftOverBytesCount > 0)
			{
				int num = this.leftOverBytesCount;
				while (num < 3 && count > 0)
				{
					this.leftOverBytes[num++] = buffer[index++];
					count--;
				}
				if (count == 0 && num < 3)
				{
					this.leftOverBytesCount = num;
					return;
				}
				int num2 = Convert.ToBase64CharArray(this.leftOverBytes, 0, 3, this.charsLine, 0);
				this.WriteChars(this.charsLine, 0, num2);
			}
			this.leftOverBytesCount = count % 3;
			if (this.leftOverBytesCount > 0)
			{
				count -= this.leftOverBytesCount;
				if (this.leftOverBytes == null)
				{
					this.leftOverBytes = new byte[3];
				}
				for (int i = 0; i < this.leftOverBytesCount; i++)
				{
					this.leftOverBytes[i] = buffer[index + count + i];
				}
			}
			int num3 = index + count;
			int num4 = 57;
			while (index < num3)
			{
				if (index + num4 > num3)
				{
					num4 = num3 - index;
				}
				int num5 = Convert.ToBase64CharArray(buffer, index, num4, this.charsLine, 0);
				this.WriteChars(this.charsLine, 0, num5);
				index += num4;
			}
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002604 File Offset: 0x00000804
		internal void Flush()
		{
			if (this.leftOverBytesCount > 0)
			{
				int num = Convert.ToBase64CharArray(this.leftOverBytes, 0, this.leftOverBytesCount, this.charsLine, 0);
				this.WriteChars(this.charsLine, 0, num);
				this.leftOverBytesCount = 0;
			}
		}

		// Token: 0x04000013 RID: 19
		private byte[] leftOverBytes;

		// Token: 0x04000014 RID: 20
		private int leftOverBytesCount;

		// Token: 0x04000015 RID: 21
		private char[] charsLine;
	}
}

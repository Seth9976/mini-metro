using System;

namespace System.Xml
{
	// Token: 0x02000010 RID: 16
	internal class ByteStack
	{
		// Token: 0x06000035 RID: 53 RVA: 0x00002D05 File Offset: 0x00000F05
		public ByteStack(int growthRate)
		{
			this.growthRate = growthRate;
			this.top = 0;
			this.stack = new byte[growthRate];
			this.size = growthRate;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002D30 File Offset: 0x00000F30
		public void Push(byte data)
		{
			if (this.size == this.top)
			{
				byte[] array = new byte[this.size + this.growthRate];
				if (this.top > 0)
				{
					Buffer.BlockCopy(this.stack, 0, array, 0, this.top);
				}
				this.stack = array;
				this.size += this.growthRate;
			}
			byte[] array2 = this.stack;
			int num = this.top;
			this.top = num + 1;
			array2[num] = data;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002DB0 File Offset: 0x00000FB0
		public byte Pop()
		{
			if (this.top > 0)
			{
				byte[] array = this.stack;
				int num = this.top - 1;
				this.top = num;
				return array[num];
			}
			return 0;
		}

		// Token: 0x04000026 RID: 38
		private byte[] stack;

		// Token: 0x04000027 RID: 39
		private int growthRate;

		// Token: 0x04000028 RID: 40
		private int top;

		// Token: 0x04000029 RID: 41
		private int size;
	}
}

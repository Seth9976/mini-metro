using System;

namespace System.Xml
{
	// Token: 0x0200000E RID: 14
	internal class BitStack
	{
		// Token: 0x0600002C RID: 44 RVA: 0x00002B3A File Offset: 0x00000D3A
		public BitStack()
		{
			this.curr = 1U;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002B49 File Offset: 0x00000D49
		public void PushBit(bool bit)
		{
			if ((this.curr & 2147483648U) != 0U)
			{
				this.PushCurr();
			}
			this.curr = (this.curr << 1) | (bit ? 1U : 0U);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002B75 File Offset: 0x00000D75
		public bool PopBit()
		{
			bool flag = (this.curr & 1U) > 0U;
			this.curr >>= 1;
			if (this.curr == 1U)
			{
				this.PopCurr();
			}
			return flag;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002B9F File Offset: 0x00000D9F
		public bool PeekBit()
		{
			return (this.curr & 1U) > 0U;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002BAC File Offset: 0x00000DAC
		private void PushCurr()
		{
			if (this.bitStack == null)
			{
				this.bitStack = new uint[16];
			}
			uint[] array = this.bitStack;
			int num = this.stackPos;
			this.stackPos = num + 1;
			array[num] = this.curr;
			this.curr = 1U;
			int num2 = this.bitStack.Length;
			if (this.stackPos >= num2)
			{
				uint[] array2 = new uint[2 * num2];
				Array.Copy(this.bitStack, array2, num2);
				this.bitStack = array2;
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002C24 File Offset: 0x00000E24
		private void PopCurr()
		{
			if (this.stackPos > 0)
			{
				uint[] array = this.bitStack;
				int num = this.stackPos - 1;
				this.stackPos = num;
				this.curr = array[num];
			}
		}

		// Token: 0x0400001E RID: 30
		private uint[] bitStack;

		// Token: 0x0400001F RID: 31
		private int stackPos;

		// Token: 0x04000020 RID: 32
		private uint curr;
	}
}

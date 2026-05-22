using System;
using System.Text;

namespace System.Xml
{
	// Token: 0x02000011 RID: 17
	internal class CharEntityEncoderFallback : EncoderFallback
	{
		// Token: 0x06000038 RID: 56 RVA: 0x00002DE0 File Offset: 0x00000FE0
		internal CharEntityEncoderFallback()
		{
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002DE8 File Offset: 0x00000FE8
		public override EncoderFallbackBuffer CreateFallbackBuffer()
		{
			if (this.fallbackBuffer == null)
			{
				this.fallbackBuffer = new CharEntityEncoderFallbackBuffer(this);
			}
			return this.fallbackBuffer;
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600003A RID: 58 RVA: 0x00002E04 File Offset: 0x00001004
		public override int MaxCharCount
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x17000006 RID: 6
		// (set) Token: 0x0600003B RID: 59 RVA: 0x00002E08 File Offset: 0x00001008
		internal int StartOffset
		{
			set
			{
				this.startOffset = value;
			}
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002E11 File Offset: 0x00001011
		internal void Reset(int[] textContentMarks, int endMarkPos)
		{
			this.textContentMarks = textContentMarks;
			this.endMarkPos = endMarkPos;
			this.curMarkPos = 0;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002E28 File Offset: 0x00001028
		internal bool CanReplaceAt(int index)
		{
			int num = this.curMarkPos;
			int num2 = this.startOffset + index;
			while (num < this.endMarkPos && num2 >= this.textContentMarks[num + 1])
			{
				num++;
			}
			this.curMarkPos = num;
			return (num & 1) != 0;
		}

		// Token: 0x0400002A RID: 42
		private CharEntityEncoderFallbackBuffer fallbackBuffer;

		// Token: 0x0400002B RID: 43
		private int[] textContentMarks;

		// Token: 0x0400002C RID: 44
		private int endMarkPos;

		// Token: 0x0400002D RID: 45
		private int curMarkPos;

		// Token: 0x0400002E RID: 46
		private int startOffset;
	}
}

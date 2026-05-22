using System;

namespace System.Xml
{
	// Token: 0x020000AD RID: 173
	internal class HWStack : ICloneable
	{
		// Token: 0x06000A61 RID: 2657 RVA: 0x0002DB26 File Offset: 0x0002BD26
		internal HWStack(int GrowthRate)
			: this(GrowthRate, int.MaxValue)
		{
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x0002DB34 File Offset: 0x0002BD34
		internal HWStack(int GrowthRate, int limit)
		{
			this.growthRate = GrowthRate;
			this.used = 0;
			this.stack = new object[GrowthRate];
			this.size = GrowthRate;
			this.limit = limit;
		}

		// Token: 0x06000A63 RID: 2659 RVA: 0x0002DB64 File Offset: 0x0002BD64
		internal object Push()
		{
			if (this.used == this.size)
			{
				if (this.limit <= this.used)
				{
					throw new XmlException("Stack overflow.", string.Empty);
				}
				object[] array = new object[this.size + this.growthRate];
				if (this.used > 0)
				{
					Array.Copy(this.stack, 0, array, 0, this.used);
				}
				this.stack = array;
				this.size += this.growthRate;
			}
			object[] array2 = this.stack;
			int num = this.used;
			this.used = num + 1;
			return array2[num];
		}

		// Token: 0x06000A64 RID: 2660 RVA: 0x0002DBFF File Offset: 0x0002BDFF
		internal object Pop()
		{
			if (0 < this.used)
			{
				this.used--;
				return this.stack[this.used];
			}
			return null;
		}

		// Token: 0x06000A65 RID: 2661 RVA: 0x0002DC27 File Offset: 0x0002BE27
		internal object Peek()
		{
			if (this.used <= 0)
			{
				return null;
			}
			return this.stack[this.used - 1];
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x0002DC43 File Offset: 0x0002BE43
		internal void AddToTop(object o)
		{
			if (this.used > 0)
			{
				this.stack[this.used - 1] = o;
			}
		}

		// Token: 0x170002F4 RID: 756
		internal object this[int index]
		{
			get
			{
				if (index >= 0 && index < this.used)
				{
					return this.stack[index];
				}
				throw new IndexOutOfRangeException();
			}
			set
			{
				if (index >= 0 && index < this.used)
				{
					this.stack[index] = value;
					return;
				}
				throw new IndexOutOfRangeException();
			}
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000A69 RID: 2665 RVA: 0x0002DC99 File Offset: 0x0002BE99
		internal int Length
		{
			get
			{
				return this.used;
			}
		}

		// Token: 0x06000A6A RID: 2666 RVA: 0x0002DCA1 File Offset: 0x0002BEA1
		private HWStack(object[] stack, int growthRate, int used, int size)
		{
			this.stack = stack;
			this.growthRate = growthRate;
			this.used = used;
			this.size = size;
		}

		// Token: 0x06000A6B RID: 2667 RVA: 0x0002DCC6 File Offset: 0x0002BEC6
		public object Clone()
		{
			return new HWStack((object[])this.stack.Clone(), this.growthRate, this.used, this.size);
		}

		// Token: 0x04000431 RID: 1073
		private object[] stack;

		// Token: 0x04000432 RID: 1074
		private int growthRate;

		// Token: 0x04000433 RID: 1075
		private int used;

		// Token: 0x04000434 RID: 1076
		private int size;

		// Token: 0x04000435 RID: 1077
		private int limit;
	}
}

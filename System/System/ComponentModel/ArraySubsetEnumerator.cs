using System;
using System.Collections;

namespace System.ComponentModel
{
	// Token: 0x02000329 RID: 809
	internal class ArraySubsetEnumerator : IEnumerator
	{
		// Token: 0x060013F6 RID: 5110 RVA: 0x0004CCBA File Offset: 0x0004AEBA
		public ArraySubsetEnumerator(Array array, int count)
		{
			this.array = array;
			this.total = count;
			this.current = -1;
		}

		// Token: 0x060013F7 RID: 5111 RVA: 0x0004CCD7 File Offset: 0x0004AED7
		public bool MoveNext()
		{
			if (this.current < this.total - 1)
			{
				this.current++;
				return true;
			}
			return false;
		}

		// Token: 0x060013F8 RID: 5112 RVA: 0x0004CCFA File Offset: 0x0004AEFA
		public void Reset()
		{
			this.current = -1;
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x060013F9 RID: 5113 RVA: 0x0004CD03 File Offset: 0x0004AF03
		public object Current
		{
			get
			{
				if (this.current == -1)
				{
					throw new InvalidOperationException();
				}
				return this.array.GetValue(this.current);
			}
		}

		// Token: 0x04000BF6 RID: 3062
		private Array array;

		// Token: 0x04000BF7 RID: 3063
		private int total;

		// Token: 0x04000BF8 RID: 3064
		private int current;
	}
}

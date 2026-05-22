using System;

namespace System.Threading
{
	// Token: 0x0200022B RID: 555
	internal struct SparselyPopulatedArrayAddInfo<T> where T : class
	{
		// Token: 0x0600143D RID: 5181 RVA: 0x00051D8A File Offset: 0x0004FF8A
		internal SparselyPopulatedArrayAddInfo(SparselyPopulatedArrayFragment<T> source, int index)
		{
			this._source = source;
			this._index = index;
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x0600143E RID: 5182 RVA: 0x00051D9A File Offset: 0x0004FF9A
		internal SparselyPopulatedArrayFragment<T> Source
		{
			get
			{
				return this._source;
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x0600143F RID: 5183 RVA: 0x00051DA2 File Offset: 0x0004FFA2
		internal int Index
		{
			get
			{
				return this._index;
			}
		}

		// Token: 0x04000A6F RID: 2671
		private SparselyPopulatedArrayFragment<T> _source;

		// Token: 0x04000A70 RID: 2672
		private int _index;
	}
}

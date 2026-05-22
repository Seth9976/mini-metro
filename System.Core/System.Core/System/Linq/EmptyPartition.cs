using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace System.Linq
{
	// Token: 0x02000026 RID: 38
	internal sealed class EmptyPartition<TElement> : IPartition<TElement>, IIListProvider<TElement>, IEnumerable<TElement>, IEnumerable, IEnumerator<TElement>, IDisposable, IEnumerator
	{
		// Token: 0x0600011E RID: 286 RVA: 0x00006E3C File Offset: 0x0000503C
		private EmptyPartition()
		{
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00002050 File Offset: 0x00000250
		public IEnumerator<TElement> GetEnumerator()
		{
			return this;
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00002050 File Offset: 0x00000250
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this;
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00007372 File Offset: 0x00005572
		public bool MoveNext()
		{
			return false;
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000122 RID: 290 RVA: 0x00007378 File Offset: 0x00005578
		[ExcludeFromCodeCoverage]
		public TElement Current
		{
			get
			{
				return default(TElement);
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000123 RID: 291 RVA: 0x00007390 File Offset: 0x00005590
		[ExcludeFromCodeCoverage]
		object IEnumerator.Current
		{
			get
			{
				return default(TElement);
			}
		}

		// Token: 0x06000124 RID: 292 RVA: 0x000050CB File Offset: 0x000032CB
		void IEnumerator.Reset()
		{
			throw Error.NotSupported();
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00006E53 File Offset: 0x00005053
		void IDisposable.Dispose()
		{
		}

		// Token: 0x06000126 RID: 294 RVA: 0x000073AC File Offset: 0x000055AC
		public TElement TryGetElementAt(int index, out bool found)
		{
			found = false;
			return default(TElement);
		}

		// Token: 0x06000127 RID: 295 RVA: 0x000073C8 File Offset: 0x000055C8
		public TElement TryGetFirst(out bool found)
		{
			found = false;
			return default(TElement);
		}

		// Token: 0x06000128 RID: 296 RVA: 0x000073E1 File Offset: 0x000055E1
		public TElement[] ToArray()
		{
			return Array.Empty<TElement>();
		}

		// Token: 0x06000129 RID: 297 RVA: 0x000073E8 File Offset: 0x000055E8
		public List<TElement> ToList()
		{
			return new List<TElement>();
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00007372 File Offset: 0x00005572
		public int GetCount(bool onlyIfCheap)
		{
			return 0;
		}

		// Token: 0x04000058 RID: 88
		public static readonly IPartition<TElement> Instance = new EmptyPartition<TElement>();
	}
}

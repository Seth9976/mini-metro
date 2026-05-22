using System;

namespace System.Collections.Generic
{
	// Token: 0x02000381 RID: 897
	internal sealed class BidirectionalDictionary<T1, T2> : IEnumerable<KeyValuePair<T1, T2>>, IEnumerable
	{
		// Token: 0x0600170F RID: 5903 RVA: 0x0005E1EC File Offset: 0x0005C3EC
		public BidirectionalDictionary(int capacity)
		{
			this._forward = new Dictionary<T1, T2>(capacity);
			this._backward = new Dictionary<T2, T1>(capacity);
		}

		// Token: 0x06001710 RID: 5904 RVA: 0x0005E20C File Offset: 0x0005C40C
		public void Add(T1 item1, T2 item2)
		{
			this._forward.Add(item1, item2);
			this._backward.Add(item2, item1);
		}

		// Token: 0x06001711 RID: 5905 RVA: 0x0005E228 File Offset: 0x0005C428
		public bool TryGetForward(T1 item1, out T2 item2)
		{
			return this._forward.TryGetValue(item1, out item2);
		}

		// Token: 0x06001712 RID: 5906 RVA: 0x0005E237 File Offset: 0x0005C437
		public bool TryGetBackward(T2 item2, out T1 item1)
		{
			return this._backward.TryGetValue(item2, out item1);
		}

		// Token: 0x06001713 RID: 5907 RVA: 0x0005E246 File Offset: 0x0005C446
		public Dictionary<T1, T2>.Enumerator GetEnumerator()
		{
			return this._forward.GetEnumerator();
		}

		// Token: 0x06001714 RID: 5908 RVA: 0x0005E253 File Offset: 0x0005C453
		IEnumerator<KeyValuePair<T1, T2>> IEnumerable<KeyValuePair<T1, T2>>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06001715 RID: 5909 RVA: 0x0005E253 File Offset: 0x0005C453
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04000CF0 RID: 3312
		private readonly Dictionary<T1, T2> _forward;

		// Token: 0x04000CF1 RID: 3313
		private readonly Dictionary<T2, T1> _backward;
	}
}

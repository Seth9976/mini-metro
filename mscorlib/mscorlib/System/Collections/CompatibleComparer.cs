using System;

namespace System.Collections
{
	// Token: 0x02000703 RID: 1795
	[Serializable]
	internal sealed class CompatibleComparer : IEqualityComparer
	{
		// Token: 0x06003960 RID: 14688 RVA: 0x000DDA45 File Offset: 0x000DBC45
		internal CompatibleComparer(IHashCodeProvider hashCodeProvider, IComparer comparer)
		{
			this._hcp = hashCodeProvider;
			this._comparer = comparer;
		}

		// Token: 0x1700093A RID: 2362
		// (get) Token: 0x06003961 RID: 14689 RVA: 0x000DDA5B File Offset: 0x000DBC5B
		internal IHashCodeProvider HashCodeProvider
		{
			get
			{
				return this._hcp;
			}
		}

		// Token: 0x1700093B RID: 2363
		// (get) Token: 0x06003962 RID: 14690 RVA: 0x000DDA63 File Offset: 0x000DBC63
		internal IComparer Comparer
		{
			get
			{
				return this._comparer;
			}
		}

		// Token: 0x06003963 RID: 14691 RVA: 0x000DDA6B File Offset: 0x000DBC6B
		public bool Equals(object a, object b)
		{
			return this.Compare(a, b) == 0;
		}

		// Token: 0x06003964 RID: 14692 RVA: 0x000DDA78 File Offset: 0x000DBC78
		public int Compare(object a, object b)
		{
			if (a == b)
			{
				return 0;
			}
			if (a == null)
			{
				return -1;
			}
			if (b == null)
			{
				return 1;
			}
			if (this._comparer != null)
			{
				return this._comparer.Compare(a, b);
			}
			IComparable comparable = a as IComparable;
			if (comparable != null)
			{
				return comparable.CompareTo(b);
			}
			throw new ArgumentException("At least one object must implement IComparable.");
		}

		// Token: 0x06003965 RID: 14693 RVA: 0x000DDAC7 File Offset: 0x000DBCC7
		public int GetHashCode(object obj)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			if (this._hcp == null)
			{
				return obj.GetHashCode();
			}
			return this._hcp.GetHashCode(obj);
		}

		// Token: 0x04001F8B RID: 8075
		private readonly IHashCodeProvider _hcp;

		// Token: 0x04001F8C RID: 8076
		private readonly IComparer _comparer;
	}
}

using System;
using System.Collections;

namespace Mono.Security.X509
{
	// Token: 0x0200001F RID: 31
	[Serializable]
	public class X509CertificateCollection : CollectionBase, IEnumerable
	{
		// Token: 0x0600012B RID: 299 RVA: 0x00009DAA File Offset: 0x00007FAA
		public X509CertificateCollection()
		{
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00009DB2 File Offset: 0x00007FB2
		public X509CertificateCollection(X509Certificate[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00009DC1 File Offset: 0x00007FC1
		public X509CertificateCollection(X509CertificateCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x17000055 RID: 85
		public X509Certificate this[int index]
		{
			get
			{
				return (X509Certificate)base.InnerList[index];
			}
			set
			{
				base.InnerList[index] = value;
			}
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00009DF2 File Offset: 0x00007FF2
		public int Add(X509Certificate value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			return base.InnerList.Add(value);
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00009E10 File Offset: 0x00008010
		public void AddRange(X509Certificate[] value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			for (int i = 0; i < value.Length; i++)
			{
				base.InnerList.Add(value[i]);
			}
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00009E48 File Offset: 0x00008048
		public void AddRange(X509CertificateCollection value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			for (int i = 0; i < value.InnerList.Count; i++)
			{
				base.InnerList.Add(value[i]);
			}
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00009E8C File Offset: 0x0000808C
		public bool Contains(X509Certificate value)
		{
			return this.IndexOf(value) != -1;
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00009E9B File Offset: 0x0000809B
		public void CopyTo(X509Certificate[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00009EAA File Offset: 0x000080AA
		public new X509CertificateCollection.X509CertificateEnumerator GetEnumerator()
		{
			return new X509CertificateCollection.X509CertificateEnumerator(this);
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00009EB2 File Offset: 0x000080B2
		IEnumerator IEnumerable.GetEnumerator()
		{
			return base.InnerList.GetEnumerator();
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00009EBF File Offset: 0x000080BF
		public override int GetHashCode()
		{
			return base.InnerList.GetHashCode();
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00009ECC File Offset: 0x000080CC
		public int IndexOf(X509Certificate value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			byte[] hash = value.Hash;
			for (int i = 0; i < base.InnerList.Count; i++)
			{
				X509Certificate x509Certificate = (X509Certificate)base.InnerList[i];
				if (this.Compare(x509Certificate.Hash, hash))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00009F28 File Offset: 0x00008128
		public void Insert(int index, X509Certificate value)
		{
			base.InnerList.Insert(index, value);
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00009F37 File Offset: 0x00008137
		public void Remove(X509Certificate value)
		{
			base.InnerList.Remove(value);
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00009F48 File Offset: 0x00008148
		private bool Compare(byte[] array1, byte[] array2)
		{
			if (array1 == null && array2 == null)
			{
				return true;
			}
			if (array1 == null || array2 == null)
			{
				return false;
			}
			if (array1.Length != array2.Length)
			{
				return false;
			}
			for (int i = 0; i < array1.Length; i++)
			{
				if (array1[i] != array2[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x02000020 RID: 32
		public class X509CertificateEnumerator : IEnumerator
		{
			// Token: 0x0600013C RID: 316 RVA: 0x00009F88 File Offset: 0x00008188
			public X509CertificateEnumerator(X509CertificateCollection mappings)
			{
				this.enumerator = ((IEnumerable)mappings).GetEnumerator();
			}

			// Token: 0x17000056 RID: 86
			// (get) Token: 0x0600013D RID: 317 RVA: 0x00009F9C File Offset: 0x0000819C
			public X509Certificate Current
			{
				get
				{
					return (X509Certificate)this.enumerator.Current;
				}
			}

			// Token: 0x17000057 RID: 87
			// (get) Token: 0x0600013E RID: 318 RVA: 0x00009FAE File Offset: 0x000081AE
			object IEnumerator.Current
			{
				get
				{
					return this.enumerator.Current;
				}
			}

			// Token: 0x0600013F RID: 319 RVA: 0x00009FBB File Offset: 0x000081BB
			bool IEnumerator.MoveNext()
			{
				return this.enumerator.MoveNext();
			}

			// Token: 0x06000140 RID: 320 RVA: 0x00009FC8 File Offset: 0x000081C8
			void IEnumerator.Reset()
			{
				this.enumerator.Reset();
			}

			// Token: 0x06000141 RID: 321 RVA: 0x00009FBB File Offset: 0x000081BB
			public bool MoveNext()
			{
				return this.enumerator.MoveNext();
			}

			// Token: 0x06000142 RID: 322 RVA: 0x00009FC8 File Offset: 0x000081C8
			public void Reset()
			{
				this.enumerator.Reset();
			}

			// Token: 0x0400009E RID: 158
			private IEnumerator enumerator;
		}
	}
}

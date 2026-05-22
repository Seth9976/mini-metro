using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Net
{
	// Token: 0x020004B7 RID: 1207
	internal abstract class ProxyChain : IEnumerable<Uri>, IEnumerable, IDisposable
	{
		// Token: 0x06001F28 RID: 7976 RVA: 0x0007C46C File Offset: 0x0007A66C
		protected ProxyChain(Uri destination)
		{
			this.m_Destination = destination;
		}

		// Token: 0x06001F29 RID: 7977 RVA: 0x0007C488 File Offset: 0x0007A688
		public IEnumerator<Uri> GetEnumerator()
		{
			ProxyChain.ProxyEnumerator proxyEnumerator = new ProxyChain.ProxyEnumerator(this);
			if (this.m_MainEnumerator == null)
			{
				this.m_MainEnumerator = proxyEnumerator;
			}
			return proxyEnumerator;
		}

		// Token: 0x06001F2A RID: 7978 RVA: 0x0007C4AC File Offset: 0x0007A6AC
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06001F2B RID: 7979 RVA: 0x0000306C File Offset: 0x0000126C
		public virtual void Dispose()
		{
		}

		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x06001F2C RID: 7980 RVA: 0x0007C4B4 File Offset: 0x0007A6B4
		internal IEnumerator<Uri> Enumerator
		{
			get
			{
				if (this.m_MainEnumerator != null)
				{
					return this.m_MainEnumerator;
				}
				return this.GetEnumerator();
			}
		}

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x06001F2D RID: 7981 RVA: 0x0007C4D8 File Offset: 0x0007A6D8
		internal Uri Destination
		{
			get
			{
				return this.m_Destination;
			}
		}

		// Token: 0x06001F2E RID: 7982 RVA: 0x0000306C File Offset: 0x0000126C
		internal virtual void Abort()
		{
		}

		// Token: 0x06001F2F RID: 7983 RVA: 0x0007C4E0 File Offset: 0x0007A6E0
		internal bool HttpAbort(HttpWebRequest request, WebException webException)
		{
			this.Abort();
			return true;
		}

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x06001F30 RID: 7984 RVA: 0x0007C4E9 File Offset: 0x0007A6E9
		internal HttpAbortDelegate HttpAbortDelegate
		{
			get
			{
				if (this.m_HttpAbortDelegate == null)
				{
					this.m_HttpAbortDelegate = new HttpAbortDelegate(this.HttpAbort);
				}
				return this.m_HttpAbortDelegate;
			}
		}

		// Token: 0x06001F31 RID: 7985
		protected abstract bool GetNextProxy(out Uri proxy);

		// Token: 0x040013E3 RID: 5091
		private List<Uri> m_Cache = new List<Uri>();

		// Token: 0x040013E4 RID: 5092
		private bool m_CacheComplete;

		// Token: 0x040013E5 RID: 5093
		private ProxyChain.ProxyEnumerator m_MainEnumerator;

		// Token: 0x040013E6 RID: 5094
		private Uri m_Destination;

		// Token: 0x040013E7 RID: 5095
		private HttpAbortDelegate m_HttpAbortDelegate;

		// Token: 0x020004B8 RID: 1208
		private class ProxyEnumerator : IEnumerator<Uri>, IDisposable, IEnumerator
		{
			// Token: 0x06001F32 RID: 7986 RVA: 0x0007C50B File Offset: 0x0007A70B
			internal ProxyEnumerator(ProxyChain chain)
			{
				this.m_Chain = chain;
			}

			// Token: 0x17000672 RID: 1650
			// (get) Token: 0x06001F33 RID: 7987 RVA: 0x0007C521 File Offset: 0x0007A721
			public Uri Current
			{
				get
				{
					if (this.m_Finished || this.m_CurrentIndex < 0)
					{
						throw new InvalidOperationException(SR.GetString("Enumeration has either not started or has already finished."));
					}
					return this.m_Chain.m_Cache[this.m_CurrentIndex];
				}
			}

			// Token: 0x17000673 RID: 1651
			// (get) Token: 0x06001F34 RID: 7988 RVA: 0x0007C55A File Offset: 0x0007A75A
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x06001F35 RID: 7989 RVA: 0x0007C564 File Offset: 0x0007A764
			public bool MoveNext()
			{
				if (this.m_Finished)
				{
					return false;
				}
				checked
				{
					this.m_CurrentIndex++;
					if (this.m_Chain.m_Cache.Count > this.m_CurrentIndex)
					{
						return true;
					}
					if (this.m_Chain.m_CacheComplete)
					{
						this.m_Finished = true;
						return false;
					}
					List<Uri> cache = this.m_Chain.m_Cache;
					bool flag2;
					lock (cache)
					{
						if (this.m_Chain.m_Cache.Count > this.m_CurrentIndex)
						{
							flag2 = true;
						}
						else if (this.m_Chain.m_CacheComplete)
						{
							this.m_Finished = true;
							flag2 = false;
						}
						else
						{
							Uri uri;
							while (this.m_Chain.GetNextProxy(out uri))
							{
								if (uri == null)
								{
									if (this.m_TriedDirect)
									{
										continue;
									}
									this.m_TriedDirect = true;
								}
								this.m_Chain.m_Cache.Add(uri);
								return true;
							}
							this.m_Finished = true;
							this.m_Chain.m_CacheComplete = true;
							flag2 = false;
						}
					}
					return flag2;
				}
			}

			// Token: 0x06001F36 RID: 7990 RVA: 0x0007C674 File Offset: 0x0007A874
			public void Reset()
			{
				this.m_Finished = false;
				this.m_CurrentIndex = -1;
			}

			// Token: 0x06001F37 RID: 7991 RVA: 0x0000306C File Offset: 0x0000126C
			public void Dispose()
			{
			}

			// Token: 0x040013E8 RID: 5096
			private ProxyChain m_Chain;

			// Token: 0x040013E9 RID: 5097
			private bool m_Finished;

			// Token: 0x040013EA RID: 5098
			private int m_CurrentIndex = -1;

			// Token: 0x040013EB RID: 5099
			private bool m_TriedDirect;
		}
	}
}

using System;
using System.Collections;

namespace System.Xml.Serialization
{
	// Token: 0x020000FE RID: 254
	internal class TempAssemblyCache
	{
		// Token: 0x1700035D RID: 861
		internal TempAssembly this[string ns, object o]
		{
			get
			{
				return (TempAssembly)this.cache[new TempAssemblyCacheKey(ns, o)];
			}
		}

		// Token: 0x06000D75 RID: 3445 RVA: 0x0003C78C File Offset: 0x0003A98C
		internal void Add(string ns, object o, TempAssembly assembly)
		{
			TempAssemblyCacheKey tempAssemblyCacheKey = new TempAssemblyCacheKey(ns, o);
			lock (this)
			{
				if (this.cache[tempAssemblyCacheKey] != assembly)
				{
					Hashtable hashtable = new Hashtable();
					foreach (object obj in this.cache.Keys)
					{
						hashtable.Add(obj, this.cache[obj]);
					}
					this.cache = hashtable;
					this.cache[tempAssemblyCacheKey] = assembly;
				}
			}
		}

		// Token: 0x040005B9 RID: 1465
		private Hashtable cache = new Hashtable();
	}
}

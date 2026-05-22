using System;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace System.Xml.Serialization
{
	// Token: 0x020000F3 RID: 243
	internal class LocalScope
	{
		// Token: 0x06000D25 RID: 3365 RVA: 0x0003AA45 File Offset: 0x00038C45
		public LocalScope()
		{
			this.locals = new Dictionary<string, LocalBuilder>();
		}

		// Token: 0x06000D26 RID: 3366 RVA: 0x0003AA58 File Offset: 0x00038C58
		public LocalScope(LocalScope parent)
			: this()
		{
			this.parent = parent;
		}

		// Token: 0x06000D27 RID: 3367 RVA: 0x0003AA67 File Offset: 0x00038C67
		public void Add(string key, LocalBuilder value)
		{
			this.locals.Add(key, value);
		}

		// Token: 0x06000D28 RID: 3368 RVA: 0x0003AA76 File Offset: 0x00038C76
		public bool ContainsKey(string key)
		{
			return this.locals.ContainsKey(key) || (this.parent != null && this.parent.ContainsKey(key));
		}

		// Token: 0x06000D29 RID: 3369 RVA: 0x0003AA9E File Offset: 0x00038C9E
		public bool TryGetValue(string key, out LocalBuilder value)
		{
			if (this.locals.TryGetValue(key, out value))
			{
				return true;
			}
			if (this.parent != null)
			{
				return this.parent.TryGetValue(key, out value);
			}
			value = null;
			return false;
		}

		// Token: 0x17000354 RID: 852
		public LocalBuilder this[string key]
		{
			get
			{
				LocalBuilder localBuilder;
				this.TryGetValue(key, out localBuilder);
				return localBuilder;
			}
			set
			{
				this.locals[key] = value;
			}
		}

		// Token: 0x06000D2C RID: 3372 RVA: 0x0003AAF4 File Offset: 0x00038CF4
		public void AddToFreeLocals(Dictionary<Tuple<Type, string>, Queue<LocalBuilder>> freeLocals)
		{
			foreach (KeyValuePair<string, LocalBuilder> keyValuePair in this.locals)
			{
				Tuple<Type, string> tuple = new Tuple<Type, string>(keyValuePair.Value.LocalType, keyValuePair.Key);
				Queue<LocalBuilder> queue;
				if (freeLocals.TryGetValue(tuple, out queue))
				{
					queue.Enqueue(keyValuePair.Value);
				}
				else
				{
					queue = new Queue<LocalBuilder>();
					queue.Enqueue(keyValuePair.Value);
					freeLocals.Add(tuple, queue);
				}
			}
		}

		// Token: 0x04000597 RID: 1431
		public readonly LocalScope parent;

		// Token: 0x04000598 RID: 1432
		private readonly Dictionary<string, LocalBuilder> locals;
	}
}

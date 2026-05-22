using System;
using System.Collections;

namespace System.ComponentModel
{
	// Token: 0x0200035A RID: 858
	internal sealed class WeakHashtable : Hashtable
	{
		// Token: 0x0600160E RID: 5646 RVA: 0x0005B87E File Offset: 0x00059A7E
		internal WeakHashtable()
			: base(WeakHashtable._comparer)
		{
		}

		// Token: 0x0600160F RID: 5647 RVA: 0x0005B88B File Offset: 0x00059A8B
		public override void Clear()
		{
			base.Clear();
		}

		// Token: 0x06001610 RID: 5648 RVA: 0x0005B893 File Offset: 0x00059A93
		public override void Remove(object key)
		{
			base.Remove(key);
		}

		// Token: 0x06001611 RID: 5649 RVA: 0x0005B89C File Offset: 0x00059A9C
		public void SetWeak(object key, object value)
		{
			this.ScavengeKeys();
			this[new WeakHashtable.EqualityWeakReference(key)] = value;
		}

		// Token: 0x06001612 RID: 5650 RVA: 0x0005B8B4 File Offset: 0x00059AB4
		private void ScavengeKeys()
		{
			int count = this.Count;
			if (count == 0)
			{
				return;
			}
			if (this._lastHashCount == 0)
			{
				this._lastHashCount = count;
				return;
			}
			long totalMemory = GC.GetTotalMemory(false);
			if (this._lastGlobalMem == 0L)
			{
				this._lastGlobalMem = totalMemory;
				return;
			}
			float num = (float)(totalMemory - this._lastGlobalMem) / (float)this._lastGlobalMem;
			float num2 = (float)(count - this._lastHashCount) / (float)this._lastHashCount;
			if (num < 0f && num2 >= 0f)
			{
				ArrayList arrayList = null;
				foreach (object obj in this.Keys)
				{
					WeakReference weakReference = obj as WeakReference;
					if (weakReference != null && !weakReference.IsAlive)
					{
						if (arrayList == null)
						{
							arrayList = new ArrayList();
						}
						arrayList.Add(weakReference);
					}
				}
				if (arrayList != null)
				{
					foreach (object obj2 in arrayList)
					{
						this.Remove(obj2);
					}
				}
			}
			this._lastGlobalMem = totalMemory;
			this._lastHashCount = count;
		}

		// Token: 0x04000C9E RID: 3230
		private static IEqualityComparer _comparer = new WeakHashtable.WeakKeyComparer();

		// Token: 0x04000C9F RID: 3231
		private long _lastGlobalMem;

		// Token: 0x04000CA0 RID: 3232
		private int _lastHashCount;

		// Token: 0x0200035B RID: 859
		private class WeakKeyComparer : IEqualityComparer
		{
			// Token: 0x06001614 RID: 5652 RVA: 0x0005BA00 File Offset: 0x00059C00
			bool IEqualityComparer.Equals(object x, object y)
			{
				if (x == null)
				{
					return y == null;
				}
				if (y != null && x.GetHashCode() == y.GetHashCode())
				{
					WeakReference weakReference = x as WeakReference;
					WeakReference weakReference2 = y as WeakReference;
					if (weakReference != null)
					{
						if (!weakReference.IsAlive)
						{
							return false;
						}
						x = weakReference.Target;
					}
					if (weakReference2 != null)
					{
						if (!weakReference2.IsAlive)
						{
							return false;
						}
						y = weakReference2.Target;
					}
					return x == y;
				}
				return false;
			}

			// Token: 0x06001615 RID: 5653 RVA: 0x0005BA64 File Offset: 0x00059C64
			int IEqualityComparer.GetHashCode(object obj)
			{
				return obj.GetHashCode();
			}
		}

		// Token: 0x0200035C RID: 860
		private sealed class EqualityWeakReference : WeakReference
		{
			// Token: 0x06001617 RID: 5655 RVA: 0x0005BA6C File Offset: 0x00059C6C
			internal EqualityWeakReference(object o)
				: base(o)
			{
				this._hashCode = o.GetHashCode();
			}

			// Token: 0x06001618 RID: 5656 RVA: 0x0005BA81 File Offset: 0x00059C81
			public override bool Equals(object o)
			{
				return o != null && o.GetHashCode() == this._hashCode && (o == this || (this.IsAlive && o == this.Target));
			}

			// Token: 0x06001619 RID: 5657 RVA: 0x0005BAB0 File Offset: 0x00059CB0
			public override int GetHashCode()
			{
				return this._hashCode;
			}

			// Token: 0x04000CA1 RID: 3233
			private int _hashCode;
		}
	}
}

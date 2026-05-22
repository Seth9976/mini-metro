using System;
using System.Collections;

namespace System.Net
{
	// Token: 0x020004D8 RID: 1240
	[Serializable]
	internal class PathList
	{
		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x06002014 RID: 8212 RVA: 0x00080F79 File Offset: 0x0007F179
		public int Count
		{
			get
			{
				return this.m_list.Count;
			}
		}

		// Token: 0x06002015 RID: 8213 RVA: 0x00080F88 File Offset: 0x0007F188
		public int GetCookiesCount()
		{
			int num = 0;
			object syncRoot = this.SyncRoot;
			lock (syncRoot)
			{
				foreach (object obj in this.m_list.Values)
				{
					CookieCollection cookieCollection = (CookieCollection)obj;
					num += cookieCollection.Count;
				}
			}
			return num;
		}

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x06002016 RID: 8214 RVA: 0x00081018 File Offset: 0x0007F218
		public ICollection Values
		{
			get
			{
				return this.m_list.Values;
			}
		}

		// Token: 0x170006B0 RID: 1712
		public object this[string s]
		{
			get
			{
				return this.m_list[s];
			}
			set
			{
				object syncRoot = this.SyncRoot;
				lock (syncRoot)
				{
					this.m_list[s] = value;
				}
			}
		}

		// Token: 0x06002019 RID: 8217 RVA: 0x0008107C File Offset: 0x0007F27C
		public IEnumerator GetEnumerator()
		{
			return this.m_list.GetEnumerator();
		}

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x0600201A RID: 8218 RVA: 0x00081089 File Offset: 0x0007F289
		public object SyncRoot
		{
			get
			{
				return this.m_list.SyncRoot;
			}
		}

		// Token: 0x04001490 RID: 5264
		private SortedList m_list = SortedList.Synchronized(new SortedList(PathList.PathListComparer.StaticInstance));

		// Token: 0x020004D9 RID: 1241
		[Serializable]
		private class PathListComparer : IComparer
		{
			// Token: 0x0600201B RID: 8219 RVA: 0x00081098 File Offset: 0x0007F298
			int IComparer.Compare(object ol, object or)
			{
				string text = CookieParser.CheckQuoted((string)ol);
				string text2 = CookieParser.CheckQuoted((string)or);
				int length = text.Length;
				int length2 = text2.Length;
				int num = Math.Min(length, length2);
				for (int i = 0; i < num; i++)
				{
					if (text[i] != text2[i])
					{
						return (int)(text[i] - text2[i]);
					}
				}
				return length2 - length;
			}

			// Token: 0x04001491 RID: 5265
			internal static readonly PathList.PathListComparer StaticInstance = new PathList.PathListComparer();
		}
	}
}

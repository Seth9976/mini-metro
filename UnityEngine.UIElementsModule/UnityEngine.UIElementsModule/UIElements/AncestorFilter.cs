using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000135 RID: 309
	internal class AncestorFilter
	{
		// Token: 0x06000886 RID: 2182 RVA: 0x00027D47 File Offset: 0x00025F47
		private void AddHash(int hash)
		{
			this.m_HashStack.Push(hash);
			this.m_CountingBloomFilter.InsertHash((uint)hash);
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x00027D64 File Offset: 0x00025F64
		public unsafe bool IsCandidate(StyleComplexSelector complexSel)
		{
			int i = 0;
			while (i < 4)
			{
				bool flag = *((ref complexSel.ancestorHashes.hashes.FixedElementField) + (IntPtr)i * 4) == 0;
				bool flag2;
				if (flag)
				{
					flag2 = true;
				}
				else
				{
					bool flag3 = !this.m_CountingBloomFilter.ContainsHash((uint)(*((ref complexSel.ancestorHashes.hashes.FixedElementField) + (IntPtr)i * 4)));
					if (!flag3)
					{
						i++;
						continue;
					}
					flag2 = false;
				}
				return flag2;
			}
			return true;
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x00027DD8 File Offset: 0x00025FD8
		public void PushElement(VisualElement element)
		{
			int count = this.m_HashStack.Count;
			this.AddHash(element.typeName.GetHashCode() * 13);
			bool flag = !string.IsNullOrEmpty(element.name);
			if (flag)
			{
				this.AddHash(element.name.GetHashCode() * 17);
			}
			foreach (string text in element.classList)
			{
				this.AddHash(text.GetHashCode() * 19);
			}
			this.m_HashStack.Push(this.m_HashStack.Count - count);
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x00027E9C File Offset: 0x0002609C
		public void PopElement()
		{
			int i = this.m_HashStack.Peek();
			this.m_HashStack.Pop();
			while (i > 0)
			{
				int num = this.m_HashStack.Peek();
				this.m_CountingBloomFilter.RemoveHash((uint)num);
				this.m_HashStack.Pop();
				i--;
			}
		}

		// Token: 0x040004CE RID: 1230
		private CountingBloomFilter m_CountingBloomFilter;

		// Token: 0x040004CF RID: 1231
		private Stack<int> m_HashStack = new Stack<int>(100);
	}
}

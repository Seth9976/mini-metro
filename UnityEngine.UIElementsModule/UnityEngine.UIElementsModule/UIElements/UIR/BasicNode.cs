using System;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020003C8 RID: 968
	internal class BasicNode<T> : LinkedPoolItem<BasicNode<T>>
	{
		// Token: 0x060019A5 RID: 6565 RVA: 0x0006E218 File Offset: 0x0006C418
		public void InsertFirst(ref BasicNode<T> first)
		{
			bool flag = first == null;
			if (flag)
			{
				first = this;
			}
			else
			{
				this.next = first.next;
				first.next = this;
			}
		}

		// Token: 0x04000D95 RID: 3477
		public BasicNode<T> next;

		// Token: 0x04000D96 RID: 3478
		public T data;
	}
}

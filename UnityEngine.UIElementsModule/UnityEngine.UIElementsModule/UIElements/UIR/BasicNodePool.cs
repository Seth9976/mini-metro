using System;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020003C9 RID: 969
	internal class BasicNodePool<T> : LinkedPool<BasicNode<T>>
	{
		// Token: 0x060019A7 RID: 6567 RVA: 0x0006E253 File Offset: 0x0006C453
		private static void Reset(BasicNode<T> node)
		{
			node.next = null;
			node.data = default(T);
		}

		// Token: 0x060019A8 RID: 6568 RVA: 0x0006E26C File Offset: 0x0006C46C
		private static BasicNode<T> Create()
		{
			return new BasicNode<T>();
		}

		// Token: 0x060019A9 RID: 6569 RVA: 0x0006E283 File Offset: 0x0006C483
		public BasicNodePool()
			: base(new Func<BasicNode<T>>(BasicNodePool<T>.Create), new Action<BasicNode<T>>(BasicNodePool<T>.Reset), 10000)
		{
		}
	}
}

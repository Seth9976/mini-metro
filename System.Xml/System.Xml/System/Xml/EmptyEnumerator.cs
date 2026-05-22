using System;
using System.Collections;

namespace System.Xml
{
	// Token: 0x020000AC RID: 172
	internal sealed class EmptyEnumerator : IEnumerator
	{
		// Token: 0x06000A5D RID: 2653 RVA: 0x00004CFD File Offset: 0x00002EFD
		bool IEnumerator.MoveNext()
		{
			return false;
		}

		// Token: 0x06000A5E RID: 2654 RVA: 0x00003060 File Offset: 0x00001260
		void IEnumerator.Reset()
		{
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000A5F RID: 2655 RVA: 0x00003640 File Offset: 0x00001840
		object IEnumerator.Current
		{
			get
			{
				throw new InvalidOperationException(Res.GetString("Operation is not valid due to the current state of the object."));
			}
		}
	}
}

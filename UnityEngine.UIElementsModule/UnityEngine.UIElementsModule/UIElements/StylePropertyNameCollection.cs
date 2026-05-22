using System;
using System.Collections;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000201 RID: 513
	public struct StylePropertyNameCollection : IEnumerable<StylePropertyName>, IEnumerable
	{
		// Token: 0x06000CC5 RID: 3269 RVA: 0x000346BE File Offset: 0x000328BE
		internal StylePropertyNameCollection(List<StylePropertyName> list)
		{
			this.propertiesList = list;
		}

		// Token: 0x06000CC6 RID: 3270 RVA: 0x000346C8 File Offset: 0x000328C8
		public StylePropertyNameCollection.Enumerator GetEnumerator()
		{
			return new StylePropertyNameCollection.Enumerator(this.propertiesList.GetEnumerator());
		}

		// Token: 0x06000CC7 RID: 3271 RVA: 0x000346EC File Offset: 0x000328EC
		IEnumerator<StylePropertyName> IEnumerable<StylePropertyName>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06000CC8 RID: 3272 RVA: 0x0003470C File Offset: 0x0003290C
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04000662 RID: 1634
		internal List<StylePropertyName> propertiesList;

		// Token: 0x02000202 RID: 514
		public struct Enumerator : IEnumerator<StylePropertyName>, IEnumerator, IDisposable
		{
			// Token: 0x06000CC9 RID: 3273 RVA: 0x00034729 File Offset: 0x00032929
			internal Enumerator(List<StylePropertyName>.Enumerator enumerator)
			{
				this.m_Enumerator = enumerator;
			}

			// Token: 0x06000CCA RID: 3274 RVA: 0x00034733 File Offset: 0x00032933
			public bool MoveNext()
			{
				return this.m_Enumerator.MoveNext();
			}

			// Token: 0x17000296 RID: 662
			// (get) Token: 0x06000CCB RID: 3275 RVA: 0x00034740 File Offset: 0x00032940
			public StylePropertyName Current
			{
				get
				{
					return this.m_Enumerator.Current;
				}
			}

			// Token: 0x17000297 RID: 663
			// (get) Token: 0x06000CCC RID: 3276 RVA: 0x0003474D File Offset: 0x0003294D
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x06000CCD RID: 3277 RVA: 0x00002F4A File Offset: 0x0000114A
			public void Reset()
			{
			}

			// Token: 0x06000CCE RID: 3278 RVA: 0x0003475A File Offset: 0x0003295A
			public void Dispose()
			{
				this.m_Enumerator.Dispose();
			}

			// Token: 0x04000663 RID: 1635
			private List<StylePropertyName>.Enumerator m_Enumerator;
		}
	}
}

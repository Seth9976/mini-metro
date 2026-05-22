using System;
using System.Collections;

namespace System.Xml
{
	// Token: 0x0200008B RID: 139
	internal sealed class XmlChildEnumerator : IEnumerator
	{
		// Token: 0x0600081D RID: 2077 RVA: 0x000262E3 File Offset: 0x000244E3
		internal XmlChildEnumerator(XmlNode container)
		{
			this.container = container;
			this.child = container.FirstChild;
			this.isFirst = true;
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x00026305 File Offset: 0x00024505
		bool IEnumerator.MoveNext()
		{
			return this.MoveNext();
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x00026310 File Offset: 0x00024510
		internal bool MoveNext()
		{
			if (this.isFirst)
			{
				this.child = this.container.FirstChild;
				this.isFirst = false;
			}
			else if (this.child != null)
			{
				this.child = this.child.NextSibling;
			}
			return this.child != null;
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x00026361 File Offset: 0x00024561
		void IEnumerator.Reset()
		{
			this.isFirst = true;
			this.child = this.container.FirstChild;
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000821 RID: 2081 RVA: 0x0002637B File Offset: 0x0002457B
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000822 RID: 2082 RVA: 0x00026383 File Offset: 0x00024583
		internal XmlNode Current
		{
			get
			{
				if (this.isFirst || this.child == null)
				{
					throw new InvalidOperationException(Res.GetString("Operation is not valid due to the current state of the object."));
				}
				return this.child;
			}
		}

		// Token: 0x040003A6 RID: 934
		internal XmlNode container;

		// Token: 0x040003A7 RID: 935
		internal XmlNode child;

		// Token: 0x040003A8 RID: 936
		internal bool isFirst;
	}
}

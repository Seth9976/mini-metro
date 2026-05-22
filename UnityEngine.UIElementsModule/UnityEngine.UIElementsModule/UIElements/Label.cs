using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020000C8 RID: 200
	public class Label : TextElement
	{
		// Token: 0x060005D0 RID: 1488 RVA: 0x0001A94E File Offset: 0x00018B4E
		public Label()
			: this(string.Empty)
		{
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x0001A95D File Offset: 0x00018B5D
		public Label(string text)
		{
			base.AddToClassList(Label.ussClassName);
			this.text = text;
		}

		// Token: 0x0400031A RID: 794
		public new static readonly string ussClassName = "unity-label";

		// Token: 0x020000C9 RID: 201
		public new class UxmlFactory : UxmlFactory<Label, Label.UxmlTraits>
		{
		}

		// Token: 0x020000CA RID: 202
		public new class UxmlTraits : TextElement.UxmlTraits
		{
		}
	}
}

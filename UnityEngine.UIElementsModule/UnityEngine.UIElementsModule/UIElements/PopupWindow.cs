using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020000F5 RID: 245
	public class PopupWindow : TextElement
	{
		// Token: 0x0600071C RID: 1820 RVA: 0x000204C8 File Offset: 0x0001E6C8
		public PopupWindow()
		{
			base.AddToClassList(PopupWindow.ussClassName);
			this.m_ContentContainer = new VisualElement
			{
				name = "unity-content-container"
			};
			this.m_ContentContainer.AddToClassList(PopupWindow.contentUssClassName);
			base.hierarchy.Add(this.m_ContentContainer);
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x0600071D RID: 1821 RVA: 0x00020528 File Offset: 0x0001E728
		public override VisualElement contentContainer
		{
			get
			{
				return this.m_ContentContainer;
			}
		}

		// Token: 0x040003DF RID: 991
		private VisualElement m_ContentContainer;

		// Token: 0x040003E0 RID: 992
		public new static readonly string ussClassName = "unity-popup-window";

		// Token: 0x040003E1 RID: 993
		public static readonly string contentUssClassName = PopupWindow.ussClassName + "__content-container";

		// Token: 0x020000F6 RID: 246
		public new class UxmlFactory : UxmlFactory<PopupWindow, PopupWindow.UxmlTraits>
		{
		}

		// Token: 0x020000F7 RID: 247
		public new class UxmlTraits : TextElement.UxmlTraits
		{
		}
	}
}

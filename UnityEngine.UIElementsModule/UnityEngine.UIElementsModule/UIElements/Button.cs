using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200006D RID: 109
	public class Button : TextElement
	{
		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060003FB RID: 1019 RVA: 0x00012D48 File Offset: 0x00010F48
		// (set) Token: 0x060003FC RID: 1020 RVA: 0x00012D60 File Offset: 0x00010F60
		public Clickable clickable
		{
			get
			{
				return this.m_Clickable;
			}
			set
			{
				bool flag = this.m_Clickable != null && this.m_Clickable.target == this;
				if (flag)
				{
					this.RemoveManipulator(this.m_Clickable);
				}
				this.m_Clickable = value;
				bool flag2 = this.m_Clickable != null;
				if (flag2)
				{
					this.AddManipulator(this.m_Clickable);
				}
			}
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x00012DBD File Offset: 0x00010FBD
		public Button()
			: this(null)
		{
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00012DC8 File Offset: 0x00010FC8
		public Button(Action clickEvent)
		{
			base.AddToClassList(Button.ussClassName);
			this.clickable = new Clickable(clickEvent);
			base.focusable = true;
			base.tabIndex = 0;
			base.RegisterCallback<NavigationSubmitEvent>(new EventCallback<NavigationSubmitEvent>(this.OnNavigationSubmit), TrickleDown.NoTrickleDown);
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x00012E1A File Offset: 0x0001101A
		private void OnNavigationSubmit(NavigationSubmitEvent evt)
		{
			Clickable clickable = this.clickable;
			if (clickable != null)
			{
				clickable.SimulateSingleClick(evt, 100);
			}
			evt.StopPropagation();
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00012E3C File Offset: 0x0001103C
		protected internal override Vector2 DoMeasure(float desiredWidth, VisualElement.MeasureMode widthMode, float desiredHeight, VisualElement.MeasureMode heightMode)
		{
			string text = this.text;
			bool flag = string.IsNullOrEmpty(text);
			if (flag)
			{
				text = Button.NonEmptyString;
			}
			return base.MeasureTextSize(text, desiredWidth, widthMode, desiredHeight, heightMode);
		}

		// Token: 0x040001F9 RID: 505
		public new static readonly string ussClassName = "unity-button";

		// Token: 0x040001FA RID: 506
		private Clickable m_Clickable;

		// Token: 0x040001FB RID: 507
		private static readonly string NonEmptyString = " ";

		// Token: 0x0200006E RID: 110
		public new class UxmlFactory : UxmlFactory<Button, Button.UxmlTraits>
		{
		}

		// Token: 0x0200006F RID: 111
		public new class UxmlTraits : TextElement.UxmlTraits
		{
			// Token: 0x06000403 RID: 1027 RVA: 0x00012E92 File Offset: 0x00011092
			public UxmlTraits()
			{
				base.focusable.defaultValue = true;
			}
		}
	}
}

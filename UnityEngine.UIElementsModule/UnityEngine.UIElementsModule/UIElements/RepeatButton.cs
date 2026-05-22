using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000102 RID: 258
	public class RepeatButton : TextElement
	{
		// Token: 0x1700015E RID: 350
		// (set) Token: 0x0600074F RID: 1871 RVA: 0x000211FC File Offset: 0x0001F3FC
		internal bool acceptClicksIfDisabled
		{
			set
			{
				bool flag = this.m_AcceptClicksIfDisabled == value;
				if (!flag)
				{
					this.m_AcceptClicksIfDisabled = value;
					bool flag2 = this.m_Clickable != null;
					if (flag2)
					{
						this.m_Clickable.acceptClicksIfDisabled = value;
					}
				}
			}
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x0002123A File Offset: 0x0001F43A
		public RepeatButton()
		{
			base.AddToClassList(RepeatButton.ussClassName);
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x00021250 File Offset: 0x0001F450
		public RepeatButton(Action clickEvent, long delay, long interval)
			: this()
		{
			this.SetAction(clickEvent, delay, interval);
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x00021264 File Offset: 0x0001F464
		public void SetAction(Action clickEvent, long delay, long interval)
		{
			this.RemoveManipulator(this.m_Clickable);
			this.m_Clickable = new Clickable(clickEvent, delay, interval);
			this.AddManipulator(this.m_Clickable);
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x0002128F File Offset: 0x0001F48F
		internal void AddAction(Action clickEvent)
		{
			this.m_Clickable.clicked += clickEvent;
		}

		// Token: 0x04000400 RID: 1024
		private Clickable m_Clickable;

		// Token: 0x04000401 RID: 1025
		private bool m_AcceptClicksIfDisabled;

		// Token: 0x04000402 RID: 1026
		public new static readonly string ussClassName = "unity-repeat-button";

		// Token: 0x02000103 RID: 259
		public new class UxmlFactory : UxmlFactory<RepeatButton, RepeatButton.UxmlTraits>
		{
		}

		// Token: 0x02000104 RID: 260
		public new class UxmlTraits : TextElement.UxmlTraits
		{
			// Token: 0x06000756 RID: 1878 RVA: 0x000212B4 File Offset: 0x0001F4B4
			public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
				base.Init(ve, bag, cc);
				RepeatButton repeatButton = (RepeatButton)ve;
				repeatButton.SetAction(null, this.m_Delay.GetValueFromBag(bag, cc), this.m_Interval.GetValueFromBag(bag, cc));
			}

			// Token: 0x04000403 RID: 1027
			private UxmlLongAttributeDescription m_Delay = new UxmlLongAttributeDescription
			{
				name = "delay"
			};

			// Token: 0x04000404 RID: 1028
			private UxmlLongAttributeDescription m_Interval = new UxmlLongAttributeDescription
			{
				name = "interval"
			};
		}
	}
}

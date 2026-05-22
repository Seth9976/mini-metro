using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020000A6 RID: 166
	public class GroupBox : BindableElement, IGroupBox
	{
		// Token: 0x170000D4 RID: 212
		// (set) Token: 0x060004E6 RID: 1254 RVA: 0x0001635C File Offset: 0x0001455C
		public string text
		{
			set
			{
				bool flag = !string.IsNullOrEmpty(value);
				if (flag)
				{
					bool flag2 = this.m_TitleLabel == null;
					if (flag2)
					{
						this.m_TitleLabel = new Label(value);
						this.m_TitleLabel.AddToClassList(GroupBox.labelUssClassName);
						base.Insert(0, this.m_TitleLabel);
					}
					this.m_TitleLabel.text = value;
				}
				else
				{
					bool flag3 = this.m_TitleLabel != null;
					if (flag3)
					{
						this.m_TitleLabel.RemoveFromHierarchy();
						this.m_TitleLabel = null;
					}
				}
			}
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x000163E4 File Offset: 0x000145E4
		public GroupBox()
			: this(null)
		{
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x000163EF File Offset: 0x000145EF
		public GroupBox(string text)
		{
			base.AddToClassList(GroupBox.ussClassName);
			this.text = text;
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x00002F4A File Offset: 0x0000114A
		void IGroupBox.OnOptionAdded(IGroupBoxOption option)
		{
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x00002F4A File Offset: 0x0000114A
		void IGroupBox.OnOptionRemoved(IGroupBoxOption option)
		{
		}

		// Token: 0x0400029D RID: 669
		public static readonly string ussClassName = "unity-group-box";

		// Token: 0x0400029E RID: 670
		public static readonly string labelUssClassName = GroupBox.ussClassName + "__label";

		// Token: 0x0400029F RID: 671
		private Label m_TitleLabel;

		// Token: 0x020000A7 RID: 167
		public new class UxmlFactory : UxmlFactory<GroupBox, GroupBox.UxmlTraits>
		{
		}

		// Token: 0x020000A8 RID: 168
		public new class UxmlTraits : BindableElement.UxmlTraits
		{
			// Token: 0x060004ED RID: 1261 RVA: 0x00016436 File Offset: 0x00014636
			public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
				base.Init(ve, bag, cc);
				((GroupBox)ve).text = this.m_Text.GetValueFromBag(bag, cc);
			}

			// Token: 0x040002A0 RID: 672
			private UxmlStringAttributeDescription m_Text = new UxmlStringAttributeDescription
			{
				name = "text"
			};
		}
	}
}

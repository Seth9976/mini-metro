using System;
using System.Collections.Generic;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.UIElements
{
	// Token: 0x020000F3 RID: 243
	[MovedFrom(true, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
	public class PopupField<T> : BasePopupField<T, T>
	{
		// Token: 0x06000710 RID: 1808 RVA: 0x000201D0 File Offset: 0x0001E3D0
		internal override string GetValueToDisplay()
		{
			bool flag = this.m_FormatSelectedValueCallback != null;
			string text;
			if (flag)
			{
				text = this.m_FormatSelectedValueCallback(this.value);
			}
			else
			{
				bool flag2 = this.value != null;
				if (flag2)
				{
					T value = this.value;
					text = UIElementsUtility.ParseMenuName(value.ToString());
				}
				else
				{
					text = string.Empty;
				}
			}
			return text;
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x00020238 File Offset: 0x0001E438
		internal override string GetListItemToDisplay(T value)
		{
			bool flag = this.m_FormatListItemCallback != null;
			string text;
			if (flag)
			{
				text = this.m_FormatListItemCallback(value);
			}
			else
			{
				text = ((value != null && this.m_Choices.Contains(value)) ? value.ToString() : string.Empty);
			}
			return text;
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000712 RID: 1810 RVA: 0x00020290 File Offset: 0x0001E490
		// (set) Token: 0x06000713 RID: 1811 RVA: 0x000202A8 File Offset: 0x0001E4A8
		public override T value
		{
			get
			{
				return base.value;
			}
			set
			{
				List<T> choices = this.m_Choices;
				this.m_Index = ((choices != null) ? choices.IndexOf(value) : (-1));
				base.value = value;
			}
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x000202CC File Offset: 0x0001E4CC
		public override void SetValueWithoutNotify(T newValue)
		{
			List<T> choices = this.m_Choices;
			this.m_Index = ((choices != null) ? choices.IndexOf(newValue) : (-1));
			base.SetValueWithoutNotify(newValue);
		}

		// Token: 0x17000155 RID: 341
		// (set) Token: 0x06000715 RID: 1813 RVA: 0x000202F0 File Offset: 0x0001E4F0
		public int index
		{
			set
			{
				bool flag = value != this.m_Index;
				if (flag)
				{
					this.m_Index = value;
					bool flag2 = this.m_Index >= 0 && this.m_Index < this.m_Choices.Count;
					if (flag2)
					{
						this.value = this.m_Choices[this.m_Index];
					}
					else
					{
						this.value = default(T);
					}
				}
			}
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x00020364 File Offset: 0x0001E564
		public PopupField(string label = null)
			: base(label)
		{
			base.AddToClassList(PopupField<T>.ussClassName);
			base.labelElement.AddToClassList(PopupField<T>.labelUssClassName);
			base.visualInput.AddToClassList(PopupField<T>.inputUssClassName);
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x000203A4 File Offset: 0x0001E5A4
		internal override void AddMenuItems(IGenericMenu menu)
		{
			bool flag = menu == null;
			if (flag)
			{
				throw new ArgumentNullException("menu");
			}
			bool flag2 = this.m_Choices == null;
			if (!flag2)
			{
				using (List<T>.Enumerator enumerator = this.m_Choices.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						T item = enumerator.Current;
						bool flag3 = EqualityComparer<T>.Default.Equals(item, this.value) && !base.showMixedValue;
						menu.AddItem(this.GetListItemToDisplay(item), flag3, delegate
						{
							this.ChangeValueFromMenu(item);
						});
					}
				}
			}
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x00020474 File Offset: 0x0001E674
		private void ChangeValueFromMenu(T menuItem)
		{
			this.value = menuItem;
		}

		// Token: 0x040003D9 RID: 985
		private int m_Index = -1;

		// Token: 0x040003DA RID: 986
		public new static readonly string ussClassName = "unity-popup-field";

		// Token: 0x040003DB RID: 987
		public new static readonly string labelUssClassName = PopupField<T>.ussClassName + "__label";

		// Token: 0x040003DC RID: 988
		public new static readonly string inputUssClassName = PopupField<T>.ussClassName + "__input";
	}
}

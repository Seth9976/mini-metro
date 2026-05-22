using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000093 RID: 147
	public class DropdownField : PopupField<string>
	{
		// Token: 0x06000484 RID: 1156 RVA: 0x000143F6 File Offset: 0x000125F6
		public DropdownField()
			: this(null)
		{
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x00014401 File Offset: 0x00012601
		public DropdownField(string label)
			: base(label)
		{
		}

		// Token: 0x02000094 RID: 148
		public new class UxmlFactory : UxmlFactory<DropdownField, DropdownField.UxmlTraits>
		{
		}

		// Token: 0x02000095 RID: 149
		public new class UxmlTraits : BaseField<string>.UxmlTraits
		{
			// Token: 0x06000487 RID: 1159 RVA: 0x00014418 File Offset: 0x00012618
			public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
				base.Init(ve, bag, cc);
				DropdownField dropdownField = (DropdownField)ve;
				List<string> list = BaseField<string>.UxmlTraits.ParseChoiceList(this.m_Choices.GetValueFromBag(bag, cc));
				bool flag = list != null;
				if (flag)
				{
					dropdownField.choices = list;
				}
				dropdownField.index = this.m_Index.GetValueFromBag(bag, cc);
			}

			// Token: 0x0400025E RID: 606
			private UxmlIntAttributeDescription m_Index = new UxmlIntAttributeDescription
			{
				name = "index",
				defaultValue = -1
			};

			// Token: 0x0400025F RID: 607
			private UxmlStringAttributeDescription m_Choices = new UxmlStringAttributeDescription
			{
				name = "choices"
			};
		}
	}
}

using System;
using System.Collections.Generic;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.UIElements
{
	// Token: 0x02000049 RID: 73
	[MovedFrom(true, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
	public abstract class BaseCompositeField<TValueType, TField, TFieldValue> : BaseField<TValueType> where TField : TextValueField<TFieldValue>, new()
	{
		// Token: 0x060002B8 RID: 696 RVA: 0x0000C7F4 File Offset: 0x0000A9F4
		private VisualElement GetSpacer()
		{
			VisualElement visualElement = new VisualElement();
			visualElement.AddToClassList(BaseCompositeField<TValueType, TField, TFieldValue>.spacerUssClassName);
			visualElement.visible = false;
			visualElement.focusable = false;
			return visualElement;
		}

		// Token: 0x060002B9 RID: 697
		internal abstract BaseCompositeField<TValueType, TField, TFieldValue>.FieldDescription[] DescribeFields();

		// Token: 0x060002BA RID: 698 RVA: 0x0000C82C File Offset: 0x0000AA2C
		protected BaseCompositeField(string label, int fieldsByLine)
			: base(label, null)
		{
			base.delegatesFocus = false;
			base.visualInput.focusable = false;
			base.AddToClassList(BaseCompositeField<TValueType, TField, TFieldValue>.ussClassName);
			base.labelElement.AddToClassList(BaseCompositeField<TValueType, TField, TFieldValue>.labelUssClassName);
			base.visualInput.AddToClassList(BaseCompositeField<TValueType, TField, TFieldValue>.inputUssClassName);
			this.m_ShouldUpdateDisplay = true;
			this.m_Fields = new List<TField>();
			BaseCompositeField<TValueType, TField, TFieldValue>.FieldDescription[] array = this.DescribeFields();
			int num = 1;
			bool flag = fieldsByLine > 1;
			if (flag)
			{
				num = array.Length / fieldsByLine;
			}
			bool flag2 = false;
			bool flag3 = num > 1;
			if (flag3)
			{
				flag2 = true;
				base.AddToClassList(BaseCompositeField<TValueType, TField, TFieldValue>.multilineVariantUssClassName);
			}
			this.m_PropertyIndex = 0;
			for (int i = 0; i < num; i++)
			{
				VisualElement visualElement = null;
				bool flag4 = flag2;
				if (flag4)
				{
					visualElement = new VisualElement();
					visualElement.AddToClassList(BaseCompositeField<TValueType, TField, TFieldValue>.fieldGroupUssClassName);
				}
				bool flag5 = true;
				for (int j = i * fieldsByLine; j < i * fieldsByLine + fieldsByLine; j++)
				{
					BaseCompositeField<TValueType, TField, TFieldValue>.<>c__DisplayClass24_0 CS$<>8__locals1 = new BaseCompositeField<TValueType, TField, TFieldValue>.<>c__DisplayClass24_0();
					CS$<>8__locals1.<>4__this = this;
					CS$<>8__locals1.desc = array[j];
					BaseCompositeField<TValueType, TField, TFieldValue>.<>c__DisplayClass24_0 CS$<>8__locals2 = CS$<>8__locals1;
					TField tfield = new TField();
					tfield.name = CS$<>8__locals1.desc.ussName;
					CS$<>8__locals2.field = tfield;
					CS$<>8__locals1.field.delegatesFocus = true;
					CS$<>8__locals1.field.AddToClassList(BaseCompositeField<TValueType, TField, TFieldValue>.fieldUssClassName);
					bool flag6 = flag5;
					if (flag6)
					{
						CS$<>8__locals1.field.AddToClassList(BaseCompositeField<TValueType, TField, TFieldValue>.firstFieldVariantUssClassName);
						flag5 = false;
					}
					CS$<>8__locals1.field.label = CS$<>8__locals1.desc.name;
					CS$<>8__locals1.field.onValidateValue += delegate(TFieldValue newValue)
					{
						TValueType value = CS$<>8__locals1.<>4__this.value;
						CS$<>8__locals1.desc.write(ref value, newValue);
						TValueType tvalueType = CS$<>8__locals1.<>4__this.ValidatedValue(value);
						return CS$<>8__locals1.desc.read(tvalueType);
					};
					CS$<>8__locals1.field.RegisterValueChangedCallback(delegate(ChangeEvent<TFieldValue> e)
					{
						TValueType value2 = CS$<>8__locals1.<>4__this.value;
						CS$<>8__locals1.desc.write(ref value2, e.newValue);
						TFieldValue newValue = e.newValue;
						string text = newValue.ToString();
						string text2 = ((TField)((object)e.currentTarget)).text;
						bool flag11 = text != text2 || CS$<>8__locals1.field.CanTryParse(text2);
						if (flag11)
						{
							CS$<>8__locals1.<>4__this.m_ShouldUpdateDisplay = false;
						}
						CS$<>8__locals1.<>4__this.value = value2;
						CS$<>8__locals1.<>4__this.m_ShouldUpdateDisplay = true;
					});
					this.m_Fields.Add(CS$<>8__locals1.field);
					bool flag7 = flag2;
					if (flag7)
					{
						visualElement.Add(CS$<>8__locals1.field);
					}
					else
					{
						base.visualInput.hierarchy.Add(CS$<>8__locals1.field);
					}
				}
				bool flag8 = fieldsByLine < 3;
				if (flag8)
				{
					int num2 = 3 - fieldsByLine;
					for (int k = 0; k < num2; k++)
					{
						bool flag9 = flag2;
						if (flag9)
						{
							visualElement.Add(this.GetSpacer());
						}
						else
						{
							base.visualInput.hierarchy.Add(this.GetSpacer());
						}
					}
				}
				bool flag10 = flag2;
				if (flag10)
				{
					base.visualInput.hierarchy.Add(visualElement);
				}
			}
			this.UpdateDisplay();
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0000CB04 File Offset: 0x0000AD04
		private void UpdateDisplay()
		{
			bool flag = this.m_Fields.Count != 0;
			if (flag)
			{
				int num = 0;
				BaseCompositeField<TValueType, TField, TFieldValue>.FieldDescription[] array = this.DescribeFields();
				foreach (BaseCompositeField<TValueType, TField, TFieldValue>.FieldDescription fieldDescription in array)
				{
					this.m_Fields[num].SetValueWithoutNotify(fieldDescription.read(base.rawValue));
					num++;
				}
			}
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0000CB80 File Offset: 0x0000AD80
		public override void SetValueWithoutNotify(TValueType newValue)
		{
			bool flag = this.m_ForceUpdateDisplay || (this.m_ShouldUpdateDisplay && !EqualityComparer<TValueType>.Default.Equals(base.rawValue, newValue));
			base.SetValueWithoutNotify(newValue);
			bool flag2 = flag;
			if (flag2)
			{
				this.UpdateDisplay();
			}
			this.m_ForceUpdateDisplay = false;
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0000CBD6 File Offset: 0x0000ADD6
		internal override void OnViewDataReady()
		{
			this.m_ForceUpdateDisplay = true;
			base.OnViewDataReady();
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0000CBE8 File Offset: 0x0000ADE8
		protected override void UpdateMixedValueContent()
		{
			foreach (TField tfield in this.m_Fields)
			{
				tfield.showMixedValue = base.showMixedValue;
			}
		}

		// Token: 0x04000108 RID: 264
		private List<TField> m_Fields;

		// Token: 0x04000109 RID: 265
		private bool m_ShouldUpdateDisplay;

		// Token: 0x0400010A RID: 266
		private bool m_ForceUpdateDisplay;

		// Token: 0x0400010B RID: 267
		private int m_PropertyIndex;

		// Token: 0x0400010C RID: 268
		public new static readonly string ussClassName = "unity-composite-field";

		// Token: 0x0400010D RID: 269
		public new static readonly string labelUssClassName = BaseCompositeField<TValueType, TField, TFieldValue>.ussClassName + "__label";

		// Token: 0x0400010E RID: 270
		public new static readonly string inputUssClassName = BaseCompositeField<TValueType, TField, TFieldValue>.ussClassName + "__input";

		// Token: 0x0400010F RID: 271
		public static readonly string spacerUssClassName = BaseCompositeField<TValueType, TField, TFieldValue>.ussClassName + "__field-spacer";

		// Token: 0x04000110 RID: 272
		public static readonly string multilineVariantUssClassName = BaseCompositeField<TValueType, TField, TFieldValue>.ussClassName + "--multi-line";

		// Token: 0x04000111 RID: 273
		public static readonly string fieldGroupUssClassName = BaseCompositeField<TValueType, TField, TFieldValue>.ussClassName + "__field-group";

		// Token: 0x04000112 RID: 274
		public static readonly string fieldUssClassName = BaseCompositeField<TValueType, TField, TFieldValue>.ussClassName + "__field";

		// Token: 0x04000113 RID: 275
		public static readonly string firstFieldVariantUssClassName = BaseCompositeField<TValueType, TField, TFieldValue>.fieldUssClassName + "--first";

		// Token: 0x04000114 RID: 276
		public static readonly string twoLinesVariantUssClassName = BaseCompositeField<TValueType, TField, TFieldValue>.ussClassName + "--two-lines";

		// Token: 0x0200004A RID: 74
		internal struct FieldDescription
		{
			// Token: 0x060002C0 RID: 704 RVA: 0x0000CD03 File Offset: 0x0000AF03
			public FieldDescription(string name, string ussName, Func<TValueType, TFieldValue> read, BaseCompositeField<TValueType, TField, TFieldValue>.FieldDescription.WriteDelegate write)
			{
				this.name = name;
				this.ussName = ussName;
				this.read = read;
				this.write = write;
			}

			// Token: 0x04000115 RID: 277
			internal readonly string name;

			// Token: 0x04000116 RID: 278
			internal readonly string ussName;

			// Token: 0x04000117 RID: 279
			internal readonly Func<TValueType, TFieldValue> read;

			// Token: 0x04000118 RID: 280
			internal readonly BaseCompositeField<TValueType, TField, TFieldValue>.FieldDescription.WriteDelegate write;

			// Token: 0x0200004B RID: 75
			// (Invoke) Token: 0x060002C2 RID: 706
			public delegate void WriteDelegate(ref TValueType val, TFieldValue fieldValue);
		}
	}
}

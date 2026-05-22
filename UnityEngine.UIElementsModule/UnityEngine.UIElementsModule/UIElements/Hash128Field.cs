using System;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.UIElements
{
	// Token: 0x020000A9 RID: 169
	[MovedFrom(true, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
	public class Hash128Field : TextInputBaseField<Hash128>
	{
		// Token: 0x060004EF RID: 1263 RVA: 0x0001647C File Offset: 0x0001467C
		public Hash128Field()
			: this(null, -1)
		{
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x00016488 File Offset: 0x00014688
		public Hash128Field(string label, int maxLength = -1)
			: base(label, maxLength, '\0', new Hash128Field.Hash128Input())
		{
			this.SetValueWithoutNotify(default(Hash128));
			base.AddToClassList(Hash128Field.ussClassName);
			base.labelElement.AddToClassList(Hash128Field.labelUssClassName);
			base.visualInput.AddToClassList(Hash128Field.inputUssClassName);
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060004F1 RID: 1265 RVA: 0x000164E4 File Offset: 0x000146E4
		// (set) Token: 0x060004F2 RID: 1266 RVA: 0x000164FC File Offset: 0x000146FC
		public override Hash128 value
		{
			get
			{
				return base.value;
			}
			set
			{
				base.value = value;
				bool updateTextFromValue = this.m_UpdateTextFromValue;
				if (updateTextFromValue)
				{
					base.text = base.rawValue.ToString();
				}
			}
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x00016538 File Offset: 0x00014738
		internal override void UpdateValueFromText()
		{
			this.m_UpdateTextFromValue = false;
			try
			{
				this.value = this.StringToValue(base.text);
			}
			finally
			{
				this.m_UpdateTextFromValue = true;
			}
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x00016580 File Offset: 0x00014780
		internal override void UpdateTextFromValue()
		{
			base.text = this.ValueToString(base.rawValue);
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x00016598 File Offset: 0x00014798
		public override void SetValueWithoutNotify(Hash128 newValue)
		{
			base.SetValueWithoutNotify(newValue);
			bool updateTextFromValue = this.m_UpdateTextFromValue;
			if (updateTextFromValue)
			{
				base.text = base.rawValue.ToString();
			}
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x000165D8 File Offset: 0x000147D8
		protected override string ValueToString(Hash128 value)
		{
			return value.ToString();
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x000165F8 File Offset: 0x000147F8
		protected override Hash128 StringToValue(string str)
		{
			return Hash128Field.Hash128Input.Parse(str);
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x00016610 File Offset: 0x00014810
		[EventInterest(new Type[] { typeof(BlurEvent) })]
		protected override void ExecuteDefaultAction(EventBase evt)
		{
			base.ExecuteDefaultAction(evt);
			bool flag = evt == null || base.textEdition.isReadOnly;
			if (!flag)
			{
				bool flag2 = evt.eventTypeId == EventBase<BlurEvent>.TypeId();
				if (flag2)
				{
					bool flag3 = string.IsNullOrEmpty(base.text);
					if (flag3)
					{
						this.value = default(Hash128);
					}
					else
					{
						base.textInputBase.UpdateValueFromText();
						base.textInputBase.UpdateTextFromValue();
					}
				}
			}
		}

		// Token: 0x040002A1 RID: 673
		public new static readonly string ussClassName = "unity-hash128-field";

		// Token: 0x040002A2 RID: 674
		public new static readonly string labelUssClassName = Hash128Field.ussClassName + "__label";

		// Token: 0x040002A3 RID: 675
		public new static readonly string inputUssClassName = Hash128Field.ussClassName + "__input";

		// Token: 0x020000AA RID: 170
		public new class UxmlFactory : UxmlFactory<Hash128Field, Hash128Field.UxmlTraits>
		{
		}

		// Token: 0x020000AB RID: 171
		public new class UxmlTraits : TextValueFieldTraits<Hash128, UxmlHash128AttributeDescription>
		{
		}

		// Token: 0x020000AC RID: 172
		private class Hash128Input : TextInputBaseField<Hash128>.TextInputBase
		{
			// Token: 0x060004FC RID: 1276 RVA: 0x000166D3 File Offset: 0x000148D3
			internal Hash128Input()
			{
				base.textEdition.AcceptCharacter = new Func<char, bool>(this.AcceptCharacter);
			}

			// Token: 0x170000D6 RID: 214
			// (get) Token: 0x060004FD RID: 1277 RVA: 0x000166F6 File Offset: 0x000148F6
			protected string allowedCharacters
			{
				get
				{
					return "0123456789abcdefABCDEF";
				}
			}

			// Token: 0x060004FE RID: 1278 RVA: 0x00016700 File Offset: 0x00014900
			internal override bool AcceptCharacter(char c)
			{
				return base.AcceptCharacter(c) && c != '\0' && this.allowedCharacters.IndexOf(c) != -1;
			}

			// Token: 0x060004FF RID: 1279 RVA: 0x00016734 File Offset: 0x00014934
			protected override Hash128 StringToValue(string str)
			{
				return Hash128Field.Hash128Input.Parse(str);
			}

			// Token: 0x06000500 RID: 1280 RVA: 0x0001674C File Offset: 0x0001494C
			internal static Hash128 Parse(string str)
			{
				ulong num;
				bool flag = str.Length == 1 && ulong.TryParse(str, out num);
				Hash128 hash;
				if (flag)
				{
					hash = new Hash128(num, 0UL);
				}
				else
				{
					hash = Hash128.Parse(str);
				}
				return hash;
			}
		}
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace UnityEngine.UIElements
{
	// Token: 0x02000334 RID: 820
	public abstract class UxmlAttributeDescription
	{
		// Token: 0x0600172D RID: 5933 RVA: 0x00062B40 File Offset: 0x00060D40
		protected UxmlAttributeDescription()
		{
			this.use = UxmlAttributeDescription.Use.Optional;
			this.restriction = null;
		}

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x0600172E RID: 5934 RVA: 0x00062B5A File Offset: 0x00060D5A
		// (set) Token: 0x0600172F RID: 5935 RVA: 0x00062B62 File Offset: 0x00060D62
		public string name { get; set; }

		// Token: 0x17000583 RID: 1411
		// (set) Token: 0x06001730 RID: 5936 RVA: 0x00062B6B File Offset: 0x00060D6B
		public IEnumerable<string> obsoleteNames
		{
			set
			{
				this.m_ObsoleteNames = value.ToArray<string>();
			}
		}

		// Token: 0x17000584 RID: 1412
		// (set) Token: 0x06001731 RID: 5937 RVA: 0x00062B7A File Offset: 0x00060D7A
		protected string type
		{
			[CompilerGenerated]
			set
			{
				this.<type>k__BackingField = value;
			}
		}

		// Token: 0x17000585 RID: 1413
		// (set) Token: 0x06001732 RID: 5938 RVA: 0x00062B83 File Offset: 0x00060D83
		protected string typeNamespace
		{
			[CompilerGenerated]
			set
			{
				this.<typeNamespace>k__BackingField = value;
			}
		}

		// Token: 0x17000586 RID: 1414
		// (set) Token: 0x06001733 RID: 5939 RVA: 0x00062B8C File Offset: 0x00060D8C
		public UxmlAttributeDescription.Use use
		{
			[CompilerGenerated]
			set
			{
				this.<use>k__BackingField = value;
			}
		}

		// Token: 0x17000587 RID: 1415
		// (set) Token: 0x06001734 RID: 5940 RVA: 0x00062B95 File Offset: 0x00060D95
		public UxmlTypeRestriction restriction
		{
			[CompilerGenerated]
			set
			{
				this.<restriction>k__BackingField = value;
			}
		}

		// Token: 0x06001735 RID: 5941 RVA: 0x00062BA0 File Offset: 0x00060DA0
		internal bool TryGetValueFromBagAsString(IUxmlAttributes bag, CreationContext cc, out string value)
		{
			bool flag = this.name == null && (this.m_ObsoleteNames == null || this.m_ObsoleteNames.Length == 0);
			bool flag2;
			if (flag)
			{
				Debug.LogError("Attribute description has no name.");
				value = null;
				flag2 = false;
			}
			else
			{
				string text;
				bag.TryGetAttributeValue("name", out text);
				bool flag3 = !string.IsNullOrEmpty(text) && cc.attributeOverrides != null;
				if (flag3)
				{
					for (int i = 0; i < cc.attributeOverrides.Count; i++)
					{
						bool flag4 = cc.attributeOverrides[i].m_ElementName != text;
						if (!flag4)
						{
							bool flag5 = cc.attributeOverrides[i].m_AttributeName != this.name;
							if (flag5)
							{
								bool flag6 = this.m_ObsoleteNames != null;
								if (!flag6)
								{
									goto IL_0147;
								}
								bool flag7 = false;
								for (int j = 0; j < this.m_ObsoleteNames.Length; j++)
								{
									bool flag8 = cc.attributeOverrides[i].m_AttributeName == this.m_ObsoleteNames[j];
									if (flag8)
									{
										flag7 = true;
										break;
									}
								}
								bool flag9 = !flag7;
								if (flag9)
								{
									goto IL_0147;
								}
							}
							value = cc.attributeOverrides[i].m_Value;
							return true;
						}
						IL_0147:;
					}
				}
				bool flag10 = this.name == null;
				if (flag10)
				{
					for (int k = 0; k < this.m_ObsoleteNames.Length; k++)
					{
						bool flag11 = bag.TryGetAttributeValue(this.m_ObsoleteNames[k], out value);
						if (flag11)
						{
							bool flag12 = cc.visualTreeAsset != null;
							if (flag12)
							{
							}
							return true;
						}
					}
					value = null;
					flag2 = false;
				}
				else
				{
					bool flag13 = !bag.TryGetAttributeValue(this.name, out value);
					if (flag13)
					{
						bool flag14 = this.m_ObsoleteNames != null;
						if (flag14)
						{
							for (int l = 0; l < this.m_ObsoleteNames.Length; l++)
							{
								bool flag15 = bag.TryGetAttributeValue(this.m_ObsoleteNames[l], out value);
								if (flag15)
								{
									bool flag16 = cc.visualTreeAsset != null;
									if (flag16)
									{
									}
									return true;
								}
							}
						}
						value = null;
						flag2 = false;
					}
					else
					{
						flag2 = true;
					}
				}
			}
			return flag2;
		}

		// Token: 0x06001736 RID: 5942 RVA: 0x00062E04 File Offset: 0x00061004
		protected bool TryGetValueFromBag<T>(IUxmlAttributes bag, CreationContext cc, Func<string, T, T> converterFunc, T defaultValue, ref T value)
		{
			string text;
			bool flag = this.TryGetValueFromBagAsString(bag, cc, out text);
			bool flag3;
			if (flag)
			{
				bool flag2 = converterFunc != null;
				if (flag2)
				{
					value = converterFunc(text, defaultValue);
				}
				else
				{
					value = defaultValue;
				}
				flag3 = true;
			}
			else
			{
				flag3 = false;
			}
			return flag3;
		}

		// Token: 0x06001737 RID: 5943 RVA: 0x00062E54 File Offset: 0x00061054
		protected T GetValueFromBag<T>(IUxmlAttributes bag, CreationContext cc, Func<string, T, T> converterFunc, T defaultValue)
		{
			bool flag = converterFunc == null;
			if (flag)
			{
				throw new ArgumentNullException("converterFunc");
			}
			string text;
			bool flag2 = this.TryGetValueFromBagAsString(bag, cc, out text);
			T t;
			if (flag2)
			{
				t = converterFunc(text, defaultValue);
			}
			else
			{
				t = defaultValue;
			}
			return t;
		}

		// Token: 0x04000B68 RID: 2920
		private string[] m_ObsoleteNames;

		// Token: 0x02000335 RID: 821
		public enum Use
		{
			// Token: 0x04000B6E RID: 2926
			None,
			// Token: 0x04000B6F RID: 2927
			Optional,
			// Token: 0x04000B70 RID: 2928
			Prohibited,
			// Token: 0x04000B71 RID: 2929
			Required
		}
	}
}

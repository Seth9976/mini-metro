using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x020000F8 RID: 248
	public abstract class AbstractProgressBar : BindableElement, INotifyValueChanged<float>
	{
		// Token: 0x17000157 RID: 343
		// (set) Token: 0x06000721 RID: 1825 RVA: 0x00020569 File Offset: 0x0001E769
		public string title
		{
			set
			{
				this.m_Title.text = value;
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000722 RID: 1826 RVA: 0x00020578 File Offset: 0x0001E778
		// (set) Token: 0x06000723 RID: 1827 RVA: 0x00020580 File Offset: 0x0001E780
		public float lowValue
		{
			get
			{
				return this.m_LowValue;
			}
			set
			{
				this.m_LowValue = value;
				this.SetProgress(this.m_Value);
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000724 RID: 1828 RVA: 0x00020597 File Offset: 0x0001E797
		// (set) Token: 0x06000725 RID: 1829 RVA: 0x0002059F File Offset: 0x0001E79F
		public float highValue
		{
			get
			{
				return this.m_HighValue;
			}
			set
			{
				this.m_HighValue = value;
				this.SetProgress(this.m_Value);
			}
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x000205B8 File Offset: 0x0001E7B8
		public AbstractProgressBar()
		{
			base.AddToClassList(AbstractProgressBar.ussClassName);
			VisualElement visualElement = new VisualElement
			{
				name = AbstractProgressBar.ussClassName
			};
			this.m_Background = new VisualElement();
			this.m_Background.AddToClassList(AbstractProgressBar.backgroundUssClassName);
			visualElement.Add(this.m_Background);
			this.m_Progress = new VisualElement();
			this.m_Progress.AddToClassList(AbstractProgressBar.progressUssClassName);
			this.m_Background.Add(this.m_Progress);
			VisualElement visualElement2 = new VisualElement();
			visualElement2.AddToClassList(AbstractProgressBar.titleContainerUssClassName);
			this.m_Background.Add(visualElement2);
			this.m_Title = new Label();
			this.m_Title.AddToClassList(AbstractProgressBar.titleUssClassName);
			visualElement2.Add(this.m_Title);
			visualElement.AddToClassList(AbstractProgressBar.containerUssClassName);
			base.hierarchy.Add(visualElement);
			base.RegisterCallback<GeometryChangedEvent>(new EventCallback<GeometryChangedEvent>(this.OnGeometryChanged), TrickleDown.NoTrickleDown);
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x000206C5 File Offset: 0x0001E8C5
		private void OnGeometryChanged(GeometryChangedEvent e)
		{
			this.SetProgress(this.value);
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000728 RID: 1832 RVA: 0x000206D8 File Offset: 0x0001E8D8
		// (set) Token: 0x06000729 RID: 1833 RVA: 0x000206F0 File Offset: 0x0001E8F0
		public virtual float value
		{
			get
			{
				return this.m_Value;
			}
			set
			{
				bool flag = !EqualityComparer<float>.Default.Equals(this.m_Value, value);
				if (flag)
				{
					bool flag2 = base.panel != null;
					if (flag2)
					{
						using (ChangeEvent<float> pooled = ChangeEvent<float>.GetPooled(this.m_Value, value))
						{
							pooled.target = this;
							this.SetValueWithoutNotify(value);
							this.SendEvent(pooled);
						}
					}
					else
					{
						this.SetValueWithoutNotify(value);
					}
				}
			}
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x00020778 File Offset: 0x0001E978
		public void SetValueWithoutNotify(float newValue)
		{
			this.m_Value = newValue;
			this.SetProgress(this.value);
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x00020790 File Offset: 0x0001E990
		private void SetProgress(float p)
		{
			bool flag = p < this.lowValue;
			float num;
			if (flag)
			{
				num = this.lowValue;
			}
			else
			{
				bool flag2 = p > this.highValue;
				if (flag2)
				{
					num = this.highValue;
				}
				else
				{
					num = p;
				}
			}
			num = this.CalculateProgressWidth(num);
			bool flag3 = num >= 0f;
			if (flag3)
			{
				this.m_Progress.style.right = num;
			}
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x00020804 File Offset: 0x0001EA04
		private float CalculateProgressWidth(float width)
		{
			bool flag = this.m_Background == null || this.m_Progress == null;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				bool flag2 = float.IsNaN(this.m_Background.layout.width);
				if (flag2)
				{
					num = 0f;
				}
				else
				{
					float num2 = this.m_Background.layout.width - 2f;
					num = num2 - Mathf.Max(num2 * width / this.highValue, 1f);
				}
			}
			return num;
		}

		// Token: 0x040003E2 RID: 994
		public static readonly string ussClassName = "unity-progress-bar";

		// Token: 0x040003E3 RID: 995
		public static readonly string containerUssClassName = AbstractProgressBar.ussClassName + "__container";

		// Token: 0x040003E4 RID: 996
		public static readonly string titleUssClassName = AbstractProgressBar.ussClassName + "__title";

		// Token: 0x040003E5 RID: 997
		public static readonly string titleContainerUssClassName = AbstractProgressBar.ussClassName + "__title-container";

		// Token: 0x040003E6 RID: 998
		public static readonly string progressUssClassName = AbstractProgressBar.ussClassName + "__progress";

		// Token: 0x040003E7 RID: 999
		public static readonly string backgroundUssClassName = AbstractProgressBar.ussClassName + "__background";

		// Token: 0x040003E8 RID: 1000
		private readonly VisualElement m_Background;

		// Token: 0x040003E9 RID: 1001
		private readonly VisualElement m_Progress;

		// Token: 0x040003EA RID: 1002
		private readonly Label m_Title;

		// Token: 0x040003EB RID: 1003
		private float m_LowValue;

		// Token: 0x040003EC RID: 1004
		private float m_HighValue = 100f;

		// Token: 0x040003ED RID: 1005
		private float m_Value;

		// Token: 0x020000F9 RID: 249
		public new class UxmlTraits : BindableElement.UxmlTraits
		{
			// Token: 0x0600072E RID: 1838 RVA: 0x0002090C File Offset: 0x0001EB0C
			public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
				base.Init(ve, bag, cc);
				AbstractProgressBar abstractProgressBar = ve as AbstractProgressBar;
				abstractProgressBar.lowValue = this.m_LowValue.GetValueFromBag(bag, cc);
				abstractProgressBar.highValue = this.m_HighValue.GetValueFromBag(bag, cc);
				string valueFromBag = this.m_Title.GetValueFromBag(bag, cc);
				abstractProgressBar.title = (string.IsNullOrEmpty(valueFromBag) ? string.Empty : valueFromBag);
				abstractProgressBar.value = this.m_Value.GetValueFromBag(bag, cc);
			}

			// Token: 0x040003EE RID: 1006
			private UxmlFloatAttributeDescription m_LowValue = new UxmlFloatAttributeDescription
			{
				name = "low-value",
				defaultValue = 0f
			};

			// Token: 0x040003EF RID: 1007
			private UxmlFloatAttributeDescription m_HighValue = new UxmlFloatAttributeDescription
			{
				name = "high-value",
				defaultValue = 100f
			};

			// Token: 0x040003F0 RID: 1008
			private UxmlFloatAttributeDescription m_Value = new UxmlFloatAttributeDescription
			{
				name = "value",
				defaultValue = 0f
			};

			// Token: 0x040003F1 RID: 1009
			private UxmlStringAttributeDescription m_Title = new UxmlStringAttributeDescription
			{
				name = "title",
				defaultValue = string.Empty
			};
		}
	}
}

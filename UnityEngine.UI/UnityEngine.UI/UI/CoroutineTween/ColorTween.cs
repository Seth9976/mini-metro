using System;
using UnityEngine.Events;

namespace UnityEngine.UI.CoroutineTween
{
	// Token: 0x0200007C RID: 124
	internal struct ColorTween : ITweenValue
	{
		// Token: 0x1700015A RID: 346
		// (set) Token: 0x06000514 RID: 1300 RVA: 0x00016163 File Offset: 0x00014363
		public Color startColor
		{
			set
			{
				this.m_StartColor = value;
			}
		}

		// Token: 0x1700015B RID: 347
		// (set) Token: 0x06000515 RID: 1301 RVA: 0x0001616C File Offset: 0x0001436C
		public Color targetColor
		{
			set
			{
				this.m_TargetColor = value;
			}
		}

		// Token: 0x1700015C RID: 348
		// (set) Token: 0x06000516 RID: 1302 RVA: 0x00016175 File Offset: 0x00014375
		public ColorTween.ColorTweenMode tweenMode
		{
			set
			{
				this.m_TweenMode = value;
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000517 RID: 1303 RVA: 0x0001617E File Offset: 0x0001437E
		// (set) Token: 0x06000518 RID: 1304 RVA: 0x00016186 File Offset: 0x00014386
		public float duration
		{
			get
			{
				return this.m_Duration;
			}
			set
			{
				this.m_Duration = value;
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000519 RID: 1305 RVA: 0x0001618F File Offset: 0x0001438F
		// (set) Token: 0x0600051A RID: 1306 RVA: 0x00016197 File Offset: 0x00014397
		public bool ignoreTimeScale
		{
			get
			{
				return this.m_IgnoreTimeScale;
			}
			set
			{
				this.m_IgnoreTimeScale = value;
			}
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x000161A0 File Offset: 0x000143A0
		public void TweenValue(float floatPercentage)
		{
			if (!this.ValidTarget())
			{
				return;
			}
			Color color = Color.Lerp(this.m_StartColor, this.m_TargetColor, floatPercentage);
			if (this.m_TweenMode == ColorTween.ColorTweenMode.Alpha)
			{
				color.r = this.m_StartColor.r;
				color.g = this.m_StartColor.g;
				color.b = this.m_StartColor.b;
			}
			else if (this.m_TweenMode == ColorTween.ColorTweenMode.RGB)
			{
				color.a = this.m_StartColor.a;
			}
			this.m_Target.Invoke(color);
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x00016231 File Offset: 0x00014431
		public void AddOnChangedCallback(UnityAction<Color> callback)
		{
			if (this.m_Target == null)
			{
				this.m_Target = new ColorTween.ColorTweenCallback();
			}
			this.m_Target.AddListener(callback);
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x00016252 File Offset: 0x00014452
		public bool ValidTarget()
		{
			return this.m_Target != null;
		}

		// Token: 0x04000249 RID: 585
		private ColorTween.ColorTweenCallback m_Target;

		// Token: 0x0400024A RID: 586
		private Color m_StartColor;

		// Token: 0x0400024B RID: 587
		private Color m_TargetColor;

		// Token: 0x0400024C RID: 588
		private ColorTween.ColorTweenMode m_TweenMode;

		// Token: 0x0400024D RID: 589
		private float m_Duration;

		// Token: 0x0400024E RID: 590
		private bool m_IgnoreTimeScale;

		// Token: 0x0200007D RID: 125
		public enum ColorTweenMode
		{
			// Token: 0x04000250 RID: 592
			All,
			// Token: 0x04000251 RID: 593
			RGB,
			// Token: 0x04000252 RID: 594
			Alpha
		}

		// Token: 0x0200007E RID: 126
		public class ColorTweenCallback : UnityEvent<Color>
		{
		}
	}
}

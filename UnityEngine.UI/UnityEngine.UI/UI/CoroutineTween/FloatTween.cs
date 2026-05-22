using System;
using UnityEngine.Events;

namespace UnityEngine.UI.CoroutineTween
{
	// Token: 0x0200007F RID: 127
	internal struct FloatTween : ITweenValue
	{
		// Token: 0x1700015F RID: 351
		// (set) Token: 0x0600051F RID: 1311 RVA: 0x00016265 File Offset: 0x00014465
		public float startValue
		{
			set
			{
				this.m_StartValue = value;
			}
		}

		// Token: 0x17000160 RID: 352
		// (set) Token: 0x06000520 RID: 1312 RVA: 0x0001626E File Offset: 0x0001446E
		public float targetValue
		{
			set
			{
				this.m_TargetValue = value;
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000521 RID: 1313 RVA: 0x00016277 File Offset: 0x00014477
		// (set) Token: 0x06000522 RID: 1314 RVA: 0x0001627F File Offset: 0x0001447F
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

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000523 RID: 1315 RVA: 0x00016288 File Offset: 0x00014488
		// (set) Token: 0x06000524 RID: 1316 RVA: 0x00016290 File Offset: 0x00014490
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

		// Token: 0x06000525 RID: 1317 RVA: 0x0001629C File Offset: 0x0001449C
		public void TweenValue(float floatPercentage)
		{
			if (!this.ValidTarget())
			{
				return;
			}
			float num = Mathf.Lerp(this.m_StartValue, this.m_TargetValue, floatPercentage);
			this.m_Target.Invoke(num);
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x000162D1 File Offset: 0x000144D1
		public void AddOnChangedCallback(UnityAction<float> callback)
		{
			if (this.m_Target == null)
			{
				this.m_Target = new FloatTween.FloatTweenCallback();
			}
			this.m_Target.AddListener(callback);
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x000162F2 File Offset: 0x000144F2
		public bool ValidTarget()
		{
			return this.m_Target != null;
		}

		// Token: 0x04000253 RID: 595
		private FloatTween.FloatTweenCallback m_Target;

		// Token: 0x04000254 RID: 596
		private float m_StartValue;

		// Token: 0x04000255 RID: 597
		private float m_TargetValue;

		// Token: 0x04000256 RID: 598
		private float m_Duration;

		// Token: 0x04000257 RID: 599
		private bool m_IgnoreTimeScale;

		// Token: 0x02000080 RID: 128
		public class FloatTweenCallback : UnityEvent<float>
		{
		}
	}
}

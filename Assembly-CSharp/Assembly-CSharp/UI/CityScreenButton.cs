using System;
using UnityEngine;

namespace UI
{
	// Token: 0x020003A2 RID: 930
	public class CityScreenButton : HitboxButton
	{
		// Token: 0x06002672 RID: 9842 RVA: 0x000EBFA7 File Offset: 0x000EA1A7
		protected CityScreenButton(ButtonContext buttonContext)
			: base(buttonContext)
		{
			base.Hitbox = new Rect(-35f, -390f, 280f, 550f);
		}

		// Token: 0x06002673 RID: 9843 RVA: 0x00003D18 File Offset: 0x00001F18
		public virtual bool HasCity(CityDefinition city)
		{
			return false;
		}

		// Token: 0x06002674 RID: 9844 RVA: 0x00004B87 File Offset: 0x00002D87
		public virtual void SwitchCity()
		{
		}

		// Token: 0x06002675 RID: 9845 RVA: 0x00003D18 File Offset: 0x00001F18
		public virtual bool SelectCity(CityDefinition city)
		{
			return false;
		}

		// Token: 0x17000975 RID: 2421
		// (get) Token: 0x06002676 RID: 9846 RVA: 0x0002987E File Offset: 0x00027A7E
		public virtual CityDefinition City
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000976 RID: 2422
		// (get) Token: 0x06002677 RID: 9847 RVA: 0x00003D18 File Offset: 0x00001F18
		public virtual bool IsAlternate
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000977 RID: 2423
		// (get) Token: 0x06002678 RID: 9848 RVA: 0x00003D18 File Offset: 0x00001F18
		public virtual bool HasAlternate
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002679 RID: 9849 RVA: 0x00004B87 File Offset: 0x00002D87
		public virtual void HandleProfileChanged()
		{
		}

		// Token: 0x0600267A RID: 9850 RVA: 0x00004B87 File Offset: 0x00002D87
		public virtual void HandleLocaleChanged(Locale newLocale)
		{
		}

		// Token: 0x0600267B RID: 9851 RVA: 0x00004B87 File Offset: 0x00002D87
		public virtual void HandleTransitionIn(GameMode mode)
		{
		}

		// Token: 0x0600267C RID: 9852 RVA: 0x00004B87 File Offset: 0x00002D87
		public virtual void HandleTransitionedIn()
		{
		}

		// Token: 0x0600267D RID: 9853 RVA: 0x00004B87 File Offset: 0x00002D87
		public virtual void HandleTransitionOut()
		{
		}

		// Token: 0x17000978 RID: 2424
		// (get) Token: 0x0600267E RID: 9854 RVA: 0x000EBFDC File Offset: 0x000EA1DC
		public float AlphaScale
		{
			get
			{
				float num = 1f;
				if (this.focalDistance >= 0f)
				{
					num = 1f - Mathf.Clamp01(this.focalDistance / 35f);
				}
				return num;
			}
		}

		// Token: 0x0600267F RID: 9855 RVA: 0x000EC018 File Offset: 0x000EA218
		public void Dock(bool tween = true)
		{
			if (tween)
			{
				if (this.dockTween == null)
				{
					this.dockTween = Go.to(this, 0.15f, new GoTweenConfig().floatProp("DockProgress", 1f, false).setEaseType(GoEaseType.CubicInOut));
					this.dockTween.setOnCompleteHandler(new Action<AbstractGoTween>(this.OnDockTweenComplete));
				}
			}
			else
			{
				if (this.dockTween != null)
				{
					this.dockTween.destroy();
					this.dockTween = null;
				}
				this.DockProgress = 1f;
			}
			this.OnDocked();
		}

		// Token: 0x06002680 RID: 9856 RVA: 0x000EC0A1 File Offset: 0x000EA2A1
		private void OnDockTweenComplete(AbstractGoTween tween)
		{
			if (this.dockTween != null)
			{
				this.dockTween.destroy();
				this.dockTween = null;
				this.OnDockCompleted();
			}
		}

		// Token: 0x17000979 RID: 2425
		// (get) Token: 0x06002681 RID: 9857 RVA: 0x000EC0C3 File Offset: 0x000EA2C3
		public bool IsDocked
		{
			get
			{
				return this.dockProgress >= 0.999f;
			}
		}

		// Token: 0x1700097A RID: 2426
		// (get) Token: 0x06002682 RID: 9858 RVA: 0x000EC0D5 File Offset: 0x000EA2D5
		// (set) Token: 0x06002683 RID: 9859 RVA: 0x000EC0DD File Offset: 0x000EA2DD
		public float DockProgress
		{
			get
			{
				return this.dockProgress;
			}
			set
			{
				this.dockProgress = value;
				this.UpdateFocus();
			}
		}

		// Token: 0x1700097B RID: 2427
		// (get) Token: 0x06002684 RID: 9860 RVA: 0x000EC0EC File Offset: 0x000EA2EC
		// (set) Token: 0x06002685 RID: 9861 RVA: 0x000EC0F4 File Offset: 0x000EA2F4
		public bool IsFocus
		{
			get
			{
				return this.isFocus;
			}
			set
			{
				if (this.isFocus == value)
				{
					return;
				}
				this.isFocus = value;
				if (this.isFocus)
				{
					this.UpdateFocus();
					return;
				}
				this.wasFocus = true;
			}
		}

		// Token: 0x1700097C RID: 2428
		// (get) Token: 0x06002686 RID: 9862 RVA: 0x000EC11D File Offset: 0x000EA31D
		// (set) Token: 0x06002687 RID: 9863 RVA: 0x000EC125 File Offset: 0x000EA325
		public bool WasFocus
		{
			get
			{
				return this.wasFocus;
			}
			set
			{
				this.wasFocus = value;
			}
		}

		// Token: 0x1700097D RID: 2429
		// (get) Token: 0x06002688 RID: 9864 RVA: 0x000EC12E File Offset: 0x000EA32E
		// (set) Token: 0x06002689 RID: 9865 RVA: 0x000EC136 File Offset: 0x000EA336
		public float FocalDistance
		{
			get
			{
				return this.focalDistance;
			}
			set
			{
				if (this.focalDistance == value)
				{
					return;
				}
				float num = this.focalDistance;
				this.focalDistance = value;
				if (num == -1f || base.IsEnabled)
				{
					this.UpdateFocus();
				}
			}
		}

		// Token: 0x0600268A RID: 9866 RVA: 0x000EC164 File Offset: 0x000EA364
		protected void UpdateFocus()
		{
			float num = 1f;
			float num2 = 1f;
			if (this.focalDistance >= 0f)
			{
				num = 1f - Mathf.Clamp01(this.focalDistance / 40f);
				num2 = 1f - Mathf.Clamp01(this.focalDistance / 100f);
			}
			if (base.IsEnabled && num < 1f)
			{
				this.dockProgress = num;
				if (num < 0.01f)
				{
					if (this.dockTween != null)
					{
						this.dockTween.destroy();
						this.dockTween = null;
					}
					this.dockProgress = 0f;
					this.wasFocus = false;
				}
			}
			this.OnFocusChanged(num2, this.dockProgress);
		}

		// Token: 0x0600268B RID: 9867 RVA: 0x00004B87 File Offset: 0x00002D87
		protected virtual void OnDocked()
		{
		}

		// Token: 0x0600268C RID: 9868 RVA: 0x00004B87 File Offset: 0x00002D87
		protected virtual void OnDockCompleted()
		{
		}

		// Token: 0x0600268D RID: 9869 RVA: 0x00004B87 File Offset: 0x00002D87
		protected virtual void OnFocusChanged(float focalScale, float dockProgress)
		{
		}

		// Token: 0x040019F5 RID: 6645
		private bool isFocus;

		// Token: 0x040019F6 RID: 6646
		private bool wasFocus;

		// Token: 0x040019F7 RID: 6647
		private float focalDistance = -1f;

		// Token: 0x040019F8 RID: 6648
		private AbstractGoTween dockTween;

		// Token: 0x040019F9 RID: 6649
		private float dockProgress;
	}
}

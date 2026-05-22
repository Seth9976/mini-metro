using System;
using UnityEngine;

namespace UI
{
	// Token: 0x020003E0 RID: 992
	public class SliderCheckbox : Checkbox
	{
		// Token: 0x170009EA RID: 2538
		// (get) Token: 0x060028EE RID: 10478 RVA: 0x000FACFE File Offset: 0x000F8EFE
		// (set) Token: 0x060028EF RID: 10479 RVA: 0x000FAD06 File Offset: 0x000F8F06
		public float CompletionPercentage
		{
			get
			{
				return this.completionPercentage;
			}
			set
			{
				this.completionPercentage = value;
				this.UpdateSpriteValues();
			}
		}

		// Token: 0x060028F0 RID: 10480 RVA: 0x000FAD18 File Offset: 0x000F8F18
		public SliderCheckbox(Theme theme, bool initialState, float width, float radius, CircadianColor offColor, CircadianColor onColor, ButtonContext context = null)
			: base(initialState, context)
		{
			this.onColor = onColor;
			this.offColor = offColor;
			this.theme = theme;
			this.width = width;
			this.radius = radius;
			base.Dimensions = new Rect(-width * 0.5f, -radius, width * 2f, radius * 2f);
			this.CreateButtonGeometry();
			this.HandleThemeChanged(theme);
		}

		// Token: 0x060028F1 RID: 10481 RVA: 0x000FAD88 File Offset: 0x000F8F88
		protected override void HandleCheckedChanged(bool isChecked)
		{
			float num = (float)(isChecked ? 1 : 0);
			Go.killAllTweensWithTarget(this);
			Go.to(this, 0.1f, new GoTweenConfig().floatProp("CompletionPercentage", num, false));
		}

		// Token: 0x060028F2 RID: 10482 RVA: 0x000FADC1 File Offset: 0x000F8FC1
		public override void HandleThemeChanged(Theme theme)
		{
			this.UpdateSpriteValues();
		}

		// Token: 0x060028F3 RID: 10483 RVA: 0x000FADCC File Offset: 0x000F8FCC
		protected override void HandleEnabledChanged(bool isEnabled)
		{
			CircadianColor circadianColor = (isEnabled ? (base.IsChecked ? this.onColor : this.offColor) : this.theme.UiGreyColor);
			this.background.color = circadianColor.GetColor(this.theme);
		}

		// Token: 0x060028F4 RID: 10484 RVA: 0x00004B87 File Offset: 0x00002D87
		public override void HandleOverButtonChanged(Button overButton)
		{
		}

		// Token: 0x060028F5 RID: 10485 RVA: 0x00004B87 File Offset: 0x00002D87
		public override void HandleOverChanged(bool isOver)
		{
		}

		// Token: 0x060028F6 RID: 10486 RVA: 0x000FAE17 File Offset: 0x000F9017
		protected override void HandleClick()
		{
			base.IsChecked = !base.IsChecked;
			base.HandleSignalChange();
			AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(base.IsChecked ? UIEventType.CheckboxChecked : UIEventType.CheckboxUnchecked, this, null, -1f, GameScreen.None, false));
		}

		// Token: 0x060028F7 RID: 10487 RVA: 0x00004B87 File Offset: 0x00002D87
		protected override void HandlePressedChanged(bool isPressed)
		{
		}

		// Token: 0x060028F8 RID: 10488 RVA: 0x000FAE54 File Offset: 0x000F9054
		private void CreateButtonGeometry()
		{
			if (this.background != null)
			{
				this.background.RemoveFromContainer();
			}
			if (this.circle != null)
			{
				this.circle.RemoveFromContainer();
			}
			FPath fpath = new FPath(true);
			fpath.AddPoints(FPath.GenerateArc(Vector2.zero, this.radius, 4.712389f, -3.1415927f, false, 1f));
			fpath.AddPoints(FPath.GenerateArc(Vector2.zero + Vector2.right * this.width, this.radius, 1.5707964f, -3.1415927f, false, 1f));
			FGeo fgeo = fpath.Fill(FFillType.TriangleFanMidpoint, null, true);
			this.background = new FGeoSprite(fgeo, Main.Instance.Scene.MenuGeoPartitionId, 0, null, -1, null);
			FPath fpath2 = new FPath(true);
			fpath2.AddCircle(Vector2.zero + Vector2.right * (this.width * this.completionPercentage), this.radius * 0.8f, 1f);
			FGeo fgeo2 = fpath2.Fill(FFillType.TriangleFanMidpoint, null, true);
			this.circle = new FGeoSprite(fgeo2, Main.Instance.Scene.MenuGeoPartitionId, 0, null, -1, null);
			this.AddChild(this.background);
			this.AddChild(this.circle);
			this.UpdateSpriteValues();
		}

		// Token: 0x060028F9 RID: 10489 RVA: 0x000FAFAC File Offset: 0x000F91AC
		private void UpdateSpriteValues()
		{
			this.background.color = Color.Lerp(this.offColor.GetColor(this.theme), this.onColor.GetColor(this.theme), this.completionPercentage);
			this.circle.color = Constants.WHITE.GetColor(this.theme);
			this.circle.x = this.completionPercentage * this.width;
		}

		// Token: 0x04001C1A RID: 7194
		private FGeoSprite background;

		// Token: 0x04001C1B RID: 7195
		private FGeoSprite circle;

		// Token: 0x04001C1C RID: 7196
		private CircadianColor onColor;

		// Token: 0x04001C1D RID: 7197
		private CircadianColor offColor;

		// Token: 0x04001C1E RID: 7198
		private float width;

		// Token: 0x04001C1F RID: 7199
		private float radius;

		// Token: 0x04001C20 RID: 7200
		private Theme theme;

		// Token: 0x04001C21 RID: 7201
		private float completionPercentage;
	}
}

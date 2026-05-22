using System;
using UnityEngine;

namespace UI
{
	// Token: 0x020003CF RID: 975
	public class ReplayButton : LabelButton
	{
		// Token: 0x06002823 RID: 10275 RVA: 0x000F7D74 File Offset: 0x000F5F74
		public ReplayButton(Theme theme, Icon icon, CircadianColor buttonColor, float anchorX, float anchorY, ButtonContext buttonContext)
			: base(theme, icon, buttonColor, null, anchorX, anchorY, buttonContext, 1)
		{
			this.liveDot = new FInstancedGeoSprite(GeoFactory.Instance.UnitCircle, Main.Instance.Scene.MenuDetailPartitionId, 1, FInstancedGeoShader.Standard);
			this.liveDot.scale = icon.Size * 0.2f;
			this.liveDot.x = base.Dimensions.width * -0.5f + base.Dimensions.height * 0.38f;
			this.liveDot.color = ReplayButton.deadColor;
			this.AddChild(this.liveDot);
		}

		// Token: 0x170009CB RID: 2507
		// (get) Token: 0x06002824 RID: 10276 RVA: 0x000F7E24 File Offset: 0x000F6024
		// (set) Token: 0x06002825 RID: 10277 RVA: 0x000F7E2C File Offset: 0x000F602C
		public bool IsLive
		{
			get
			{
				return this.isLive;
			}
			set
			{
				if (this.isLive == value)
				{
					return;
				}
				this.isLive = value;
				if (this.isLive && this.liveTween == null)
				{
					this.StartLiveTween();
				}
			}
		}

		// Token: 0x06002826 RID: 10278 RVA: 0x000F7E55 File Offset: 0x000F6055
		public void Snap()
		{
			if (!this.isLive && this.liveTween != null)
			{
				this.liveTween.destroy();
				this.liveTween = null;
				this.LiveColor = 0f;
			}
		}

		// Token: 0x170009CC RID: 2508
		// (get) Token: 0x06002827 RID: 10279 RVA: 0x000F7E84 File Offset: 0x000F6084
		// (set) Token: 0x06002828 RID: 10280 RVA: 0x000F7E8C File Offset: 0x000F608C
		public float LiveColor
		{
			get
			{
				return this.liveColor;
			}
			set
			{
				this.liveColor = value;
				float num = ((this.liveColor < 0.5f) ? (this.liveColor / 0.5f) : (1f - (this.liveColor - 0.5f) / 0.5f));
				this.liveDot.color = num * ReplayButton.recordingColor + (1f - num) * ReplayButton.deadColor;
			}
		}

		// Token: 0x06002829 RID: 10281 RVA: 0x000F7F05 File Offset: 0x000F6105
		protected override float GetExtraWidth(Vector2 size)
		{
			return size.y * 0.6f;
		}

		// Token: 0x0600282A RID: 10282 RVA: 0x000F7F14 File Offset: 0x000F6114
		private void StartLiveTween()
		{
			GoTweenFlow goTweenFlow = new GoTweenFlow();
			this.LiveColor = 0f;
			goTweenFlow.insert(0f, new GoTween(this, 1f, new GoTweenConfig().floatProp("LiveColor", 1f, false).setEaseType(GoEaseType.Linear), null));
			goTweenFlow.setOnCompleteHandler(new Action<AbstractGoTween>(this.LoopLiveTween));
			goTweenFlow.play();
			this.liveTween = goTweenFlow;
		}

		// Token: 0x0600282B RID: 10283 RVA: 0x000F7F84 File Offset: 0x000F6184
		private void LoopLiveTween(AbstractGoTween tween)
		{
			if (this.isLive)
			{
				this.StartLiveTween();
				return;
			}
			this.liveTween = null;
		}

		// Token: 0x04001BB6 RID: 7094
		private FInstancedGeoSprite liveDot;

		// Token: 0x04001BB7 RID: 7095
		private float liveColor;

		// Token: 0x04001BB8 RID: 7096
		private bool isLive;

		// Token: 0x04001BB9 RID: 7097
		private AbstractGoTween liveTween;

		// Token: 0x04001BBA RID: 7098
		private static Color deadColor = new Color32(54, 50, 55, byte.MaxValue);

		// Token: 0x04001BBB RID: 7099
		private static Color recordingColor = new Color32(byte.MaxValue, 86, 106, byte.MaxValue);
	}
}

using System;
using UI;
using UnityEngine;

// Token: 0x020001DE RID: 478
public class VCRButton : CircleButton
{
	// Token: 0x06001637 RID: 5687 RVA: 0x00086FAC File Offset: 0x000851AC
	public VCRButton(VCRButtonType type, Theme theme, ButtonContext buttonContext, float scale = 0.9f, int layer = 0, bool applyAudioProfiles = true, bool tweenColor = true)
		: base(theme, buttonContext, layer, -1, false, 1f, true)
	{
		this.type = type;
		this.icon = GeoFactory.Instance.GetVCRIcon(type, 1f, global::UI.Constants.BLACK, -1, layer);
		this.circleContainer.AddChild(this.icon);
		this.circle.RemoveFromContainer();
		this.tweenColor = tweenColor;
		this.UpdateColor(false);
		if (applyAudioProfiles)
		{
			switch (this.type)
			{
			case VCRButtonType.PAUSE:
				base.AudioProfile = UIAudioProfile.Pause;
				break;
			case VCRButtonType.PLAY:
				base.AudioProfile = UIAudioProfile.Play;
				break;
			case VCRButtonType.FAST_FORWARD:
				base.AudioProfile = UIAudioProfile.FastForward;
				break;
			}
		}
		base.scale = scale;
	}

	// Token: 0x17000625 RID: 1573
	// (get) Token: 0x06001638 RID: 5688 RVA: 0x00087062 File Offset: 0x00085262
	public VCRButtonType Type
	{
		get
		{
			return this.type;
		}
	}

	// Token: 0x06001639 RID: 5689 RVA: 0x0008706A File Offset: 0x0008526A
	public override void HandleThemeChanged(Theme theme)
	{
		base.HandleThemeChanged(theme);
		this.UpdateColor(this.tweenColor);
	}

	// Token: 0x0600163A RID: 5690 RVA: 0x0008707F File Offset: 0x0008527F
	protected override void HandleEnabledChanged(bool isEnabled)
	{
		this.UpdateColor(this.tweenColor);
	}

	// Token: 0x0600163B RID: 5691 RVA: 0x0008708D File Offset: 0x0008528D
	protected override bool ContainsPoint(Vector2 point)
	{
		return base.container != null && base.ContainsPoint(point);
	}

	// Token: 0x0600163C RID: 5692 RVA: 0x000870A0 File Offset: 0x000852A0
	private void UpdateColor(bool tween)
	{
		Color32 color = (base.IsEnabled ? global::UI.Constants.BLACK : this.theme.UiGreyColor);
		if (tween)
		{
			if (this.colorTween != null)
			{
				this.colorTween.destroy();
				this.colorTween = null;
			}
			this.colorTween = Go.to(this.icon, CircleButton.TWEEN_DURATION, new GoTweenConfig().color32Prop("color", color, false).setEaseType(GoEaseType.SineInOut).onComplete(new Action<AbstractGoTween>(this.OnColorTweenComplete)));
			return;
		}
		this.icon.color = color;
	}

	// Token: 0x0600163D RID: 5693 RVA: 0x00087135 File Offset: 0x00085335
	private void OnColorTweenComplete(AbstractGoTween tween)
	{
		this.colorTween = null;
	}

	// Token: 0x0600163E RID: 5694 RVA: 0x0008713E File Offset: 0x0008533E
	public override string ToString()
	{
		return string.Format("[VCRButton: Type={0}]", this.type);
	}

	// Token: 0x17000626 RID: 1574
	// (get) Token: 0x0600163F RID: 5695 RVA: 0x00087155 File Offset: 0x00085355
	// (set) Token: 0x06001640 RID: 5696 RVA: 0x0008715D File Offset: 0x0008535D
	public bool IsSuppressingNextEvent { get; set; }

	// Token: 0x06001641 RID: 5697 RVA: 0x00087166 File Offset: 0x00085366
	protected override bool IsEventSuppressed(UIEventType type)
	{
		if (this.IsSuppressingNextEvent)
		{
			this.IsSuppressingNextEvent = false;
			return true;
		}
		return false;
	}

	// Token: 0x04000D3F RID: 3391
	private FInstancedGeoSprite icon;

	// Token: 0x04000D40 RID: 3392
	private VCRButtonType type;

	// Token: 0x04000D41 RID: 3393
	private bool tweenColor;

	// Token: 0x04000D42 RID: 3394
	private GoTween colorTween;
}

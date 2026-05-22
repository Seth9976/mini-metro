using System;
using System.Collections.Generic;
using UI;
using UnityEngine;

// Token: 0x0200032E RID: 814
public class AnchoredMessage : FContainer
{
	// Token: 0x170008A5 RID: 2213
	// (get) Token: 0x06002258 RID: 8792 RVA: 0x000DB65C File Offset: 0x000D985C
	private float LineBreakWidth
	{
		get
		{
			if (!this.shouldLineBreak)
			{
				return -1f;
			}
			if (!Main.IsMobile)
			{
				return Futile.screen.width * 0.2f;
			}
			return Futile.screen.width * 0.3f;
		}
	}

	// Token: 0x170008A6 RID: 2214
	// (get) Token: 0x06002259 RID: 8793 RVA: 0x000DB694 File Offset: 0x000D9894
	// (set) Token: 0x0600225A RID: 8794 RVA: 0x000DB69C File Offset: 0x000D989C
	public float Radius
	{
		get
		{
			return this.radius;
		}
		set
		{
			this.radius = value;
			this.BuildBackground();
		}
	}

	// Token: 0x170008A7 RID: 2215
	// (get) Token: 0x0600225B RID: 8795 RVA: 0x000DB6AB File Offset: 0x000D98AB
	// (set) Token: 0x0600225C RID: 8796 RVA: 0x000DB6B4 File Offset: 0x000D98B4
	public float BounceAmount
	{
		get
		{
			return this.bounceAmount;
		}
		set
		{
			this.bounceAmount = value;
			this.radius = this.desiredRadius * this.bounceAmount;
			this.length = this.desiredLength * this.bounceAmount;
			this.label.scale = this.bounceAmount;
			if (this.icon != null)
			{
				Vector2 vector = Direction.ToVector(this.direction);
				this.icon.SetPosition(vector * this.length);
				this.icon.scale = this.bounceAmount;
			}
			this.BuildBackground();
		}
	}

	// Token: 0x170008A8 RID: 2216
	// (get) Token: 0x0600225D RID: 8797 RVA: 0x000DB741 File Offset: 0x000D9941
	// (set) Token: 0x0600225E RID: 8798 RVA: 0x000DB749 File Offset: 0x000D9949
	public float Length
	{
		get
		{
			return this.length;
		}
		set
		{
			this.length = value;
			this.BuildBackground();
		}
	}

	// Token: 0x170008A9 RID: 2217
	// (get) Token: 0x0600225F RID: 8799 RVA: 0x000DB758 File Offset: 0x000D9958
	private Vector2 IconPosition
	{
		get
		{
			return Direction.ToVector(this.direction) * this.desiredLength;
		}
	}

	// Token: 0x170008AA RID: 2218
	// (get) Token: 0x06002260 RID: 8800 RVA: 0x000DB770 File Offset: 0x000D9970
	public float DesiredLength
	{
		get
		{
			return this.desiredLength;
		}
	}

	// Token: 0x170008AB RID: 2219
	// (get) Token: 0x06002261 RID: 8801 RVA: 0x000DB778 File Offset: 0x000D9978
	public float VisibleLength
	{
		get
		{
			return this.desiredLength + this.desiredRadius * 2f;
		}
	}

	// Token: 0x170008AC RID: 2220
	// (get) Token: 0x06002262 RID: 8802 RVA: 0x000DB78D File Offset: 0x000D998D
	public float DesiredRadius
	{
		get
		{
			return this.desiredRadius;
		}
	}

	// Token: 0x170008AD RID: 2221
	// (get) Token: 0x06002263 RID: 8803 RVA: 0x000DB795 File Offset: 0x000D9995
	public CardinalDirection TextDirection
	{
		get
		{
			return this.direction;
		}
	}

	// Token: 0x06002264 RID: 8804 RVA: 0x000DB7A0 File Offset: 0x000D99A0
	public AnchoredMessage(StringKey stringKey, CardinalDirection direction, float capRadius, Theme theme, int layer, bool isHollow = false, bool noAnchorMargin = false, Icon icon = null, bool shouldLineBreak = true)
	{
		this.direction = direction;
		this.layer = layer;
		this.Radius = 0f;
		this.isHollow = isHollow;
		this.noAnchorMargin = noAnchorMargin;
		this.icon = icon;
		this.stringKey = stringKey;
		this.ConfigureIcon();
		this.shouldLineBreak = shouldLineBreak;
		this.ConfigureLabel(null);
		this.PositionIcon();
		this.desiredRadius = capRadius;
		this.length = this.Radius;
		this.theme = theme;
		this.HandleThemeChanged(theme);
	}

	// Token: 0x06002265 RID: 8805 RVA: 0x000DB847 File Offset: 0x000D9A47
	public void ReduceFontSize()
	{
		this.ConfigureLabel(AnchoredMessage.MessageFontDefault);
		this.PositionIcon();
	}

	// Token: 0x06002266 RID: 8806 RVA: 0x0004C405 File Offset: 0x0004A605
	public void Release()
	{
		base.RemoveFromContainer();
	}

	// Token: 0x06002267 RID: 8807 RVA: 0x000DB85A File Offset: 0x000D9A5A
	public void HideAndRelease()
	{
		this.Hide(0.45f, new Action(this.Release));
	}

	// Token: 0x170008AE RID: 2222
	// (set) Token: 0x06002268 RID: 8808 RVA: 0x000DB874 File Offset: 0x000D9A74
	public IMessageAnchor Anchor
	{
		set
		{
			if (this.anchor == value)
			{
				return;
			}
			if (this.visible && this.anchor != null)
			{
				this.anchor.OnMessageHide();
			}
			this.anchor = value;
			if (this.visible && this.anchor != null)
			{
				this.anchor.OnMessageShow();
			}
		}
	}

	// Token: 0x06002269 RID: 8809 RVA: 0x000DB8C8 File Offset: 0x000D9AC8
	public void Show(Vector2 position, CardinalDirection newDirection = CardinalDirection.NONE, bool isInteractingWithHUD = false)
	{
		if (!this.visible && this.enabled)
		{
			if (newDirection != CardinalDirection.NONE)
			{
				this.direction = newDirection;
				this.ConfigureLabel(null);
				this.PositionIcon();
			}
			base.alpha = 255;
			GoTweenConfig goTweenConfig = this.RadiusGoTweenConfig(this.desiredRadius);
			GoTweenConfig goTweenConfig2 = this.LengthGoTweenConfig(this.desiredLength);
			GoTweenConfig goTweenConfig3 = this.TextFadeGoTweenConfig(255);
			goTweenConfig2.setDelay(0.65f);
			goTweenConfig3.setDelay(1.3f);
			GoTween goTween = new GoTween(this, 0.65f, goTweenConfig, null);
			GoTween goTween2 = new GoTween(this, 0.65f, goTweenConfig2, null);
			GoTween goTween3 = new GoTween(this.label, 0.65f, goTweenConfig3, null);
			goTween2.setOnCompleteHandler(delegate(AbstractGoTween c)
			{
				this.ShowText();
			});
			if (this.icon != null)
			{
				Go.addTween(new GoTween(this.icon, 0.65f, goTweenConfig3, null));
			}
			Go.addTween(goTween);
			Go.addTween(goTween2);
			Go.addTween(goTween3);
			if (isInteractingWithHUD)
			{
				this.unscaledPosition = position;
				this.updatePosition = true;
			}
			else
			{
				base.SetPosition(position);
			}
			AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateEvent(AudioSystem.Instance.DspTime, AudioEventType.TextMessageShown, null, 0.5f, 1f, null, -1f));
			this.visible = true;
			if (this.anchor != null)
			{
				this.anchor.OnMessageShow();
				return;
			}
		}
		else if (!this.enabled)
		{
			this.Hide(0f, null);
		}
	}

	// Token: 0x0600226A RID: 8810 RVA: 0x000DBA38 File Offset: 0x000D9C38
	public void Hide(float duration = 0.45f, Action onCompleteHandler = null)
	{
		if (this.visible)
		{
			if (duration <= 0f)
			{
				base.RemoveFromContainer();
			}
			else
			{
				GoTweenConfig goTweenConfig = this.TextFadeGoTweenConfig(0);
				GoTween goTween = new GoTween(this.label, duration, goTweenConfig, null);
				goTween.setOnCompleteHandler(delegate(AbstractGoTween c)
				{
					this.HideText();
				});
				Go.addTween(goTween);
				if (this.icon != null)
				{
					Go.addTween(new GoTween(this.icon, duration, goTweenConfig, null));
				}
				GoTweenConfig goTweenConfig2 = this.LengthGoTweenConfig(0f);
				GoTweenConfig goTweenConfig3 = this.RadiusGoTweenConfig(0f);
				goTweenConfig2.setDelay(duration);
				goTweenConfig3.setDelay(duration * 2f);
				goTweenConfig3.removeWhenComplete();
				GoTween goTween2 = new GoTween(this, duration, goTweenConfig2, null);
				GoTween goTween3 = new GoTween(this, duration, goTweenConfig3, null);
				Go.addTween(goTween2);
				Go.addTween(goTween3);
				Go.addTween(new GoTween(this, 0.05f, new GoTweenConfig().intProp("alpha", 0, false).setDelay(duration * 3f - 0.1f), null));
				if (onCompleteHandler != null)
				{
					goTween3.setOnCompleteHandler(delegate(AbstractGoTween c)
					{
						onCompleteHandler();
					});
				}
			}
			this.visible = false;
		}
	}

	// Token: 0x0600226B RID: 8811 RVA: 0x000DBB70 File Offset: 0x000D9D70
	public void Pulse()
	{
		if (this.BounceAmount == 1f && this.Length == this.desiredLength)
		{
			Go.killAllTweensWithTarget(this);
			float num = this.BounceAmount;
			GoTweenConfig goTweenConfig = new GoTweenConfig();
			goTweenConfig.floatProp("BounceAmount", this.BounceAmount * 1.2f, false);
			goTweenConfig.setEaseType(GoEaseType.BackOut);
			GoTweenConfig goTweenConfig2 = new GoTweenConfig();
			goTweenConfig2.floatProp("BounceAmount", num, false);
			goTweenConfig2.setEaseType(GoEaseType.ElasticOut);
			GoTweenFlow goTweenFlow = new GoTweenFlow();
			goTweenFlow.insert(0f, new GoTween(this, 0.25f, goTweenConfig, null));
			goTweenFlow.insert(0.25f, new GoTween(this, 0.5f, goTweenConfig2, null));
			goTweenFlow.play();
		}
	}

	// Token: 0x0600226C RID: 8812 RVA: 0x000DBC2C File Offset: 0x000D9E2C
	public void Enable()
	{
		this.enabled = true;
	}

	// Token: 0x0600226D RID: 8813 RVA: 0x000DBC35 File Offset: 0x000D9E35
	public void Disable()
	{
		this.enabled = false;
		this.Hide(0.45f, null);
	}

	// Token: 0x170008AF RID: 2223
	// (get) Token: 0x0600226E RID: 8814 RVA: 0x000DBC4A File Offset: 0x000D9E4A
	public bool IsVisible
	{
		get
		{
			return this.visible;
		}
	}

	// Token: 0x0600226F RID: 8815 RVA: 0x000DBC52 File Offset: 0x000D9E52
	public void Update(Game game)
	{
		if (base.container != null && this.updatePosition)
		{
			base.SetPosition(game.City.CityLayer.GlobalToLocal(this.unscaledPosition));
		}
	}

	// Token: 0x170008B0 RID: 2224
	// (get) Token: 0x06002270 RID: 8816 RVA: 0x000DBC80 File Offset: 0x000D9E80
	public string Text
	{
		get
		{
			return this.label.GetText();
		}
	}

	// Token: 0x170008B1 RID: 2225
	// (get) Token: 0x06002271 RID: 8817 RVA: 0x000DBC8D File Offset: 0x000D9E8D
	public StringId StringId
	{
		get
		{
			return this.label.StringKey.id;
		}
	}

	// Token: 0x06002272 RID: 8818 RVA: 0x000DBCA0 File Offset: 0x000D9EA0
	public void HandleThemeChanged(Theme theme)
	{
		this.theme = theme;
		bool flag = ((theme == null) ? Profile.Instance.IsNightModeOn : theme.IsDark);
		if (this.label != null)
		{
			this.label.HandleThemeChanged(theme);
		}
		if (this.icon != null)
		{
			this.icon.HandleThemeChanged(theme);
		}
		if (this.background != null)
		{
			this.background.color = (flag ? global::UI.Constants.TIP_BACKGROUND_GREY.NightColor : global::UI.Constants.TIP_BACKGROUND_GREY.DayColor);
		}
	}

	// Token: 0x06002273 RID: 8819 RVA: 0x000DBD1E File Offset: 0x000D9F1E
	public override void HandleRemovedFromContainer()
	{
		base.HandleRemovedFromContainer();
		if (this.anchor != null)
		{
			this.anchor.OnMessageHide();
		}
		this.anchor = null;
	}

	// Token: 0x06002274 RID: 8820 RVA: 0x000DBD40 File Offset: 0x000D9F40
	private void ShowText()
	{
		this.AddChild(this.label);
		if (this.icon != null)
		{
			this.AddChild(this.icon);
			this.icon.SetPosition(this.IconPosition);
		}
	}

	// Token: 0x06002275 RID: 8821 RVA: 0x000DBD73 File Offset: 0x000D9F73
	private void HideText()
	{
		this.label.RemoveFromContainer();
		if (this.icon != null)
		{
			this.icon.RemoveFromContainer();
		}
	}

	// Token: 0x06002276 RID: 8822 RVA: 0x000DBD94 File Offset: 0x000D9F94
	private FGeo CreateCapsuleGeometry(float radius, float shapeLength, CardinalDirection direction)
	{
		FPath fpath = new FPath(true);
		Vector2 vector = Direction.ToVector(direction);
		float num = Direction.ToRadians(Direction.Rotate(direction, -2));
		float num2 = radius * 0.6f;
		List<Vector2> list = null;
		List<Vector2> list2 = null;
		if (this.isHollow)
		{
			list = FPath.GenerateArc(Vector2.zero, num2, num, -6.2831855f, false, 1f);
		}
		List<Vector2> list3 = FPath.GenerateArc(Vector2.zero, radius, num + 3.1415927f, -3.1415927f, false, 1f);
		List<Vector2> list4 = FPath.GenerateArc(Vector2.zero, radius, num, -3.1415927f, false, 1f);
		if (this.isHollow)
		{
			fpath.AddPoints(list);
		}
		fpath.AddPoints(list4);
		fpath.AddPoints(list3);
		FGeo fgeo;
		if (this.isHollow)
		{
			fgeo = fpath.Fill(FFillType.HalfColumn, null, false);
		}
		else
		{
			fgeo = fpath.Fill(FFillType.TriangleFanMidpoint, null, false);
		}
		if (shapeLength > radius)
		{
			list2 = FPath.GenerateArc(vector * shapeLength, radius, num, -3.1415927f, false, 1f);
			FPath fpath2 = new FPath(true);
			fpath2.AddPoints(list2);
			list4.Reverse();
			fpath2.AddPoints(list4);
			list4.Reverse();
			fgeo.AddGeo(fpath2.Fill(FFillType.Concave, null, false));
		}
		FPath fpath3 = new FPath(true);
		fpath3.AddPoints(list3);
		if (shapeLength > radius)
		{
			fpath3.AddPoints(list2);
		}
		else
		{
			fpath3.AddPoints(list4);
		}
		fgeo.AddAlphaFringe(fpath3, false);
		if (this.isHollow)
		{
			fpath3 = new FPath(true);
			list.Reverse();
			fpath3.AddPoints(list);
			fgeo.AddAlphaFringe(fpath3, false);
		}
		return fgeo;
	}

	// Token: 0x06002277 RID: 8823 RVA: 0x000DBF3C File Offset: 0x000DA13C
	private void ConfigureIcon()
	{
		if (this.icon == null)
		{
			return;
		}
		if (this.icon.Size <= 0f)
		{
			global::Font font = (Main.IsMobile ? FontDatabase.Helvetica60Bold : FontDatabase.Helvetica45Bold);
			this.iconSize = font.GetFFont(LocaleDatabase.Instance.FallbackLocale).lineHeight;
			this.icon.Size = this.iconSize;
		}
	}

	// Token: 0x06002278 RID: 8824 RVA: 0x000DBFA4 File Offset: 0x000DA1A4
	private void PositionIcon()
	{
		if (this.icon == null)
		{
			return;
		}
		Vector2 vector = Direction.ToVector(this.direction);
		this.icon.SetPosition(vector * this.desiredLength);
		this.icon.rotation = Direction.ToDegrees(this.direction);
		this.icon.alpha = 0;
		if (Direction.Difference(this.direction, CardinalDirection.WEST) <= 1)
		{
			this.icon.rotation += 180f;
		}
	}

	// Token: 0x06002279 RID: 8825 RVA: 0x000DC028 File Offset: 0x000DA228
	private float CalculateDesiredLength()
	{
		float num = 10f + this.label.textRect.width + 10f;
		num += (this.noAnchorMargin ? 0f : this.desiredRadius);
		if (this.icon != null)
		{
			num += this.icon.Size / 2f + 5f;
		}
		return num;
	}

	// Token: 0x0600227A RID: 8826 RVA: 0x000DC098 File Offset: 0x000DA298
	private void ConfigureLabel(global::Font overrideFont = null)
	{
		global::Font font;
		if (overrideFont == null)
		{
			if ((Main.Instance.DeviceTraits & DeviceTraits.Tablet) == DeviceTraits.Tablet)
			{
				font = AnchoredMessage.MessageFontTablet;
			}
			else if ((Main.Instance.DeviceTraits & DeviceTraits.Phone) == DeviceTraits.Phone)
			{
				font = AnchoredMessage.MessageFontPhone;
			}
			else
			{
				font = (FontDatabase.UseBigFonts ? AnchoredMessage.MessageFontBig : AnchoredMessage.MessageFontDefault);
			}
		}
		else
		{
			font = overrideFont;
		}
		this.label = new Label(this.theme, this.stringKey, font, global::UI.Constants.WHITE, TextJustification.Center, this.LineBreakWidth, Main.Instance.Scene.MenuDetailPartitionId, this.layer, null);
		if (this.label.textRect.height > this.desiredRadius * 2f)
		{
			font = AnchoredMessage.MessageFontDefault;
			this.label = new Label(this.theme, this.stringKey, font, global::UI.Constants.WHITE, TextJustification.Center, this.LineBreakWidth, Main.Instance.Scene.MenuDetailPartitionId, this.layer, null);
		}
		Vector2 vector = Direction.ToVector(this.direction);
		this.label.alignToPixel = true;
		if (this.noAnchorMargin)
		{
			this.label.SetPosition(Vector2.zero);
		}
		else
		{
			this.label.SetPosition(vector * this.desiredRadius * 1.5f);
		}
		this.label.rotation = Direction.ToDegrees(this.direction);
		this.label.SetAnchor(0f, 0.5f);
		this.label.alpha = 0;
		if (Direction.Difference(this.direction, CardinalDirection.WEST) <= 1)
		{
			this.label.rotation += 180f;
			this.label.SetAnchor(1f, 0.5f);
		}
		this.desiredLength = this.CalculateDesiredLength();
	}

	// Token: 0x0600227B RID: 8827 RVA: 0x000DC25C File Offset: 0x000DA45C
	private void BuildBackground()
	{
		FGeo fgeo = this.CreateCapsuleGeometry(this.radius, this.length, this.direction);
		if (this.background != null)
		{
			this.background.RemoveFromContainer();
		}
		this.background = new FGeoSprite(fgeo, Main.Instance.Scene.MenuGeoPartitionId, this.layer, null, -1, null);
		this.AddChild(this.background);
		this.HandleThemeChanged(this.theme);
	}

	// Token: 0x0600227C RID: 8828 RVA: 0x000DC2D4 File Offset: 0x000DA4D4
	private GoTweenConfig RadiusGoTweenConfig(float value)
	{
		Go.killAllTweensWithTarget(this);
		GoEaseType goEaseType = ((value < this.Radius) ? GoEaseType.BackIn : GoEaseType.ElasticOut);
		GoTweenConfig goTweenConfig = new GoTweenConfig();
		goTweenConfig.floatProp("Radius", value, false);
		goTweenConfig.setEaseType(goEaseType);
		return goTweenConfig;
	}

	// Token: 0x0600227D RID: 8829 RVA: 0x000DC314 File Offset: 0x000DA514
	private GoTweenConfig LengthGoTweenConfig(float value)
	{
		Go.killAllTweensWithTarget(this);
		GoEaseType goEaseType = ((value < this.Length) ? GoEaseType.BackIn : GoEaseType.ElasticOut);
		GoTweenConfig goTweenConfig = new GoTweenConfig();
		goTweenConfig.floatProp("Length", value, false);
		goTweenConfig.setEaseType(goEaseType);
		return goTweenConfig;
	}

	// Token: 0x0600227E RID: 8830 RVA: 0x000DC352 File Offset: 0x000DA552
	private GoTweenConfig TextFadeGoTweenConfig(int value)
	{
		Go.killAllTweensWithTarget(this.label);
		GoTweenConfig goTweenConfig = new GoTweenConfig();
		goTweenConfig.intProp("alpha", value, false);
		goTweenConfig.setEaseType(GoEaseType.Linear);
		return goTweenConfig;
	}

	// Token: 0x0400174F RID: 5967
	public const float HideQuicklyDuration = 0.3f;

	// Token: 0x04001750 RID: 5968
	private IMessageAnchor anchor;

	// Token: 0x04001751 RID: 5969
	private Label label;

	// Token: 0x04001752 RID: 5970
	private StringKey stringKey;

	// Token: 0x04001753 RID: 5971
	private FGeoSprite background;

	// Token: 0x04001754 RID: 5972
	private bool shouldLineBreak;

	// Token: 0x04001755 RID: 5973
	private bool updatePosition;

	// Token: 0x04001756 RID: 5974
	private Vector2 unscaledPosition;

	// Token: 0x04001757 RID: 5975
	private const float MARGIN = 10f;

	// Token: 0x04001758 RID: 5976
	private float radius;

	// Token: 0x04001759 RID: 5977
	private float bounceAmount = 1f;

	// Token: 0x0400175A RID: 5978
	private float length;

	// Token: 0x0400175B RID: 5979
	private float iconSize;

	// Token: 0x0400175C RID: 5980
	private Theme theme;

	// Token: 0x0400175D RID: 5981
	private float desiredLength;

	// Token: 0x0400175E RID: 5982
	private float desiredRadius = 36f;

	// Token: 0x0400175F RID: 5983
	private CardinalDirection direction;

	// Token: 0x04001760 RID: 5984
	private int layer;

	// Token: 0x04001761 RID: 5985
	private bool isHollow;

	// Token: 0x04001762 RID: 5986
	private bool noAnchorMargin;

	// Token: 0x04001763 RID: 5987
	private Icon icon;

	// Token: 0x04001764 RID: 5988
	private bool visible;

	// Token: 0x04001765 RID: 5989
	private bool enabled = true;

	// Token: 0x04001766 RID: 5990
	private static global::Font MessageFontPhone = FontDatabase.Helvetica28;

	// Token: 0x04001767 RID: 5991
	private static global::Font MessageFontTablet = FontDatabase.Helvetica22;

	// Token: 0x04001768 RID: 5992
	private static global::Font MessageFontDefault = FontDatabase.Helvetica18;

	// Token: 0x04001769 RID: 5993
	private static global::Font MessageFontBig = FontDatabase.Helvetica22;
}

using System;
using Metro;
using UnityEngine;

// Token: 0x020002F8 RID: 760
public class PostFx
{
	// Token: 0x06001FFF RID: 8191 RVA: 0x000D1C38 File Offset: 0x000CFE38
	public PostFx()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		FStage overlayStage = Main.Instance.Scene.OverlayStage;
		bool flag = true;
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		if (commandLineArgs != null)
		{
			for (int i = 0; i < commandLineArgs.Length; i++)
			{
				if (commandLineArgs[i] == "-novignette")
				{
					flag = false;
				}
			}
		}
		if (flag)
		{
			this.vignette = new FSprite("Atlases/vignette", FShader.Multiplicative, Main.Instance.Scene.VignettePartitionId, 1);
			this.vignette.scaleX = (Futile.screen.pixelWidth + 2f) / (this.vignette.localRect.width * Futile.displayScale);
			this.vignette.scaleY = (Futile.screen.pixelHeight + 2f) / (this.vignette.localRect.height * Futile.displayScale);
			this.VignetteStrength = 1f;
			overlayStage.AddChild(this.vignette);
			FShader.Multiplicative.StrengthScale = VignetteConfig.StrengthScale;
		}
		this.flash = new FGeoSprite(GeoFactory.Instance.UnitSquare, Main.Instance.Scene.EffectPartitionId, 0, null, -1, null);
		this.flash.scaleX = (Futile.screen.pixelWidth + 2f) / (2f * Futile.displayScale);
		this.flash.scaleY = (Futile.screen.pixelHeight + 2f) / (2f * Futile.displayScale);
		this.blackout = new FSprite(Futile.whiteElement, Main.Instance.Scene.EffectPartitionId, 1);
		this.blackout.color = new Color32(0, 0, 0, byte.MaxValue);
		this.blackout.scale = 9999999f;
		this.blur = new BlurEffect();
		float realtimeSinceStartup2 = Time.realtimeSinceStartup;
		global::Metro.Debug.Log("PostFx: Initialised in {0}s.", new object[] { realtimeSinceStartup2 - realtimeSinceStartup });
	}

	// Token: 0x170007E8 RID: 2024
	// (get) Token: 0x06002000 RID: 8192 RVA: 0x000D1E57 File Offset: 0x000D0057
	// (set) Token: 0x06002001 RID: 8193 RVA: 0x000D1E6D File Offset: 0x000D006D
	public float VignetteStrength
	{
		get
		{
			if (this.vignette != null)
			{
				return this.vignetteStrength;
			}
			return 0f;
		}
		set
		{
			if (this.vignette != null)
			{
				if (this.vignetteStrength == value)
				{
					return;
				}
				this.vignetteStrength = value;
				this.vignette.alpha = Mathf.CeilToInt(VignetteConfig.GetStrength(this.vignetteStrength) * 255f);
			}
		}
	}

	// Token: 0x170007E9 RID: 2025
	// (get) Token: 0x06002002 RID: 8194 RVA: 0x000D1EA9 File Offset: 0x000D00A9
	// (set) Token: 0x06002003 RID: 8195 RVA: 0x000D1EBC File Offset: 0x000D00BC
	public bool Blackout
	{
		get
		{
			return this.blackout.container != null;
		}
		set
		{
			if (this.Blackout == value)
			{
				return;
			}
			if (value)
			{
				Main.Instance.Scene.OverlayStage.AddChild(this.blackout);
				this.blackout.alpha = 255;
				return;
			}
			this.blackout.RemoveFromContainer();
		}
	}

	// Token: 0x06002004 RID: 8196 RVA: 0x000D1F0C File Offset: 0x000D010C
	public void FadeOutBlackout(float fadeDuration)
	{
		if (this.blackout.container != null)
		{
			Go.to(this.blackout, fadeDuration, new GoTweenConfig().intProp("alpha", 0, false).setEaseType(GoEaseType.QuadOut)).setOnCompleteHandler(new Action<AbstractGoTween>(this.HideBlackout));
		}
	}

	// Token: 0x06002005 RID: 8197 RVA: 0x000D1F5A File Offset: 0x000D015A
	public void ConfigureVignette(float strength, float tweenDuration = 1f, float delay = 0f)
	{
		if (tweenDuration <= 0f)
		{
			this.VignetteStrength = strength;
			return;
		}
		Go.to(this, tweenDuration, new GoTweenConfig().floatProp("VignetteStrength", strength, false).setEaseType(GoEaseType.QuadInOut).setDelay(delay));
	}

	// Token: 0x06002006 RID: 8198 RVA: 0x000D1F94 File Offset: 0x000D0194
	public void ConfigureBlur(float strength, PostFx.MaskState maskState, float levelsStrength = 1f, float tweenDuration = 1f, float delay = 0f)
	{
		float num = this.blur.MaskStrength;
		if (maskState == PostFx.MaskState.ENABLE)
		{
			num = 1f;
		}
		else if (maskState == PostFx.MaskState.DISABLE)
		{
			num = 0f;
		}
		for (int i = 0; i < 2; i++)
		{
			if (this.blurTweens[i] != null)
			{
				this.blurTweens[i].destroy();
				this.blurTweens[i] = null;
			}
		}
		if (tweenDuration <= 0f)
		{
			this.blur.Strength = strength;
			this.blur.LevelsStrength = levelsStrength;
			this.blur.MaskStrength = num;
			return;
		}
		this.blurTweens[0] = Go.to(this.blur, tweenDuration, new GoTweenConfig().floatProp("Strength", strength, false).floatProp("LevelsStrength", levelsStrength, false).setEaseType(GoEaseType.QuadInOut)
			.setDelay(delay));
		this.blurTweens[1] = Go.to(this.blur, tweenDuration * 0.3f, new GoTweenConfig().floatProp("MaskStrength", num, false).setEaseType(GoEaseType.QuadInOut).setDelay(delay));
	}

	// Token: 0x170007EA RID: 2026
	// (get) Token: 0x06002007 RID: 8199 RVA: 0x000D2094 File Offset: 0x000D0294
	public float BlurLevelsStrength
	{
		get
		{
			if (this.blur == null)
			{
				return 0f;
			}
			return this.blur.LevelsStrength;
		}
	}

	// Token: 0x170007EB RID: 2027
	// (set) Token: 0x06002008 RID: 8200 RVA: 0x000D20AF File Offset: 0x000D02AF
	public float BlurMaskStrength
	{
		set
		{
			if (this.blur != null)
			{
				if (this.blurTweens[1] != null)
				{
					this.blurTweens[1].destroy();
					this.blurTweens[1] = null;
				}
				this.blur.MaskStrength = value;
			}
		}
	}

	// Token: 0x06002009 RID: 8201 RVA: 0x000D20E8 File Offset: 0x000D02E8
	public void DoFlash()
	{
		this.flash.isVisible = true;
		this.flash.alpha = 255;
		Main.Instance.Scene.OverlayStage.AddChild(this.flash);
		Go.to(this.flash, 2f, new GoTweenConfig().intProp("alpha", 0, false).setDelay(0.25f).setEaseType(GoEaseType.QuadOut)).setOnCompleteHandler(new Action<AbstractGoTween>(this.HideFlash));
	}

	// Token: 0x0600200A RID: 8202 RVA: 0x000D2170 File Offset: 0x000D0370
	public void HandleResolutionChanged(int width, int height)
	{
		if (this.vignette != null)
		{
			this.vignette.scaleX = ((float)width + 2f) / (this.vignette.localRect.width * Futile.displayScale);
			this.vignette.scaleY = ((float)height + 2f) / (this.vignette.localRect.height * Futile.displayScale);
		}
		this.flash.scaleX = ((float)width + 2f) / (2f * Futile.displayScale);
		this.flash.scaleY = ((float)height + 2f) / (2f * Futile.displayScale);
	}

	// Token: 0x0600200B RID: 8203 RVA: 0x000D221D File Offset: 0x000D041D
	public void HandleThemeChanged(Theme theme, bool tween = true)
	{
		if (!this.hasSetTheme)
		{
			this.hasSetTheme = true;
			tween = false;
		}
		if (this.blur != null)
		{
			this.blur.HandleThemeChanged(theme, tween);
		}
		FShader.Multiplicative.StrengthScale = VignetteConfig.StrengthScale;
	}

	// Token: 0x170007EC RID: 2028
	// (get) Token: 0x0600200C RID: 8204 RVA: 0x000D2255 File Offset: 0x000D0455
	// (set) Token: 0x0600200D RID: 8205 RVA: 0x000D2260 File Offset: 0x000D0460
	public bool IsVisible
	{
		get
		{
			return this.isVisible;
		}
		set
		{
			if (this.isVisible == value)
			{
				return;
			}
			this.isVisible = value;
			if (!value)
			{
				if (this.vignette != null)
				{
					this.vignette.RemoveFromContainer();
					return;
				}
			}
			else
			{
				FStage overlayStage = Main.Instance.Scene.OverlayStage;
				if (this.vignette != null)
				{
					overlayStage.AddChild(this.vignette);
				}
			}
		}
	}

	// Token: 0x0600200E RID: 8206 RVA: 0x000D22B9 File Offset: 0x000D04B9
	private void HideFlash(AbstractGoTween tween)
	{
		Main.Instance.Scene.OverlayStage.RemoveChild(this.flash);
	}

	// Token: 0x0600200F RID: 8207 RVA: 0x000D22D5 File Offset: 0x000D04D5
	private void HideBlackout(AbstractGoTween tween)
	{
		this.Blackout = false;
	}

	// Token: 0x04001596 RID: 5526
	private bool isVisible = true;

	// Token: 0x04001597 RID: 5527
	private FSprite vignette;

	// Token: 0x04001598 RID: 5528
	private FGeoSprite flash;

	// Token: 0x04001599 RID: 5529
	private float vignetteStrength = -1f;

	// Token: 0x0400159A RID: 5530
	private BlurEffect blur;

	// Token: 0x0400159B RID: 5531
	private AbstractGoTween[] blurTweens = new AbstractGoTween[2];

	// Token: 0x0400159C RID: 5532
	private FSprite blackout;

	// Token: 0x0400159D RID: 5533
	private bool hasSetTheme;

	// Token: 0x020002F9 RID: 761
	public enum MaskState
	{
		// Token: 0x0400159F RID: 5535
		ENABLE,
		// Token: 0x040015A0 RID: 5536
		DISABLE,
		// Token: 0x040015A1 RID: 5537
		RETAIN
	}
}

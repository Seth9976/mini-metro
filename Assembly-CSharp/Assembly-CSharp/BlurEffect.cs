using System;
using Metro;
using UnityEngine;

// Token: 0x020002F6 RID: 758
public class BlurEffect : FPostEffect
{
	// Token: 0x06001FF0 RID: 8176 RVA: 0x000D15E8 File Offset: 0x000CF7E8
	public BlurEffect()
	{
		this.maskTexture = Resources.Load("Atlases/mask", typeof(Texture)) as Texture2D;
		bool flag = true;
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		if (commandLineArgs != null)
		{
			for (int i = 0; i < commandLineArgs.Length; i++)
			{
				if (commandLineArgs[i] == "-noblur")
				{
					flag = false;
					break;
				}
			}
		}
		Shader shader = null;
		if (flag && (Profile.Instance.FxSupport == FxSupport.Unknown || Profile.Instance.FxSupport == FxSupport.Supported))
		{
			string text = "Blur";
			this.tapCount = 5;
			shader = Shader.Find(text);
		}
		if (shader != null && shader.isSupported)
		{
			this.technique = BlurEffect.Technique.BlurAndLevels;
			this.blurMaterial = new Material(shader);
			this.blurMaterial.SetTexture("_Mask", this.maskTexture);
		}
		else
		{
			this.technique = BlurEffect.Technique.Levels;
			this.blurMaterial = new Material(Shader.Find("Levels"));
		}
		this.blurSize = Vector2.zero;
		this.LevelsStrength = 1f;
	}

	// Token: 0x170007E1 RID: 2017
	// (get) Token: 0x06001FF1 RID: 8177 RVA: 0x000D16E4 File Offset: 0x000CF8E4
	public override bool UsesRenderTarget
	{
		get
		{
			return this.technique == BlurEffect.Technique.BlurAndLevels;
		}
	}

	// Token: 0x170007E2 RID: 2018
	// (get) Token: 0x06001FF2 RID: 8178 RVA: 0x000D16EF File Offset: 0x000CF8EF
	// (set) Token: 0x06001FF3 RID: 8179 RVA: 0x000D16F8 File Offset: 0x000CF8F8
	public float Strength
	{
		get
		{
			return this.strength;
		}
		set
		{
			if (this.strength == value)
			{
				return;
			}
			if (this.strength <= 0f && value > 0f)
			{
				Futile.instance.postEffect = this;
				if (Profile.Instance.FxSupport == FxSupport.Unknown)
				{
					global::Metro.Debug.Log("BlurEffect: Testing support!");
					Profile.Instance.FxSupport = FxSupport.Testing;
				}
			}
			else if (this.strength > 0f && value <= 0f)
			{
				Futile.instance.postEffect = null;
			}
			this.strength = value;
		}
	}

	// Token: 0x170007E3 RID: 2019
	// (get) Token: 0x06001FF4 RID: 8180 RVA: 0x000D1779 File Offset: 0x000CF979
	// (set) Token: 0x06001FF5 RID: 8181 RVA: 0x000D1781 File Offset: 0x000CF981
	public float MaskStrength
	{
		get
		{
			return this.maskStrength;
		}
		set
		{
			this.maskStrength = value;
		}
	}

	// Token: 0x06001FF6 RID: 8182 RVA: 0x000D178C File Offset: 0x000CF98C
	public override void Render(RenderTexture source, RenderTexture destination)
	{
		if (this.technique == BlurEffect.Technique.BlurAndLevels)
		{
			Vector2 vector = new Vector2(1024f, 1024f);
			if (source.width > source.height)
			{
				vector.y = (float)source.height / (float)source.width * vector.x;
			}
			else if (source.height < source.width)
			{
				vector.x = (float)source.width / (float)source.height * vector.y;
			}
			if (this.blurSize.x != vector.x || this.blurSize.y != vector.y)
			{
				if (this.tapCount == 5)
				{
					float[] array = new float[] { 1.3846154f, 3.2307692f };
					for (int i = 0; i < 2; i++)
					{
						this.blurMaterial.SetFloat(string.Format("_OffsetX{0}", i + 1), array[i] / vector.x);
						this.blurMaterial.SetFloat(string.Format("_OffsetY{0}", i + 1), array[i] / vector.y);
					}
				}
				else if (this.tapCount == 3)
				{
					float num = 1.2857143f;
					this.blurMaterial.SetFloat("_OffsetX", num / vector.x);
					this.blurMaterial.SetFloat("_OffsetY", num / vector.y);
				}
				this.blurSize = vector;
			}
			this.blurMaterial.SetTexture("_Original", source);
			this.blurMaterial.SetFloat("_Strength", this.strength);
			this.blurMaterial.SetFloat("_MaskWeight", this.maskStrength);
			this.blurMaterial.SetFloat("_LevelsRange", this.LevelsRange);
			this.blurMaterial.SetFloat("_LevelsOffset", this.LevelsOffset);
			int num2;
			if (this.tapCount == 3)
			{
				num2 = 2;
			}
			else
			{
				num2 = Mathf.Clamp(source.width / 512, 1, 4);
			}
			RenderTexture temporary = RenderTexture.GetTemporary((int)vector.x, (int)vector.y);
			RenderTexture temporary2 = RenderTexture.GetTemporary((int)vector.x, (int)vector.y);
			if (temporary == null || temporary2 == null)
			{
				global::UnityEngine.Debug.Log("Warning! Unable to allocate ping or pong texture for blur.");
				this.RenderFallback();
				return;
			}
			Graphics.Blit(source, temporary);
			for (int j = 0; j < num2; j++)
			{
				if (j < num2 - 1)
				{
					Graphics.Blit(temporary, temporary2, this.blurMaterial, 0);
					Graphics.Blit(temporary2, temporary, this.blurMaterial, 1);
				}
				else
				{
					Graphics.Blit(temporary, temporary2, this.blurMaterial, 0);
					Graphics.Blit(temporary2, destination, this.blurMaterial, 2);
				}
			}
			RenderTexture.ReleaseTemporary(temporary);
			if (temporary2 != null)
			{
				RenderTexture.ReleaseTemporary(temporary2);
				return;
			}
		}
		else
		{
			this.RenderFallback();
		}
	}

	// Token: 0x06001FF7 RID: 8183 RVA: 0x000D1A50 File Offset: 0x000CFC50
	private void RenderFallback()
	{
		Texture texture = ((this.MaskStrength > 0f) ? this.maskTexture : Futile.whiteElement.atlas.texture);
		this.blurMaterial.SetColor("_MaskStrength", new Color(1f, 1f, 1f, this.MaskStrength));
		this.blurMaterial.SetColor("_LevelsColor", new Color(this.LevelsOffset * this.Strength, this.LevelsOffset * this.Strength, this.LevelsOffset * this.Strength, 1f - (1f * (1f - this.Strength) + this.LevelsRange * this.Strength)));
		Graphics.Blit(texture, null, this.blurMaterial);
	}

	// Token: 0x06001FF8 RID: 8184 RVA: 0x000D1B1C File Offset: 0x000CFD1C
	public void HandleThemeChanged(Theme theme, bool tween)
	{
		float num = (theme.IsDark ? 1f : 0f);
		if (tween)
		{
			if (this.levelsTween != null)
			{
				this.levelsTween.destroy();
			}
			this.levelsTween = Go.to(this, Constants.THEME_TWEEN_DURATION, new GoTweenConfig().floatProp("LevelsThemeParameter", num, false).setEaseType(Constants.THEME_TWEEN_EASE_TYPE));
			return;
		}
		this.LevelsThemeParameter = num;
	}

	// Token: 0x170007E4 RID: 2020
	// (get) Token: 0x06001FF9 RID: 8185 RVA: 0x000D1B88 File Offset: 0x000CFD88
	// (set) Token: 0x06001FFA RID: 8186 RVA: 0x000D1B90 File Offset: 0x000CFD90
	public float LevelsThemeParameter { get; set; }

	// Token: 0x170007E5 RID: 2021
	// (get) Token: 0x06001FFB RID: 8187 RVA: 0x000D1B99 File Offset: 0x000CFD99
	// (set) Token: 0x06001FFC RID: 8188 RVA: 0x000D1BA1 File Offset: 0x000CFDA1
	public float LevelsStrength { get; set; }

	// Token: 0x170007E6 RID: 2022
	// (get) Token: 0x06001FFD RID: 8189 RVA: 0x000D1BAC File Offset: 0x000CFDAC
	public float LevelsOffset
	{
		get
		{
			float num = 0.4f / this.LevelsStrength;
			float num2 = 1f - num;
			float num3 = 0f;
			return num2 * (1f - this.LevelsThemeParameter) + num3 * this.LevelsThemeParameter;
		}
	}

	// Token: 0x170007E7 RID: 2023
	// (get) Token: 0x06001FFE RID: 8190 RVA: 0x000D1BEC File Offset: 0x000CFDEC
	public float LevelsRange
	{
		get
		{
			float num = 0.4f / this.LevelsStrength;
			float num2 = Mathf.Lerp(0.5f / this.LevelsStrength, 0.5f, 0.5f);
			return num * (1f - this.LevelsThemeParameter) + num2 * this.LevelsThemeParameter;
		}
	}

	// Token: 0x04001585 RID: 5509
	private Texture2D maskTexture;

	// Token: 0x04001586 RID: 5510
	private Material blurMaterial;

	// Token: 0x04001587 RID: 5511
	private Vector2 blurSize;

	// Token: 0x04001588 RID: 5512
	private float strength;

	// Token: 0x04001589 RID: 5513
	private float maskStrength;

	// Token: 0x0400158A RID: 5514
	private BlurEffect.Technique technique;

	// Token: 0x0400158B RID: 5515
	private int tapCount;

	// Token: 0x0400158C RID: 5516
	private AbstractGoTween levelsTween;

	// Token: 0x0400158D RID: 5517
	private const float DayLevelsRange = 0.4f;

	// Token: 0x0400158E RID: 5518
	private const float DayLevelsOffset = 0.6f;

	// Token: 0x0400158F RID: 5519
	private const float NightLevelsRange = 0.5f;

	// Token: 0x04001590 RID: 5520
	private const float NightLevelsOffset = 0f;

	// Token: 0x020002F7 RID: 759
	private enum Technique
	{
		// Token: 0x04001594 RID: 5524
		BlurAndLevels,
		// Token: 0x04001595 RID: 5525
		Levels
	}
}

using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

// Token: 0x0200031E RID: 798
public class SplashScreen : MonoBehaviour
{
	// Token: 0x17000884 RID: 2180
	// (get) Token: 0x060021DD RID: 8669 RVA: 0x000D90DC File Offset: 0x000D72DC
	private static bool IsFirstRun
	{
		get
		{
			return PlayerPrefs.GetInt("IsFirstRun", 0) != 1;
		}
	}

	// Token: 0x060021DE RID: 8670 RVA: 0x000D90EF File Offset: 0x000D72EF
	private static void SetFirstRunFlag()
	{
		if (SplashScreen.IsFirstRun)
		{
			PlayerPrefs.SetInt("IsFirstRun", 1);
			PlayerPrefs.Save();
		}
	}

	// Token: 0x060021DF RID: 8671 RVA: 0x000D9108 File Offset: 0x000D7308
	private void Awake()
	{
		Image[] logoImages = this._logoImages;
		for (int i = 0; i < logoImages.Length; i++)
		{
			logoImages[i].color = new Color(1f, 1f, 1f, 0f);
		}
		this._fadeImage.color = Color.clear;
	}

	// Token: 0x060021E0 RID: 8672 RVA: 0x000D915C File Offset: 0x000D735C
	private void Start()
	{
		this._splashStage = SplashScreen.SplashStage.PlayingVideo;
		if (this.splashScreenVideo != null)
		{
			if (!string.IsNullOrEmpty(this.splashScreenVideo.videoPlayer.url))
			{
				this.splashScreenVideo.videoPlayer.Play();
				this.splashScreenVideo.videoPlayer.loopPointReached += this.OnSplashVideoComplete;
			}
			else
			{
				this.OnSplashVideoComplete(this.splashScreenVideo.videoPlayer);
			}
		}
		else
		{
			this._fadeImage.color = Color.black;
			this._hasFinishedSplashVideo = true;
			this._splashStage = SplashScreen.SplashStage.ShowingDeveloperLogo;
		}
		this._sceneLoadOperation = SceneManager.LoadSceneAsync(this.sceneStringToLoad, LoadSceneMode.Single);
		this._sceneLoadOperation.allowSceneActivation = false;
	}

	// Token: 0x060021E1 RID: 8673 RVA: 0x000D9214 File Offset: 0x000D7414
	private void Update()
	{
		if (this._splashStage == SplashScreen.SplashStage.PlayingVideo)
		{
			if (this._hasFinishedSplashVideo)
			{
				this._stageTimer = 0f;
				this._splashStage = SplashScreen.SplashStage.ShowingDeveloperLogo;
				return;
			}
			if (!SplashScreen.IsFirstRun && Input.anyKey)
			{
				this._stageTimer = 0f;
				this._splashStage = SplashScreen.SplashStage.SkippingVideo;
			}
			return;
		}
		else
		{
			if (this._splashStage != SplashScreen.SplashStage.SkippingVideo)
			{
				if (this._splashStage == SplashScreen.SplashStage.ShowingDeveloperLogo)
				{
					if (!SplashScreen.IsFirstRun && Input.anyKey)
					{
						if (this._stageTimer < this.logoFadeInDurationSeconds)
						{
							float num = this._stageTimer / this.logoFadeInDurationSeconds;
							this._stageTimer = Mathf.Lerp(this.logoFadeInDurationSeconds + this.logoHoldDurationSeconds + this.logoFadeOutDurationSeconds, this.logoFadeInDurationSeconds + this.logoHoldDurationSeconds, num);
						}
						else
						{
							this._stageTimer = Mathf.Max(this._stageTimer, this.logoFadeInDurationSeconds + this.logoHoldDurationSeconds);
						}
					}
					float num2 = 1f;
					if (this._stageTimer < this.logoFadeInDurationSeconds)
					{
						num2 = this._stageTimer / this.logoFadeInDurationSeconds;
					}
					else if (this._stageTimer > this.logoFadeInDurationSeconds + this.logoHoldDurationSeconds)
					{
						num2 = 1f - (this._stageTimer - (this.logoFadeInDurationSeconds + this.logoHoldDurationSeconds)) / this.logoFadeOutDurationSeconds;
						if (num2 <= 0f)
						{
							num2 = 0f;
							if (this._logoIndex >= this._logoImages.Length - 1)
							{
								this._splashStage = SplashScreen.SplashStage.HoldingOnBlackScreen;
								this._sceneLoadOperation.allowSceneActivation = true;
								SplashScreen.SetFirstRunFlag();
							}
							else
							{
								this._logoImages[this._logoIndex].color = new Color(1f, 1f, 1f, 0f);
								this._stageTimer = 0f;
								this._logoIndex++;
							}
						}
					}
					this._stageTimer += Time.deltaTime;
					this._logoImages[this._logoIndex].color = new Color(1f, 1f, 1f, Mathf.Lerp(0f, 1f, this.FadeAnimationFunction(num2)));
				}
				SplashScreen.SplashStage splashStage = this._splashStage;
				return;
			}
			if (this._hasFinishedSplashVideo)
			{
				this._stageTimer = 0f;
				this._splashStage = SplashScreen.SplashStage.ShowingDeveloperLogo;
				return;
			}
			if (this._stageTimer > this.videoFadeOutDurationSeconds)
			{
				this.OnSplashVideoComplete(this.splashScreenVideo.videoPlayer);
				return;
			}
			this._fadeImage.color = Color.Lerp(Color.clear, Color.black, this.FadeAnimationFunction(this._stageTimer / this.videoFadeOutDurationSeconds));
			this._stageTimer += Time.deltaTime;
			return;
		}
	}

	// Token: 0x060021E2 RID: 8674 RVA: 0x000D94A2 File Offset: 0x000D76A2
	private float FadeAnimationFunction(float x)
	{
		return SplashScreen.AppleArcadeFadeInAnimationFunction.Solve(x, UnitBezier.SolveEpsilon(0.35f));
	}

	// Token: 0x060021E3 RID: 8675 RVA: 0x000D94B9 File Offset: 0x000D76B9
	private void OnSplashVideoComplete(VideoPlayer source)
	{
		this._fadeImage.color = Color.black;
		this._hasFinishedSplashVideo = true;
		global::UnityEngine.Object.Destroy(this.splashScreenVideo);
	}

	// Token: 0x040016D4 RID: 5844
	public MultiResolutionVideoPlayer splashScreenVideo;

	// Token: 0x040016D5 RID: 5845
	[SerializeField]
	private Image _fadeImage;

	// Token: 0x040016D6 RID: 5846
	[SerializeField]
	private string sceneStringToLoad = "main";

	// Token: 0x040016D7 RID: 5847
	[SerializeField]
	private float videoFadeOutDurationSeconds = 0.35f;

	// Token: 0x040016D8 RID: 5848
	[SerializeField]
	private float logoFadeInDurationSeconds = 0.35f;

	// Token: 0x040016D9 RID: 5849
	[SerializeField]
	private float logoHoldDurationSeconds = 0.35f;

	// Token: 0x040016DA RID: 5850
	[SerializeField]
	private float logoFadeOutDurationSeconds = 0.35f;

	// Token: 0x040016DB RID: 5851
	[SerializeField]
	private Image[] _logoImages;

	// Token: 0x040016DC RID: 5852
	private AsyncOperation _sceneLoadOperation;

	// Token: 0x040016DD RID: 5853
	private float _stageTimer;

	// Token: 0x040016DE RID: 5854
	private SplashScreen.SplashStage _splashStage;

	// Token: 0x040016DF RID: 5855
	private int _logoIndex;

	// Token: 0x040016E0 RID: 5856
	private bool _hasFinishedSplashVideo;

	// Token: 0x040016E1 RID: 5857
	private bool _canStartFade;

	// Token: 0x040016E2 RID: 5858
	private bool _isFadeComplete;

	// Token: 0x040016E3 RID: 5859
	private const string IsFirstRunPlayerPrefsKey = "IsFirstRun";

	// Token: 0x040016E4 RID: 5860
	private const int OpenedBefore = 1;

	// Token: 0x040016E5 RID: 5861
	private const int NotOpenedBefore = 0;

	// Token: 0x040016E6 RID: 5862
	private static readonly UnitBezier AppleArcadeFadeInAnimationFunction = new UnitBezier(0f, 0f, 0.6f, 1f);

	// Token: 0x0200031F RID: 799
	private enum SplashStage
	{
		// Token: 0x040016E8 RID: 5864
		PlayingVideo,
		// Token: 0x040016E9 RID: 5865
		SkippingVideo,
		// Token: 0x040016EA RID: 5866
		ShowingDeveloperLogo,
		// Token: 0x040016EB RID: 5867
		HoldingOnBlackScreen
	}
}

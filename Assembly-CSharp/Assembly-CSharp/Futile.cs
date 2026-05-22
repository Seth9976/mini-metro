using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200003E RID: 62
public class Futile : MonoBehaviour
{
	// Token: 0x14000003 RID: 3
	// (add) Token: 0x06000224 RID: 548 RVA: 0x0000B9EC File Offset: 0x00009BEC
	// (remove) Token: 0x06000225 RID: 549 RVA: 0x0000BA24 File Offset: 0x00009C24
	public event Futile.FutileUpdateDelegate SignalEarlyUpdate;

	// Token: 0x14000004 RID: 4
	// (add) Token: 0x06000226 RID: 550 RVA: 0x0000BA5C File Offset: 0x00009C5C
	// (remove) Token: 0x06000227 RID: 551 RVA: 0x0000BA94 File Offset: 0x00009C94
	public event Futile.FutileUpdateDelegate SignalUpdate;

	// Token: 0x14000005 RID: 5
	// (add) Token: 0x06000228 RID: 552 RVA: 0x0000BACC File Offset: 0x00009CCC
	// (remove) Token: 0x06000229 RID: 553 RVA: 0x0000BB04 File Offset: 0x00009D04
	public event Futile.FutileUpdateDelegate SignalFixedUpdate;

	// Token: 0x14000006 RID: 6
	// (add) Token: 0x0600022A RID: 554 RVA: 0x0000BB3C File Offset: 0x00009D3C
	// (remove) Token: 0x0600022B RID: 555 RVA: 0x0000BB74 File Offset: 0x00009D74
	public event Futile.FutileUpdateDelegate SignalLateUpdate;

	// Token: 0x0600022C RID: 556 RVA: 0x0000BBA9 File Offset: 0x00009DA9
	private void Awake()
	{
		Futile.instance = this;
		Futile.isOpenGL = SystemInfo.graphicsDeviceVersion.Contains("OpenGL");
		base.enabled = false;
		base.name = "Futile";
	}

	// Token: 0x0600022D RID: 557 RVA: 0x0000BBD8 File Offset: 0x00009DD8
	public void Init(FutileParams futileParams)
	{
		base.enabled = true;
		this._futileParams = futileParams;
		FShader.Init();
		FFacetType.Init();
		Futile.screen = new FScreen(this._futileParams, -1, -1);
		for (int i = 0; i < 2; i++)
		{
			GameObject gameObject = new GameObject();
			gameObject.transform.parent = base.gameObject.transform;
			this._cameras[i] = gameObject.AddComponent<Camera>();
			this._cameras[i].tag = "MainCamera";
			this._cameras[i].name = "Camera";
			this._cameras[i].clearFlags = ((i == 0) ? CameraClearFlags.Color : CameraClearFlags.Nothing);
			this._cameras[i].nearClipPlane = 0f;
			this._cameras[i].farClipPlane = 500f;
			this._cameras[i].depth = (float)(100 + i);
			this._cameras[i].rect = new Rect(0f, 0f, 1f, 1f);
			this._cameras[i].backgroundColor = this._futileParams.backgroundColor;
			this._cameras[i].orthographic = true;
			this._cameras[i].orthographicSize = Futile.screen.pixelHeight / 2f * Futile.displayScaleInverse;
			this._cameras[i].cullingMask = 1 << i;
			this._cameras[i].useOcclusionCulling = false;
			if (i == 1)
			{
				this._postEffectRenderer = gameObject.AddComponent<FPostEffectRenderer>();
			}
		}
		this.CreateSceneTexture(Screen.width, Screen.height);
		this.UpdateCameraPosition();
		Futile.touchManager = new FTouchManager();
		Futile.atlasManager = new FAtlasManager();
		this.CreateDefaultAtlases();
		Futile._stages = new List<FStage>();
	}

	// Token: 0x0600022E RID: 558 RVA: 0x0000BD93 File Offset: 0x00009F93
	private void CreateSceneTexture(int width, int height)
	{
		if (this.sceneTexture != null)
		{
			this.sceneTexture.Release();
		}
		this.sceneTexture = new RenderTexture(width, height, 0);
		this._postEffectRenderer.srcTexture = this.sceneTexture;
	}

	// Token: 0x0600022F RID: 559 RVA: 0x0000BDD0 File Offset: 0x00009FD0
	public void Resize(int width, int height)
	{
		Futile.screen = new FScreen(this._futileParams, width, height);
		for (int i = 0; i < 2; i++)
		{
			this._cameras[i].orthographicSize = Futile.screen.pixelHeight / 2f * Futile.displayScaleInverse;
		}
		this.CreateSceneTexture(width, height);
		this.UpdateCameraPosition();
	}

	// Token: 0x06000230 RID: 560 RVA: 0x0000BE2C File Offset: 0x0000A02C
	public FDelayedCallback StartDelayedCallback(Action func, float delayTime)
	{
		if (delayTime <= 0f)
		{
			delayTime = 1E-05f;
		}
		FDelayedCallback fdelayedCallback = new FDelayedCallback(func, delayTime);
		this._delayedCallbacks.Add(fdelayedCallback);
		return fdelayedCallback;
	}

	// Token: 0x06000231 RID: 561 RVA: 0x0000BE60 File Offset: 0x0000A060
	public void StopDelayedCall(Action func)
	{
		int num = this._delayedCallbacks.Count;
		for (int i = 0; i < num; i++)
		{
			if (this._delayedCallbacks[i].func == func)
			{
				this._delayedCallbacks.RemoveAt(i);
				i--;
				num--;
			}
		}
	}

	// Token: 0x06000232 RID: 562 RVA: 0x0000BEB2 File Offset: 0x0000A0B2
	public void StopDelayedCall(FDelayedCallback callToRemove)
	{
		this._delayedCallbacks.Remove(callToRemove);
	}

	// Token: 0x06000233 RID: 563 RVA: 0x0000BEC4 File Offset: 0x0000A0C4
	public void CreateDefaultAtlases()
	{
		Texture2D texture2D = new Texture2D(16, 16);
		texture2D.filterMode = FilterMode.Bilinear;
		texture2D.wrapMode = TextureWrapMode.Clamp;
		Color color = Futile.white;
		for (int i = 0; i < 16; i++)
		{
			for (int j = 0; j < 16; j++)
			{
				texture2D.SetPixel(j, i, color);
			}
		}
		texture2D.Apply();
		Futile.atlasManager.LoadAtlasFromTexture("Futile_White", texture2D);
		Futile.whiteElement = Futile.atlasManager.GetElementWithName("Futile_White");
	}

	// Token: 0x06000234 RID: 564 RVA: 0x0000BF44 File Offset: 0x0000A144
	public static void AddStage(FStage stageToAdd)
	{
		int num = Futile._stages.IndexOf(stageToAdd);
		if (num == -1)
		{
			stageToAdd.HandleAddedToFutile();
			Futile._stages.Add(stageToAdd);
			Futile.UpdateStageIndices();
			return;
		}
		if (num != Futile._stages.Count - 1)
		{
			Futile._stages.RemoveAt(num);
			Futile._stages.Add(stageToAdd);
			Futile.UpdateStageIndices();
		}
	}

	// Token: 0x06000235 RID: 565 RVA: 0x0000BFA4 File Offset: 0x0000A1A4
	public static void AddStageAtIndex(FStage stageToAdd, int newIndex)
	{
		int num = Futile._stages.IndexOf(stageToAdd);
		if (newIndex > Futile._stages.Count)
		{
			newIndex = Futile._stages.Count;
		}
		if (num == newIndex)
		{
			return;
		}
		if (num == -1)
		{
			stageToAdd.HandleAddedToFutile();
			Futile._stages.Insert(newIndex, stageToAdd);
		}
		else
		{
			Futile._stages.RemoveAt(num);
			if (num < newIndex)
			{
				Futile._stages.Insert(newIndex - 1, stageToAdd);
			}
			else
			{
				Futile._stages.Insert(newIndex, stageToAdd);
			}
		}
		Futile.UpdateStageIndices();
	}

	// Token: 0x06000236 RID: 566 RVA: 0x0000C023 File Offset: 0x0000A223
	public static void RemoveStage(FStage stageToRemove)
	{
		stageToRemove.HandleRemovedFromFutile();
		stageToRemove.index = -1;
		Futile._stages.Remove(stageToRemove);
		Futile.UpdateStageIndices();
	}

	// Token: 0x06000237 RID: 567 RVA: 0x0000C044 File Offset: 0x0000A244
	public static void UpdateStageIndices()
	{
		int count = Futile._stages.Count;
		for (int i = 0; i < count; i++)
		{
			Futile._stages[i].index = i;
		}
		Futile._isDepthChangeNeeded = true;
	}

	// Token: 0x06000238 RID: 568 RVA: 0x0000C07F File Offset: 0x0000A27F
	public static int GetStageCount()
	{
		return Futile._stages.Count;
	}

	// Token: 0x06000239 RID: 569 RVA: 0x0000C08B File Offset: 0x0000A28B
	public static FStage GetStageAt(int index)
	{
		return Futile._stages[index];
	}

	// Token: 0x0600023A RID: 570 RVA: 0x0000C098 File Offset: 0x0000A298
	public static Vector2 RoundToPixel(Vector2 pos)
	{
		return new Vector2(Mathf.Round(pos.x * Futile.displayScale) * Futile.displayScaleInverse, Mathf.Round(pos.y * Futile.displayScale) * Futile.displayScaleInverse);
	}

	// Token: 0x0600023B RID: 571 RVA: 0x0000C0D0 File Offset: 0x0000A2D0
	private void ProcessDelayedCallbacks()
	{
		int num = this._delayedCallbacks.Count;
		for (int i = 0; i < num; i++)
		{
			FDelayedCallback fdelayedCallback = this._delayedCallbacks[i];
			fdelayedCallback.timeRemaining -= Time.deltaTime;
			if (fdelayedCallback.timeRemaining < 0f)
			{
				fdelayedCallback.func();
				this._delayedCallbacks.RemoveAt(i);
				i--;
				num--;
			}
		}
	}

	// Token: 0x0600023C RID: 572 RVA: 0x0000C140 File Offset: 0x0000A340
	private void Update()
	{
		this.ProcessDelayedCallbacks();
		Futile.screen.Update();
		Futile.touchManager.Update();
		if (this.SignalEarlyUpdate != null)
		{
			this.SignalEarlyUpdate();
		}
		if (this.SignalUpdate != null)
		{
			this.SignalUpdate();
		}
		for (int i = 0; i < Futile._stages.Count; i++)
		{
			Futile._stages[i].Redraw(false, Futile._isDepthChangeNeeded, false);
		}
		Futile._isDepthChangeNeeded = false;
		if (this._shouldRunGCNextUpdate)
		{
			this._shouldRunGCNextUpdate = false;
			GC.Collect();
		}
	}

	// Token: 0x0600023D RID: 573 RVA: 0x0000C1D4 File Offset: 0x0000A3D4
	public void Redraw()
	{
		for (int i = 0; i < Futile._stages.Count; i++)
		{
			Futile._stages[i].Redraw(false, Futile._isDepthChangeNeeded, false);
		}
		Futile._isDepthChangeNeeded = false;
		Futile.nextRenderLayerDepth = 0;
		for (int j = 0; j < Futile._stages.Count; j++)
		{
			Futile._stages[j].LateUpdate();
		}
	}

	// Token: 0x0600023E RID: 574 RVA: 0x0000C240 File Offset: 0x0000A440
	private void LateUpdate()
	{
		Futile.nextRenderLayerDepth = 0;
		for (int i = 0; i < Futile._stages.Count; i++)
		{
			Futile._stages[i].LateUpdate();
		}
		if (this.SignalLateUpdate != null)
		{
			this.SignalLateUpdate();
		}
		for (int j = 0; j < Futile._stages.Count; j++)
		{
			Futile._stages[j].LogStatistics();
		}
	}

	// Token: 0x0600023F RID: 575 RVA: 0x0000C2B0 File Offset: 0x0000A4B0
	private void FixedUpdate()
	{
		if (this.SignalFixedUpdate != null)
		{
			this.SignalFixedUpdate();
		}
	}

	// Token: 0x06000240 RID: 576 RVA: 0x0000C2C5 File Offset: 0x0000A4C5
	private void OnApplicationQuit()
	{
		Futile.instance = null;
	}

	// Token: 0x06000241 RID: 577 RVA: 0x0000C2C5 File Offset: 0x0000A4C5
	private void OnDestroy()
	{
		Futile.instance = null;
	}

	// Token: 0x06000242 RID: 578 RVA: 0x0000C2D0 File Offset: 0x0000A4D0
	public void UpdateCameraPosition()
	{
		float num = (Futile.screen.originX - 0.5f) * -Futile.screen.pixelWidth * Futile.displayScaleInverse + Futile.screenPixelOffset;
		float num2 = (Futile.screen.originY - 0.5f) * -Futile.screen.pixelHeight * Futile.displayScaleInverse - Futile.screenPixelOffset;
		for (int i = 0; i < 2; i++)
		{
			this._cameras[i].orthographicSize = Futile.screen.pixelHeight / 2f * Futile.displayScaleInverse;
			this._cameras[i].transform.position = new Vector3(num, num2, -10f);
		}
	}

	// Token: 0x06000243 RID: 579 RVA: 0x0000C37C File Offset: 0x0000A57C
	public void ForceGarbageCollectionNextUpdate()
	{
		this._shouldRunGCNextUpdate = true;
	}

	// Token: 0x17000070 RID: 112
	// (get) Token: 0x06000244 RID: 580 RVA: 0x0000C385 File Offset: 0x0000A585
	public Camera camera
	{
		get
		{
			return this._cameras[0];
		}
	}

	// Token: 0x17000071 RID: 113
	// (get) Token: 0x06000245 RID: 581 RVA: 0x0000C38F File Offset: 0x0000A58F
	// (set) Token: 0x06000246 RID: 582 RVA: 0x0000C39C File Offset: 0x0000A59C
	public FPostEffect postEffect
	{
		get
		{
			return this._postEffectRenderer.effect;
		}
		set
		{
			this._postEffectRenderer.effect = value;
			if (value != null && value.UsesRenderTarget)
			{
				this._cameras[0].targetTexture = this.sceneTexture;
				return;
			}
			this._cameras[0].targetTexture = null;
		}
	}

	// Token: 0x06000247 RID: 583 RVA: 0x0000C3D7 File Offset: 0x0000A5D7
	[Obsolete("Futile.IsLandscape() is obsolete, use Futile.screen.IsLandscape() instead")]
	public bool IsLandscape()
	{
		throw new NotSupportedException("Obsolete! Use Futile.screen.IsLandscape() instead");
	}

	// Token: 0x17000072 RID: 114
	// (get) Token: 0x06000248 RID: 584 RVA: 0x0000C3E3 File Offset: 0x0000A5E3
	// (set) Token: 0x06000249 RID: 585 RVA: 0x0000C3E3 File Offset: 0x0000A5E3
	[Obsolete("Futile.originX is obsolete, use Futile.screen.originX instead")]
	public float originX
	{
		get
		{
			throw new NotSupportedException("Obsolete! Use Futile.screen.originX instead");
		}
		set
		{
			throw new NotSupportedException("Obsolete! Use Futile.screen.originX instead");
		}
	}

	// Token: 0x17000073 RID: 115
	// (get) Token: 0x0600024A RID: 586 RVA: 0x0000C3EF File Offset: 0x0000A5EF
	// (set) Token: 0x0600024B RID: 587 RVA: 0x0000C3EF File Offset: 0x0000A5EF
	[Obsolete("Futile.originY is obsolete, use Futile.screen.originY instead")]
	public float originY
	{
		get
		{
			throw new NotSupportedException("Obsolete! Use Futile.screen.originY instead");
		}
		set
		{
			throw new NotSupportedException("Obsolete! Use Futile.screen.originY instead");
		}
	}

	// Token: 0x17000074 RID: 116
	// (get) Token: 0x0600024C RID: 588 RVA: 0x0000C3FB File Offset: 0x0000A5FB
	// (set) Token: 0x0600024D RID: 589 RVA: 0x0000C3FB File Offset: 0x0000A5FB
	[Obsolete("Futile.currentOrientation is obsolete, use Futile.screen.currentOrientation instead")]
	public ScreenOrientation currentOrientation
	{
		get
		{
			throw new NotSupportedException("Obsolete! Use Futile.screen.currentOrientation instead");
		}
		set
		{
			throw new NotSupportedException("Obsolete! Use Futile.screen.currentOrientation instead");
		}
	}

	// Token: 0x17000075 RID: 117
	// (get) Token: 0x0600024E RID: 590 RVA: 0x0000C407 File Offset: 0x0000A607
	// (set) Token: 0x0600024F RID: 591 RVA: 0x0000C407 File Offset: 0x0000A607
	[Obsolete("Futile.width is obsolete, use Futile.screen.width instead")]
	public static float width
	{
		get
		{
			throw new NotSupportedException("Obsolete! Use Futile.screen.width instead");
		}
		set
		{
			throw new NotSupportedException("Obsolete! Use Futile.screen.width instead");
		}
	}

	// Token: 0x17000076 RID: 118
	// (get) Token: 0x06000250 RID: 592 RVA: 0x0000C413 File Offset: 0x0000A613
	// (set) Token: 0x06000251 RID: 593 RVA: 0x0000C413 File Offset: 0x0000A613
	[Obsolete("Futile.height is obsolete, use Futile.screen.height instead")]
	public static float height
	{
		get
		{
			throw new NotSupportedException("Obsolete! Use Futile.screen.height instead");
		}
		set
		{
			throw new NotSupportedException("Obsolete! Use Futile.screen.height instead");
		}
	}

	// Token: 0x0400015C RID: 348
	public static Futile instance = null;

	// Token: 0x0400015D RID: 349
	public static FScreen screen;

	// Token: 0x0400015E RID: 350
	public static FAtlasManager atlasManager;

	// Token: 0x0400015F RID: 351
	public static FTouchManager touchManager;

	// Token: 0x04000160 RID: 352
	public static bool isOpenGL;

	// Token: 0x04000161 RID: 353
	public static int baseRenderQueueDepth = 3000;

	// Token: 0x04000162 RID: 354
	public static bool shouldRemoveAtlasElementFileExtensions = true;

	// Token: 0x04000163 RID: 355
	public static float displayScale;

	// Token: 0x04000164 RID: 356
	public static float displayScaleInverse;

	// Token: 0x04000165 RID: 357
	public static float resourceScale;

	// Token: 0x04000166 RID: 358
	public static float resourceScaleInverse;

	// Token: 0x04000167 RID: 359
	public static float screenPixelOffset;

	// Token: 0x04000168 RID: 360
	public static string resourceSuffix;

	// Token: 0x04000169 RID: 361
	public static FAtlasElement whiteElement;

	// Token: 0x0400016A RID: 362
	public static Color32 white = Color.white;

	// Token: 0x0400016B RID: 363
	internal static int nextRenderLayerDepth = 0;

	// Token: 0x0400016C RID: 364
	private static List<FStage> _stages;

	// Token: 0x0400016D RID: 365
	private static bool _isDepthChangeNeeded = false;

	// Token: 0x04000172 RID: 370
	public bool shouldTrackNodesInRXProfiler = true;

	// Token: 0x04000173 RID: 371
	private Camera[] _cameras = new Camera[2];

	// Token: 0x04000174 RID: 372
	private RenderTexture sceneTexture;

	// Token: 0x04000175 RID: 373
	private FPostEffectRenderer _postEffectRenderer;

	// Token: 0x04000176 RID: 374
	private bool _shouldRunGCNextUpdate;

	// Token: 0x04000177 RID: 375
	private FutileParams _futileParams;

	// Token: 0x04000178 RID: 376
	private List<FDelayedCallback> _delayedCallbacks = new List<FDelayedCallback>();

	// Token: 0x0200003F RID: 63
	// (Invoke) Token: 0x06000255 RID: 597
	public delegate void FutileUpdateDelegate();
}

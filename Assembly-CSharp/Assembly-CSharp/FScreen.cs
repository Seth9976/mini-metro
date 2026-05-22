using System;
using UnityEngine;

// Token: 0x02000021 RID: 33
public class FScreen
{
	// Token: 0x14000001 RID: 1
	// (add) Token: 0x060000EC RID: 236 RVA: 0x00006374 File Offset: 0x00004574
	// (remove) Token: 0x060000ED RID: 237 RVA: 0x000063AC File Offset: 0x000045AC
	public event FScreen.ScreenOrientationChangeDelegate SignalOrientationChange;

	// Token: 0x14000002 RID: 2
	// (add) Token: 0x060000EE RID: 238 RVA: 0x000063E4 File Offset: 0x000045E4
	// (remove) Token: 0x060000EF RID: 239 RVA: 0x0000641C File Offset: 0x0000461C
	public event FScreen.ScreenResizeDelegate SignalResize;

	// Token: 0x060000F0 RID: 240 RVA: 0x00006454 File Offset: 0x00004654
	public FScreen(FutileParams futileParams, int screenWidth = -1, int screenHeight = -1)
	{
		if (screenWidth == -1)
		{
			screenWidth = Screen.width;
		}
		if (screenHeight == -1)
		{
			screenHeight = Screen.height;
		}
		this._futileParams = futileParams;
		if (screenHeight > screenWidth)
		{
			this._currentOrientation = ScreenOrientation.Portrait;
		}
		else
		{
			this._currentOrientation = ScreenOrientation.LandscapeLeft;
		}
		this._currentOrientation = ScreenOrientation.LandscapeLeft;
		if (this._futileParams.supportsAutoRotation)
		{
			this._currentOrientation = ScreenOrientation.AutoRotation;
		}
		else if (this._futileParams.useSingleOrientation)
		{
			this._currentOrientation = this._futileParams.singleOrientation;
		}
		else if (this._currentOrientation == ScreenOrientation.LandscapeLeft && !this._futileParams.supportsLandscapeLeft)
		{
			if (this._futileParams.supportsLandscapeRight)
			{
				this._currentOrientation = ScreenOrientation.LandscapeRight;
			}
			else if (this._futileParams.supportsPortrait)
			{
				this._currentOrientation = ScreenOrientation.Portrait;
			}
			else if (this._futileParams.supportsPortraitUpsideDown)
			{
				this._currentOrientation = ScreenOrientation.PortraitUpsideDown;
			}
		}
		else if (this._currentOrientation == ScreenOrientation.LandscapeRight && !this._futileParams.supportsLandscapeRight)
		{
			if (this._futileParams.supportsLandscapeLeft)
			{
				this._currentOrientation = ScreenOrientation.LandscapeLeft;
			}
			else if (this._futileParams.supportsPortrait)
			{
				this._currentOrientation = ScreenOrientation.Portrait;
			}
			else if (this._futileParams.supportsPortraitUpsideDown)
			{
				this._currentOrientation = ScreenOrientation.PortraitUpsideDown;
			}
		}
		else if (this._currentOrientation == ScreenOrientation.Portrait && !this._futileParams.supportsPortrait)
		{
			if (this._futileParams.supportsPortraitUpsideDown)
			{
				this._currentOrientation = ScreenOrientation.PortraitUpsideDown;
			}
			else if (this._futileParams.supportsLandscapeLeft)
			{
				this._currentOrientation = ScreenOrientation.LandscapeLeft;
			}
			else if (this._futileParams.supportsLandscapeRight)
			{
				this._currentOrientation = ScreenOrientation.LandscapeRight;
			}
		}
		else if (this._currentOrientation == ScreenOrientation.PortraitUpsideDown && !this._futileParams.supportsPortraitUpsideDown)
		{
			if (this._futileParams.supportsPortrait)
			{
				this._currentOrientation = ScreenOrientation.Portrait;
			}
			else if (this._futileParams.supportsLandscapeLeft)
			{
				this._currentOrientation = ScreenOrientation.LandscapeLeft;
			}
			else if (this._futileParams.supportsLandscapeRight)
			{
				this._currentOrientation = ScreenOrientation.LandscapeRight;
			}
		}
		Screen.orientation = this._currentOrientation;
		this._screenLongLength = (float)Math.Max(Screen.height, Screen.width);
		this._screenShortLength = (float)Math.Min(Screen.height, Screen.width);
		if (this._currentOrientation == ScreenOrientation.AutoRotation)
		{
			this.pixelWidth = (float)Screen.width;
			this.pixelHeight = (float)Screen.height;
		}
		else if (this._currentOrientation == ScreenOrientation.Portrait || this._currentOrientation == ScreenOrientation.PortraitUpsideDown)
		{
			this.pixelWidth = this._screenShortLength;
			this.pixelHeight = this._screenLongLength;
		}
		else
		{
			this.pixelWidth = (float)Screen.width;
			this.pixelHeight = (float)Screen.height;
		}
		this._resLevel = null;
		float num = 1.3333334f;
		this._screenLongLength = (float)screenWidth;
		this._screenShortLength = (float)screenHeight;
		float num2 = this._screenLongLength;
		if ((float)screenWidth / (float)screenHeight > num)
		{
			num2 = Mathf.Round((float)screenHeight * num);
		}
		else
		{
			num2 = (float)screenWidth;
		}
		foreach (FResolutionLevel fresolutionLevel in this._futileParams.resLevels)
		{
			if (num2 <= fresolutionLevel.maxLength)
			{
				this._resLevel = fresolutionLevel;
				break;
			}
		}
		if (this._resLevel == null)
		{
			this._resLevel = this._futileParams.resLevels.GetLastObject<FResolutionLevel>();
			if (this._resLevel == null)
			{
				throw new FutileException("You must add at least one FResolutionLevel!");
			}
		}
		Futile.resourceSuffix = this._resLevel.resourceSuffix;
		float num3 = 1f;
		if (this._futileParams.shouldLerpToNearestResolutionLevel)
		{
			num3 = num2 / this._resLevel.maxLength;
			FScreen.loadingScaleModifier = this._screenLongLength / num2;
		}
		Futile.displayScale = this._resLevel.displayScale * num3;
		Futile.displayScaleInverse = 1f / Futile.displayScale;
		Futile.resourceScale = this._resLevel.resourceScale;
		Futile.resourceScaleInverse = 1f / Futile.resourceScale;
		this.width = this.pixelWidth * Futile.displayScaleInverse;
		this.height = this.pixelHeight * Futile.displayScaleInverse;
		if (Futile.isOpenGL)
		{
			Futile.screenPixelOffset = 0f;
		}
		else
		{
			Futile.screenPixelOffset = 0.5f * Futile.displayScaleInverse;
		}
		this.halfWidth = this.width / 2f;
		this.halfHeight = this.height / 2f;
		this._originX = this._futileParams.origin.x;
		this._originY = this._futileParams.origin.y;
		this._didJustResize = true;
	}

	// Token: 0x060000F1 RID: 241 RVA: 0x000068D8 File Offset: 0x00004AD8
	public void Update()
	{
		if (Input.deviceOrientation == DeviceOrientation.LandscapeLeft && this._currentOrientation != ScreenOrientation.LandscapeLeft && this._futileParams.supportsLandscapeLeft)
		{
			this.SwitchOrientation(ScreenOrientation.LandscapeLeft);
		}
		else if (Input.deviceOrientation == DeviceOrientation.LandscapeRight && this._currentOrientation != ScreenOrientation.LandscapeRight && this._futileParams.supportsLandscapeRight)
		{
			this.SwitchOrientation(ScreenOrientation.LandscapeRight);
		}
		else if (Input.deviceOrientation == DeviceOrientation.Portrait && this._currentOrientation != ScreenOrientation.Portrait && this._futileParams.supportsPortrait)
		{
			this.SwitchOrientation(ScreenOrientation.Portrait);
		}
		else if (Input.deviceOrientation == DeviceOrientation.PortraitUpsideDown && this._currentOrientation != ScreenOrientation.PortraitUpsideDown && this._futileParams.supportsPortraitUpsideDown)
		{
			this.SwitchOrientation(ScreenOrientation.PortraitUpsideDown);
		}
		if (this._didJustResize)
		{
			this._didJustResize = false;
			this._oldWidth = (float)Screen.width;
			this._oldHeight = (float)Screen.height;
			return;
		}
		if (this._oldWidth != (float)Screen.width || this._oldHeight != (float)Screen.height)
		{
			this._oldWidth = (float)Screen.width;
			this._oldHeight = (float)Screen.height;
			this.UpdateScreenDimensions();
			if (this.SignalResize != null)
			{
				this.SignalResize(false);
			}
		}
	}

	// Token: 0x060000F2 RID: 242 RVA: 0x000069F8 File Offset: 0x00004BF8
	public void SwitchOrientation(ScreenOrientation newOrientation)
	{
		Debug.Log("Futile: Orientation changed to " + newOrientation.ToString());
		if (this._futileParams.useSingleOrientation)
		{
			this._currentOrientation = newOrientation;
			if (this.SignalOrientationChange != null)
			{
				this.SignalOrientationChange();
				return;
			}
		}
		else
		{
			if (!this._futileParams.supportsAutoRotation)
			{
				Screen.orientation = newOrientation;
			}
			this._currentOrientation = newOrientation;
			this.UpdateScreenDimensions();
			Debug.Log(string.Concat(new string[]
			{
				"Orientation switched to ",
				this._currentOrientation.ToString(),
				" screen is now: ",
				this.pixelWidth.ToString(),
				"x",
				this.pixelHeight.ToString(),
				"px"
			}));
			if (this.SignalOrientationChange != null)
			{
				this.SignalOrientationChange();
			}
			if (this.SignalResize != null)
			{
				this.SignalResize(true);
			}
			this._didJustResize = true;
		}
	}

	// Token: 0x060000F3 RID: 243 RVA: 0x00006AFC File Offset: 0x00004CFC
	private void UpdateScreenDimensions()
	{
		this._screenLongLength = (float)Math.Max(Screen.width, Screen.height);
		this._screenShortLength = (float)Math.Min(Screen.width, Screen.height);
		if (this._currentOrientation == ScreenOrientation.Portrait || this._currentOrientation == ScreenOrientation.PortraitUpsideDown)
		{
			this.pixelWidth = this._screenShortLength;
			this.pixelHeight = this._screenLongLength;
		}
		else
		{
			this.pixelWidth = this._screenLongLength;
			this.pixelHeight = this._screenShortLength;
		}
		this.width = this.pixelWidth * Futile.displayScaleInverse;
		this.height = this.pixelHeight * Futile.displayScaleInverse;
		this.halfWidth = this.width / 2f;
		this.halfHeight = this.height / 2f;
		Futile.instance.UpdateCameraPosition();
	}

	// Token: 0x17000025 RID: 37
	// (get) Token: 0x060000F4 RID: 244 RVA: 0x00006BCB File Offset: 0x00004DCB
	public FResolutionLevel resLevel
	{
		get
		{
			return this._resLevel;
		}
	}

	// Token: 0x17000026 RID: 38
	// (get) Token: 0x060000F5 RID: 245 RVA: 0x00006BD3 File Offset: 0x00004DD3
	// (set) Token: 0x060000F6 RID: 246 RVA: 0x00006BDB File Offset: 0x00004DDB
	public float originX
	{
		get
		{
			return this._originX;
		}
		set
		{
			if (this._originX != value)
			{
				this._originX = value;
				Futile.instance.UpdateCameraPosition();
			}
		}
	}

	// Token: 0x17000027 RID: 39
	// (get) Token: 0x060000F7 RID: 247 RVA: 0x00006BF7 File Offset: 0x00004DF7
	// (set) Token: 0x060000F8 RID: 248 RVA: 0x00006BFF File Offset: 0x00004DFF
	public float originY
	{
		get
		{
			return this._originY;
		}
		set
		{
			if (this._originY != value)
			{
				this._originY = value;
				Futile.instance.UpdateCameraPosition();
			}
		}
	}

	// Token: 0x17000028 RID: 40
	// (get) Token: 0x060000F9 RID: 249 RVA: 0x00006C1B File Offset: 0x00004E1B
	// (set) Token: 0x060000FA RID: 250 RVA: 0x00006C23 File Offset: 0x00004E23
	public ScreenOrientation currentOrientation
	{
		get
		{
			return this._currentOrientation;
		}
		set
		{
			if (this._currentOrientation != value)
			{
				this.SwitchOrientation(value);
			}
		}
	}

	// Token: 0x060000FB RID: 251 RVA: 0x00006C35 File Offset: 0x00004E35
	public bool IsLandscape()
	{
		return this._currentOrientation == ScreenOrientation.LandscapeLeft || this._currentOrientation == ScreenOrientation.LandscapeRight;
	}

	// Token: 0x040000A3 RID: 163
	public float width;

	// Token: 0x040000A4 RID: 164
	public float height;

	// Token: 0x040000A5 RID: 165
	public float halfWidth;

	// Token: 0x040000A6 RID: 166
	public float halfHeight;

	// Token: 0x040000A7 RID: 167
	public float pixelWidth;

	// Token: 0x040000A8 RID: 168
	public float pixelHeight;

	// Token: 0x040000AB RID: 171
	private float _originX;

	// Token: 0x040000AC RID: 172
	private float _originY;

	// Token: 0x040000AD RID: 173
	private ScreenOrientation _currentOrientation;

	// Token: 0x040000AE RID: 174
	private float _screenLongLength;

	// Token: 0x040000AF RID: 175
	private float _screenShortLength;

	// Token: 0x040000B0 RID: 176
	private bool _didJustResize;

	// Token: 0x040000B1 RID: 177
	private float _oldWidth;

	// Token: 0x040000B2 RID: 178
	private float _oldHeight;

	// Token: 0x040000B3 RID: 179
	private FResolutionLevel _resLevel;

	// Token: 0x040000B4 RID: 180
	private FutileParams _futileParams;

	// Token: 0x040000B5 RID: 181
	public static float loadingScaleModifier = 1f;

	// Token: 0x02000022 RID: 34
	// (Invoke) Token: 0x060000FE RID: 254
	public delegate void ScreenOrientationChangeDelegate();

	// Token: 0x02000023 RID: 35
	// (Invoke) Token: 0x06000102 RID: 258
	public delegate void ScreenResizeDelegate(bool wasResizedDueToOrientationChange);
}

using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;

// Token: 0x0200031A RID: 794
public class ResolutionChange
{
	// Token: 0x06002175 RID: 8565 RVA: 0x000D7FC4 File Offset: 0x000D61C4
	public ResolutionChange(int width, int height, bool fullscreen, int displayIndex = -1)
	{
		this._width = width;
		this._height = height;
		this._fullscreen = fullscreen;
		this._displayIndex = displayIndex;
		int num = Time.frameCount + 1;
		if (this._fullscreen && !Screen.fullScreen)
		{
			this._fullscreenFrame = num++;
		}
		else
		{
			this._fullscreenFrame = -1;
		}
		this._switchFrame = num + 1;
		this._validateFrame = num + 2;
		if (this._fullscreen == Screen.fullScreen && this._width == Screen.width && this._height == Screen.height && this._displayIndex == -1)
		{
			this._validateFrame = -1;
			global::Metro.Debug.Log("ResolutionChange: Ignoring resolution change to ({0}x{1} {2}).", new object[]
			{
				this._width,
				this._height,
				ResolutionChange.GetFullscreenString(this._fullscreen)
			});
		}
		else
		{
			global::Metro.Debug.Log("ResolutionChange: Switching to resolution ({0}x{1} {2} on display {3}) from ({4}x{5}, {6}).", new object[]
			{
				this._width,
				this._height,
				ResolutionChange.GetFullscreenString(this._fullscreen),
				this._displayIndex,
				Screen.width,
				Screen.height,
				Screen.fullScreen
			});
		}
		if (Futile.instance != null)
		{
			this._oldWidth = Screen.width;
			this._oldHeight = Screen.height;
			this._oldFullscreen = Screen.fullScreen;
		}
	}

	// Token: 0x06002176 RID: 8566 RVA: 0x000D815C File Offset: 0x000D635C
	public void Update()
	{
		if (this._validateFrame < 0)
		{
			return;
		}
		int frameCount = Time.frameCount;
		if (this._fullscreenFrame != -1 && frameCount >= this._fullscreenFrame)
		{
			global::Metro.Debug.Log("ResolutionChange: Forcing to fullscreen on frame {0}.", new object[] { frameCount });
			Screen.fullScreen = this._fullscreen;
			this._fullscreenFrame = -1;
		}
		if (this._switchFrame != -1 && frameCount >= this._switchFrame)
		{
			if (this._displayIndex != -1)
			{
				global::Metro.Debug.Log("ResolutionChange: Switching to display {0} on frame {1}.", new object[] { this._displayIndex, frameCount });
				if (!Application.isEditor)
				{
					NativeExtensions.setActiveDisplay(this._displayIndex);
				}
				global::Metro.Resolution.ClearResolutions();
				this._didDisplayChange = true;
			}
			else if (this._didDisplayChange)
			{
				List<global::Metro.Resolution> resolutions = global::Metro.Resolution.GetResolutions();
				int num = resolutions.Count - 1;
				if (num > -1 && (this._fullscreen || this._width > resolutions[num].Width || this._height > resolutions[num].Height))
				{
					this._width = resolutions[num].Width;
					this._height = resolutions[num].Height;
					global::Metro.Debug.Log("ResolutionChange: Native resolution on new display is {0}x{1} on frame {2}.", new object[] { this._width, this._height, frameCount });
				}
				if (!this._fullscreen && !Application.isEditor)
				{
					NativeExtensions.resizeWindow(this._width, this._height);
				}
			}
			global::Metro.Debug.Log("ResolutionChange: Setting resolution to {0}x{1} {2} on frame {3} ...", new object[]
			{
				this._width,
				this._height,
				ResolutionChange.GetFullscreenString(this._fullscreen),
				frameCount
			});
			Screen.SetResolution(this._width, this._height, this._fullscreen);
			global::Metro.Debug.Log("ResolutionChange: ... new resolution is {0}x{1} {2}.", new object[]
			{
				Screen.width,
				Screen.height,
				ResolutionChange.GetFullscreenString(Screen.fullScreen)
			});
			if (this._displayIndex == -1)
			{
				this._switchFrame = -1;
			}
			else
			{
				this._displayIndex = -1;
				global::Metro.Debug.Log("ResolutionChange: Attempting resolution change again.");
				this._switchFrame = Time.frameCount + 1;
				this._validateFrame = this._switchFrame + 1;
			}
		}
		if (frameCount >= this._validateFrame)
		{
			if (this._validateTime < 0f)
			{
				this._validateTime = Time.realtimeSinceStartup;
				global::Metro.Debug.Log("ResolutionChange: Validating resolution change from {0}s on frame {1}.", new object[] { this._validateTime, this._validateFrame });
			}
			int width = Screen.width;
			int height = Screen.height;
			bool flag = false;
			if (width != this._oldWidth || height != this._oldHeight)
			{
				if (width == this._unstableWidth && height == this._unstableHeight)
				{
					if (Time.realtimeSinceStartup - this._unstableResolutionTime > 0.1f)
					{
						global::Metro.Debug.Log("ResolutionChange: Determined that new resolution {0}x{1} is now stable at {2}s.", new object[]
						{
							this._unstableWidth,
							this._unstableHeight,
							Time.realtimeSinceStartup
						});
						flag = true;
					}
				}
				else
				{
					this._unstableWidth = width;
					this._unstableHeight = height;
					this._unstableResolutionTime = Time.realtimeSinceStartup;
					global::Metro.Debug.Log("ResolutionChange: Detected resolution change to {0}x{1} at {2}s.", new object[] { width, height, this._unstableResolutionTime });
				}
			}
			else if (width == this._width && height == this._height)
			{
				global::Metro.Debug.Log("ResolutionChange: Not waiting to validate resolution because the screen is already {0}x{1}.", new object[] { this._width, this._height });
				flag = true;
			}
			if (flag || Time.realtimeSinceStartup - this._validateTime > 2f)
			{
				if (!flag)
				{
					global::Metro.Debug.Log("ResolutionChange: Couldn't wait for the new resolution to stabilise.");
				}
				this._width = Screen.width;
				this._height = Screen.height;
				this._fullscreen = Screen.fullScreen;
				this._validateFrame = -1;
				if (!this._fullscreen && !Application.isEditor)
				{
					NativeExtensions.resizeWindow(this._width, this._height);
				}
				global::Metro.Debug.Log("ResolutionChange: Validated new resolution of {0}x{1} on frame {2}.", new object[]
				{
					this._width,
					this._height,
					Time.frameCount
				});
			}
		}
	}

	// Token: 0x17000853 RID: 2131
	// (get) Token: 0x06002177 RID: 8567 RVA: 0x000D85D5 File Offset: 0x000D67D5
	public int Width
	{
		get
		{
			return this._width;
		}
	}

	// Token: 0x17000854 RID: 2132
	// (get) Token: 0x06002178 RID: 8568 RVA: 0x000D85DD File Offset: 0x000D67DD
	public int Height
	{
		get
		{
			return this._height;
		}
	}

	// Token: 0x17000855 RID: 2133
	// (get) Token: 0x06002179 RID: 8569 RVA: 0x000D85E5 File Offset: 0x000D67E5
	public bool IsFullscreen
	{
		get
		{
			return this._fullscreen;
		}
	}

	// Token: 0x17000856 RID: 2134
	// (get) Token: 0x0600217A RID: 8570 RVA: 0x000D85ED File Offset: 0x000D67ED
	public int Display
	{
		get
		{
			return this._displayIndex;
		}
	}

	// Token: 0x17000857 RID: 2135
	// (get) Token: 0x0600217B RID: 8571 RVA: 0x000D85F5 File Offset: 0x000D67F5
	public bool HasChanged
	{
		get
		{
			return this._validateFrame < 0;
		}
	}

	// Token: 0x17000858 RID: 2136
	// (get) Token: 0x0600217C RID: 8572 RVA: 0x000D8600 File Offset: 0x000D6800
	public bool DidResolutionChange
	{
		get
		{
			global::Metro.Debug.Log("ResolutionChange: Did resolution change? {0}x{1} to {2}x{3}.", new object[] { this._oldWidth, this._oldHeight, this._width, this._height });
			return this._width != this._oldWidth || this._height != this._oldHeight || this._fullscreen != this._oldFullscreen || this._didDisplayChange;
		}
	}

	// Token: 0x0600217D RID: 8573 RVA: 0x000D8688 File Offset: 0x000D6888
	public static int GetNativeResolutionIndex(global::UnityEngine.Resolution[] resolutions)
	{
		int num = -1;
		for (int i = 0; i < resolutions.Length; i++)
		{
			if (num == -1 || resolutions[i].width > resolutions[num].width || (resolutions[i].width == resolutions[num].width && resolutions[i].height > resolutions[num].height))
			{
				num = i;
			}
		}
		return num;
	}

	// Token: 0x0600217E RID: 8574 RVA: 0x000D86FA File Offset: 0x000D68FA
	private static string GetFullscreenString(bool fullscreen)
	{
		if (!fullscreen)
		{
			return "windowed";
		}
		return "fullscreen";
	}

	// Token: 0x0400166F RID: 5743
	private int _width;

	// Token: 0x04001670 RID: 5744
	private int _height;

	// Token: 0x04001671 RID: 5745
	private bool _fullscreen;

	// Token: 0x04001672 RID: 5746
	private int _displayIndex;

	// Token: 0x04001673 RID: 5747
	private int _fullscreenFrame;

	// Token: 0x04001674 RID: 5748
	private int _switchFrame;

	// Token: 0x04001675 RID: 5749
	private int _validateFrame;

	// Token: 0x04001676 RID: 5750
	private float _validateTime = -1f;

	// Token: 0x04001677 RID: 5751
	private const float VALIDATION_TIMEOUT = 2f;

	// Token: 0x04001678 RID: 5752
	private float _unstableResolutionTime;

	// Token: 0x04001679 RID: 5753
	private const float RESOLUTION_STABILITY_DURATION = 0.1f;

	// Token: 0x0400167A RID: 5754
	private int _unstableWidth;

	// Token: 0x0400167B RID: 5755
	private int _unstableHeight;

	// Token: 0x0400167C RID: 5756
	private int _oldWidth = -1;

	// Token: 0x0400167D RID: 5757
	private int _oldHeight = -1;

	// Token: 0x0400167E RID: 5758
	private bool _oldFullscreen;

	// Token: 0x0400167F RID: 5759
	private bool _didDisplayChange;
}

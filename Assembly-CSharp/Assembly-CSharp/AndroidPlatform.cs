using System;
using System.IO;
using Metro;
using UnityEngine;

// Token: 0x0200028C RID: 652
public class AndroidPlatform : Platform
{
	// Token: 0x06001C93 RID: 7315 RVA: 0x000C552C File Offset: 0x000C372C
	public override bool Start()
	{
		base.Id = "android";
		base.HistogramPlatformId = "arcade";
		if (Application.platform == RuntimePlatform.Android)
		{
			this.nativeLocale = new AndroidJavaObject("com.dinopoloclub.minimetro.extensions.Locale", Array.Empty<object>());
			this.nativeHapticEngine = new AndroidJavaObject("com.dinopoloclub.minimetro.extensions.HapticEngine", Array.Empty<object>());
			this.nativeShareTool = new AndroidJavaObject("com.dinopoloclub.minimetro.extensions.ShareTool", Array.Empty<object>());
		}
		return base.Start();
	}

	// Token: 0x06001C94 RID: 7316 RVA: 0x00004B87 File Offset: 0x00002D87
	public override void Update()
	{
	}

	// Token: 0x17000753 RID: 1875
	// (get) Token: 0x06001C95 RID: 7317 RVA: 0x000C559D File Offset: 0x000C379D
	// (set) Token: 0x06001C96 RID: 7318 RVA: 0x000C55A5 File Offset: 0x000C37A5
	public override bool IsIdleTimerDisabled
	{
		get
		{
			return this.isIdleTimerDisabled;
		}
		set
		{
			this.isIdleTimerDisabled = value;
			Screen.sleepTimeout = (value ? (-1) : (-2));
		}
	}

	// Token: 0x17000754 RID: 1876
	// (get) Token: 0x06001C97 RID: 7319 RVA: 0x000C55BC File Offset: 0x000C37BC
	public override string LocaleId
	{
		get
		{
			if (this.nativeLocale != null)
			{
				int num = this.nativeLocale.Call<int>("getLocaleCount", Array.Empty<object>());
				for (int i = 0; i < num; i++)
				{
					string text = this.nativeLocale.Call<string>("getLocale", new object[] { i });
					global::Metro.Debug.Log("AndroidPlatform: Platform locale #{0} is {1}.", new object[] { i, text });
					Locale locale = LocaleDatabase.Instance.MatchLocale(text);
					if (locale != null)
					{
						global::Metro.Debug.Log("AndroidPlatform: Found a match, as {0}.", new object[] { locale.Id });
						return locale.Id;
					}
				}
			}
			return this.DefaultLocaleId;
		}
	}

	// Token: 0x17000755 RID: 1877
	// (get) Token: 0x06001C98 RID: 7320 RVA: 0x000C5668 File Offset: 0x000C3868
	public override LocalizedString ScreenshotMessage
	{
		get
		{
			return new LocalizedString(LocaleDatabase.Instance.CurrentLocale, null);
		}
	}

	// Token: 0x06001C99 RID: 7321 RVA: 0x000C567A File Offset: 0x000C387A
	public override bool SaveScreenshot(Texture2D screenshot, CityDefinition city, string tag)
	{
		return this.nativeShareTool != null && this.ShareFile(screenshot.EncodeToPNG(), this.nativeShareTool.Call<string>("getPhotoPath", Array.Empty<object>()), "image/png");
	}

	// Token: 0x06001C9A RID: 7322 RVA: 0x000C56AC File Offset: 0x000C38AC
	public override bool SaveGIF(byte[] gifData, string tag)
	{
		return this.nativeShareTool != null && this.ShareFile(gifData, this.nativeShareTool.Call<string>("getMoviePath", Array.Empty<object>()), "image/gif");
	}

	// Token: 0x17000756 RID: 1878
	// (get) Token: 0x06001C9B RID: 7323 RVA: 0x000C5668 File Offset: 0x000C3868
	public override LocalizedString GIFMessage
	{
		get
		{
			return new LocalizedString(LocaleDatabase.Instance.CurrentLocale, null);
		}
	}

	// Token: 0x06001C9C RID: 7324 RVA: 0x000C56DC File Offset: 0x000C38DC
	private bool ShareFile(byte[] fileData, string filepath, string mimetype)
	{
		bool flag;
		try
		{
			if (this.nativeShareTool == null)
			{
				flag = false;
			}
			else
			{
				using (FileStream fileStream = File.Open(filepath, FileMode.Create))
				{
					if (fileStream == null)
					{
						flag = false;
					}
					else
					{
						using (BinaryWriter binaryWriter = new BinaryWriter(fileStream))
						{
							if (binaryWriter == null)
							{
								return false;
							}
							binaryWriter.Write(fileData);
						}
						this.nativeShareTool.Call("shareFile", new object[]
						{
							filepath,
							mimetype,
							LocaleDatabase.Instance.CurrentLocale.GetString(StringId.SHARE).localString
						});
						flag = true;
					}
				}
			}
		}
		catch (Exception ex)
		{
			global::Metro.Debug.Log("Failed to save screenshot.");
			global::Metro.Debug.Log(ex.ToString());
			flag = false;
		}
		return flag;
	}

	// Token: 0x06001C9D RID: 7325 RVA: 0x000C57BC File Offset: 0x000C39BC
	public override float GetMaximumAspectRatio()
	{
		return 1.7777778f;
	}

	// Token: 0x17000757 RID: 1879
	// (get) Token: 0x06001C9E RID: 7326 RVA: 0x0000F230 File Offset: 0x0000D430
	public override bool HasHapticEngine
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06001C9F RID: 7327 RVA: 0x000C57C4 File Offset: 0x000C39C4
	public override void TriggerHapticEvent(Platform.HapticEventType eventType)
	{
		if (!Profile.Instance.UseHaptic)
		{
			return;
		}
		if (this.nativeHapticEngine == null)
		{
			return;
		}
		try
		{
			switch (eventType)
			{
			case Platform.HapticEventType.LinkStation:
				this.nativeHapticEngine.Call("performPositiveFeedback", Array.Empty<object>());
				break;
			case Platform.HapticEventType.UnlinkStation:
			case Platform.HapticEventType.CloseLine:
				this.nativeHapticEngine.Call("performNegativeFeedback", Array.Empty<object>());
				break;
			case Platform.HapticEventType.AssetHover:
				this.nativeHapticEngine.Call("performLightFeedback", Array.Empty<object>());
				break;
			}
		}
		catch (AndroidJavaException ex)
		{
			global::Metro.Debug.LogWarning("Caught Java exception.\n{0}", new object[] { ex });
		}
	}

	// Token: 0x040013ED RID: 5101
	private AndroidJavaObject nativeLocale;

	// Token: 0x040013EE RID: 5102
	private AndroidJavaObject nativeHapticEngine;

	// Token: 0x040013EF RID: 5103
	private AndroidJavaObject nativeShareTool;

	// Token: 0x040013F0 RID: 5104
	private bool isIdleTimerDisabled;
}

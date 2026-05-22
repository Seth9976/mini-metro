using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x020000F1 RID: 241
public class Bootstrap : MonoBehaviour
{
	// Token: 0x06000875 RID: 2165 RVA: 0x000329AD File Offset: 0x00030BAD
	private void Start()
	{
		global::Metro.Debug.Log("Bootstrap: Loading profile.");
		Profile.Instance.LoadLocal();
		if (Screen.fullScreen == Profile.Instance.IsScreenWindowed)
		{
			this.delay = 60;
		}
	}

	// Token: 0x06000876 RID: 2166 RVA: 0x000329E0 File Offset: 0x00030BE0
	private void Update()
	{
		if (this.delay > 0)
		{
			this.delay--;
			return;
		}
		if (this.resolutionChange == null)
		{
			this.resolutionChange = this.SelectResolution();
		}
		this.resolutionChange.Update();
		if (this.resolutionChange.HasChanged)
		{
			Profile.Instance.ScreenWidth = this.resolutionChange.Width;
			Profile.Instance.ScreenHeight = this.resolutionChange.Height;
			Profile.Instance.IsScreenWindowed = !this.resolutionChange.IsFullscreen;
			Profile.Instance.DisplayIndex = NativeExtensions.getActiveDisplayIndex();
			Profile.Instance.SaveLocal();
			string text = "metro";
			global::Metro.Debug.Log("Bootstrap: Loading '{0}' scene on frame {1}.", new object[]
			{
				text,
				Time.frameCount
			});
			SceneManager.LoadScene(text);
		}
	}

	// Token: 0x06000877 RID: 2167 RVA: 0x00032AC0 File Offset: 0x00030CC0
	private ResolutionChange SelectResolution()
	{
		global::Metro.Debug.Log("Bootstrap: Selecting resolution.");
		List<global::Metro.Resolution> resolutions = global::Metro.Resolution.GetResolutions();
		int num = Profile.Instance.ScreenWidth;
		int num2 = Profile.Instance.ScreenHeight;
		bool flag = !Profile.Instance.IsScreenWindowed;
		int num3 = Profile.Instance.DisplayIndex;
		bool flag2 = true;
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		if (commandLineArgs != null)
		{
			for (int i = 0; i < commandLineArgs.Length; i++)
			{
				int num8;
				if (commandLineArgs[i] == "-width")
				{
					int num4;
					if (i != commandLineArgs.Length - 1 && int.TryParse(commandLineArgs[i + 1], out num4))
					{
						num = num4;
						i++;
					}
				}
				else if (commandLineArgs[i] == "-height")
				{
					int num5;
					if (i != commandLineArgs.Length - 1 && int.TryParse(commandLineArgs[i + 1], out num5))
					{
						num2 = num5;
						i++;
					}
				}
				else if (commandLineArgs[i] == "-fullscreen")
				{
					int num6;
					if (i != commandLineArgs.Length - 1 && int.TryParse(commandLineArgs[i + 1], out num6))
					{
						flag = num6 != 0;
						i++;
					}
				}
				else if (commandLineArgs[i] == "-display")
				{
					int num7;
					if (i != commandLineArgs.Length - 1 && int.TryParse(commandLineArgs[i + 1], out num7))
					{
						num3 = num7;
						i++;
					}
				}
				else if (commandLineArgs[i] == "-vsync" && i != commandLineArgs.Length - 1 && int.TryParse(commandLineArgs[i + 1], out num8))
				{
					flag2 = num8 > 0;
					i++;
				}
			}
		}
		if (!flag2)
		{
			QualitySettings.vSyncCount = 0;
			Application.targetFrameRate = -1;
		}
		if (num >= 0 && num < global::Metro.Resolution.MinWidth)
		{
			global::Metro.Debug.Log("Bootstrap: Forcing window width from {0} to minimum of {1}.", new object[]
			{
				num,
				global::Metro.Resolution.MinWidth
			});
			num = global::Metro.Resolution.MinWidth;
		}
		if (num2 >= 0 && num2 < global::Metro.Resolution.MinHeight)
		{
			global::Metro.Debug.Log("Bootstrap: Forcing window height from {0} to minimum of {1}.", new object[]
			{
				num2,
				global::Metro.Resolution.MinHeight
			});
			num2 = global::Metro.Resolution.MinHeight;
		}
		int displayCount = NativeExtensions.getDisplayCount();
		int activeDisplayIndex = NativeExtensions.getActiveDisplayIndex();
		global::Metro.Debug.Log("Bootstrap: Found {0} display{1}. Active display is {2}, selected display is {3}.", new object[]
		{
			displayCount,
			(displayCount == 1) ? "" : "s",
			activeDisplayIndex,
			num3
		});
		num3 = Mathf.Min(num3, displayCount - 1);
		global::Metro.Debug.Log("Bootstrap: Desired resolution is {0}x{1} {2} on display {3}.", new object[]
		{
			num,
			num2,
			flag ? "fullscreen" : "window",
			num3
		});
		if (flag && num3 != activeDisplayIndex)
		{
			num = -1;
			num2 = -1;
		}
		else
		{
			num3 = -1;
		}
		if (num > 0 && num2 > 0)
		{
			if (!flag)
			{
				num = Mathf.Min(Screen.currentResolution.width, num);
				num2 = Mathf.Min(Screen.currentResolution.height, num2);
				global::Metro.Debug.Log("Bootstrap: Switching to {0}x{1} window within {2}x{3} desktop.", new object[]
				{
					num,
					num2,
					Screen.currentResolution.width,
					Screen.currentResolution.height
				});
			}
			else
			{
				bool flag3 = false;
				for (int j = 0; j < resolutions.Count; j++)
				{
					if (resolutions[j].Width == num && resolutions[j].Height == num2)
					{
						flag3 = true;
						break;
					}
				}
				if (flag3)
				{
					global::Metro.Debug.Log("Bootstrap: Switching to {0}x{1} fullscreen (validated).", new object[] { num, num2 });
				}
				else
				{
					global::Metro.Debug.Log("Bootstrap: Switching to native fullscreen, as {0}x{1} did not validate.", new object[] { num, num2 });
					num = -1;
					num2 = -1;
				}
			}
		}
		if (num3 == -1 && (num == -1 || num2 == -1))
		{
			int num9 = resolutions.Count - 1;
			if (num9 != -1)
			{
				num = resolutions[num9].Width;
				num2 = resolutions[num9].Height;
				flag = true;
				global::Metro.Debug.Log("Bootstrap: Selected {0}x{1} as native resolution.", new object[] { num, num2 });
			}
			else
			{
				num = global::Metro.Resolution.MinWidth;
				num2 = global::Metro.Resolution.MinHeight;
				flag = false;
				global::Metro.Debug.Log("Bootstrap: Unable to find native resolution. Falling back to {0}x{1} window.", new object[] { num, num2 });
			}
		}
		return new ResolutionChange(num, num2, flag, num3);
	}

	// Token: 0x04000507 RID: 1287
	private ResolutionChange resolutionChange;

	// Token: 0x04000508 RID: 1288
	private int delay = 1;
}

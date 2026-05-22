using System;
using AntiAddiction.StandAlone;

// Token: 0x02000293 RID: 659
public class GameCenterChinaPlatform : GameCenterPlatform
{
	// Token: 0x1700075B RID: 1883
	// (get) Token: 0x06001CDF RID: 7391 RVA: 0x0000F230 File Offset: 0x0000D430
	public override bool SupportsAntiAddictionProfiles
	{
		get
		{
			return true;
		}
	}

	// Token: 0x1700075C RID: 1884
	// (get) Token: 0x06001CE0 RID: 7392 RVA: 0x00003D18 File Offset: 0x00001F18
	public override bool SupportsSocialMediaLinks
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06001CE1 RID: 7393 RVA: 0x000C60E8 File Offset: 0x000C42E8
	public override bool Start()
	{
		this.onAntiAddictionResult = (Action<int, string>)Delegate.Combine(this.onAntiAddictionResult, new Action<int, string>(this.onAntiAddictionHandler));
		AntiAddiction.init(this.onAntiAddictionResult);
		AntiAddiction.saveBizIdAndSku("2100005153", "5801");
		this.config = new AntiAddictionConfig.Builder().UseSdkRealName(true).UseSdkPaymentLimit(true).UseSdkOnlineTimeLimit(true)
			.ShowSwitchAccountButton(false)
			.Build();
		AntiAddiction.fuctionConfig(this.config);
		AntiAddiction.closeCheckID();
		return base.Start();
	}

	// Token: 0x06001CE2 RID: 7394 RVA: 0x000C616F File Offset: 0x000C436F
	public override void OnActiveChange(bool isActive)
	{
		base.OnActiveChange(isActive);
		if (isActive)
		{
			AntiAddiction.onResume();
			return;
		}
		AntiAddiction.onStop();
	}

	// Token: 0x06001CE3 RID: 7395 RVA: 0x000C6186 File Offset: 0x000C4386
	public void OpenAntiAddictionLogin()
	{
		AntiAddiction.openRealName();
	}

	// Token: 0x06001CE4 RID: 7396 RVA: 0x000C618D File Offset: 0x000C438D
	public override void AntiAddictionLogout()
	{
		AntiAddiction.logout();
	}

	// Token: 0x06001CE5 RID: 7397 RVA: 0x000C6194 File Offset: 0x000C4394
	public override void OnAntiAddictionProfileLogin(string aaProfileId)
	{
		this.reachedTimeLimit = false;
		base.OnAaAsyncFunctionStart();
		AntiAddiction.checkLogin(aaProfileId);
	}

	// Token: 0x06001CE6 RID: 7398 RVA: 0x000C61AC File Offset: 0x000C43AC
	private void onAntiAddictionHandler(int resultCode, string msg)
	{
		if (resultCode == 500)
		{
			this.callbackStatus = "Successfully Entered Game";
			if (!Profile.Instance.ActiveAaProfile.IsSaved)
			{
				base.OnAaProfileCreated();
			}
			else if (Profile.Instance.ActiveAaProfile.IsEditing)
			{
				base.OnAaProfileEdit();
			}
			else
			{
				base.OnAaProfileLogin();
			}
			base.OnAaAsyncFunctionEnd();
		}
		else if (resultCode == 1000)
		{
			this.callbackStatus = "Click to Switch Account";
		}
		else if (resultCode == 1020)
		{
			this.callbackStatus = "Unlimited Payment";
		}
		else if (resultCode == 1025)
		{
			this.callbackStatus = "Restricted Payment";
		}
		else if (resultCode == 1030)
		{
			this.callbackStatus = "Time Limit Reached";
			this.reachedTimeLimit = true;
			base.OnAaTimeLimitReached();
		}
		else if (resultCode == 1060)
		{
			this.callbackStatus = "Open Real Name Window";
		}
		else if (resultCode == 1080)
		{
			this.callbackStatus = "Unlimited Chat";
		}
		else if (resultCode == 1500)
		{
			this.callbackStatus = "User Type Changed";
		}
		else if (resultCode == 2000)
		{
			this.callbackStatus = "SDK Window Shown";
		}
		else if (resultCode == 2500)
		{
			this.callbackStatus = "SDK Window Dismissed";
		}
		else if (resultCode == 3001)
		{
			if (this.reachedTimeLimit)
			{
				return;
			}
			this.last3001Msg = string.Format("{0}: {1}", DateTime.Now, msg);
			string[] array = msg.Split('+', StringSplitOptions.None);
			string text = array[0];
			AntiAddictionUserType antiAddictionUserType = (AntiAddictionUserType)int.Parse(array[1]);
			string text2 = array[2];
			AaProfileData aaProfileData = null;
			foreach (AaProfileData aaProfileData2 in Profile.Instance.AllAaProfiles())
			{
				if (aaProfileData2 != Profile.Instance.ActiveAaProfile && aaProfileData2.RealNameId == text2)
				{
					aaProfileData = aaProfileData2;
					break;
				}
			}
			if (aaProfileData != null)
			{
				Profile.Instance.SelectAaProfile(aaProfileData);
				return;
			}
			if (string.IsNullOrWhiteSpace(text2) && !Profile.Instance.ActiveAaProfile.IsSaved)
			{
				AntiAddiction.openRealName();
			}
			else
			{
				if (!Profile.Instance.ActiveAaProfile.IsSaved)
				{
					Profile.Instance.ActiveAaProfile.RealNameId = text2;
				}
				AntiAddiction.login(text, (int)antiAddictionUserType, text2);
			}
		}
		else if (resultCode == 1010)
		{
			this.callbackStatus = "Real Name Success";
			if (!Profile.Instance.ActiveAaProfile.IsSaved)
			{
				string id = Profile.Instance.ActiveAaProfile.Id;
				this.AntiAddictionLogout();
				this.OnAntiAddictionProfileLogin(id);
			}
			base.OnAaAsyncFunctionEnd();
		}
		else if (resultCode == 1015)
		{
			this.callbackStatus = "Real Name Fail";
			base.OnAaAsyncFunctionEnd();
		}
		else
		{
			this.callbackStatus = "Unknown result code: " + resultCode.ToString();
		}
		if (resultCode != 3001)
		{
			this.callbackStatus = this.callbackStatus + " msg: " + msg;
		}
	}

	// Token: 0x1700075D RID: 1885
	// (get) Token: 0x06001CE7 RID: 7399 RVA: 0x000C64A0 File Offset: 0x000C46A0
	public override string LocaleId
	{
		get
		{
			return "zh_CN";
		}
	}

	// Token: 0x040013F6 RID: 5110
	public Action<int, string> onAntiAddictionResult;

	// Token: 0x040013F7 RID: 5111
	public string callbackStatus = "None";

	// Token: 0x040013F8 RID: 5112
	public string last3001Msg = "No 3001 yet";

	// Token: 0x040013F9 RID: 5113
	private bool reachedTimeLimit;

	// Token: 0x040013FA RID: 5114
	private AntiAddictionConfig config;
}

using System;
using System.Collections;
using System.Reflection;
using System.Text;
using Unity.Cloud.UserReporting;
using Unity.Cloud.UserReporting.Client;
using Unity.Cloud.UserReporting.Plugin;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Token: 0x02000342 RID: 834
public class UserReportingScript : MonoBehaviour
{
	// Token: 0x060022D9 RID: 8921 RVA: 0x000DDB6C File Offset: 0x000DBD6C
	public UserReportingScript()
	{
		this.UserReportSubmitting = new UnityEvent();
		this.unityUserReportingUpdater = new UnityUserReportingUpdater();
	}

	// Token: 0x170008C4 RID: 2244
	// (get) Token: 0x060022DA RID: 8922 RVA: 0x000DDB8A File Offset: 0x000DBD8A
	// (set) Token: 0x060022DB RID: 8923 RVA: 0x000DDB92 File Offset: 0x000DBD92
	public UserReport CurrentUserReport { get; private set; }

	// Token: 0x170008C5 RID: 2245
	// (get) Token: 0x060022DC RID: 8924 RVA: 0x000DDB9B File Offset: 0x000DBD9B
	public UserReportingState State
	{
		get
		{
			if (this.CurrentUserReport != null)
			{
				if (this.IsInSilentMode)
				{
					return UserReportingState.Idle;
				}
				if (this.isSubmitting)
				{
					return UserReportingState.SubmittingForm;
				}
				return UserReportingState.ShowingForm;
			}
			else
			{
				if (this.isCreatingUserReport)
				{
					return UserReportingState.CreatingUserReport;
				}
				return UserReportingState.Idle;
			}
		}
	}

	// Token: 0x060022DD RID: 8925 RVA: 0x000DDBC6 File Offset: 0x000DBDC6
	public void CancelUserReport()
	{
		this.CurrentUserReport = null;
		this.ClearForm();
	}

	// Token: 0x060022DE RID: 8926 RVA: 0x000DDBD5 File Offset: 0x000DBDD5
	private IEnumerator ClearError()
	{
		yield return new WaitForSeconds(10f);
		this.isShowingError = false;
		yield break;
	}

	// Token: 0x060022DF RID: 8927 RVA: 0x000DDBE4 File Offset: 0x000DBDE4
	private void ClearForm()
	{
		this.SummaryInput.text = null;
		this.DescriptionInput.text = null;
	}

	// Token: 0x060022E0 RID: 8928 RVA: 0x000DDC00 File Offset: 0x000DBE00
	public void CreateUserReport()
	{
		if (this.isCreatingUserReport)
		{
			return;
		}
		this.isCreatingUserReport = true;
		UnityUserReporting.CurrentClient.TakeScreenshot(2048, 2048, delegate(UserReportScreenshot s)
		{
		});
		UnityUserReporting.CurrentClient.TakeScreenshot(512, 512, delegate(UserReportScreenshot s)
		{
		});
		UnityUserReporting.CurrentClient.CreateUserReport(delegate(UserReport br)
		{
			if (string.IsNullOrEmpty(br.ProjectIdentifier))
			{
				Debug.LogWarning("The user report's project identifier is not set. Please setup cloud services using the Services tab or manually specify a project identifier when calling UnityUserReporting.Configure().");
			}
			br.Attachments.Add(new UserReportAttachment("Sample Attachment.txt", "SampleAttachment.txt", "text/plain", Encoding.UTF8.GetBytes("This is a sample attachment.")));
			string text = "Unknown";
			string text2 = "0.0";
			foreach (UserReportNamedValue userReportNamedValue in br.DeviceMetadata)
			{
				if (userReportNamedValue.Name == "Platform")
				{
					text = userReportNamedValue.Value;
				}
				if (userReportNamedValue.Name == "Version")
				{
					text2 = userReportNamedValue.Value;
				}
			}
			br.Dimensions.Add(new UserReportNamedValue("Platform.Version", string.Format("{0}.{1}", text, text2)));
			this.CurrentUserReport = br;
			this.isCreatingUserReport = false;
			this.SetThumbnail(br);
			if (this.IsInSilentMode)
			{
				this.SubmitUserReport();
			}
		});
	}

	// Token: 0x060022E1 RID: 8929 RVA: 0x000DDC99 File Offset: 0x000DBE99
	private UserReportingClientConfiguration GetConfiguration()
	{
		return new UserReportingClientConfiguration();
	}

	// Token: 0x060022E2 RID: 8930 RVA: 0x000DDCA0 File Offset: 0x000DBEA0
	public bool IsSubmitting()
	{
		return this.isSubmitting;
	}

	// Token: 0x060022E3 RID: 8931 RVA: 0x000DDCA8 File Offset: 0x000DBEA8
	private void SetThumbnail(UserReport userReport)
	{
		if (userReport != null && this.ThumbnailViewer != null)
		{
			byte[] array = Convert.FromBase64String(userReport.Thumbnail.DataBase64);
			Texture2D texture2D = new Texture2D(1, 1);
			texture2D.LoadImage(array);
			this.ThumbnailViewer.sprite = Sprite.Create(texture2D, new Rect(0f, 0f, (float)texture2D.width, (float)texture2D.height), new Vector2(0.5f, 0.5f));
			this.ThumbnailViewer.preserveAspect = true;
		}
	}

	// Token: 0x060022E4 RID: 8932 RVA: 0x000DDD34 File Offset: 0x000DBF34
	private void Start()
	{
		if (Application.isPlaying && global::UnityEngine.Object.FindObjectOfType<EventSystem>() == null)
		{
			GameObject gameObject = new GameObject("EventSystem");
			gameObject.AddComponent<EventSystem>();
			gameObject.AddComponent<StandaloneInputModule>();
		}
		bool flag = false;
		if (this.UserReportingPlatform == UserReportingPlatformType.Async)
		{
			Type type = Assembly.GetExecutingAssembly().GetType("Unity.Cloud.UserReporting.Plugin.Version2018_3.AsyncUnityUserReportingPlatform");
			if (type != null)
			{
				IUserReportingPlatform userReportingPlatform = Activator.CreateInstance(type) as IUserReportingPlatform;
				if (userReportingPlatform != null)
				{
					UnityUserReporting.Configure(userReportingPlatform, this.GetConfiguration());
					flag = true;
				}
			}
		}
		if (!flag)
		{
			UnityUserReporting.Configure(this.GetConfiguration());
		}
		string text = string.Format("https://userreporting.cloud.unity3d.com/api/userreporting/projects/{0}/ping", UnityUserReporting.CurrentClient.ProjectIdentifier);
		UnityUserReporting.CurrentClient.Platform.Post(text, "application/json", Encoding.UTF8.GetBytes("\"Ping\""), delegate(float upload, float download)
		{
		}, delegate(bool result, byte[] bytes)
		{
		});
	}

	// Token: 0x060022E5 RID: 8933 RVA: 0x000DDE34 File Offset: 0x000DC034
	public void SubmitUserReport()
	{
		if (this.isSubmitting || this.CurrentUserReport == null)
		{
			return;
		}
		this.isSubmitting = true;
		if (this.SummaryInput != null)
		{
			this.CurrentUserReport.Summary = this.SummaryInput.text;
		}
		if (this.CategoryDropdown != null)
		{
			string text = this.CategoryDropdown.options[this.CategoryDropdown.value].text;
			this.CurrentUserReport.Dimensions.Add(new UserReportNamedValue("Category", text));
			this.CurrentUserReport.Fields.Add(new UserReportNamedValue("Category", text));
		}
		if (this.DescriptionInput != null)
		{
			UserReportNamedValue userReportNamedValue = default(UserReportNamedValue);
			userReportNamedValue.Name = "Description";
			userReportNamedValue.Value = this.DescriptionInput.text;
			this.CurrentUserReport.Fields.Add(userReportNamedValue);
		}
		this.ClearForm();
		this.RaiseUserReportSubmitting();
		UnityUserReporting.CurrentClient.SendUserReport(this.CurrentUserReport, delegate(float uploadProgress, float downloadProgress)
		{
			if (this.ProgressText != null)
			{
				string text2 = string.Format("{0:P}", uploadProgress);
				this.ProgressText.text = text2;
			}
		}, delegate(bool success, UserReport br2)
		{
			if (!success)
			{
				this.isShowingError = true;
				base.StartCoroutine(this.ClearError());
			}
			this.CurrentUserReport = null;
			this.isSubmitting = false;
		});
	}

	// Token: 0x060022E6 RID: 8934 RVA: 0x000DDF5C File Offset: 0x000DC15C
	private void Update()
	{
		if (this.IsHotkeyEnabled && Input.GetKey(KeyCode.LeftShift) && Input.GetKey(KeyCode.LeftAlt) && Input.GetKeyDown(KeyCode.B))
		{
			this.CreateUserReport();
		}
		UnityUserReporting.CurrentClient.IsSelfReporting = this.IsSelfReporting;
		UnityUserReporting.CurrentClient.SendEventsToAnalytics = this.SendEventsToAnalytics;
		if (this.UserReportButton != null)
		{
			this.UserReportButton.interactable = this.State == UserReportingState.Idle;
		}
		if (this.UserReportForm != null)
		{
			this.UserReportForm.enabled = this.State == UserReportingState.ShowingForm;
		}
		if (this.SubmittingPopup != null)
		{
			this.SubmittingPopup.enabled = this.State == UserReportingState.SubmittingForm;
		}
		if (this.ErrorPopup != null)
		{
			this.ErrorPopup.enabled = this.isShowingError;
		}
		this.unityUserReportingUpdater.Reset();
		base.StartCoroutine(this.unityUserReportingUpdater);
	}

	// Token: 0x060022E7 RID: 8935 RVA: 0x000DE055 File Offset: 0x000DC255
	protected virtual void RaiseUserReportSubmitting()
	{
		if (this.UserReportSubmitting != null)
		{
			this.UserReportSubmitting.Invoke();
		}
	}

	// Token: 0x040017CE RID: 6094
	[Tooltip("The category dropdown.")]
	public Dropdown CategoryDropdown;

	// Token: 0x040017CF RID: 6095
	[Tooltip("The description input on the user report form.")]
	public InputField DescriptionInput;

	// Token: 0x040017D0 RID: 6096
	[Tooltip("The UI shown when there's an error.")]
	public Canvas ErrorPopup;

	// Token: 0x040017D1 RID: 6097
	private bool isCreatingUserReport;

	// Token: 0x040017D2 RID: 6098
	[Tooltip("A value indicating whether the hotkey is enabled (Left Alt + Left Shift + B).")]
	public bool IsHotkeyEnabled;

	// Token: 0x040017D3 RID: 6099
	[Tooltip("A value indicating whether the prefab is in silent mode. Silent mode does not show the user report form.")]
	public bool IsInSilentMode;

	// Token: 0x040017D4 RID: 6100
	[Tooltip("A value indicating whether the user report client reports metrics about itself.")]
	public bool IsSelfReporting;

	// Token: 0x040017D5 RID: 6101
	private bool isShowingError;

	// Token: 0x040017D6 RID: 6102
	private bool isSubmitting;

	// Token: 0x040017D7 RID: 6103
	[Tooltip("The display text for the progress text.")]
	public Text ProgressText;

	// Token: 0x040017D8 RID: 6104
	[Tooltip("A value indicating whether the user report client send events to analytics.")]
	public bool SendEventsToAnalytics;

	// Token: 0x040017D9 RID: 6105
	[Tooltip("The UI shown while submitting.")]
	public Canvas SubmittingPopup;

	// Token: 0x040017DA RID: 6106
	[Tooltip("The summary input on the user report form.")]
	public InputField SummaryInput;

	// Token: 0x040017DB RID: 6107
	[Tooltip("The thumbnail viewer on the user report form.")]
	public Image ThumbnailViewer;

	// Token: 0x040017DC RID: 6108
	private UnityUserReportingUpdater unityUserReportingUpdater;

	// Token: 0x040017DD RID: 6109
	[Tooltip("The user report button used to create a user report.")]
	public Button UserReportButton;

	// Token: 0x040017DE RID: 6110
	[Tooltip("The UI for the user report form. Shown after a user report is created.")]
	public Canvas UserReportForm;

	// Token: 0x040017DF RID: 6111
	[Tooltip("The User Reporting platform. Different platforms have different features but may require certain Unity versions or target platforms. The Async platform adds async screenshotting and report creation, but requires Unity 2018.3 and above, the package manager version of Unity User Reporting, and a target platform that supports asynchronous GPU readback such as DirectX.")]
	public UserReportingPlatformType UserReportingPlatform;

	// Token: 0x040017E0 RID: 6112
	[Tooltip("The event raised when a user report is submitting.")]
	public UnityEvent UserReportSubmitting;
}

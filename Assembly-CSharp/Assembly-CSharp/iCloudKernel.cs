using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using AOT;
using Metro;
using UnityEngine;

// Token: 0x020002B0 RID: 688
public class iCloudKernel
{
	// Token: 0x14000010 RID: 16
	// (add) Token: 0x06001DE4 RID: 7652 RVA: 0x000C9C60 File Offset: 0x000C7E60
	// (remove) Token: 0x06001DE5 RID: 7653 RVA: 0x000C9C98 File Offset: 0x000C7E98
	private event Action<string> _userChanged;

	// Token: 0x14000011 RID: 17
	// (add) Token: 0x06001DE6 RID: 7654 RVA: 0x000C9CD0 File Offset: 0x000C7ED0
	// (remove) Token: 0x06001DE7 RID: 7655 RVA: 0x000C9D08 File Offset: 0x000C7F08
	private event Action _filesChanged;

	// Token: 0x14000012 RID: 18
	// (add) Token: 0x06001DE8 RID: 7656 RVA: 0x000C9D40 File Offset: 0x000C7F40
	// (remove) Token: 0x06001DE9 RID: 7657 RVA: 0x000C9D78 File Offset: 0x000C7F78
	private event Action<bool> _loadCompleted;

	// Token: 0x14000013 RID: 19
	// (add) Token: 0x06001DEA RID: 7658 RVA: 0x000C9DB0 File Offset: 0x000C7FB0
	// (remove) Token: 0x06001DEB RID: 7659 RVA: 0x000C9DE8 File Offset: 0x000C7FE8
	private event Action<string> _fileDeleted;

	// Token: 0x14000014 RID: 20
	// (add) Token: 0x06001DEC RID: 7660 RVA: 0x000C9E20 File Offset: 0x000C8020
	// (remove) Token: 0x06001DED RID: 7661 RVA: 0x000C9E58 File Offset: 0x000C8058
	private event Action<string> _userMessageChanged;

	// Token: 0x17000789 RID: 1929
	// (get) Token: 0x06001DEE RID: 7662 RVA: 0x000C9E8D File Offset: 0x000C808D
	public static iCloudKernel Instance
	{
		get
		{
			if (iCloudKernel._instance == null)
			{
				iCloudKernel._instance = new iCloudKernel();
			}
			return iCloudKernel._instance;
		}
	}

	// Token: 0x06001DEF RID: 7663 RVA: 0x000C9EA8 File Offset: 0x000C80A8
	public void Connect()
	{
		if (this._hasConnected)
		{
			return;
		}
		this._hasConnected = true;
		IntPtr intPtr = IntPtr.Zero;
		intPtr = Marshal.GetFunctionPointerForDelegate<Action<string>>(new Action<string>(iCloudKernel.OnLogMessageDelegate));
		string text = "iCloud.nz.co.codepoint.minimetro";
		iCloudKernel.iCloudAttemptLogin(Marshal.GetFunctionPointerForDelegate<Action<string>>(new Action<string>(iCloudKernel.OnUserChangedDelegate)), Marshal.GetFunctionPointerForDelegate<Action<string>>(new Action<string>(iCloudKernel.OnFileWriteCompletedDelegate)), Marshal.GetFunctionPointerForDelegate<Action>(new Action(iCloudKernel.OnFilesChangedDelegate)), Marshal.GetFunctionPointerForDelegate<Action<string>>(new Action<string>(iCloudKernel.OnFileDeletedDelegate)), Marshal.GetFunctionPointerForDelegate<Action<bool>>(new Action<bool>(iCloudKernel.OnLoadCompletedDelegate)), intPtr, Marshal.GetFunctionPointerForDelegate<Action<string>>(new Action<string>(iCloudKernel.OnUserMessageDelegate)), text);
		this._connectionStartTime = Time.realtimeSinceStartup;
		iCloudKernel.AppDelegateSetNotificationCallback(iCloudKernel.iCloudGetFunctionPointerToNotificationCallback());
	}

	// Token: 0x1700078A RID: 1930
	// (get) Token: 0x06001DF0 RID: 7664 RVA: 0x000C9F65 File Offset: 0x000C8165
	public float TimeSinceConnection
	{
		get
		{
			return Time.realtimeSinceStartup - this._connectionStartTime;
		}
	}

	// Token: 0x14000015 RID: 21
	// (add) Token: 0x06001DF1 RID: 7665 RVA: 0x000C9F74 File Offset: 0x000C8174
	// (remove) Token: 0x06001DF2 RID: 7666 RVA: 0x000C9FC4 File Offset: 0x000C81C4
	public event Action<string> UserChanged
	{
		add
		{
			if (this._hasUserChanged)
			{
				value(this._userId);
			}
			lock (this)
			{
				this._userChanged += value;
			}
		}
		remove
		{
			lock (this)
			{
				this._userChanged -= value;
			}
		}
	}

	// Token: 0x14000016 RID: 22
	// (add) Token: 0x06001DF3 RID: 7667 RVA: 0x000CA000 File Offset: 0x000C8200
	// (remove) Token: 0x06001DF4 RID: 7668 RVA: 0x000CA04C File Offset: 0x000C824C
	public event Action FilesChanged
	{
		add
		{
			if (this._haveFilesChanged)
			{
				value();
			}
			lock (this)
			{
				this._filesChanged += value;
			}
		}
		remove
		{
			lock (this)
			{
				this._filesChanged -= value;
			}
		}
	}

	// Token: 0x14000017 RID: 23
	// (add) Token: 0x06001DF5 RID: 7669 RVA: 0x000CA088 File Offset: 0x000C8288
	// (remove) Token: 0x06001DF6 RID: 7670 RVA: 0x000CA0D8 File Offset: 0x000C82D8
	public event Action<bool> LoadCompleted
	{
		add
		{
			if (this._hasLoadCompleted)
			{
				value(this._wasLoadSuccessful);
			}
			lock (this)
			{
				this._loadCompleted += value;
			}
		}
		remove
		{
			lock (this)
			{
				this._loadCompleted -= value;
			}
		}
	}

	// Token: 0x14000018 RID: 24
	// (add) Token: 0x06001DF7 RID: 7671 RVA: 0x000CA114 File Offset: 0x000C8314
	// (remove) Token: 0x06001DF8 RID: 7672 RVA: 0x000CA194 File Offset: 0x000C8394
	public event Action<string> FileDeleted
	{
		add
		{
			foreach (string text in this._deletedFiles)
			{
				value(text);
			}
			lock (this)
			{
				this._fileDeleted += value;
			}
		}
		remove
		{
			lock (this)
			{
				this._fileDeleted -= value;
			}
		}
	}

	// Token: 0x14000019 RID: 25
	// (add) Token: 0x06001DF9 RID: 7673 RVA: 0x000CA1D0 File Offset: 0x000C83D0
	// (remove) Token: 0x06001DFA RID: 7674 RVA: 0x000CA228 File Offset: 0x000C8428
	public event Action<string> UserMessageChanged
	{
		add
		{
			if (!string.IsNullOrEmpty(this._messageStringKey))
			{
				value(this._messageStringKey);
			}
			lock (this)
			{
				this._userMessageChanged += value;
			}
		}
		remove
		{
			lock (this)
			{
				this._userMessageChanged -= value;
			}
		}
	}

	// Token: 0x1400001A RID: 26
	// (add) Token: 0x06001DFB RID: 7675 RVA: 0x000CA264 File Offset: 0x000C8464
	// (remove) Token: 0x06001DFC RID: 7676 RVA: 0x000CA29C File Offset: 0x000C849C
	public event Action<string> FileStored;

	// Token: 0x06001DFD RID: 7677 RVA: 0x000CA2D4 File Offset: 0x000C84D4
	private void OnUserChanged(string newUserId)
	{
		if (this._userId == newUserId && this._hasUserChanged)
		{
			return;
		}
		this._hasUserChanged = true;
		this._userId = newUserId;
		if (string.IsNullOrEmpty(this._userId))
		{
			global::Metro.Debug.Log("iCloud user disconnected.");
		}
		else
		{
			global::Metro.Debug.Log("iCloud user connected with id {0}.", new object[] { this._userId });
		}
		Action<string> userChanged = this._userChanged;
		if (userChanged == null)
		{
			return;
		}
		userChanged(this._userId);
	}

	// Token: 0x06001DFE RID: 7678 RVA: 0x000CA34E File Offset: 0x000C854E
	private void OnFilesChanged()
	{
		global::Metro.Debug.Log("Data changed, processing new files.");
		this._haveFilesChanged = true;
		Action filesChanged = this._filesChanged;
		if (filesChanged == null)
		{
			return;
		}
		filesChanged();
	}

	// Token: 0x06001DFF RID: 7679 RVA: 0x000CA371 File Offset: 0x000C8571
	private void OnLoadCompleted(bool didSucceed)
	{
		if (didSucceed)
		{
			global::Metro.Debug.Log("Load completed with no errors.");
		}
		else
		{
			global::Metro.Debug.Log("Load completed with errors.");
		}
		this._hasLoadCompleted = true;
		this._wasLoadSuccessful = didSucceed;
		Action<bool> loadCompleted = this._loadCompleted;
		if (loadCompleted == null)
		{
			return;
		}
		loadCompleted(this._wasLoadSuccessful);
	}

	// Token: 0x06001E00 RID: 7680 RVA: 0x000CA3B0 File Offset: 0x000C85B0
	private void OnFileDeleted(string deletedFilename)
	{
		global::Metro.Debug.Log("File {0} has been deleted from the database.", new object[] { deletedFilename });
		this._deletedFiles.Add(deletedFilename);
		Action<string> fileDeleted = this._fileDeleted;
		if (fileDeleted == null)
		{
			return;
		}
		fileDeleted(deletedFilename);
	}

	// Token: 0x06001E01 RID: 7681 RVA: 0x000CA3E3 File Offset: 0x000C85E3
	private void OnUserMessage(string messageStringKey)
	{
		global::Metro.Debug.Log("Received message {0}.", new object[] { messageStringKey });
		this._messageStringKey = messageStringKey;
		Action<string> userMessageChanged = this._userMessageChanged;
		if (userMessageChanged == null)
		{
			return;
		}
		userMessageChanged(messageStringKey);
	}

	// Token: 0x06001E02 RID: 7682 RVA: 0x000CA411 File Offset: 0x000C8611
	private void OnFileStored(string filename)
	{
		global::Metro.Debug.Log("File {0} was stored successfully.", new object[] { filename });
		Action<string> fileStored = this.FileStored;
		if (fileStored == null)
		{
			return;
		}
		fileStored(filename);
	}

	// Token: 0x06001E03 RID: 7683 RVA: 0x000CA438 File Offset: 0x000C8638
	[MonoPInvokeCallback(typeof(Action<string>))]
	private static void OnUserChangedDelegate(string userId)
	{
		iCloudKernel instance = iCloudKernel.Instance;
		if (instance == null)
		{
			return;
		}
		instance.OnUserChanged(userId);
	}

	// Token: 0x06001E04 RID: 7684 RVA: 0x000CA44A File Offset: 0x000C864A
	[MonoPInvokeCallback(typeof(Action))]
	private static void OnFilesChangedDelegate()
	{
		iCloudKernel instance = iCloudKernel.Instance;
		if (instance == null)
		{
			return;
		}
		instance.OnFilesChanged();
	}

	// Token: 0x06001E05 RID: 7685 RVA: 0x000CA45B File Offset: 0x000C865B
	[MonoPInvokeCallback(typeof(Action<bool>))]
	private static void OnLoadCompletedDelegate(bool didSucceed)
	{
		iCloudKernel instance = iCloudKernel.Instance;
		if (instance == null)
		{
			return;
		}
		instance.OnLoadCompleted(didSucceed);
	}

	// Token: 0x06001E06 RID: 7686 RVA: 0x000CA46D File Offset: 0x000C866D
	[MonoPInvokeCallback(typeof(Action<string>))]
	private static void OnFileDeletedDelegate(string deletedFilename)
	{
		iCloudKernel instance = iCloudKernel.Instance;
		if (instance == null)
		{
			return;
		}
		instance.OnFileDeleted(deletedFilename);
	}

	// Token: 0x06001E07 RID: 7687 RVA: 0x000CA47F File Offset: 0x000C867F
	[MonoPInvokeCallback(typeof(Action<string>))]
	private static void OnUserMessageDelegate(string messageStringKey)
	{
		iCloudKernel instance = iCloudKernel.Instance;
		if (instance == null)
		{
			return;
		}
		instance.OnUserMessage(messageStringKey);
	}

	// Token: 0x06001E08 RID: 7688 RVA: 0x000C6DA1 File Offset: 0x000C4FA1
	[MonoPInvokeCallback(typeof(Action<string>))]
	private static void OnLogMessageDelegate(string logMessage)
	{
		global::Metro.Debug.Log(logMessage);
	}

	// Token: 0x06001E09 RID: 7689 RVA: 0x000CA491 File Offset: 0x000C8691
	[MonoPInvokeCallback(typeof(Action<string>))]
	private static void OnFileWriteCompletedDelegate(string filename)
	{
		iCloudKernel instance = iCloudKernel.Instance;
		if (instance == null)
		{
			return;
		}
		instance.OnFileStored(filename);
	}

	// Token: 0x06001E0A RID: 7690 RVA: 0x00004B87 File Offset: 0x00002D87
	private static void iCloudAttemptLogin(IntPtr userChangedCallback, IntPtr fileWriteCompletedCallback, IntPtr filesChangedCallback, IntPtr fileDeletedCallback, IntPtr loadCompletedCallback, IntPtr logCallback, IntPtr errorCallback, string containerId)
	{
	}

	// Token: 0x06001E0B RID: 7691 RVA: 0x000CA4A3 File Offset: 0x000C86A3
	private static long iCloudGetFunctionPointerToNotificationCallback()
	{
		return 0L;
	}

	// Token: 0x06001E0C RID: 7692 RVA: 0x00004B87 File Offset: 0x00002D87
	private static void AppDelegateSetNotificationCallback(long functionAddress)
	{
	}

	// Token: 0x04001487 RID: 5255
	private bool _hasConnected;

	// Token: 0x04001488 RID: 5256
	private float _connectionStartTime;

	// Token: 0x04001489 RID: 5257
	private bool _haveFilesChanged;

	// Token: 0x0400148A RID: 5258
	private bool _hasLoadCompleted;

	// Token: 0x0400148B RID: 5259
	private bool _wasLoadSuccessful;

	// Token: 0x0400148C RID: 5260
	private string _userId;

	// Token: 0x0400148D RID: 5261
	private bool _hasUserChanged;

	// Token: 0x0400148E RID: 5262
	private string _messageStringKey;

	// Token: 0x0400148F RID: 5263
	private readonly List<string> _deletedFiles = new List<string>();

	// Token: 0x04001495 RID: 5269
	private static iCloudKernel _instance;
}

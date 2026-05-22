using System;
using System.Collections.Generic;
using System.Net;
using Metro;
using UnityEngine;

// Token: 0x020000F5 RID: 245
public class DeepLinkProcessor
{
	// Token: 0x170001DF RID: 479
	// (get) Token: 0x0600088E RID: 2190 RVA: 0x0003329A File Offset: 0x0003149A
	public bool hasChallengeToUse
	{
		get
		{
			return this.activeChallenge != null;
		}
	}

	// Token: 0x170001E0 RID: 480
	// (get) Token: 0x0600088F RID: 2191 RVA: 0x000332A5 File Offset: 0x000314A5
	// (set) Token: 0x06000890 RID: 2192 RVA: 0x000332AD File Offset: 0x000314AD
	public ChallengeDatabase.ChallengeDefinition activeChallenge { get; private set; }

	// Token: 0x14000008 RID: 8
	// (add) Token: 0x06000891 RID: 2193 RVA: 0x000332B8 File Offset: 0x000314B8
	// (remove) Token: 0x06000892 RID: 2194 RVA: 0x000332F0 File Offset: 0x000314F0
	public event DeepLinkProcessor.ChallengeActivatedHandler ChallengeActivated;

	// Token: 0x06000893 RID: 2195 RVA: 0x00033325 File Offset: 0x00031525
	public void Start()
	{
		if (!string.IsNullOrEmpty(null))
		{
			this.OnDeepLinkActivated(null);
		}
		Application.deepLinkActivated += this.OnDeepLinkActivated;
		if (!string.IsNullOrEmpty(Application.absoluteURL))
		{
			this.OnDeepLinkActivated(Application.absoluteURL);
		}
	}

	// Token: 0x06000894 RID: 2196 RVA: 0x0003335E File Offset: 0x0003155E
	public void End()
	{
		Application.deepLinkActivated -= this.OnDeepLinkActivated;
	}

	// Token: 0x06000895 RID: 2197 RVA: 0x00033374 File Offset: 0x00031574
	public void OnDeepLinkActivated(string url)
	{
		this._deepLinkURL = url;
		this.activeChallenge = null;
		this.parameters.Clear();
		global::Metro.Debug.Log("DeepLinkProcessor Deeplink url received {0}", new object[] { url });
		if (url.Contains("https://api.dinopoloclub.com/1/minimetro/start-challenge/") || url.Contains("https//api.dinopoloclub.com/1/minimetro/start-challenge/"))
		{
			this.ExtractParametersFromUrl();
			this.ProcessParameters();
		}
	}

	// Token: 0x06000896 RID: 2198 RVA: 0x000333D4 File Offset: 0x000315D4
	private void ExtractParametersFromUrl()
	{
		string[] array = new Uri(this._deepLinkURL).Query.TrimStart('?').Split('&', StringSplitOptions.None);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('=', StringSplitOptions.None);
			if (array2.Length == 2)
			{
				this.parameters.Add(array2[0], WebUtility.UrlDecode(array2[1]));
				global::Metro.Debug.Log("DeepLinkProcessor Parameter found: {0} {1}", new object[]
				{
					array2[0],
					array2[1]
				});
			}
		}
	}

	// Token: 0x06000897 RID: 2199 RVA: 0x00033454 File Offset: 0x00031654
	private void ProcessParameters()
	{
		string text;
		if (!this.parameters.TryGetValue("a", out text))
		{
			global::Metro.Debug.LogWarning("DeepLinkProcessor activity parameter invalid. Expected {0}", new object[] { "a" });
			return;
		}
		ChallengeDatabase.ChallengeDefinition challengeDefinition;
		if (!ChallengeDatabase.Instance.TryGetChallenge(text, out challengeDefinition))
		{
			global::Metro.Debug.LogWarning("DeepLinkProcessor Failed to find challengeId  \"{0}\"", new object[] { text });
			return;
		}
		this.activeChallenge = challengeDefinition;
		if (this.ChallengeActivated != null)
		{
			this.ChallengeActivated(this.activeChallenge);
		}
	}

	// Token: 0x06000898 RID: 2200 RVA: 0x000334D2 File Offset: 0x000316D2
	public void ConsumeChallenge()
	{
		this.activeChallenge = null;
	}

	// Token: 0x04000512 RID: 1298
	private const string FALLBACK_URL = "https://api.dinopoloclub.com/1/minimetro/start-challenge/";

	// Token: 0x04000513 RID: 1299
	private const string STRIPPED_FALLBACK_URL = "https//api.dinopoloclub.com/1/minimetro/start-challenge/";

	// Token: 0x04000514 RID: 1300
	private const string ACTIVITY_PARAMETER = "a";

	// Token: 0x04000515 RID: 1301
	private const string TEST_URL = null;

	// Token: 0x04000516 RID: 1302
	private readonly Dictionary<string, string> parameters = new Dictionary<string, string>();

	// Token: 0x04000517 RID: 1303
	private string _deepLinkURL;

	// Token: 0x020000F6 RID: 246
	// (Invoke) Token: 0x0600089B RID: 2203
	public delegate void ChallengeActivatedHandler(ChallengeDatabase.ChallengeDefinition challenge);
}

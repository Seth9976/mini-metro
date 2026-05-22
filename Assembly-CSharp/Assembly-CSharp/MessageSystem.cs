using System;
using System.Collections;
using System.Collections.Generic;
using Metro;
using UnityEngine.Networking;

// Token: 0x02000282 RID: 642
public class MessageSystem : ILocalized
{
	// Token: 0x06001C4C RID: 7244 RVA: 0x000C4B0C File Offset: 0x000C2D0C
	private MessageSystem()
	{
		LocaleDatabase.Instance.AddLocalizedObject(this);
	}

	// Token: 0x06001C4D RID: 7245 RVA: 0x000C4B35 File Offset: 0x000C2D35
	public void LoadMessages()
	{
		this.messages.Clear();
		if (!Main.Instance.RemoteApi.IsEnabled)
		{
			return;
		}
		if (!this.waitingOnFetch)
		{
			Main.Instance.StartCoroutine(this.FetchMessages());
		}
	}

	// Token: 0x06001C4E RID: 7246 RVA: 0x000C4B70 File Offset: 0x000C2D70
	public void Update(float deltaTime)
	{
		if (this.timeTillMessage > 0f)
		{
			this.timeTillMessage -= deltaTime;
			if (this.timeTillMessage <= 0f && this.messages.Count > 0)
			{
				NotificationSystem.Instance.AddNotification(this.messages[0].Text, NotificationSystem.Position.BOTTOM_LEFT, this.messages[0].Link);
				Profile.Instance.MessageViewed(this.messages[0].Id);
				Profile.Instance.Save();
				this.messages.RemoveAt(0);
			}
		}
	}

	// Token: 0x06001C4F RID: 7247 RVA: 0x000C4C15 File Offset: 0x000C2E15
	public void HandleLocaleChanged(Locale newLocale)
	{
		this.LoadMessages();
	}

	// Token: 0x06001C50 RID: 7248 RVA: 0x000C4C1D File Offset: 0x000C2E1D
	public void OnEnterGame()
	{
		this.enteredGame = true;
	}

	// Token: 0x06001C51 RID: 7249 RVA: 0x000C4C26 File Offset: 0x000C2E26
	public void OnEnterMenu()
	{
		if (this.enteredGame && !this.enteredMenu)
		{
			this.enteredMenu = true;
			if (this.messages.Count > 0)
			{
				this.timeTillMessage = MessageSystem.MessageDelay;
			}
		}
	}

	// Token: 0x06001C52 RID: 7250 RVA: 0x000C4C58 File Offset: 0x000C2E58
	private IEnumerator FetchMessages()
	{
		this.waitingOnFetch = true;
		UnityWebRequest www = UnityWebRequest.Get(MessageSystem.url);
		yield return www.SendWebRequest();
		if (www.error == null && www.downloadHandler.text != null)
		{
			JSON.Dictionary dictionary = JSON.LoadFromString(www.downloadHandler.text) as JSON.Dictionary;
			if (dictionary != null)
			{
				JSON.Array array = dictionary.GetArray("messages");
				if (array != null)
				{
					for (int i = 0; i < array.Count; i++)
					{
						Message message = Message.FromJSON(array.GetDictionary(i));
						if (message != null)
						{
							this.messages.Add(message);
						}
					}
				}
			}
		}
		else
		{
			Debug.Log(www.error);
		}
		this.waitingOnFetch = false;
		yield break;
	}

	// Token: 0x17000748 RID: 1864
	// (get) Token: 0x06001C53 RID: 7251 RVA: 0x000C4C67 File Offset: 0x000C2E67
	public static MessageSystem Instance
	{
		get
		{
			if (MessageSystem.instance == null)
			{
				MessageSystem.instance = new MessageSystem();
			}
			return MessageSystem.instance;
		}
	}

	// Token: 0x040013C9 RID: 5065
	private static MessageSystem instance;

	// Token: 0x040013CA RID: 5066
	private bool waitingOnFetch;

	// Token: 0x040013CB RID: 5067
	private List<Message> messages = new List<Message>();

	// Token: 0x040013CC RID: 5068
	private bool enteredGame;

	// Token: 0x040013CD RID: 5069
	private bool enteredMenu;

	// Token: 0x040013CE RID: 5070
	private float timeTillMessage = -1f;

	// Token: 0x040013CF RID: 5071
	private static float MessageDelay = 3f;

	// Token: 0x040013D0 RID: 5072
	private static string url = "https://api.dinopoloclub.com/1/minimetro/messages/";
}

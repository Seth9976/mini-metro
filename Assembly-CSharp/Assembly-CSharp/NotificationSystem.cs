using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000287 RID: 647
public class NotificationSystem : FSingleTouchableInterface, FCapturedTouchableInterface
{
	// Token: 0x06001C79 RID: 7289 RVA: 0x000C4F20 File Offset: 0x000C3120
	public void AddNotification(LocalizedString message, NotificationSystem.Position position = NotificationSystem.Position.BOTTOM_LEFT, string link = null)
	{
		if (this.IsShowingMessage(message))
		{
			return;
		}
		this.notifications.Add(new NotificationSystem.Notification(message, position, link));
	}

	// Token: 0x06001C7A RID: 7290 RVA: 0x000C4F40 File Offset: 0x000C3140
	public void Update(float deltaTime)
	{
		if (this.timer > 0f)
		{
			this.timer -= deltaTime;
		}
		if (this.timer > 0f)
		{
			return;
		}
		if (this.currentNotification != null)
		{
			this.currentNotification.FadeOut(0.45f, 0f);
			this.currentNotification = null;
			this.timer = 2f;
			return;
		}
		if (this.isListeningForInput)
		{
			Futile.touchManager.RemoveSingleTouchTarget(this);
			this.isListeningForInput = false;
			this.currentLink = null;
		}
		if (this.notifications.Count > 0)
		{
			this.ShowNotification(this.notifications[0]);
			this.notifications.RemoveAt(0);
			this.timer = 9f;
		}
	}

	// Token: 0x06001C7B RID: 7291 RVA: 0x000C4FFE File Offset: 0x000C31FE
	public void DismissNotifications()
	{
		if (this.timer > 0f)
		{
			this.timer = 0f;
		}
		this.notifications.Clear();
	}

	// Token: 0x06001C7C RID: 7292 RVA: 0x000C5024 File Offset: 0x000C3224
	private bool IsShowingMessage(LocalizedString message)
	{
		for (int i = 0; i < this.notifications.Count; i++)
		{
			if (this.notifications[i].Message.localString == message.localString)
			{
				return true;
			}
		}
		return this.currentNotification != null && this.currentNotification.Text == message.localString;
	}

	// Token: 0x06001C7D RID: 7293 RVA: 0x000C5090 File Offset: 0x000C3290
	private void ShowNotification(NotificationSystem.Notification notification)
	{
		this.currentNotification = new TextMessage(notification.Message, null, 1);
		if (this.IsVisible)
		{
			Main.Instance.Scene.OverlayStage.AddChild(this.currentNotification);
		}
		NotificationSystem.Position position = notification.Position;
		if (position != NotificationSystem.Position.BOTTOM_LEFT)
		{
			if (position == NotificationSystem.Position.TOP_CENTRE)
			{
				this.currentNotification.x = 0f;
				this.currentNotification.y = Futile.screen.halfHeight - this.currentNotification.Dimensions.height * 0.5f - 50f;
			}
		}
		else
		{
			this.currentNotification.x = -Futile.screen.halfWidth + this.currentNotification.Dimensions.width * 0.5f + 50f;
			this.currentNotification.y = -Futile.screen.halfHeight + this.currentNotification.Dimensions.height * 0.5f + 50f;
		}
		this.currentNotification.Show();
		if (!string.IsNullOrEmpty(notification.Link))
		{
			this.currentLink = notification.Link;
			this.currentLinkPosition = notification.Position;
			if (!this.isListeningForInput)
			{
				Futile.touchManager.AddSingleTouchTarget(this);
				this.isListeningForInput = true;
			}
		}
	}

	// Token: 0x1700074B RID: 1867
	// (get) Token: 0x06001C7E RID: 7294 RVA: 0x000C51E7 File Offset: 0x000C33E7
	// (set) Token: 0x06001C7F RID: 7295 RVA: 0x000C51F0 File Offset: 0x000C33F0
	public bool IsVisible
	{
		get
		{
			return this.isVisible;
		}
		set
		{
			if (this.isVisible == value)
			{
				return;
			}
			this.isVisible = value;
			if (this.currentNotification != null)
			{
				if (this.IsVisible)
				{
					Main.Instance.Scene.OverlayStage.AddChild(this.currentNotification);
					return;
				}
				this.currentNotification.RemoveFromContainer();
			}
		}
	}

	// Token: 0x06001C80 RID: 7296 RVA: 0x000C5244 File Offset: 0x000C3444
	public bool HandleSingleTouchBegan(FTouch touch)
	{
		if (!string.IsNullOrEmpty(this.currentLink))
		{
			this.hasCapturedTouch = this.IsTouchNearMessagePosition(touch.position, this.currentLinkPosition);
			return this.hasCapturedTouch;
		}
		this.hasCapturedTouch = false;
		return false;
	}

	// Token: 0x06001C81 RID: 7297 RVA: 0x00004B87 File Offset: 0x00002D87
	public void HandleSingleTouchMoved(FTouch touch)
	{
	}

	// Token: 0x06001C82 RID: 7298 RVA: 0x000C527C File Offset: 0x000C347C
	public void HandleSingleTouchEnded(FTouch touch)
	{
		if (this.hasCapturedTouch)
		{
			this.hasCapturedTouch = false;
			if (!string.IsNullOrEmpty(this.currentLink) && this.IsTouchNearMessagePosition(touch.position, this.currentLinkPosition))
			{
				Application.OpenURL(this.currentLink);
				this.currentLink = null;
				if (this.currentNotification != null)
				{
					this.timer = 0f;
				}
			}
		}
	}

	// Token: 0x06001C83 RID: 7299 RVA: 0x00004B87 File Offset: 0x00002D87
	public void HandleSingleTouchCanceled(FTouch touch)
	{
	}

	// Token: 0x1700074C RID: 1868
	// (get) Token: 0x06001C84 RID: 7300 RVA: 0x000C52DE File Offset: 0x000C34DE
	public int touchPriority
	{
		get
		{
			return 100;
		}
	}

	// Token: 0x1700074D RID: 1869
	// (get) Token: 0x06001C85 RID: 7301 RVA: 0x000C52E2 File Offset: 0x000C34E2
	public static NotificationSystem Instance
	{
		get
		{
			if (NotificationSystem.instance == null)
			{
				NotificationSystem.instance = new NotificationSystem();
				return NotificationSystem.instance;
			}
			return NotificationSystem.instance;
		}
	}

	// Token: 0x06001C86 RID: 7302 RVA: 0x000C5300 File Offset: 0x000C3500
	private bool IsTouchNearMessagePosition(Vector2 touchPosition, NotificationSystem.Position messagePosition)
	{
		if (messagePosition == NotificationSystem.Position.BOTTOM_LEFT)
		{
			float num = -Futile.screen.halfHeight + 150f;
			return touchPosition.y < num;
		}
		return false;
	}

	// Token: 0x040013DB RID: 5083
	private List<NotificationSystem.Notification> notifications = new List<NotificationSystem.Notification>();

	// Token: 0x040013DC RID: 5084
	private TextMessage currentNotification;

	// Token: 0x040013DD RID: 5085
	private float timer = -1f;

	// Token: 0x040013DE RID: 5086
	private string currentLink;

	// Token: 0x040013DF RID: 5087
	private NotificationSystem.Position currentLinkPosition;

	// Token: 0x040013E0 RID: 5088
	private bool isListeningForInput;

	// Token: 0x040013E1 RID: 5089
	private bool hasCapturedTouch;

	// Token: 0x040013E2 RID: 5090
	private bool isVisible = true;

	// Token: 0x040013E3 RID: 5091
	private static NotificationSystem instance;

	// Token: 0x02000288 RID: 648
	public enum Position
	{
		// Token: 0x040013E5 RID: 5093
		BOTTOM_LEFT,
		// Token: 0x040013E6 RID: 5094
		TOP_CENTRE
	}

	// Token: 0x02000289 RID: 649
	private struct Notification
	{
		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x06001C88 RID: 7304 RVA: 0x000C5352 File Offset: 0x000C3552
		// (set) Token: 0x06001C89 RID: 7305 RVA: 0x000C535A File Offset: 0x000C355A
		public LocalizedString Message { readonly get; private set; }

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x06001C8A RID: 7306 RVA: 0x000C5363 File Offset: 0x000C3563
		// (set) Token: 0x06001C8B RID: 7307 RVA: 0x000C536B File Offset: 0x000C356B
		public NotificationSystem.Position Position { readonly get; private set; }

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x06001C8C RID: 7308 RVA: 0x000C5374 File Offset: 0x000C3574
		// (set) Token: 0x06001C8D RID: 7309 RVA: 0x000C537C File Offset: 0x000C357C
		public string Link { readonly get; private set; }

		// Token: 0x06001C8E RID: 7310 RVA: 0x000C5385 File Offset: 0x000C3585
		public Notification(LocalizedString message, NotificationSystem.Position position, string link = null)
		{
			this.Message = message;
			this.Position = position;
			this.Link = link;
		}
	}
}

using System;
using UnityEngine;

namespace UI
{
	// Token: 0x020003D0 RID: 976
	public class Screen
	{
		// Token: 0x0600282D RID: 10285 RVA: 0x000F7FD8 File Offset: 0x000F61D8
		public Screen(Theme theme)
		{
			this.theme = theme;
			this.frame = new Frame();
			this.globalFrame = new Frame();
			this.frame.IsLocked = true;
			this.globalFrame.IsLocked = true;
			this.isVisible = false;
			this.container = null;
			this.isBackVisible = true;
		}

		// Token: 0x0600282E RID: 10286 RVA: 0x000F803C File Offset: 0x000F623C
		public virtual void Release()
		{
			this.frame.RemoveFromContainer();
			this.globalFrame.RemoveFromContainer();
		}

		// Token: 0x0600282F RID: 10287 RVA: 0x00004B87 File Offset: 0x00002D87
		public virtual void Update(TimeInterval time)
		{
		}

		// Token: 0x06002830 RID: 10288 RVA: 0x000F8054 File Offset: 0x000F6254
		public virtual void HandleTransitionIn(Screen previousScreen)
		{
			this.frame.IsLocked = true;
			this.frame.Reset(false);
			this.globalFrame.IsLocked = true;
			this.globalFrame.Reset(false);
			this.IsVisible = true;
		}

		// Token: 0x06002831 RID: 10289 RVA: 0x00004B87 File Offset: 0x00002D87
		public virtual void HandleTransitionedIn()
		{
		}

		// Token: 0x06002832 RID: 10290 RVA: 0x000F808D File Offset: 0x000F628D
		public virtual void HandleTransitionOut(Screen nextScreen)
		{
			this.frame.IsLocked = true;
			this.globalFrame.IsLocked = true;
		}

		// Token: 0x06002833 RID: 10291 RVA: 0x000F80A7 File Offset: 0x000F62A7
		public virtual void HandleThemeChanged(Theme theme)
		{
			this.frame.HandleThemeChanged(theme);
			this.globalFrame.HandleThemeChanged(theme);
			if (this.backPanel != null)
			{
				this.backPanel.HandleThemeChanged(theme);
			}
		}

		// Token: 0x06002834 RID: 10292 RVA: 0x00004B87 File Offset: 0x00002D87
		public virtual void HandleProfileChanged()
		{
		}

		// Token: 0x06002835 RID: 10293 RVA: 0x00004B87 File Offset: 0x00002D87
		public virtual void HandleGameArchivesChanged()
		{
		}

		// Token: 0x06002836 RID: 10294 RVA: 0x000F80D5 File Offset: 0x000F62D5
		public virtual void HandleResolutionChanged(int width, int height)
		{
			this.frame.HandleResolutionChanged(width, height);
			this.globalFrame.HandleResolutionChanged(width, height);
			if (this.backPanel != null)
			{
				this.backPanel.SetPosition(this.BackPosition);
			}
		}

		// Token: 0x06002837 RID: 10295 RVA: 0x000F810A File Offset: 0x000F630A
		public virtual void HandleOrientationChanged()
		{
			if (this.backPanel != null)
			{
				this.backPanel.SetPosition(this.BackPosition);
			}
		}

		// Token: 0x06002838 RID: 10296 RVA: 0x00004B87 File Offset: 0x00002D87
		public virtual void HandleLocaleChanged(Locale newLocale)
		{
		}

		// Token: 0x06002839 RID: 10297 RVA: 0x00004B87 File Offset: 0x00002D87
		public virtual void HandleGameOver()
		{
		}

		// Token: 0x0600283A RID: 10298 RVA: 0x00004B87 File Offset: 0x00002D87
		public virtual void HandlePause()
		{
		}

		// Token: 0x170009CD RID: 2509
		// (get) Token: 0x0600283B RID: 10299 RVA: 0x000F8125 File Offset: 0x000F6325
		public Frame Frame
		{
			get
			{
				return this.frame;
			}
		}

		// Token: 0x170009CE RID: 2510
		// (get) Token: 0x0600283C RID: 10300 RVA: 0x000F8125 File Offset: 0x000F6325
		public Frame LocalFrame
		{
			get
			{
				return this.frame;
			}
		}

		// Token: 0x170009CF RID: 2511
		// (get) Token: 0x0600283D RID: 10301 RVA: 0x000F812D File Offset: 0x000F632D
		public Frame GlobalFrame
		{
			get
			{
				return this.globalFrame;
			}
		}

		// Token: 0x170009D0 RID: 2512
		// (get) Token: 0x0600283E RID: 10302 RVA: 0x000F8135 File Offset: 0x000F6335
		// (set) Token: 0x0600283F RID: 10303 RVA: 0x000F8142 File Offset: 0x000F6342
		public Vector2 Position
		{
			get
			{
				return this.frame.GetPosition();
			}
			set
			{
				this.frame.SetPosition(value);
				this.globalFrame.SetPosition(value);
			}
		}

		// Token: 0x170009D1 RID: 2513
		// (get) Token: 0x06002840 RID: 10304 RVA: 0x000F8135 File Offset: 0x000F6335
		// (set) Token: 0x06002841 RID: 10305 RVA: 0x000F815C File Offset: 0x000F635C
		public Vector2 LocalPosition
		{
			get
			{
				return this.frame.GetPosition();
			}
			set
			{
				this.frame.SetPosition(value);
			}
		}

		// Token: 0x170009D2 RID: 2514
		// (get) Token: 0x06002842 RID: 10306 RVA: 0x000F816A File Offset: 0x000F636A
		// (set) Token: 0x06002843 RID: 10307 RVA: 0x000F8177 File Offset: 0x000F6377
		public float Rotation
		{
			get
			{
				return this.frame.rotation;
			}
			set
			{
				this.frame.rotation = value;
				this.globalFrame.rotation = value;
			}
		}

		// Token: 0x170009D3 RID: 2515
		// (get) Token: 0x06002844 RID: 10308 RVA: 0x000F8191 File Offset: 0x000F6391
		// (set) Token: 0x06002845 RID: 10309 RVA: 0x000F819E File Offset: 0x000F639E
		public float Scale
		{
			get
			{
				return this.frame.scale;
			}
			set
			{
				this.frame.scale = value;
				this.globalFrame.scale = value;
			}
		}

		// Token: 0x170009D4 RID: 2516
		// (get) Token: 0x06002846 RID: 10310 RVA: 0x000F81B8 File Offset: 0x000F63B8
		protected Game Game
		{
			get
			{
				return this.game;
			}
		}

		// Token: 0x170009D5 RID: 2517
		// (get) Token: 0x06002847 RID: 10311 RVA: 0x000F81C0 File Offset: 0x000F63C0
		// (set) Token: 0x06002848 RID: 10312 RVA: 0x000F81C8 File Offset: 0x000F63C8
		public virtual bool IsVisible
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
				if (this.isVisible)
				{
					if (this.container != null)
					{
						this.container.AddChild(this.frame);
						this.container.AddChild(this.globalFrame);
					}
				}
				else
				{
					this.frame.RemoveFromContainer();
					this.globalFrame.RemoveFromContainer();
				}
				this.OnChangeVisibility(this.isVisible);
			}
		}

		// Token: 0x170009D6 RID: 2518
		// (get) Token: 0x06002849 RID: 10313 RVA: 0x000F823C File Offset: 0x000F643C
		// (set) Token: 0x0600284A RID: 10314 RVA: 0x000F8244 File Offset: 0x000F6444
		public bool IsBackVisible
		{
			get
			{
				return this.isBackVisible;
			}
			set
			{
				if (this.isBackVisible == value)
				{
					return;
				}
				this.isBackVisible = value;
				this.backPanel.isVisible = this.isBackVisible;
			}
		}

		// Token: 0x0600284B RID: 10315 RVA: 0x000F8268 File Offset: 0x000F6468
		public virtual void HandleGameCityChanged()
		{
			if (this.game != null)
			{
				this.AddToCity(this.game.City);
			}
		}

		// Token: 0x0600284C RID: 10316 RVA: 0x00004B87 File Offset: 0x00002D87
		public virtual void HandleGameRestarted()
		{
		}

		// Token: 0x0600284D RID: 10317 RVA: 0x00004B87 File Offset: 0x00002D87
		public virtual void HandleGameModeChanged()
		{
		}

		// Token: 0x0600284E RID: 10318 RVA: 0x00004B87 File Offset: 0x00002D87
		public virtual void HandleApplicationLostFocus()
		{
		}

		// Token: 0x170009D7 RID: 2519
		// (get) Token: 0x0600284F RID: 10319 RVA: 0x000F8283 File Offset: 0x000F6483
		public Theme Theme
		{
			get
			{
				return this.theme;
			}
		}

		// Token: 0x06002850 RID: 10320 RVA: 0x00004B87 File Offset: 0x00002D87
		protected virtual void OnChangeVisibility(bool isVisible)
		{
		}

		// Token: 0x06002851 RID: 10321 RVA: 0x000F828B File Offset: 0x000F648B
		protected void AddToGame(Game game)
		{
			this.AddToCity(game.City);
			this.game = game;
		}

		// Token: 0x06002852 RID: 10322 RVA: 0x000F82A0 File Offset: 0x000F64A0
		protected void AddToCity(City city)
		{
			this.container = city.CityLayer.MenuLayer;
			if (this.IsVisible)
			{
				this.frame.RemoveFromContainer();
				this.container.AddChild(this.frame);
				this.globalFrame.RemoveFromContainer();
				this.container.AddChild(this.globalFrame);
			}
		}

		// Token: 0x06002853 RID: 10323 RVA: 0x000F8300 File Offset: 0x000F6500
		protected void AddToUI()
		{
			this.container = Main.Instance.Scene.OverlayStage;
			if (this.IsVisible)
			{
				this.frame.RemoveFromContainer();
				this.container.AddChild(this.frame);
				this.globalFrame.RemoveFromContainer();
				this.container.AddChild(this.globalFrame);
			}
			this.game = null;
		}

		// Token: 0x170009D8 RID: 2520
		// (get) Token: 0x06002854 RID: 10324 RVA: 0x000F8369 File Offset: 0x000F6569
		// (set) Token: 0x06002855 RID: 10325 RVA: 0x000F8371 File Offset: 0x000F6571
		protected CardinalDirection BackDirection
		{
			get
			{
				return this.backDirection;
			}
			set
			{
				if (value == this.backDirection)
				{
					return;
				}
				this.ConfigureBackButton(value, KeyCode.Escape, 0, -1f, KeyCode.None);
			}
		}

		// Token: 0x06002856 RID: 10326 RVA: 0x000F8390 File Offset: 0x000F6590
		protected virtual void ConfigureBackButton(CardinalDirection direction, KeyCode shortcutKey = KeyCode.Escape, int layer = 0, float size = -1f, KeyCode alternateShortcutKey = KeyCode.None)
		{
			this.backDirection = direction;
			if (this.backPanel != null)
			{
				this.backPanel.Release();
				this.backPanel.RemoveFromContainer();
				this.backPanel = null;
			}
			if (this.backDirection != CardinalDirection.NONE)
			{
				this.backPanel = new Panel(this.theme, -1f, false, null);
				IconButton iconButton = this.backPanel.AddIconButton(this.CreateBackIcon(this.backDirection, size, layer), new Button.TouchEventDelegate(this.OnBack), 17f, shortcutKey);
				iconButton.AudioProfile = UIAudioProfile.Back;
				iconButton.TouchPriorityOverride = Constants.HIGH_TOUCH_PRIORITY;
				iconButton.AlternateShortcutKey = alternateShortcutKey;
				this.backPanel.Build(0f, 0.5f);
				this.frame.AddPanel(this.backPanel, this.BackPosition);
			}
		}

		// Token: 0x06002857 RID: 10327 RVA: 0x000F845F File Offset: 0x000F665F
		protected virtual Icon CreateBackIcon(CardinalDirection direction, float size, int layer)
		{
			return new Icon(this.theme, this.backDirection, Constants.BLACK, size, layer);
		}

		// Token: 0x06002858 RID: 10328 RVA: 0x00004B87 File Offset: 0x00002D87
		protected virtual void OnBack(Button button, FTouch touch)
		{
		}

		// Token: 0x170009D9 RID: 2521
		// (get) Token: 0x06002859 RID: 10329 RVA: 0x000F847C File Offset: 0x000F667C
		protected virtual Vector2 BackPosition
		{
			get
			{
				Vector2 vector = new Vector2(-Futile.screen.halfWidth + Platform.Instance.GetSafeAreaOffset(CardinalDirection.WEST).x, Futile.screen.halfHeight);
				if (this.game == null)
				{
					vector /= Main.Instance.AspectScale;
				}
				vector += new Vector2(this.backPanel.Dimensions.width + (Screen.MARGIN + 3f), -this.backPanel.Dimensions.height * 0.5f - (Screen.MARGIN - 2f));
				return vector;
			}
		}

		// Token: 0x04001BBC RID: 7100
		protected Theme theme;

		// Token: 0x04001BBD RID: 7101
		protected Frame frame;

		// Token: 0x04001BBE RID: 7102
		protected Frame globalFrame;

		// Token: 0x04001BBF RID: 7103
		protected Panel backPanel;

		// Token: 0x04001BC0 RID: 7104
		private bool isBackVisible;

		// Token: 0x04001BC1 RID: 7105
		private CardinalDirection backDirection = CardinalDirection.NONE;

		// Token: 0x04001BC2 RID: 7106
		protected Game game;

		// Token: 0x04001BC3 RID: 7107
		private bool isVisible;

		// Token: 0x04001BC4 RID: 7108
		private FContainer container;

		// Token: 0x04001BC5 RID: 7109
		protected static float MARGIN = 15f;
	}
}

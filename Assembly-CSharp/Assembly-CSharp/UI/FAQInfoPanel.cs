using System;
using System.Collections.Generic;
using UnityEngine;

namespace UI
{
	// Token: 0x020003AD RID: 941
	public class FAQInfoPanel : Panel
	{
		// Token: 0x17000987 RID: 2439
		// (get) Token: 0x060026C0 RID: 9920 RVA: 0x000ED498 File Offset: 0x000EB698
		public static Vector2 INFO_PANEL_POSITION
		{
			get
			{
				float num = -0.4f;
				float num2 = -0.6f;
				float num3 = Mathf.Lerp(num, num2, Mathf.InverseLerp(1.3333334f, 1.7777778f, Main.Instance.AspectRatio));
				return new Vector2(Futile.screen.halfWidth * num3, 0f);
			}
		}

		// Token: 0x17000988 RID: 2440
		// (get) Token: 0x060026C1 RID: 9921 RVA: 0x000ED4E6 File Offset: 0x000EB6E6
		// (set) Token: 0x060026C2 RID: 9922 RVA: 0x000ED4ED File Offset: 0x000EB6ED
		private static Game Game { get; set; }

		// Token: 0x17000989 RID: 2441
		// (get) Token: 0x060026C3 RID: 9923 RVA: 0x000ED4F5 File Offset: 0x000EB6F5
		// (set) Token: 0x060026C4 RID: 9924 RVA: 0x000ED4FC File Offset: 0x000EB6FC
		public static City City { get; private set; }

		// Token: 0x1700098A RID: 2442
		// (get) Token: 0x060026C5 RID: 9925 RVA: 0x000ED504 File Offset: 0x000EB704
		public Vector2 AdjustedCityPosition
		{
			get
			{
				float num = Mathf.Lerp(this.squareCityAdjustment, this.wideCityAdjustment, Mathf.InverseLerp(1.3333334f, 1.7777778f, Main.Instance.AspectRatio));
				return this.cityPosition + new Vector2(num, this.cityYadjustment);
			}
		}

		// Token: 0x1700098B RID: 2443
		// (get) Token: 0x060026C6 RID: 9926 RVA: 0x000ED553 File Offset: 0x000EB753
		// (set) Token: 0x060026C7 RID: 9927 RVA: 0x000ED55C File Offset: 0x000EB75C
		private bool ButtonsEnabled
		{
			get
			{
				return this.buttonsEnabled;
			}
			set
			{
				this.buttonsEnabled = value;
				foreach (FAQSelectButton faqselectButton in this.selectButtons)
				{
					faqselectButton.IsEnabled = this.buttonsEnabled;
				}
			}
		}

		// Token: 0x060026C8 RID: 9928 RVA: 0x000ED5BC File Offset: 0x000EB7BC
		public FAQInfoPanel(Theme theme, GameLayer layer, Vector2 position)
			: base(theme, FAQInfoPanel.INFO_PANEL_WIDTH, false, null)
		{
			this.cityPosition = position;
			if (FAQInfoPanel.City == null)
			{
				FAQInfoPanel.City = new City(CityDatabase.Instance["faq"], null, 0, false, true);
				FAQInfoPanel.City.MoveTo(this.cityPosition, true);
			}
			if (FAQInfoPanel.Game == null)
			{
				FAQInfoPanel.Game = new Game(GameMode.FAQ, null, FAQInfoPanel.City, null, false);
				FAQInfoPanel.Game.HudScreen.IsLocked = true;
			}
			this.layer = layer;
			FAQInfoPanel.Game.City.CityLayer.container = this.layer;
			FAQInfoPanel.Game.City.CityLayer.SetPosition(this.cityPosition);
			this.radioButtonContext = new ButtonContext();
			this.arrowButtonContext = new ButtonContext();
			this.book = new FAQBook(FAQInfoPanel.Game, this.theme);
			this.ConstructButtons();
			this.HandleThemeChanged(this.theme);
			Vector2 vector = new Vector2(base.x, base.y);
			Vector2 vector2 = vector - Vector2.right * 430f;
			Vector2 vector3 = vector + Vector2.right * 430f;
			Vector2 vector4 = FAQInfoPanel.InfoPanelButtonsOrigin;
			vector4.x = FAQInfoPanel.INFO_PANEL_POSITION.x - 215f;
			vector4.y += FAQInfoPanel.InfoPanelArrowSize * 0.5f;
			this.scrollPanel = base.AddScrollPanel(vector2, vector3);
			this.scrollPanel.SetTouchCoordinates(vector2, vector3);
			this.scrollPanel.SetTouchableArea(new Rect(vector4, new Vector2(430f, 300f)));
			this.scrollPanel.SetSnapPoints(new List<float> { vector2.x, vector.x, vector3.x });
			this.scrollPanel.SignalDocking += this.OnDock;
			this.scrollPanel.SignalScrollEnd += this.OnScrollEnd;
			this.scrollPanel.SignalPosition += this.UpdatePosition;
			this.SelectPage(0, true);
			this.scrollPanel.ScrollToSnapPoint(1, 0f, false);
		}

		// Token: 0x060026C9 RID: 9929 RVA: 0x000ED820 File Offset: 0x000EBA20
		public static void SetFAQCityTouchEnabled(bool enabled, Game otherGame = null)
		{
			if (enabled)
			{
				Futile.touchManager.AddSmartTouchTarget(FAQInfoPanel.Game);
				if (Main.IsTouch)
				{
					Futile.touchManager.AddMultiTouchTarget(FAQInfoPanel.Game);
				}
				if (otherGame != null)
				{
					Futile.touchManager.RemoveSmartTouchTarget(otherGame);
					if (Main.IsTouch)
					{
						Futile.touchManager.RemoveMultiTouchTarget(otherGame);
						return;
					}
				}
			}
			else
			{
				Futile.touchManager.RemoveSmartTouchTarget(FAQInfoPanel.Game);
				if (Main.IsTouch)
				{
					Futile.touchManager.RemoveMultiTouchTarget(FAQInfoPanel.Game);
				}
				if (otherGame != null)
				{
					Futile.touchManager.AddSmartTouchTarget(otherGame);
					if (Main.IsTouch)
					{
						Futile.touchManager.AddMultiTouchTarget(otherGame);
					}
				}
			}
		}

		// Token: 0x060026CA RID: 9930 RVA: 0x000ED8BC File Offset: 0x000EBABC
		private void UpdatePosition(Vector2 position, float percentage, bool overThreshold)
		{
			this.ButtonsEnabled = false;
			this.currentPagePanel.x = -position.x;
			int num = 255 - (int)(Mathf.Abs(percentage - 0.5f) * 2f * 255f);
			this.currentPagePanel.alpha = num;
			BooleanDirection booleanDirection = ((position.x < 0f) ? BooleanDirection.RIGHT : BooleanDirection.LEFT);
			if (this.followingPagePanel == null || booleanDirection != this.previousDragDirection)
			{
				if (this.followingPagePanel != null)
				{
					this.followingPagePanel.RemoveFromContainer();
				}
				int num2;
				if (booleanDirection == BooleanDirection.RIGHT)
				{
					num2 = ((this.book.currentPageIndex - 1 < 0) ? (this.book.TotalPageCount - 1) : (this.book.currentPageIndex - 1));
				}
				else
				{
					num2 = (this.book.currentPageIndex + 1) % this.book.TotalPageCount;
				}
				this.followingPagePanel = this.book.GetPanel(num2);
				this.AddChild(this.followingPagePanel);
			}
			if (this.followingPagePanel != null)
			{
				this.followingPagePanel.alpha = 255 - num;
				float num3 = ((booleanDirection == BooleanDirection.RIGHT) ? (-430f) : 430f);
				this.followingPagePanel.x = -position.x + num3;
			}
			this.previousDragDirection = booleanDirection;
		}

		// Token: 0x060026CB RID: 9931 RVA: 0x000ED9F3 File Offset: 0x000EBBF3
		public void OnScrollEnd(bool organic)
		{
			if (this.hasDocked)
			{
				this.SetupPanel();
				this.hasDocked = false;
				this.scrollPanel.ScrollToSnapPoint(1, 0f, false);
				this.ButtonsEnabled = true;
				return;
			}
			if (!this.ButtonsEnabled)
			{
				this.ButtonsEnabled = true;
			}
		}

		// Token: 0x060026CC RID: 9932 RVA: 0x000EDA34 File Offset: 0x000EBC34
		public void OnDock(int index)
		{
			if (index != 1 && !this.hasDocked)
			{
				int num = this.book.currentPageIndex;
				if (index == 2)
				{
					num = (this.book.currentPageIndex + 1) % this.book.TotalPageCount;
				}
				else if (index == 0)
				{
					num = ((this.book.currentPageIndex - 1 < 0) ? (this.book.TotalPageCount - 1) : (this.book.currentPageIndex - 1));
				}
				this.hasDocked = true;
				this.SelectPage(num, false);
			}
		}

		// Token: 0x060026CD RID: 9933 RVA: 0x000EDAB8 File Offset: 0x000EBCB8
		public void ResetFAQ()
		{
			this.SelectPage(0, true);
			this.book.ResetFAQ();
		}

		// Token: 0x060026CE RID: 9934 RVA: 0x000EDAD0 File Offset: 0x000EBCD0
		private void ConstructButtons()
		{
			this.selectButtons = new List<FAQSelectButton>();
			float num = (float)(this.book.TotalPageCount - 1) * (FAQInfoPanel.InfoPanelButtonSpacing + FAQInfoPanel.InfoPanelButtonSize);
			for (int i = 0; i < this.book.TotalPageCount; i++)
			{
				float num2 = (float)i * (FAQInfoPanel.InfoPanelButtonSize + FAQInfoPanel.InfoPanelButtonSpacing) - num * 0.5f;
				this.AddFAQCheckbox(i, FAQInfoPanel.InfoPanelButtonsOrigin + new Vector2(num2, 0f));
			}
			this.SelectPage(0, true);
			this.leftButton = new IconButton(new Icon(this.theme, CardinalDirection.WEST, Constants.BLACK, FAQInfoPanel.InfoPanelArrowSize, 1), 29f, this.arrowButtonContext);
			this.leftButton.SetPosition(FAQInfoPanel.InfoPanelButtonsOrigin);
			this.leftButton.x += num * -0.5f - FAQInfoPanel.InfoPanelArrowSpacing;
			this.leftButton.AudioProfile = UIAudioProfile.ArrowLeft;
			this.leftButton.SignalRelease += this.OnPreviousPage;
			this.leftButton.ShortcutKey = KeyCode.LeftArrow;
			this.AddChild(this.leftButton);
			this.rightButton = new IconButton(new Icon(this.theme, CardinalDirection.EAST, Constants.BLACK, FAQInfoPanel.InfoPanelArrowSize, 1), 29f, this.arrowButtonContext);
			this.rightButton.SetPosition(FAQInfoPanel.InfoPanelButtonsOrigin);
			this.rightButton.AudioProfile = UIAudioProfile.ArrowRight;
			this.rightButton.x += num * 0.5f + FAQInfoPanel.InfoPanelArrowSpacing;
			this.rightButton.SignalRelease += this.OnNextPage;
			this.rightButton.ShortcutKey = KeyCode.RightArrow;
			this.rightButton.AlternateShortcutKey = KeyCode.Space;
			this.AddChild(this.rightButton);
		}

		// Token: 0x060026CF RID: 9935 RVA: 0x000EDCD8 File Offset: 0x000EBED8
		private void AddFAQCheckbox(int index, Vector2 position)
		{
			FAQSelectButton faqselectButton = new FAQSelectButton(index, FAQInfoPanel.InfoPanelButtonSize, false, this.radioButtonContext);
			faqselectButton.FAQIndex = index;
			faqselectButton.AudioProfile = UIAudioProfile.ArrowRight;
			faqselectButton.SignalRelease += this.OnSelectPage;
			faqselectButton.SetPosition(position);
			this.AddChild(faqselectButton);
			this.elements.Add(faqselectButton);
			this.selectButtons.Add(faqselectButton);
		}

		// Token: 0x060026D0 RID: 9936 RVA: 0x000EDD48 File Offset: 0x000EBF48
		public void Update(TimeInterval time)
		{
			this.arrowButtonContext.Update();
			this.radioButtonContext.Update();
			FAQInfoPanel.Game.Update(time.Delta);
			if (this.scrollPanel != null)
			{
				this.scrollPanel.Update(time);
			}
			if (Main.IsMobile)
			{
				float num = 0.9f;
				FAQInfoPanel.City.Zoom = 1f / Main.Instance.AspectScale * (num / Main.AspectRatioDelta);
			}
			FAQInfoPanel.Game.City.CityLayer.SetPosition(this.AdjustedCityPosition);
			this.book.Update(time);
			if (FAQInfoPanel.Game.OvercrowdedStation != null && FAQInfoPanel.Game.CanStationsOvercrowd)
			{
				FAQInfoPanel.Game.CanStationsOvercrowd = false;
				FAQInfoPanel.Game.ResetOvercrowdedStation();
				this.SelectPage(0, true);
			}
		}

		// Token: 0x060026D1 RID: 9937 RVA: 0x000EDE1C File Offset: 0x000EC01C
		public override void HandleThemeChanged(Theme theme)
		{
			base.HandleThemeChanged(theme);
			this.currentPagePanel.HandleThemeChanged(theme);
			FAQInfoPanel.Game.HandleThemeChanged();
			this.book.HandleThemeChanged(theme);
			this.leftButton.HandleThemeChanged(theme);
			this.rightButton.HandleThemeChanged(theme);
		}

		// Token: 0x060026D2 RID: 9938 RVA: 0x000EDE6A File Offset: 0x000EC06A
		public void HandleTransitionOut()
		{
			this.book.HandleTransitionOut();
		}

		// Token: 0x060026D3 RID: 9939 RVA: 0x000EDE77 File Offset: 0x000EC077
		private void SelectPage(int index, bool setupPanels = true)
		{
			this.ButtonsEnabled = true;
			this.selectButtons[index].IsSelected = true;
			this.book.SetPagePanel(index);
			if (setupPanels)
			{
				this.SetupPanel();
			}
		}

		// Token: 0x060026D4 RID: 9940 RVA: 0x000EDEA8 File Offset: 0x000EC0A8
		private void OnNextPage(Button button, FTouch position)
		{
			if (!this.ButtonsEnabled)
			{
				return;
			}
			int num = (this.book.currentPageIndex + 1) % this.book.TotalPageCount;
			this.SelectPage(num, true);
			AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.Click, button, null, -1f, GameScreen.None, false));
		}

		// Token: 0x060026D5 RID: 9941 RVA: 0x000EDEFC File Offset: 0x000EC0FC
		private void OnPreviousPage(Button button, FTouch position)
		{
			if (!this.ButtonsEnabled)
			{
				return;
			}
			int num = ((this.book.currentPageIndex - 1 < 0) ? (this.book.TotalPageCount - 1) : (this.book.currentPageIndex - 1));
			this.SelectPage(num, true);
			AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.Click, button, null, -1f, GameScreen.None, false));
		}

		// Token: 0x060026D6 RID: 9942 RVA: 0x000EDF64 File Offset: 0x000EC164
		private void SetupPanel()
		{
			this.currentPagePanel = this.book.CurrentPagePanel;
			this.followingPagePanel = null;
			this.AddChild(this.currentPagePanel);
			this.currentPagePanel.alpha = 255;
			this.currentPagePanel.x = 0f;
		}

		// Token: 0x060026D7 RID: 9943 RVA: 0x000EDFB8 File Offset: 0x000EC1B8
		private void OnSelectPage(Button button, FTouch position)
		{
			if (!this.ButtonsEnabled)
			{
				return;
			}
			int faqindex = ((FAQSelectButton)button).FAQIndex;
			this.SelectPage(faqindex, true);
		}

		// Token: 0x04001A48 RID: 6728
		private static float INFO_PANEL_WIDTH = 150f;

		// Token: 0x04001A49 RID: 6729
		private FAQBook book;

		// Token: 0x04001A4A RID: 6730
		private ScrollPanel scrollPanel;

		// Token: 0x04001A4B RID: 6731
		private Panel followingPagePanel;

		// Token: 0x04001A4C RID: 6732
		private Panel currentPagePanel;

		// Token: 0x04001A4D RID: 6733
		private BooleanDirection previousDragDirection;

		// Token: 0x04001A4E RID: 6734
		private bool hasDocked;

		// Token: 0x04001A4F RID: 6735
		private GameLayer layer;

		// Token: 0x04001A52 RID: 6738
		private Vector2 cityPosition;

		// Token: 0x04001A53 RID: 6739
		private float squareCityAdjustment = -20f;

		// Token: 0x04001A54 RID: 6740
		private float wideCityAdjustment;

		// Token: 0x04001A55 RID: 6741
		private float cityYadjustment = -18f;

		// Token: 0x04001A56 RID: 6742
		private ButtonContext arrowButtonContext;

		// Token: 0x04001A57 RID: 6743
		private ButtonContext radioButtonContext;

		// Token: 0x04001A58 RID: 6744
		private bool buttonsEnabled = true;

		// Token: 0x04001A59 RID: 6745
		private static DeviceVariable<Vector2> InfoPanelButtonsOrigin = new DeviceVariable<Vector2>(new Vector2[]
		{
			new Vector2(0f, -232f),
			new Vector2(0f, -232f)
		});

		// Token: 0x04001A5A RID: 6746
		private static DeviceVariable<float> InfoPanelButtonSize = new DeviceVariable<float>(new float[] { 21.6f, 21.6f });

		// Token: 0x04001A5B RID: 6747
		private static DeviceVariable<float> InfoPanelButtonSpacing = new DeviceVariable<float>(new float[] { 22f, 22f });

		// Token: 0x04001A5C RID: 6748
		private static DeviceVariable<float> InfoPanelArrowSize = new DeviceVariable<float>(new float[] { 54f, 54f });

		// Token: 0x04001A5D RID: 6749
		private static DeviceVariable<float> InfoPanelArrowSpacing = new DeviceVariable<float>(new float[] { 64f, 64f });

		// Token: 0x04001A5E RID: 6750
		private const float ArrowTouchTolerance = 29f;

		// Token: 0x04001A5F RID: 6751
		private List<FAQSelectButton> selectButtons;

		// Token: 0x04001A60 RID: 6752
		private Button leftButton;

		// Token: 0x04001A61 RID: 6753
		private Button rightButton;
	}
}

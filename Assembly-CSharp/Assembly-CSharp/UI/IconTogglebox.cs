using System;
using System.Collections.Generic;
using UnityEngine;

namespace UI
{
	// Token: 0x020003BA RID: 954
	public class IconTogglebox : Togglebox
	{
		// Token: 0x06002745 RID: 10053 RVA: 0x000F0C70 File Offset: 0x000EEE70
		public IconTogglebox(Theme theme, List<Icon> icons, int initialState, ButtonContext context = null, bool doesAnimate = false)
			: base(initialState, icons.Count, context)
		{
			this.icons = icons;
			this.doesAnimate = doesAnimate;
			float num = 0f;
			foreach (Icon icon in icons)
			{
				if (icon.Size <= 0f)
				{
					icon.Size = FontDatabase.Helvetica45Bold.GetFFont(LocaleDatabase.Instance.FallbackLocale).lineHeight;
				}
				if (icon.Size > num)
				{
					num = icon.Size;
				}
			}
			this.SetIcon(base.State, false);
			base.Dimensions = new Rect(num * -0.5f, num * -0.5f, num, num);
			this.HandleThemeChanged(theme);
		}

		// Token: 0x06002746 RID: 10054 RVA: 0x000F0D48 File Offset: 0x000EEF48
		protected override void HandleToggleChanged(int newState)
		{
			this.SetIcon(newState, this.doesAnimate);
		}

		// Token: 0x06002747 RID: 10055 RVA: 0x000F0D58 File Offset: 0x000EEF58
		public override void HandleThemeChanged(Theme theme)
		{
			base.HandleThemeChanged(theme);
			foreach (Icon icon in this.icons)
			{
				icon.HandleThemeChanged(theme);
			}
		}

		// Token: 0x06002748 RID: 10056 RVA: 0x00004B87 File Offset: 0x00002D87
		protected override void HandleEnabledChanged(bool isEnabled)
		{
		}

		// Token: 0x06002749 RID: 10057 RVA: 0x000F0DB0 File Offset: 0x000EEFB0
		private void SetIcon(int index, bool tween = false)
		{
			float num = 1f;
			if (this.currentIcon != null)
			{
				num = this.currentIcon.scale;
				Icon oldIcon = this.currentIcon;
				if (tween)
				{
					Go.to(oldIcon, 0.5f, new GoTweenConfig().floatProp("scale", 0f, false).setEaseType(GoEaseType.BackOut)).setOnCompleteHandler(delegate(AbstractGoTween c)
					{
						oldIcon.RemoveFromContainer();
					});
				}
				else
				{
					oldIcon.RemoveFromContainer();
				}
			}
			this.currentIcon = this.icons[index];
			if (tween)
			{
				this.currentIcon.scale = 0f;
				Go.to(this.currentIcon, 0.7f, new GoTweenConfig().floatProp("scale", num, false).setEaseType(GoEaseType.ElasticOut));
				this.currentIcon.scale = num;
			}
			else
			{
				this.currentIcon.scale = num;
			}
			this.AddChild(this.currentIcon);
		}

		// Token: 0x04001AD8 RID: 6872
		private List<Icon> icons;

		// Token: 0x04001AD9 RID: 6873
		private Icon currentIcon;

		// Token: 0x04001ADA RID: 6874
		private bool doesAnimate;
	}
}

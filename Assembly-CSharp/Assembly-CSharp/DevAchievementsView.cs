using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;

// Token: 0x0200016C RID: 364
public class DevAchievementsView
{
	// Token: 0x0600109A RID: 4250 RVA: 0x0005FAF7 File Offset: 0x0005DCF7
	public void Initialise(Game game, int[][] gameMinimum, int[][] gameMaximum)
	{
		this.game = game;
		this.restrictedAssetMinimum = gameMinimum;
		this.restrictedAssetMaximum = gameMaximum;
		this.achievements.Clear();
	}

	// Token: 0x0600109B RID: 4251 RVA: 0x0005FB19 File Offset: 0x0005DD19
	public void AddAchievement(AchievementDefinition achievement)
	{
		this.achievements.Add(achievement);
	}

	// Token: 0x0600109C RID: 4252 RVA: 0x0005FB28 File Offset: 0x0005DD28
	public void Update()
	{
		if (this.game == null)
		{
			return;
		}
		DebugView overlayDebugView = Main.Instance.Scene.OverlayDebugView;
		int num = 5030834;
		float num2 = -Futile.screen.halfHeight + 100f;
		float num3 = Futile.screen.halfWidth - 250f;
		foreach (AchievementDefinition achievementDefinition in this.achievements)
		{
			int num4 = 0;
			int num5 = 0;
			if (achievementDefinition.Type == AchievementType.Score)
			{
				num4 = this.game.Score;
				num5 = achievementDefinition.Score;
			}
			else if (achievementDefinition.Type == AchievementType.Day)
			{
				num4 = this.game.City.Clock.Day;
				num5 = achievementDefinition.Day;
			}
			overlayDebugView.SetText(new Vector2(num3, num2), string.Format("{0}: {1} / {2}", achievementDefinition.Id, num4, num5), Color.black, num++);
			num2 -= 13f;
			for (int i = 0; i < achievementDefinition.RestrictionCount; i++)
			{
				AchievementRestrictionDefinition restriction = achievementDefinition.GetRestriction(i);
				int num6 = this.restrictedAssetMinimum[(int)restriction.Type][(int)restriction.Scope];
				int num7 = this.restrictedAssetMaximum[(int)restriction.Type][(int)restriction.Scope];
				bool flag = restriction.IsMet(num6, num7);
				string text = ((restriction.Minimum == -1) ? "" : string.Format(", {0} at least {1}", num6, restriction.Minimum));
				string text2 = ((restriction.Maximum == -1) ? "" : string.Format(", {0} at most {1}", num7, restriction.Maximum));
				overlayDebugView.SetText(new Vector2(num3, num2), string.Format(" {0} / {1}{2}{3} ({4})", new object[]
				{
					restriction.Type,
					restriction.Scope,
					text,
					text2,
					flag ? "met" : "failed"
				}), flag ? Color.black : Color.red, num++);
				num2 -= 13f;
			}
		}
	}

	// Token: 0x0600109D RID: 4253 RVA: 0x0005FD98 File Offset: 0x0005DF98
	public void StartDebugging()
	{
		global::Metro.Debug.Log("DevAchievementsView.StartDebugging");
		DebugView overlayDebugView = Main.Instance.Scene.OverlayDebugView;
		float num = -Futile.screen.halfHeight + 20f;
		float num2 = -Futile.screen.halfWidth + 20f;
		this.textIds.Add(overlayDebugView.SetText(new Vector2(num2, num + 30f), "ACHIEVEMENTS MODE", Color.black, -1));
		this.textIds.Add(overlayDebugView.SetText(new Vector2(num2, num + 15f), "Press 'e' to leave achievements mode.", Color.black, -1));
	}

	// Token: 0x0600109E RID: 4254 RVA: 0x0005FE35 File Offset: 0x0005E035
	public void StopDebugging()
	{
		global::Metro.Debug.Log("DevAchievementsView.StopDebugging");
		this.ClearText();
	}

	// Token: 0x170004BF RID: 1215
	// (get) Token: 0x0600109F RID: 4255 RVA: 0x0005FE47 File Offset: 0x0005E047
	public static DevAchievementsView Instance
	{
		get
		{
			if (DevAchievementsView.instance == null)
			{
				DevAchievementsView.instance = new DevAchievementsView();
			}
			return DevAchievementsView.instance;
		}
	}

	// Token: 0x060010A0 RID: 4256 RVA: 0x0005FE60 File Offset: 0x0005E060
	private void ClearText()
	{
		DebugView overlayDebugView = Main.Instance.Scene.OverlayDebugView;
		foreach (int num in this.textIds)
		{
			overlayDebugView.RemoveMarker(num);
		}
		this.textIds.Clear();
		for (int i = 5030834; i < 5030934; i++)
		{
			overlayDebugView.RemoveMarker(i);
		}
	}

	// Token: 0x04000981 RID: 2433
	private static DevAchievementsView instance;

	// Token: 0x04000982 RID: 2434
	private Game game;

	// Token: 0x04000983 RID: 2435
	private int[][] restrictedAssetMinimum;

	// Token: 0x04000984 RID: 2436
	private int[][] restrictedAssetMaximum;

	// Token: 0x04000985 RID: 2437
	private List<AchievementDefinition> achievements = new List<AchievementDefinition>();

	// Token: 0x04000986 RID: 2438
	private List<int> textIds = new List<int>();

	// Token: 0x04000987 RID: 2439
	private const int BaseMarkerId = 5030834;
}

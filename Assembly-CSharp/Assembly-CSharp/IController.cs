using System;

// Token: 0x02000235 RID: 565
public interface IController
{
	// Token: 0x060018C5 RID: 6341
	void Release();

	// Token: 0x060018C6 RID: 6342
	void Update(float deltaTime);

	// Token: 0x060018C7 RID: 6343
	void LateUpdate(float deltaTime);

	// Token: 0x060018C8 RID: 6344
	void FixedUpdate(float deltaTime);

	// Token: 0x060018C9 RID: 6345
	void HandleThemeChanged();

	// Token: 0x060018CA RID: 6346
	void HandleProfileChanged();

	// Token: 0x060018CB RID: 6347
	void HandleGameArchivesChanged();

	// Token: 0x060018CC RID: 6348
	void HandleOrientationChanged();

	// Token: 0x060018CD RID: 6349
	void HandleResolutionChanged(int width, int height);

	// Token: 0x060018CE RID: 6350
	void HandleChallengeActivated(ChallengeDatabase.ChallengeDefinition challenge);

	// Token: 0x060018CF RID: 6351
	void HandleApplicationResumed();

	// Token: 0x060018D0 RID: 6352
	void HandleApplicationPaused();

	// Token: 0x060018D1 RID: 6353
	void HandleApplicationLostFocus();
}

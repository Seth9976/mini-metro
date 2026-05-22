using System;

// Token: 0x020000BF RID: 191
[Flags]
public enum AudioEventType : long
{
	// Token: 0x04000359 RID: 857
	None = 0L,
	// Token: 0x0400035A RID: 858
	StationSpawn = 1L,
	// Token: 0x0400035B RID: 859
	StationCountdown = 2L,
	// Token: 0x0400035C RID: 860
	TrainStopping = 4L,
	// Token: 0x0400035D RID: 861
	TrainArrives = 8L,
	// Token: 0x0400035E RID: 862
	TrainDeparts = 16L,
	// Token: 0x0400035F RID: 863
	LineChanged = 32L,
	// Token: 0x04000360 RID: 864
	PeepAppears = 64L,
	// Token: 0x04000361 RID: 865
	PeepArrives = 128L,
	// Token: 0x04000362 RID: 866
	PeepEmbarks = 256L,
	// Token: 0x04000363 RID: 867
	PeepImpatient = 512L,
	// Token: 0x04000364 RID: 868
	ScoreMilestone = 1024L,
	// Token: 0x04000365 RID: 869
	ClockEveryHour = 2048L,
	// Token: 0x04000366 RID: 870
	CityStart = 4096L,
	// Token: 0x04000367 RID: 871
	ClockStart = 8192L,
	// Token: 0x04000368 RID: 872
	WeekStart = 16384L,
	// Token: 0x04000369 RID: 873
	StationMutate = 32768L,
	// Token: 0x0400036A RID: 874
	AssetDragged = 65536L,
	// Token: 0x0400036B RID: 875
	AssetReleased = 131072L,
	// Token: 0x0400036C RID: 876
	AssetOver = 262144L,
	// Token: 0x0400036D RID: 877
	AssetOut = 524288L,
	// Token: 0x0400036E RID: 878
	RailcarPlaced = 1048576L,
	// Token: 0x0400036F RID: 879
	RailcarDisappears = 2097152L,
	// Token: 0x04000370 RID: 880
	RailcarStarts = 4194304L,
	// Token: 0x04000371 RID: 881
	InterchangePlaced = 8388608L,
	// Token: 0x04000372 RID: 882
	UserInterface = 16777216L,
	// Token: 0x04000373 RID: 883
	TextMessageShown = 33554432L,
	// Token: 0x04000374 RID: 884
	GameOver = 67108864L,
	// Token: 0x04000375 RID: 885
	GameRestart = 134217728L,
	// Token: 0x04000376 RID: 886
	GameContinue = 268435456L,
	// Token: 0x04000377 RID: 887
	StationWarning = 536870912L,
	// Token: 0x04000378 RID: 888
	TimeScaleChanged = 1073741824L,
	// Token: 0x04000379 RID: 889
	LineError = 2147483648L,
	// Token: 0x0400037A RID: 890
	Pulse = 4294967296L,
	// Token: 0x0400037B RID: 891
	NewAsset = 8589934592L,
	// Token: 0x0400037C RID: 892
	TipTouchDown = 17179869184L,
	// Token: 0x0400037D RID: 893
	TipTouchUp = 34359738368L,
	// Token: 0x0400037E RID: 894
	LineOpened = 68719476736L,
	// Token: 0x0400037F RID: 895
	LineClosed = 137438953472L,
	// Token: 0x04000380 RID: 896
	StartGame = 274877906944L,
	// Token: 0x04000381 RID: 897
	AnchoredArrow = 549755813888L,
	// Token: 0x04000382 RID: 898
	EditStation = 1099511627776L,
	// Token: 0x04000383 RID: 899
	RadialMenuIn = 2199023255552L,
	// Token: 0x04000384 RID: 900
	RadialMenuOut = 4398046511104L
}

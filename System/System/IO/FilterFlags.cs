using System;

namespace System.IO
{
	// Token: 0x020003B8 RID: 952
	[Flags]
	internal enum FilterFlags : uint
	{
		// Token: 0x04000DC0 RID: 3520
		ReadPoll = 4096U,
		// Token: 0x04000DC1 RID: 3521
		ReadOutOfBand = 8192U,
		// Token: 0x04000DC2 RID: 3522
		ReadLowWaterMark = 1U,
		// Token: 0x04000DC3 RID: 3523
		WriteLowWaterMark = 1U,
		// Token: 0x04000DC4 RID: 3524
		NoteTrigger = 16777216U,
		// Token: 0x04000DC5 RID: 3525
		NoteFFNop = 0U,
		// Token: 0x04000DC6 RID: 3526
		NoteFFAnd = 1073741824U,
		// Token: 0x04000DC7 RID: 3527
		NoteFFOr = 2147483648U,
		// Token: 0x04000DC8 RID: 3528
		NoteFFCopy = 3221225472U,
		// Token: 0x04000DC9 RID: 3529
		NoteFFCtrlMask = 3221225472U,
		// Token: 0x04000DCA RID: 3530
		NoteFFlagsMask = 16777215U,
		// Token: 0x04000DCB RID: 3531
		VNodeDelete = 1U,
		// Token: 0x04000DCC RID: 3532
		VNodeWrite = 2U,
		// Token: 0x04000DCD RID: 3533
		VNodeExtend = 4U,
		// Token: 0x04000DCE RID: 3534
		VNodeAttrib = 8U,
		// Token: 0x04000DCF RID: 3535
		VNodeLink = 16U,
		// Token: 0x04000DD0 RID: 3536
		VNodeRename = 32U,
		// Token: 0x04000DD1 RID: 3537
		VNodeRevoke = 64U,
		// Token: 0x04000DD2 RID: 3538
		VNodeNone = 128U,
		// Token: 0x04000DD3 RID: 3539
		ProcExit = 2147483648U,
		// Token: 0x04000DD4 RID: 3540
		ProcFork = 1073741824U,
		// Token: 0x04000DD5 RID: 3541
		ProcExec = 536870912U,
		// Token: 0x04000DD6 RID: 3542
		ProcReap = 268435456U,
		// Token: 0x04000DD7 RID: 3543
		ProcSignal = 134217728U,
		// Token: 0x04000DD8 RID: 3544
		ProcExitStatus = 67108864U,
		// Token: 0x04000DD9 RID: 3545
		ProcResourceEnd = 33554432U,
		// Token: 0x04000DDA RID: 3546
		ProcAppactive = 8388608U,
		// Token: 0x04000DDB RID: 3547
		ProcAppBackground = 4194304U,
		// Token: 0x04000DDC RID: 3548
		ProcAppNonUI = 2097152U,
		// Token: 0x04000DDD RID: 3549
		ProcAppInactive = 1048576U,
		// Token: 0x04000DDE RID: 3550
		ProcAppAllStates = 15728640U,
		// Token: 0x04000DDF RID: 3551
		ProcPDataMask = 1048575U,
		// Token: 0x04000DE0 RID: 3552
		ProcControlMask = 4293918720U,
		// Token: 0x04000DE1 RID: 3553
		VMPressure = 2147483648U,
		// Token: 0x04000DE2 RID: 3554
		VMPressureTerminate = 1073741824U,
		// Token: 0x04000DE3 RID: 3555
		VMPressureSuddenTerminate = 536870912U,
		// Token: 0x04000DE4 RID: 3556
		VMError = 268435456U,
		// Token: 0x04000DE5 RID: 3557
		TimerSeconds = 1U,
		// Token: 0x04000DE6 RID: 3558
		TimerMicroSeconds = 2U,
		// Token: 0x04000DE7 RID: 3559
		TimerNanoSeconds = 4U,
		// Token: 0x04000DE8 RID: 3560
		TimerAbsolute = 8U
	}
}

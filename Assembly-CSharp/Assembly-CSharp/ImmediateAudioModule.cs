using System;

// Token: 0x020000D2 RID: 210
public class ImmediateAudioModule : IAudioModule
{
	// Token: 0x06000703 RID: 1795 RVA: 0x0002D6BC File Offset: 0x0002B8BC
	public ImmediateAudioModule(AudioEventFilter filter, string sampleName, bool isImportant, float gain = 1f, float pan = -1f, string moduleName = "", float pitch = 1f)
	{
		this.filter = filter;
		this.sampleName = sampleName;
		this.pan = pan;
		this.gain = gain;
		this.moduleName = moduleName;
		this.pitch = pitch;
		this.isImportant = isImportant;
	}

	// Token: 0x06000704 RID: 1796 RVA: 0x0002D70F File Offset: 0x0002B90F
	public void Activate(AudioEnvironment environment)
	{
		this.Reset();
		this.Environment = environment;
		this.EventListener.Start(new Action(this.AddEventListeners));
	}

	// Token: 0x06000705 RID: 1797 RVA: 0x0002D736 File Offset: 0x0002B936
	public virtual void Deactivate()
	{
		this.Environment = null;
		this.EventListener.Stop();
	}

	// Token: 0x06000706 RID: 1798 RVA: 0x00004B87 File Offset: 0x00002D87
	public void Pause()
	{
	}

	// Token: 0x06000707 RID: 1799 RVA: 0x00004B87 File Offset: 0x00002D87
	public void Reset()
	{
	}

	// Token: 0x06000708 RID: 1800 RVA: 0x00004B87 File Offset: 0x00002D87
	public void UpdateModule()
	{
	}

	// Token: 0x06000709 RID: 1801 RVA: 0x0002D74A File Offset: 0x0002B94A
	protected virtual void AddEventListeners()
	{
		this.EventListener.Add(new Action<AudioEvent>(this.OnDefaultAudioEvent), this.filter);
	}

	// Token: 0x0600070A RID: 1802 RVA: 0x00004B87 File Offset: 0x00002D87
	protected virtual void OnAudioEvent(AudioEvent audioEvent)
	{
	}

	// Token: 0x0600070B RID: 1803 RVA: 0x0002D769 File Offset: 0x0002B969
	private void OnDefaultAudioEvent(AudioEvent audioEvent)
	{
		this.OnAudioEvent(audioEvent);
	}

	// Token: 0x0400042B RID: 1067
	protected AudioEnvironment Environment;

	// Token: 0x0400042C RID: 1068
	protected AudioEventFilter filter;

	// Token: 0x0400042D RID: 1069
	protected string sampleName;

	// Token: 0x0400042E RID: 1070
	protected string moduleName;

	// Token: 0x0400042F RID: 1071
	protected float pan;

	// Token: 0x04000430 RID: 1072
	protected float gain;

	// Token: 0x04000431 RID: 1073
	protected float pitch;

	// Token: 0x04000432 RID: 1074
	protected bool isImportant;

	// Token: 0x04000433 RID: 1075
	protected AudioEventListener EventListener = new AudioEventListener();
}

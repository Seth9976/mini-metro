using System;
using System.Collections.Generic;

// Token: 0x020000D1 RID: 209
public class AudioEventListener
{
	// Token: 0x060006FD RID: 1789 RVA: 0x0002D5D3 File Offset: 0x0002B7D3
	public virtual void Start(Action AddEventListeners)
	{
		AddEventListeners();
	}

	// Token: 0x060006FE RID: 1790 RVA: 0x0002D5DC File Offset: 0x0002B7DC
	public virtual void Stop()
	{
		for (int i = 0; i < this.eventListenerIds.Count; i++)
		{
			AudioSystem.Instance.RemoveAudioEventListener(this.eventListenerIds[i]);
		}
		this.eventListenerIds.Clear();
	}

	// Token: 0x060006FF RID: 1791 RVA: 0x0002D620 File Offset: 0x0002B820
	public void Add(Action<AudioEvent> function, AudioEventType eventTypes)
	{
		AudioEventFilter audioEventFilter = new AudioEventFilter(eventTypes);
		this.eventListenerIds.Add(AudioSystem.Instance.AddAudioEventListener(new AudioSystem.SignalAudioEventScheduled(function.Invoke), audioEventFilter));
	}

	// Token: 0x06000700 RID: 1792 RVA: 0x0002D657 File Offset: 0x0002B857
	public void Add(Action<AudioEvent> function, UIEventType uiEventTypes, UIAudioProfile uiAudioProfile = UIAudioProfile.None)
	{
		this.eventListenerIds.Add(AudioSystem.Instance.AddAudioEventListener(new AudioSystem.SignalAudioEventScheduled(function.Invoke), new AudioEventFilter(uiEventTypes, uiAudioProfile, GameScreen.None)));
	}

	// Token: 0x06000701 RID: 1793 RVA: 0x0002D682 File Offset: 0x0002B882
	public void Add(Action<AudioEvent> function, AudioEventFilter filter)
	{
		this.eventListenerIds.Add(AudioSystem.Instance.AddAudioEventListener(new AudioSystem.SignalAudioEventScheduled(function.Invoke), filter));
	}

	// Token: 0x0400042A RID: 1066
	private List<int> eventListenerIds = new List<int>();
}

using System;
using System.IO;
using UnityEngine;

// Token: 0x02000284 RID: 644
public class MovieRecorder : MonoBehaviour
{
	// Token: 0x06001C5B RID: 7259 RVA: 0x000C4DAA File Offset: 0x000C2FAA
	private void Start()
	{
		Time.captureFramerate = this.frameRate;
	}

	// Token: 0x06001C5C RID: 7260 RVA: 0x000C4DB8 File Offset: 0x000C2FB8
	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.R))
		{
			this.recording = !this.recording;
			if (this.recording)
			{
				this.realFolder = this.folder;
				int num = 1;
				while (Directory.Exists(this.realFolder))
				{
					this.realFolder = this.folder + num.ToString();
					num++;
				}
				Directory.CreateDirectory(this.realFolder);
			}
		}
		if (this.recording)
		{
			if (this.frameCount == 0)
			{
				ScreenCapture.CaptureScreenshot(string.Format("{0}/{1:D04}.png", this.realFolder, Time.frameCount));
			}
			this.frameCount++;
			if (this.frameCount >= this.frameSkip + 1)
			{
				this.frameCount = 0;
			}
		}
	}

	// Token: 0x040013D5 RID: 5077
	public string folder = "Movie";

	// Token: 0x040013D6 RID: 5078
	public int frameRate = 60;

	// Token: 0x040013D7 RID: 5079
	public int frameSkip = 4;

	// Token: 0x040013D8 RID: 5080
	private string realFolder = "";

	// Token: 0x040013D9 RID: 5081
	private bool recording;

	// Token: 0x040013DA RID: 5082
	private int frameCount;
}

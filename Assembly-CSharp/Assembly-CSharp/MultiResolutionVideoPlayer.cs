using System;
using System.IO;
using Metro;
using UnityEngine;
using UnityEngine.Video;

// Token: 0x020000B1 RID: 177
public class MultiResolutionVideoPlayer : MonoBehaviour
{
	// Token: 0x0600056C RID: 1388 RVA: 0x00016160 File Offset: 0x00014360
	private void Awake()
	{
		this.videoPlayer = base.gameObject.AddComponent<VideoPlayer>();
		this.videoPlayer.playOnAwake = false;
		this.videoPlayer.isLooping = false;
		this.videoPlayer.targetCamera = this.targetCamera;
		this.videoPlayer.renderMode = VideoRenderMode.CameraNearPlane;
		this.videoPlayer.aspectRatio = VideoAspectRatio.FitOutside;
		try
		{
			if (!this.TryLoadBestMatchingVideoClip())
			{
				return;
			}
		}
		catch (Exception ex)
		{
			global::UnityEngine.Debug.LogError(ex.Message);
		}
		this.videoPlayer.Prepare();
		if (Application.isEditor)
		{
			int num = 0;
			foreach (MultiResolutionVideoPlayer.VideoClipAspectGroup videoClipAspectGroup in this.videoCandidates)
			{
				foreach (VideoClipData videoClipData2 in videoClipAspectGroup.videoClipData)
				{
					if (videoClipData2.clip)
					{
						num++;
					}
					else
					{
						string text = this.BuildFilePath(videoClipAspectGroup, videoClipData2);
						global::Metro.Debug.Assert(File.Exists(text), "Video file not found at " + text, Array.Empty<object>());
					}
				}
			}
			global::Metro.Debug.Assert(num <= 1, "You have more than 1 embedded video clip.", Array.Empty<object>());
		}
	}

	// Token: 0x0600056D RID: 1389 RVA: 0x00016298 File Offset: 0x00014498
	private bool TryLoadBestMatchingVideoClip()
	{
		if (this.videoCandidates.Length == 0)
		{
			global::UnityEngine.Debug.LogError("No video candidates found.");
			return false;
		}
		float aspect = this.videoPlayer.targetCamera.aspect;
		int num = 0;
		float num2 = this.videoCandidates[num].Aspect;
		for (int i = 1; i < this.videoCandidates.Length; i++)
		{
			float aspect2 = this.videoCandidates[i].Aspect;
			if (Mathf.Abs(aspect2 - aspect) < Math.Abs(num2 - aspect))
			{
				num = i;
				num2 = aspect2;
			}
		}
		MultiResolutionVideoPlayer.VideoClipAspectGroup videoClipAspectGroup = this.videoCandidates[num];
		global::Metro.Debug.Log("Selected aspect ratio: {0}x{1}", new object[]
		{
			videoClipAspectGroup.size.x,
			videoClipAspectGroup.size.y
		});
		if (videoClipAspectGroup.videoClipData.Length == 0 || string.IsNullOrEmpty(videoClipAspectGroup.videoClipData[0].ClipName))
		{
			global::UnityEngine.Debug.LogErrorFormat("No video clips in aspect group {0}x{1}", new object[]
			{
				videoClipAspectGroup.size.x,
				videoClipAspectGroup.size.y
			});
			return false;
		}
		int num3 = 0;
		uint num4 = videoClipAspectGroup.videoClipData[num3].Width * videoClipAspectGroup.videoClipData[num3].Height;
		int num5 = this.targetCamera.pixelWidth * this.targetCamera.pixelHeight;
		for (int j = 1; j < videoClipAspectGroup.videoClipData.Length; j++)
		{
			uint num6 = videoClipAspectGroup.videoClipData[j].Width * videoClipAspectGroup.videoClipData[j].Height;
			if ((ulong)num6 < (ulong)((long)num5) && (Mathf.Abs((float)((ulong)num6 - (ulong)((long)num5))) < (float)Math.Abs((long)((ulong)num4 - (ulong)((long)num5))) || (ulong)num4 > (ulong)((long)num5)))
			{
				num3 = j;
				num4 = num6;
			}
		}
		VideoClipData videoClipData = videoClipAspectGroup.videoClipData[num3];
		global::Metro.Debug.Log("Selected resolution: {0}x{1}", new object[] { videoClipData.Width, videoClipData.Height });
		if (videoClipData.clip)
		{
			global::Metro.Debug.Log("Playing from embedded clip.", new object[] { videoClipData.Width, videoClipData.Height });
			this.videoPlayer.source = VideoSource.VideoClip;
			this.videoPlayer.clip = videoClipData.clip;
		}
		else
		{
			string text = this.BuildFilePath(videoClipAspectGroup, videoClipData);
			global::Metro.Debug.Log("Playing from " + text);
			this.videoPlayer.source = VideoSource.Url;
			this.videoPlayer.url = text;
		}
		return true;
	}

	// Token: 0x0600056E RID: 1390 RVA: 0x00016543 File Offset: 0x00014743
	private string BuildFilePath(MultiResolutionVideoPlayer.VideoClipAspectGroup aspectGroup, VideoClipData bestClip)
	{
		return string.Concat(new string[]
		{
			Application.streamingAssetsPath,
			"/AppleArcadeSplashVideos/",
			aspectGroup.folderName,
			"/",
			bestClip.ClipName,
			".mp4"
		});
	}

	// Token: 0x040002FC RID: 764
	public Camera targetCamera;

	// Token: 0x040002FD RID: 765
	[HideInInspector]
	public VideoPlayer videoPlayer;

	// Token: 0x040002FE RID: 766
	[SerializeField]
	public MultiResolutionVideoPlayer.VideoClipAspectGroup[] videoCandidates;

	// Token: 0x020000B2 RID: 178
	[Serializable]
	public struct VideoClipAspectGroup
	{
		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000570 RID: 1392 RVA: 0x00016582 File Offset: 0x00014782
		public string name
		{
			get
			{
				return string.Format("{0}x{1}", this.size.x, this.size.y);
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000571 RID: 1393 RVA: 0x000165AE File Offset: 0x000147AE
		public float Aspect
		{
			get
			{
				return this.size.x / this.size.y;
			}
		}

		// Token: 0x040002FF RID: 767
		public Vector2 size;

		// Token: 0x04000300 RID: 768
		public VideoClipData[] videoClipData;

		// Token: 0x04000301 RID: 769
		public string folderName;
	}
}

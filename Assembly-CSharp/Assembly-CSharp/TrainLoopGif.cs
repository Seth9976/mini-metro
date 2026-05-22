using System;
using System.Collections.Generic;
using System.IO;
using Gif.Components;
using Metro;
using UnityEngine;

// Token: 0x02000220 RID: 544
public class TrainLoopGif : GifCapturer
{
	// Token: 0x17000687 RID: 1671
	// (get) Token: 0x060017D1 RID: 6097 RVA: 0x0008FA84 File Offset: 0x0008DC84
	public float GifDuration
	{
		get
		{
			return TrainLoopGif.GifDurationSeconds;
		}
	}

	// Token: 0x060017D2 RID: 6098 RVA: 0x0008FA8B File Offset: 0x0008DC8B
	public TrainLoopGif(CityDefinition cityDefinition)
	{
		this.renderCity = new City(cityDefinition, null, 1, false, false);
		this.renderCity.IsSchedulingAudioEvents = false;
	}

	// Token: 0x060017D3 RID: 6099 RVA: 0x0008FABA File Offset: 0x0008DCBA
	public void Release()
	{
		this.renderCity.Release();
	}

	// Token: 0x17000688 RID: 1672
	// (get) Token: 0x060017D4 RID: 6100 RVA: 0x0008FAC7 File Offset: 0x0008DCC7
	public int FrameCount
	{
		get
		{
			return this.frames.Count;
		}
	}

	// Token: 0x17000689 RID: 1673
	// (get) Token: 0x060017D5 RID: 6101 RVA: 0x0008FAD4 File Offset: 0x0008DCD4
	public City RenderCity
	{
		get
		{
			return this.renderCity;
		}
	}

	// Token: 0x060017D6 RID: 6102 RVA: 0x0008FADC File Offset: 0x0008DCDC
	public void GenerateFrames()
	{
		bool flag = false;
		this.frames.Add(new TrainLoopGif.Frame(this.RenderCity));
		int num = 1;
		float num2 = 0.016666668f;
		if (num2 >= TrainLoopGif.SecondsPerFrame)
		{
			num2 = TrainLoopGif.SecondsPerFrame;
		}
		else
		{
			num = Mathf.CeilToInt(TrainLoopGif.SecondsPerFrame / num2);
			num2 = TrainLoopGif.SecondsPerFrame / (float)num;
		}
		TimeInterval timeInterval = new TimeInterval
		{
			UnsyncedDelta = num2,
			Delta = num2,
			Scale = TimeScale.Single,
			IsPaused = false
		};
		while (!flag)
		{
			for (int i = 0; i < num; i++)
			{
				this.RenderCity.Update(timeInterval);
				float num3 = timeInterval.Scale.ScaleTime(AudioSystem.Instance.PulseLatency);
				this.RenderCity.ScheduleAudioEvents(num3);
			}
			this.frames.Add(new TrainLoopGif.Frame(this.RenderCity));
			this.elapsedDurationSeconds += num2 * (float)num;
			flag = this.elapsedDurationSeconds >= TrainLoopGif.GifDurationSeconds;
		}
		this.frames[0].ConfigureCity(this.RenderCity);
	}

	// Token: 0x060017D7 RID: 6103 RVA: 0x0008FBEC File Offset: 0x0008DDEC
	public bool SaveGIF(Game game, string tag)
	{
		this.gifTag = tag;
		this.gifStream = new MemoryStream();
		this.gifEncoder = new AnimatedGifEncoder();
		this.gifEncoder.Start(this.gifStream);
		this.gifEncoder.SetFrameRate(TrainLoopGif.GifFramerate);
		this.gifEncoder.SetRepeat(0);
		int num = TrainLoopGif.GifWidth;
		int num2 = Mathf.RoundToInt((float)num / Main.Instance.AspectRatio);
		int num3 = num2;
		if (game.IsPlayableAreaLimited)
		{
			if (Main.Instance.AspectRatio > Main.DefaultAspectRatio)
			{
				num = Mathf.RoundToInt((float)TrainLoopGif.GifWidth * (Main.Instance.AspectRatio / Main.DefaultAspectRatio));
			}
			else
			{
				num = TrainLoopGif.GifWidth;
			}
			num3 = Mathf.RoundToInt((float)TrainLoopGif.GifWidth / Main.DefaultAspectRatio);
			num2 = Mathf.RoundToInt((float)num / Main.Instance.AspectRatio);
		}
		num = Mathf.Max(TrainLoopGif.GifWidth, num);
		num3 = Mathf.Min(num3, num2);
		num3 = Mathf.Min(num3, TrainLoopGif.MaxGifHeight);
		this.gifRenderTarget = RenderTexture.GetTemporary(num, num2);
		this.gifTexture = new Texture2D(TrainLoopGif.GifWidth, num3, TextureFormat.RGBA32, false);
		this.elapsedDurationSeconds = 0f;
		this.gifFrameIndex = 0;
		global::Metro.Debug.Log("Movie: Saving GIF of size {0}x{1} from render size {2}x{3}.", new object[]
		{
			TrainLoopGif.GifWidth,
			num3,
			num,
			num2
		});
		return true;
	}

	// Token: 0x060017D8 RID: 6104 RVA: 0x0008FD50 File Offset: 0x0008DF50
	public float ProcessSave(Game game)
	{
		if (!this.IsSaving)
		{
			return 1f;
		}
		City city = game.City;
		FContainer container = city.CityLayer.container;
		FContainer container2 = this.renderCity.CityLayer.container;
		Vector2 position = this.renderCity.CityLayer.container.stage.GetPosition();
		float scale = this.renderCity.CityLayer.container.stage.scale;
		this.frames[this.gifFrameIndex].ConfigureCity(this.RenderCity);
		this.renderCity.CityLayer.container = container;
		this.renderCity.CityLayer.IsTransformingStage = true;
		Camera camera = Futile.instance.camera;
		int cullingMask = camera.cullingMask;
		camera.cullingMask = 2;
		float vignetteStrength = Main.Instance.PostFx.VignetteStrength;
		Main.Instance.PostFx.VignetteStrength = 1f;
		NotificationSystem.Instance.IsVisible = false;
		RenderTexture active = RenderTexture.active;
		RenderTexture.active = this.gifRenderTarget;
		RenderTexture targetTexture = camera.targetTexture;
		camera.targetTexture = this.gifRenderTarget;
		Futile.instance.Redraw();
		camera.Render();
		this.gifTexture.ReadPixels(new Rect((float)((this.gifRenderTarget.width - TrainLoopGif.GifWidth) / 2), (float)((this.gifRenderTarget.height - this.gifTexture.height) / 2), (float)TrainLoopGif.GifWidth, (float)this.gifTexture.height), 0, 0);
		this.gifTexture.Apply(false);
		camera.targetTexture = targetTexture;
		RenderTexture.active = active;
		Main.Instance.PostFx.VignetteStrength = vignetteStrength;
		NotificationSystem.Instance.IsVisible = true;
		camera.cullingMask = cullingMask;
		this.renderCity.CityLayer.IsTransformingStage = false;
		this.renderCity.CityLayer.container.stage.SetPosition(position);
		this.renderCity.CityLayer.container.stage.scale = scale;
		this.renderCity.CityLayer.container = container2;
		city.CityLayer.IsTransformingStage = true;
		this.gifEncoder.AddFrame(this.gifTexture);
		bool flag = this.gifFrameIndex + 1 >= this.frames.Count;
		if (flag || this.gifFrameIndex % 10 == 0)
		{
			GC.Collect();
		}
		this.gifFrameIndex++;
		if (flag)
		{
			GameArchive gameArchive = game.CreateArchive(GameArchiveMotive.DiagnosticsReport);
			if (gameArchive != null)
			{
				bool flag2 = false;
				using (MemoryStream memoryStream = new MemoryStream())
				{
					using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
					{
						if (gameArchive.ToStream(binaryWriter))
						{
							flag2 = true;
						}
					}
					if (flag2)
					{
						byte[] array = memoryStream.ToArray();
						this.gifEncoder.AddComment(array);
					}
				}
			}
			this.gifEncoder.Finish();
			this.gifEncoder = null;
			RenderTexture.ReleaseTemporary(this.gifRenderTarget);
			this.gifRenderTarget = null;
			this.gifTexture = null;
			Platform.Instance.SaveGIF(this.gifStream.ToArray(), this.gifTag);
			this.gifTag = null;
			this.gifStream = null;
			return 1f;
		}
		return (float)this.gifFrameIndex / (float)this.frames.Count;
	}

	// Token: 0x1700068A RID: 1674
	// (get) Token: 0x060017D9 RID: 6105 RVA: 0x000900B8 File Offset: 0x0008E2B8
	public bool IsSaving
	{
		get
		{
			return this.gifEncoder != null;
		}
	}

	// Token: 0x060017DA RID: 6106 RVA: 0x000900C3 File Offset: 0x0008E2C3
	public void HandleThemeChanged()
	{
		this.renderCity.HandleThemeChanged();
	}

	// Token: 0x060017DB RID: 6107 RVA: 0x000900D0 File Offset: 0x0008E2D0
	public void SetFrame(Game game, int frame)
	{
		if (this.renderCity == null)
		{
			return;
		}
		if (frame >= 0 && frame < this.frames.Count && this.frames[frame] != null)
		{
			this.frames[frame].ConfigureCity(this.renderCity);
			Futile.instance.Redraw();
			return;
		}
		global::UnityEngine.Debug.Log("FAIL FRAME");
	}

	// Token: 0x04000E2F RID: 3631
	private City renderCity;

	// Token: 0x04000E30 RID: 3632
	private List<TrainLoopGif.Frame> frames = new List<TrainLoopGif.Frame>();

	// Token: 0x04000E31 RID: 3633
	private string gifTag;

	// Token: 0x04000E32 RID: 3634
	private MemoryStream gifStream;

	// Token: 0x04000E33 RID: 3635
	private AnimatedGifEncoder gifEncoder;

	// Token: 0x04000E34 RID: 3636
	private RenderTexture gifRenderTarget;

	// Token: 0x04000E35 RID: 3637
	private Texture2D gifTexture;

	// Token: 0x04000E36 RID: 3638
	private float elapsedDurationSeconds;

	// Token: 0x04000E37 RID: 3639
	private int gifFrameIndex;

	// Token: 0x04000E38 RID: 3640
	private static int GifWidth = 610;

	// Token: 0x04000E39 RID: 3641
	private static int MaxGifHeight = 610;

	// Token: 0x04000E3A RID: 3642
	private static float GifDurationSeconds = 12f;

	// Token: 0x04000E3B RID: 3643
	private static float GifFramerate = 30f;

	// Token: 0x04000E3C RID: 3644
	private static float SecondsPerFrame = 1f / TrainLoopGif.GifFramerate;

	// Token: 0x02000221 RID: 545
	private class Frame
	{
		// Token: 0x060017DD RID: 6109 RVA: 0x0009016C File Offset: 0x0008E36C
		public Frame(City city)
		{
			for (int i = 0; i < city.LineCount; i++)
			{
				Line line = city.GetLine(i);
				List<TrainArchive> list = new List<TrainArchive>();
				for (int j = 0; j < line.TrainCount; j++)
				{
					list.Add(line.GetTrain(j).CreateArchive());
				}
				this.trainsByLine.Add(i, list);
			}
		}

		// Token: 0x060017DE RID: 6110 RVA: 0x000901DC File Offset: 0x0008E3DC
		public void ConfigureCity(City renderCity)
		{
			for (int i = 0; i < renderCity.LineCount; i++)
			{
				Line line = renderCity.GetLine(i);
				while (line.TrainCount > 0)
				{
					line.RemoveTrain(line.GetTrain(0), false);
				}
			}
			foreach (KeyValuePair<int, List<TrainArchive>> keyValuePair in this.trainsByLine)
			{
				Line line2 = renderCity.GetLine(keyValuePair.Key);
				List<TrainArchive> value = keyValuePair.Value;
				for (int j = 0; j < value.Count; j++)
				{
					line2.AddTrain(value[j]);
				}
			}
		}

		// Token: 0x04000E3D RID: 3645
		private Dictionary<int, List<TrainArchive>> trainsByLine = new Dictionary<int, List<TrainArchive>>();
	}
}

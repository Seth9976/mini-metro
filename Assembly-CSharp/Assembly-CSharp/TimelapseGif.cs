using System;
using System.Collections.Generic;
using System.IO;
using Gif.Components;
using Metro;
using UnityEngine;

// Token: 0x020001EA RID: 490
public class TimelapseGif : GifCapturer
{
	// Token: 0x06001690 RID: 5776 RVA: 0x00088C87 File Offset: 0x00086E87
	public TimelapseGif(CityDefinition cityDefinition)
	{
		this.renderCity = new City(cityDefinition, null, 1, false, false);
		this.renderCity.IsSchedulingAudioEvents = false;
	}

	// Token: 0x06001691 RID: 5777 RVA: 0x00088CB8 File Offset: 0x00086EB8
	public TimelapseGif(CityDefinition cityDefinition, MovieArchive archive)
		: this(cityDefinition)
	{
		for (int i = 0; i < archive.FrameCount; i++)
		{
			this.frames.Add(new TimelapseGif.Frame(archive.GetFrame(i)));
		}
	}

	// Token: 0x06001692 RID: 5778 RVA: 0x00088CF4 File Offset: 0x00086EF4
	public void Release()
	{
		this.renderCity.Release();
	}

	// Token: 0x06001693 RID: 5779 RVA: 0x00088D01 File Offset: 0x00086F01
	public void Reset(CityDefinition cityDefinition)
	{
		this.frames.Clear();
		this.renderCity.Release();
		this.renderCity = new City(cityDefinition, null, 1, false, true);
	}

	// Token: 0x06001694 RID: 5780 RVA: 0x00088D2C File Offset: 0x00086F2C
	public void AddFrame(City city, float time)
	{
		TimelapseGif.Frame frame = new TimelapseGif.Frame(city, time);
		if (this.frames.Count > 0 && this.frames[this.frames.Count - 1] == frame)
		{
			return;
		}
		this.frames.Add(frame);
		if (this.frames.Count > TimelapseGif.MaxFrameCount)
		{
			for (int i = this.frames.Count - 2; i > 0; i -= 4)
			{
				this.frames.RemoveAt(i);
			}
		}
	}

	// Token: 0x06001695 RID: 5781 RVA: 0x00088DB4 File Offset: 0x00086FB4
	public void SetFrame(Game game, int frame)
	{
		if (this.renderCity == null)
		{
			return;
		}
		if (game == null || game.City == null)
		{
			return;
		}
		this.renderCity.Origin = game.City.Origin;
		this.renderCity.Zoom = game.GetZoomAtTime(game.City.Clock.Time);
		if (frame >= 0 && frame < this.frames.Count && this.frames[frame] != null)
		{
			this.frames[frame].ConfigureCity(game.City, this.renderCity);
		}
	}

	// Token: 0x17000634 RID: 1588
	// (get) Token: 0x06001696 RID: 5782 RVA: 0x00088E51 File Offset: 0x00087051
	public int FrameCount
	{
		get
		{
			return this.frames.Count;
		}
	}

	// Token: 0x17000635 RID: 1589
	// (get) Token: 0x06001697 RID: 5783 RVA: 0x00088E5E File Offset: 0x0008705E
	public City RenderCity
	{
		get
		{
			return this.renderCity;
		}
	}

	// Token: 0x06001698 RID: 5784 RVA: 0x00088E68 File Offset: 0x00087068
	public bool SaveGIF(Game game, string tag)
	{
		this.gifTag = tag;
		this.gifStream = new MemoryStream();
		this.gifEncoder = new AnimatedGifEncoder();
		this.gifEncoder.Start(this.gifStream);
		this.gifEncoder.SetFrameRate(3f);
		this.gifEncoder.SetRepeat(0);
		int num = TimelapseGif.GifWidth;
		int num2 = Mathf.RoundToInt((float)num / Main.Instance.AspectRatio);
		int num3 = num2;
		if (game.IsPlayableAreaLimited)
		{
			if (Main.Instance.AspectRatio > Main.DefaultAspectRatio)
			{
				num = Mathf.RoundToInt((float)TimelapseGif.GifWidth * (Main.Instance.AspectRatio / Main.DefaultAspectRatio));
			}
			else
			{
				num = TimelapseGif.GifWidth;
			}
			num3 = Mathf.RoundToInt((float)TimelapseGif.GifWidth / Main.DefaultAspectRatio);
			num2 = Mathf.RoundToInt((float)num / Main.Instance.AspectRatio);
		}
		num = Mathf.Max(TimelapseGif.GifWidth, num);
		num3 = Mathf.Min(num3, num2);
		num3 = Mathf.Min(num3, TimelapseGif.MaxGifHeight);
		this.gifRenderTarget = RenderTexture.GetTemporary(num, num2);
		this.gifTexture = new Texture2D(TimelapseGif.GifWidth, num3, TextureFormat.RGBA32, false);
		this.nextGifFrame = 0;
		global::Metro.Debug.Log("Movie: Saving GIF of size {0}x{1} from render size {2}x{3}.", new object[]
		{
			TimelapseGif.GifWidth,
			num3,
			num,
			num2
		});
		return true;
	}

	// Token: 0x06001699 RID: 5785 RVA: 0x00088FC0 File Offset: 0x000871C0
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
		this.renderCity.CityLayer.container = container;
		this.renderCity.CityLayer.IsTransformingStage = true;
		this.renderCity.Origin = city.Origin;
		this.renderCity.Zoom = game.GetZoomAtTime(game.City.Clock.Time);
		this.frames[this.nextGifFrame].ConfigureCity(game.City, this.renderCity);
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
		this.gifTexture.ReadPixels(new Rect((float)((this.gifRenderTarget.width - TimelapseGif.GifWidth) / 2), (float)((this.gifRenderTarget.height - this.gifTexture.height) / 2), (float)TimelapseGif.GifWidth, (float)this.gifTexture.height), 0, 0);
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
		bool flag = this.nextGifFrame + 1 >= this.frames.Count;
		if (flag)
		{
			this.gifEncoder.SetFrameRate(1f);
		}
		this.gifEncoder.AddFrame(this.gifTexture);
		if (flag || this.nextGifFrame % 10 == 0)
		{
			GC.Collect();
		}
		this.nextGifFrame++;
		if (flag)
		{
			this.nextGifFrame = 0;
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
		return (float)this.nextGifFrame / (float)this.frames.Count;
	}

	// Token: 0x17000636 RID: 1590
	// (get) Token: 0x0600169A RID: 5786 RVA: 0x0008937C File Offset: 0x0008757C
	public bool IsSaving
	{
		get
		{
			return this.gifEncoder != null;
		}
	}

	// Token: 0x17000637 RID: 1591
	// (get) Token: 0x0600169B RID: 5787 RVA: 0x00089387 File Offset: 0x00087587
	public float GifDuration
	{
		get
		{
			return (float)this.FrameCount * 0.4f;
		}
	}

	// Token: 0x0600169C RID: 5788 RVA: 0x00089396 File Offset: 0x00087596
	public void HandleThemeChanged()
	{
		this.renderCity.HandleThemeChanged();
	}

	// Token: 0x0600169D RID: 5789 RVA: 0x000893A4 File Offset: 0x000875A4
	public MovieArchive CreateArchive()
	{
		MovieArchive movieArchive = new MovieArchive();
		for (int i = 0; i < this.frames.Count; i++)
		{
			movieArchive.AddFrame(this.frames[i].CreateArchive());
		}
		return movieArchive;
	}

	// Token: 0x04000D71 RID: 3441
	private City renderCity;

	// Token: 0x04000D72 RID: 3442
	private List<TimelapseGif.Frame> frames = new List<TimelapseGif.Frame>();

	// Token: 0x04000D73 RID: 3443
	private string gifTag;

	// Token: 0x04000D74 RID: 3444
	private MemoryStream gifStream;

	// Token: 0x04000D75 RID: 3445
	private AnimatedGifEncoder gifEncoder;

	// Token: 0x04000D76 RID: 3446
	private RenderTexture gifRenderTarget;

	// Token: 0x04000D77 RID: 3447
	private Texture2D gifTexture;

	// Token: 0x04000D78 RID: 3448
	private int nextGifFrame;

	// Token: 0x04000D79 RID: 3449
	private static int MaxFrameCount = 128;

	// Token: 0x04000D7A RID: 3450
	private static int GifWidth = 610;

	// Token: 0x04000D7B RID: 3451
	private static int MaxGifHeight = 610;

	// Token: 0x020001EB RID: 491
	private class Frame
	{
		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x0600169F RID: 5791 RVA: 0x00089405 File Offset: 0x00087605
		// (set) Token: 0x060016A0 RID: 5792 RVA: 0x0008940D File Offset: 0x0008760D
		public float Time { get; private set; }

		// Token: 0x060016A1 RID: 5793 RVA: 0x00089418 File Offset: 0x00087618
		public Frame(City city, float time)
		{
			this.Time = time;
			for (int i = 0; i < city.LineCount; i++)
			{
				LineArchive lineArchive = city.GetLine(i).CreateArchive(false, false);
				if (lineArchive != null)
				{
					this.lines.Add(lineArchive);
				}
			}
		}

		// Token: 0x060016A2 RID: 5794 RVA: 0x00089474 File Offset: 0x00087674
		public Frame(FrameArchive archive)
		{
			this.Time = archive.Time;
			for (int i = 0; i < archive.LineCount; i++)
			{
				this.lines.Add(archive.GetLine(i));
			}
		}

		// Token: 0x060016A3 RID: 5795 RVA: 0x000894C4 File Offset: 0x000876C4
		public bool ConfigureCity(City city, City renderCity)
		{
			while (renderCity.LineCount > 0)
			{
				renderCity.RemoveLine(renderCity.GetLine(0));
			}
			for (int i = 0; i < city.StationCount; i++)
			{
				Station station = city.GetStation(i);
				bool flag = station.ActiveTime <= this.Time;
				StationType stationType = station.Type;
				if (station.ScheduledType != StationType.NONE && station.ScheduledTypeChangeTime > this.Time)
				{
					stationType = station.OriginalType;
				}
				Station stationById = renderCity.GetStationById(station.Id);
				if (stationById != null)
				{
					if (flag)
					{
						stationById.IsVisible = true;
						stationById.SetType(stationType, false);
					}
					else
					{
						stationById.IsVisible = false;
					}
				}
				else if (flag)
				{
					renderCity.AddStation(stationType, 0, station.Position, false, station.Id, false);
				}
			}
			for (int j = 0; j < this.lines.Count; j++)
			{
				renderCity.AddLine(this.lines[j]);
			}
			return true;
		}

		// Token: 0x060016A4 RID: 5796 RVA: 0x000895BC File Offset: 0x000877BC
		public FrameArchive CreateArchive()
		{
			FrameArchive frameArchive = new FrameArchive();
			frameArchive.Time = this.Time;
			for (int i = 0; i < this.lines.Count; i++)
			{
				frameArchive.AddLine(this.lines[i]);
			}
			return frameArchive;
		}

		// Token: 0x060016A5 RID: 5797 RVA: 0x00089604 File Offset: 0x00087804
		public override bool Equals(object obj)
		{
			return obj != null && obj is TimelapseGif.Frame && this.Equals(obj as TimelapseGif.Frame);
		}

		// Token: 0x060016A6 RID: 5798 RVA: 0x00089624 File Offset: 0x00087824
		public bool Equals(TimelapseGif.Frame obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (this.lines.Count != obj.lines.Count)
			{
				return false;
			}
			for (int i = 0; i < this.lines.Count; i++)
			{
				LineArchive lineArchive = this.lines[i];
				LineArchive lineArchive2 = null;
				for (int j = 0; j < obj.lines.Count; j++)
				{
					lineArchive2 = obj.lines[j];
					if (lineArchive2.Index == lineArchive.Index)
					{
						break;
					}
				}
				if (lineArchive2 == null || lineArchive != lineArchive2)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060016A7 RID: 5799 RVA: 0x000896BC File Offset: 0x000878BC
		public override int GetHashCode()
		{
			return this.Time.GetHashCode() ^ this.lines.GetHashCode();
		}

		// Token: 0x060016A8 RID: 5800 RVA: 0x000896E3 File Offset: 0x000878E3
		public static bool operator ==(TimelapseGif.Frame x, TimelapseGif.Frame y)
		{
			return x.Equals(y);
		}

		// Token: 0x060016A9 RID: 5801 RVA: 0x000896EC File Offset: 0x000878EC
		public static bool operator !=(TimelapseGif.Frame x, TimelapseGif.Frame y)
		{
			return !x.Equals(y);
		}

		// Token: 0x04000D7D RID: 3453
		private List<LineArchive> lines = new List<LineArchive>();
	}
}

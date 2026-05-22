using System;
using System.IO;
using System.Runtime.InteropServices;
using GifEncoder;
using Metro;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

namespace Gif.Components
{
	// Token: 0x0200038E RID: 910
	public class AnimatedGifEncoder
	{
		// Token: 0x06002556 RID: 9558 RVA: 0x000E56E5 File Offset: 0x000E38E5
		public void SetDelay(int ms)
		{
			this.delay = (int)Math.Round((double)((float)ms / 10f));
		}

		// Token: 0x06002557 RID: 9559 RVA: 0x000E56FC File Offset: 0x000E38FC
		public void SetDispose(int code)
		{
			if (code >= 0)
			{
				this.dispose = code;
			}
		}

		// Token: 0x06002558 RID: 9560 RVA: 0x000E5709 File Offset: 0x000E3909
		public void SetRepeat(int iter)
		{
			if (iter >= 0)
			{
				this.repeat = iter;
			}
		}

		// Token: 0x06002559 RID: 9561 RVA: 0x000E5718 File Offset: 0x000E3918
		public bool AddFrame(Texture2D im)
		{
			if (im == null || !this.started)
			{
				return false;
			}
			bool flag = true;
			try
			{
				if (!this.sizeSet)
				{
					this.SetSize(im.width, im.height);
				}
				this.image = im;
				this.GetImagePixels();
				this.AnalyzePixels();
				if (this.firstFrame)
				{
					this.WriteLSD();
					this.WritePalette();
					if (this.repeat >= 0)
					{
						this.WriteNetscapeExt();
					}
				}
				this.WriteGraphicCtrlExt();
				this.WriteImageDesc();
				if (!this.firstFrame)
				{
					this.WritePalette();
				}
				this.WritePixels();
				this.firstFrame = false;
			}
			catch (IOException)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600255A RID: 9562 RVA: 0x000E57CC File Offset: 0x000E39CC
		public bool AddComment(byte[] comment)
		{
			if (!this.started)
			{
				return false;
			}
			this.fs.WriteByte(33);
			this.fs.WriteByte(254);
			int num = comment.Length;
			int num2;
			for (int i = 0; i < num; i += num2)
			{
				num2 = num - i;
				num2 = ((num2 > 255) ? 255 : num2);
				this.fs.WriteByte((byte)num2);
				this.fs.Write(comment, i, num2);
			}
			this.fs.WriteByte(0);
			return true;
		}

		// Token: 0x0600255B RID: 9563 RVA: 0x000E5850 File Offset: 0x000E3A50
		public bool Finish()
		{
			if (!this.started)
			{
				return false;
			}
			bool flag = true;
			this.started = false;
			try
			{
				this.fs.WriteByte(59);
				this.fs.Flush();
				if (this.closeStream)
				{
					this.fs.Close();
				}
			}
			catch (IOException)
			{
				flag = false;
			}
			this.transIndex = 0;
			this.fs = null;
			this.image = null;
			this.closeStream = false;
			this.firstFrame = true;
			return flag;
		}

		// Token: 0x0600255C RID: 9564 RVA: 0x000E58D8 File Offset: 0x000E3AD8
		public void SetFrameRate(float fps)
		{
			if (fps != 0f)
			{
				this.delay = (int)Math.Round((double)(100f / fps));
			}
		}

		// Token: 0x0600255D RID: 9565 RVA: 0x000E58F6 File Offset: 0x000E3AF6
		public void SetQuality(int quality)
		{
			if (quality < 1)
			{
				quality = 1;
			}
			this.sample = quality;
		}

		// Token: 0x0600255E RID: 9566 RVA: 0x000E5908 File Offset: 0x000E3B08
		public void SetSize(int w, int h)
		{
			if (this.started && !this.firstFrame)
			{
				return;
			}
			this.width = w;
			this.height = h;
			if (this.width < 1)
			{
				this.width = 320;
			}
			if (this.height < 1)
			{
				this.height = 240;
			}
			this.sizeSet = true;
		}

		// Token: 0x0600255F RID: 9567 RVA: 0x000E5964 File Offset: 0x000E3B64
		public bool Start(Stream os)
		{
			if (os == null)
			{
				return false;
			}
			bool flag = true;
			this.closeStream = false;
			this.fs = os;
			try
			{
				this.WriteString("GIF89a");
			}
			catch (IOException)
			{
				flag = false;
			}
			return this.started = flag;
		}

		// Token: 0x06002560 RID: 9568 RVA: 0x000E59B4 File Offset: 0x000E3BB4
		public bool Start(string file)
		{
			bool flag = true;
			try
			{
				this.fs = new FileStream(file, FileMode.OpenOrCreate, FileAccess.Write, FileShare.None);
				flag = this.Start(this.fs);
				this.closeStream = true;
			}
			catch (IOException)
			{
				flag = false;
			}
			return this.started = flag;
		}

		// Token: 0x06002561 RID: 9569 RVA: 0x000E5A08 File Offset: 0x000E3C08
		private void AnalyzePixels()
		{
			GCHandle gchandle = GCHandle.Alloc(AnimatedGifEncoder.indexedPixels, GCHandleType.Pinned);
			GCHandle gchandle2 = GCHandle.Alloc(AnimatedGifEncoder.colorTab, GCHandleType.Pinned);
			if (Application.isEditor || Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.OSXPlayer || Application.platform == RuntimePlatform.LinuxPlayer)
			{
				GCHandle gchandle3 = GCHandle.Alloc(this.image.GetPixels32(), GCHandleType.Pinned);
				NativeExtensions.quantizeImageSafe(gchandle.AddrOfPinnedObject(), gchandle2.AddrOfPinnedObject(), gchandle3.AddrOfPinnedObject(), this.width, this.height, this.firstFrame);
				gchandle3.Free();
			}
			else
			{
				NativeArray<Color32> pixelData = this.image.GetPixelData<Color32>(0);
				NativeExtensions.quantizeImageUnsafe(gchandle.AddrOfPinnedObject(), gchandle2.AddrOfPinnedObject(), pixelData.GetUnsafePtr<Color32>(), this.width, this.height, this.firstFrame);
			}
			gchandle.Free();
			gchandle2.Free();
			this.colorDepth = 8;
			this.palSize = 7;
		}

		// Token: 0x06002562 RID: 9570 RVA: 0x000E5AE8 File Offset: 0x000E3CE8
		private void GetImagePixels()
		{
			int num = this.image.width;
			int num2 = this.image.height;
			if (num != this.width || num2 != this.height)
			{
				global::Metro.Debug.Assert(false);
			}
		}

		// Token: 0x06002563 RID: 9571 RVA: 0x000E5B24 File Offset: 0x000E3D24
		protected void WriteGraphicCtrlExt()
		{
			this.fs.WriteByte(33);
			this.fs.WriteByte(249);
			this.fs.WriteByte(4);
			if (this.firstFrame)
			{
				this.fs.WriteByte(0);
			}
			else
			{
				this.fs.WriteByte(5);
			}
			this.WriteShort(this.delay);
			this.fs.WriteByte(byte.MaxValue);
			this.fs.WriteByte(0);
		}

		// Token: 0x06002564 RID: 9572 RVA: 0x000E5BA4 File Offset: 0x000E3DA4
		protected void WriteImageDesc()
		{
			this.fs.WriteByte(44);
			this.WriteShort(0);
			this.WriteShort(0);
			this.WriteShort(this.width);
			this.WriteShort(this.height);
			if (this.firstFrame)
			{
				this.fs.WriteByte(0);
				return;
			}
			this.fs.WriteByte(Convert.ToByte(128 | this.palSize));
		}

		// Token: 0x06002565 RID: 9573 RVA: 0x000E5C18 File Offset: 0x000E3E18
		protected void WriteLSD()
		{
			this.WriteShort(this.width);
			this.WriteShort(this.height);
			this.fs.WriteByte(Convert.ToByte(240 | this.palSize));
			this.fs.WriteByte(0);
			this.fs.WriteByte(0);
		}

		// Token: 0x06002566 RID: 9574 RVA: 0x000E5C74 File Offset: 0x000E3E74
		protected void WriteNetscapeExt()
		{
			this.fs.WriteByte(33);
			this.fs.WriteByte(byte.MaxValue);
			this.fs.WriteByte(11);
			this.WriteString("NETSCAPE2.0");
			this.fs.WriteByte(3);
			this.fs.WriteByte(1);
			this.WriteShort(this.repeat);
			this.fs.WriteByte(0);
		}

		// Token: 0x06002567 RID: 9575 RVA: 0x000E5CE8 File Offset: 0x000E3EE8
		protected void WritePalette()
		{
			this.fs.Write(AnimatedGifEncoder.colorTab, 0, AnimatedGifEncoder.colorTab.Length);
			int num = 768 - AnimatedGifEncoder.colorTab.Length;
			for (int i = 0; i < num; i++)
			{
				this.fs.WriteByte(0);
			}
		}

		// Token: 0x06002568 RID: 9576 RVA: 0x000E5D33 File Offset: 0x000E3F33
		protected void WritePixels()
		{
			new LZWEncoder(this.width, this.height, AnimatedGifEncoder.indexedPixels, this.colorDepth).Encode(this.fs);
		}

		// Token: 0x06002569 RID: 9577 RVA: 0x000E5D5C File Offset: 0x000E3F5C
		protected void WriteShort(int value)
		{
			this.fs.WriteByte(Convert.ToByte(value & 255));
			this.fs.WriteByte(Convert.ToByte((value >> 8) & 255));
		}

		// Token: 0x0600256A RID: 9578 RVA: 0x000E5D90 File Offset: 0x000E3F90
		protected void WriteString(string s)
		{
			char[] array = s.ToCharArray();
			for (int i = 0; i < array.Length; i++)
			{
				this.fs.WriteByte((byte)array[i]);
			}
		}

		// Token: 0x0400192D RID: 6445
		protected int width;

		// Token: 0x0400192E RID: 6446
		protected int height;

		// Token: 0x0400192F RID: 6447
		protected int transIndex;

		// Token: 0x04001930 RID: 6448
		protected int repeat = -1;

		// Token: 0x04001931 RID: 6449
		protected int delay;

		// Token: 0x04001932 RID: 6450
		protected bool started;

		// Token: 0x04001933 RID: 6451
		protected Stream fs;

		// Token: 0x04001934 RID: 6452
		protected Texture2D image;

		// Token: 0x04001935 RID: 6453
		protected int colorDepth;

		// Token: 0x04001936 RID: 6454
		protected int palSize = 7;

		// Token: 0x04001937 RID: 6455
		protected int dispose = -1;

		// Token: 0x04001938 RID: 6456
		protected bool closeStream;

		// Token: 0x04001939 RID: 6457
		protected bool firstFrame = true;

		// Token: 0x0400193A RID: 6458
		protected bool sizeSet;

		// Token: 0x0400193B RID: 6459
		protected int sample = 10;

		// Token: 0x0400193C RID: 6460
		protected const int MaxPixelCount = 372100;

		// Token: 0x0400193D RID: 6461
		protected static byte[] indexedPixels = new byte[372100];

		// Token: 0x0400193E RID: 6462
		protected static byte[] colorTab = new byte[765];
	}
}

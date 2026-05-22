using System;
using System.Collections.Generic;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Runtime.InteropServices;
using Metro;
using UnityEngine;

// Token: 0x020000BB RID: 187
public class AudioDataBank
{
	// Token: 0x1700011D RID: 285
	// (get) Token: 0x060005DD RID: 1501 RVA: 0x00017436 File Offset: 0x00015636
	// (set) Token: 0x060005DE RID: 1502 RVA: 0x0001743E File Offset: 0x0001563E
	public string Id { get; private set; }

	// Token: 0x1700011E RID: 286
	// (get) Token: 0x060005DF RID: 1503 RVA: 0x00017447 File Offset: 0x00015647
	// (set) Token: 0x060005E0 RID: 1504 RVA: 0x0001744F File Offset: 0x0001564F
	public int Frequency { get; private set; }

	// Token: 0x060005E1 RID: 1505 RVA: 0x00017458 File Offset: 0x00015658
	public AudioDataBank(string id, int frequency, bool isCompressed)
	{
		this.Id = id;
		this.Frequency = frequency;
		this.IsCompressed = isCompressed;
		this.outputSampleRate = AudioSettings.outputSampleRate;
		if (AudioDataBank.maxDecompressedSamples < 0)
		{
			AudioDataBank.maxDecompressedSamples = Mathf.FloorToInt(10485760f * ((float)this.outputSampleRate / 48000f));
		}
		if (this.Frequency == this.outputSampleRate)
		{
			this.resampleFactor = 1f;
			return;
		}
		if (this.outputSampleRate < 0)
		{
			this.resampleFactor = 0f;
			return;
		}
		this.resampleFactor = (float)this.outputSampleRate / (float)this.Frequency;
		if (this.resampleFactor > 1.5f)
		{
			this.resampleFactor = 2f;
			return;
		}
		this.resampleFactor = 1f;
	}

	// Token: 0x060005E2 RID: 1506 RVA: 0x0001752E File Offset: 0x0001572E
	public void AddSampleData(string name, int offset, int length)
	{
		this.samples.Add(new AudioSampleData(this, name, offset, length, this.GetResampledLength(length)));
	}

	// Token: 0x060005E3 RID: 1507 RVA: 0x0001754C File Offset: 0x0001574C
	public bool Load()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		string text = (this.IsCompressed ? "flac" : "raw");
		string text2 = this.Id + "." + text + ".bytes";
		string text3 = string.Format("Sounds/{0}/{1}", this.Frequency, text2);
		if (Application.platform == RuntimePlatform.Android)
		{
			IntPtr androidAssetManager = NativeExtensions.GetAndroidAssetManager();
			int num = NativeExtensions.readAsset(text3, androidAssetManager, IntPtr.Zero, 0);
			GCHandle gchandle;
			if (this.IsCompressed)
			{
				this.compressedData = new byte[num];
				gchandle = GCHandle.Alloc(this.compressedData, GCHandleType.Pinned);
			}
			else
			{
				this.uncompressedData = new short[(num + 1) / 2];
				gchandle = GCHandle.Alloc(this.uncompressedData, GCHandleType.Pinned);
			}
			int num2 = NativeExtensions.readAsset(text3, androidAssetManager, gchandle.AddrOfPinnedObject(), num);
			gchandle.Free();
			if (num2 != num)
			{
				global::Metro.Debug.LogWarning("AudioBank: Only read {0} bytes of an expected {1} from {2}.", new object[] { num2, num, text3 });
			}
		}
		else
		{
			text3 = Application.streamingAssetsPath + "/" + text3;
			if (this.IsCompressed)
			{
				this.compressedData = File.ReadAllBytes(text3);
			}
			else
			{
				using (MemoryMappedFile memoryMappedFile = MemoryMappedFile.CreateFromFile(text3, FileMode.Open))
				{
					using (MemoryMappedViewAccessor memoryMappedViewAccessor = memoryMappedFile.CreateViewAccessor())
					{
						long length = new FileInfo(text3).Length;
						this.uncompressedData = new short[(length + 1L) / 2L];
						memoryMappedViewAccessor.ReadArray<short>(0L, this.uncompressedData, 0, (int)length / 2);
					}
				}
			}
		}
		if (this.compressedData == null && this.uncompressedData == null)
		{
			global::Metro.Debug.Log("AudioBank: Failed to load audio data from '{0}'.", new object[] { text3 });
			return false;
		}
		if (this.compressedData != null)
		{
			this.compressedDataHandle = GCHandle.Alloc(this.compressedData, GCHandleType.Pinned);
		}
		float realtimeSinceStartup2 = Time.realtimeSinceStartup;
		global::Metro.Debug.Log("AudioDataBank: Loaded audio bank '{0}' in {1}s.", new object[]
		{
			this.Id,
			realtimeSinceStartup2 - realtimeSinceStartup
		});
		return true;
	}

	// Token: 0x1700011F RID: 287
	// (get) Token: 0x060005E4 RID: 1508 RVA: 0x0001776C File Offset: 0x0001596C
	public bool IsCompressed { get; }

	// Token: 0x060005E5 RID: 1509 RVA: 0x00017774 File Offset: 0x00015974
	public AudioSampleData GetSampleData(string name)
	{
		for (int i = 0; i < this.samples.Count; i++)
		{
			if (this.samples[i].Name == name)
			{
				return this.samples[i];
			}
		}
		return null;
	}

	// Token: 0x060005E6 RID: 1510 RVA: 0x000177C0 File Offset: 0x000159C0
	public short[] DecompressSample(AudioSampleData sample)
	{
		if (this.compressedData != null)
		{
			if (AudioDataBank.totalDecompressedSamples + sample.Length > AudioDataBank.maxDecompressedSamples)
			{
				double dspTime = AudioSettings.dspTime;
				foreach (AudioSampleData audioSampleData in this.samples)
				{
					double lastUseTime = audioSampleData.LastUseTime;
					if (lastUseTime > 0.0 && dspTime - lastUseTime > 30.0 && audioSampleData.SampleBuffer != null)
					{
						AudioDataBank.totalDecompressedSamples -= audioSampleData.Length;
						AudioDataBank.freeSampleBuffers.Add(audioSampleData.SampleBuffer);
						audioSampleData.ReleaseBuffer();
					}
				}
			}
			AudioDataBank.totalDecompressedSamples += sample.Length;
			short[] array = null;
			foreach (short[] array2 in AudioDataBank.freeSampleBuffers)
			{
				int num = array2.Length - sample.Length;
				if (num >= 0)
				{
					if (num == 0)
					{
						array = array2;
						break;
					}
					if (array == null || array.Length > array2.Length)
					{
						array = array2;
					}
				}
			}
			if (array != null)
			{
				AudioDataBank.freeSampleBuffers.Remove(array);
			}
			else
			{
				array = new short[sample.Length];
			}
			GCHandle gchandle = GCHandle.Alloc(array, GCHandleType.Pinned);
			NativeExtensions.decompressAudioSample(gchandle.AddrOfPinnedObject(), 0, sample.NativeLength, sample.Length, this.outputSampleRate, this.compressedDataHandle.AddrOfPinnedObject(), sample.Offset, this.Frequency);
			gchandle.Free();
			return array;
		}
		return this.uncompressedData;
	}

	// Token: 0x060005E7 RID: 1511 RVA: 0x00017970 File Offset: 0x00015B70
	public static void PruneSampleBuffers()
	{
		int num = 0;
		for (int i = 0; i < AudioDataBank.freeSampleBuffers.Count; i++)
		{
			num += AudioDataBank.freeSampleBuffers[i].Length;
		}
		if (num * 2 > AudioDataBank.totalDecompressedSamples)
		{
			AudioDataBank.freeSampleBuffers.Clear();
			num = 0;
		}
		global::Metro.Debug.Log("AudioDataBank: {0} bytes allocated for playing samples, {2} bytes allocated for {1} free sample buffers.\n\t{3} bytes allocated in total.", new object[]
		{
			AudioDataBank.totalDecompressedSamples * 2,
			AudioDataBank.freeSampleBuffers.Count,
			num * 2,
			(AudioDataBank.totalDecompressedSamples + num) * 2
		});
	}

	// Token: 0x060005E8 RID: 1512 RVA: 0x00017A07 File Offset: 0x00015C07
	private int GetResampledLength(int nativeLength)
	{
		if (this.resampleFactor == 1f)
		{
			return nativeLength;
		}
		return Mathf.CeilToInt((float)nativeLength * this.resampleFactor);
	}

	// Token: 0x04000335 RID: 821
	private List<AudioSampleData> samples = new List<AudioSampleData>();

	// Token: 0x04000336 RID: 822
	private const double MaxSampleAge = 30.0;

	// Token: 0x04000337 RID: 823
	private short[] uncompressedData;

	// Token: 0x04000338 RID: 824
	private byte[] compressedData;

	// Token: 0x04000339 RID: 825
	private GCHandle compressedDataHandle;

	// Token: 0x0400033A RID: 826
	private readonly int outputSampleRate;

	// Token: 0x0400033B RID: 827
	private float resampleFactor = 1f;

	// Token: 0x0400033C RID: 828
	private static int totalDecompressedSamples = 0;

	// Token: 0x0400033D RID: 829
	private static int maxDecompressedSamples = -1;

	// Token: 0x0400033E RID: 830
	private static readonly List<short[]> freeSampleBuffers = new List<short[]>();
}

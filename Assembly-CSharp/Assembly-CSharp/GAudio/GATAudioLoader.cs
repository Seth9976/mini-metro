using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;

namespace GAudio
{
	// Token: 0x02000445 RID: 1093
	public class GATAudioLoader
	{
		// Token: 0x17000AB0 RID: 2736
		// (get) Token: 0x06002C02 RID: 11266 RVA: 0x00104788 File Offset: 0x00102988
		public static GATAudioLoader SharedInstance
		{
			get
			{
				if (GATAudioLoader.__sharedInstance == null)
				{
					return new GATAudioLoader();
				}
				return GATAudioLoader.__sharedInstance;
			}
		}

		// Token: 0x06002C03 RID: 11267 RVA: 0x0010479C File Offset: 0x0010299C
		public void LoadFilesToSampleBank(string[] filePaths, PathRelativeType pathType, GATSampleBank targetBank, GATDataAllocationMode allocationMode, OperationCompletedHandler onOperationCompleted, bool forceMono = false)
		{
			AGATLoadingOperation agatloadingOperation = new GATAudioLoader.LoadingOperation(allocationMode, filePaths.Length, new FileLoadedHandler(targetBank.AddLoadedFile), forceMono);
			for (int i = 0; i < filePaths.Length; i++)
			{
				agatloadingOperation.AddFile(filePaths[i], pathType);
			}
			agatloadingOperation.OnOperationCompleted = onOperationCompleted;
			this.EnqueueOperation(agatloadingOperation);
		}

		// Token: 0x06002C04 RID: 11268 RVA: 0x001047EC File Offset: 0x001029EC
		public void LoadFolderToSampleBank(string folderPath, PathRelativeType pathType, GATSampleBank targetBank, GATDataAllocationMode allocationMode, OperationCompletedHandler onOperationCompleted, bool forceMono = false)
		{
			folderPath = GATPathsHelper.GetAbsolutePath(folderPath, pathType, false);
			if (!Directory.Exists(folderPath))
			{
				throw new GATException("No such directory!");
			}
			string[] files = Directory.GetFiles(folderPath);
			if (files.Length == 0)
			{
				return;
			}
			this.LoadFilesToSampleBank(files, PathRelativeType.Absolute, targetBank, allocationMode, onOperationCompleted, forceMono);
		}

		// Token: 0x06002C05 RID: 11269 RVA: 0x00104831 File Offset: 0x00102A31
		public void CancelPendingOperations()
		{
			if (this._bw != null)
			{
				this._pendingOperations.Clear();
				this._bw.CancelAsync();
			}
		}

		// Token: 0x06002C06 RID: 11270 RVA: 0x00104851 File Offset: 0x00102A51
		public AGATLoadingOperation NewOperation(int numFilesToLoad, GATDataAllocationMode allocationMode, FileLoadedHandler onFileWasLoaded, bool forceMono = false)
		{
			return new GATAudioLoader.LoadingOperation(allocationMode, numFilesToLoad, onFileWasLoaded, forceMono);
		}

		// Token: 0x06002C07 RID: 11271 RVA: 0x00104860 File Offset: 0x00102A60
		public void EnqueueOperation(AGATLoadingOperation operation)
		{
			if (this._bw == null)
			{
				this.SetupWorker();
				this._currentOperation = (GATAudioLoader.LoadingOperation)operation;
				this._currentOperation.OperationWillStart();
				this._bw.RunWorkerAsync(this._currentOperation);
				return;
			}
			this._pendingOperations.Enqueue((GATAudioLoader.LoadingOperation)operation);
		}

		// Token: 0x06002C08 RID: 11272 RVA: 0x001048B5 File Offset: 0x00102AB5
		private GATAudioLoader()
		{
			this._buffer = new float[16384 * GATInfo.MaxIOChannels];
			GATAudioLoader.__sharedInstance = this;
		}

		// Token: 0x06002C09 RID: 11273 RVA: 0x001048E4 File Offset: 0x00102AE4
		private void SetupWorker()
		{
			this._bw = new BackgroundWorker();
			this._bw.WorkerSupportsCancellation = true;
			this._bw.WorkerReportsProgress = true;
			this._bw.DoWork += this.bw_Work;
			this._bw.RunWorkerCompleted += this.bw_Completed;
			this._bw.ProgressChanged += this.bw_Progress;
		}

		// Token: 0x06002C0A RID: 11274 RVA: 0x0010495C File Offset: 0x00102B5C
		private void bw_Work(object sender, DoWorkEventArgs e)
		{
			BackgroundWorker backgroundWorker = sender as BackgroundWorker;
			if (backgroundWorker.CancellationPending)
			{
				e.Cancel = true;
				return;
			}
			GATAudioLoader.LoadingOperation loadingOperation = e.Argument as GATAudioLoader.LoadingOperation;
			for (;;)
			{
				GATData[] array = loadingOperation.LoadNext(backgroundWorker, this._buffer);
				if (array == null)
				{
					break;
				}
				backgroundWorker.ReportProgress(0, new GATAudioLoader.ProgressInfo(array, loadingOperation.CurrentFileName));
			}
			if (loadingOperation.Status == LoadOperationStatus.Cancelled)
			{
				e.Cancel = true;
			}
		}

		// Token: 0x06002C0B RID: 11275 RVA: 0x001049C8 File Offset: 0x00102BC8
		private void bw_Completed(object sender, RunWorkerCompletedEventArgs e)
		{
			if (e.Error != null)
			{
				this._currentOperation.SetStatus(LoadOperationStatus.Failed);
			}
			else if (e.Cancelled)
			{
				this._currentOperation.SetStatus(LoadOperationStatus.Cancelled);
				this._pendingOperations.Clear();
			}
			if (this._currentOperation.OnOperationCompleted != null)
			{
				this._currentOperation.OnOperationCompleted(this._currentOperation);
			}
			if (this._pendingOperations.Count > 0)
			{
				this._currentOperation = this._pendingOperations.Dequeue();
				this._currentOperation.OperationWillStart();
				this._bw.RunWorkerAsync(this._currentOperation);
				return;
			}
			this._bw = null;
			this._currentOperation = null;
		}

		// Token: 0x06002C0C RID: 11276 RVA: 0x00104A78 File Offset: 0x00102C78
		private void bw_Progress(object sender, ProgressChangedEventArgs e)
		{
			GATAudioLoader.ProgressInfo progressInfo = (GATAudioLoader.ProgressInfo)e.UserState;
			if (progressInfo.IsFileProgress)
			{
				if (this._currentOperation.OnFileLoadProgress != null)
				{
					this._currentOperation.OnFileLoadProgress(progressInfo.progress, progressInfo.fileName);
					return;
				}
			}
			else if (this._currentOperation.OnFileWasLoaded != null)
			{
				this._currentOperation.OnFileWasLoaded(progressInfo.data, progressInfo.fileName);
			}
		}

		// Token: 0x06002C0D RID: 11277 RVA: 0x00104AF0 File Offset: 0x00102CF0
		public GATData[] LoadSync(AGATAudioFile file, GATDataAllocationMode allocationMode)
		{
			bool flag = false;
			GATData[] array = new GATData[file.Channels];
			int i = 0;
			while (i < file.Channels)
			{
				if (allocationMode == GATDataAllocationMode.Fixed)
				{
					try
					{
						array[i] = GATManager.GetFixedDataContainer(file.NumFrames, file.FileName);
						goto IL_005D;
					}
					catch (Exception)
					{
						flag = true;
						goto IL_005D;
					}
					goto IL_0031;
				}
				goto IL_0031;
				IL_005D:
				i++;
				continue;
				IL_0031:
				if (allocationMode == GATDataAllocationMode.Managed)
				{
					try
					{
						array[i] = GATManager.GetDataContainer(file.NumFrames);
						goto IL_005D;
					}
					catch (Exception)
					{
						flag = true;
						goto IL_005D;
					}
				}
				array[i] = new GATData(new float[file.NumFrames]);
				goto IL_005D;
			}
			if (flag)
			{
				for (i = 0; i < array.Length; i++)
				{
					if (array[i] != null)
					{
						array[i].Release();
					}
				}
				return null;
			}
			if (file.Channels == 1)
			{
				file.ReadNextChunk(array[0].ParentArray, array[0].MemOffset, file.NumFrames);
				return array;
			}
			int num = 0;
			int num2 = this._buffer.Length / file.Channels;
			int num3;
			do
			{
				num3 = file.ReadNextChunk(this._buffer, 0, num2);
				for (i = 0; i < file.Channels; i++)
				{
					array[i].CopyFromInterlaced(this._buffer, num3, num, i, file.Channels);
				}
				num += num3;
			}
			while (num3 >= num2);
			return array;
		}

		// Token: 0x04001DBA RID: 7610
		private BackgroundWorker _bw;

		// Token: 0x04001DBB RID: 7611
		private GATAudioLoader.LoadingOperation _currentOperation;

		// Token: 0x04001DBC RID: 7612
		private Queue<GATAudioLoader.LoadingOperation> _pendingOperations = new Queue<GATAudioLoader.LoadingOperation>();

		// Token: 0x04001DBD RID: 7613
		private float[] _buffer;

		// Token: 0x04001DBE RID: 7614
		private static GATAudioLoader __sharedInstance;

		// Token: 0x02000446 RID: 1094
		private struct ProgressInfo
		{
			// Token: 0x17000AB1 RID: 2737
			// (get) Token: 0x06002C0E RID: 11278 RVA: 0x00104C28 File Offset: 0x00102E28
			public bool IsFileProgress
			{
				get
				{
					return this.data == null;
				}
			}

			// Token: 0x06002C0F RID: 11279 RVA: 0x00104C33 File Offset: 0x00102E33
			public ProgressInfo(float iprogress, string filename)
			{
				this.data = null;
				this.progress = iprogress;
				this.fileName = filename;
			}

			// Token: 0x06002C10 RID: 11280 RVA: 0x00104C4A File Offset: 0x00102E4A
			public ProgressInfo(GATData[] channelData, string filename)
			{
				this.progress = 1f;
				this.data = channelData;
				this.fileName = filename;
			}

			// Token: 0x04001DBF RID: 7615
			public readonly float progress;

			// Token: 0x04001DC0 RID: 7616
			public readonly GATData[] data;

			// Token: 0x04001DC1 RID: 7617
			public readonly string fileName;
		}

		// Token: 0x02000447 RID: 1095
		private class LoadingOperation : AGATLoadingOperation
		{
			// Token: 0x06002C11 RID: 11281 RVA: 0x00104C65 File Offset: 0x00102E65
			public LoadingOperation(GATDataAllocationMode allocationMode, int numFiles, FileLoadedHandler handler, bool forceMono = false)
			{
				this._allocationMode = allocationMode;
				this._paths = new Queue<string>(numFiles);
				base.Status = LoadOperationStatus.Configuring;
				base.OnFileWasLoaded = handler;
				this._forceMono = forceMono;
			}

			// Token: 0x06002C12 RID: 11282 RVA: 0x00104C96 File Offset: 0x00102E96
			public void SetStatus(LoadOperationStatus status)
			{
				base.Status = status;
			}

			// Token: 0x06002C13 RID: 11283 RVA: 0x00104CA0 File Offset: 0x00102EA0
			public override bool AddFile(string relativePath, PathRelativeType pathType)
			{
				if (base.Status != LoadOperationStatus.Configuring)
				{
					return false;
				}
				string text = Path.GetExtension(relativePath).ToLower();
				if (text != ".wav" && text != ".ogg")
				{
					return false;
				}
				string absolutePath = GATPathsHelper.GetAbsolutePath(relativePath, pathType, false);
				if (!File.Exists(absolutePath))
				{
					return false;
				}
				this._paths.Enqueue(absolutePath);
				return true;
			}

			// Token: 0x06002C14 RID: 11284 RVA: 0x00104CFF File Offset: 0x00102EFF
			public void OperationWillStart()
			{
				base.Status = LoadOperationStatus.Loading;
				this._reportsProgress = base.OnFileLoadProgress != null;
			}

			// Token: 0x06002C15 RID: 11285 RVA: 0x00104D18 File Offset: 0x00102F18
			public GATData[] LoadNext(BackgroundWorker worker, float[] deInterleaveBuffer)
			{
				if (this._paths.Count == 0)
				{
					base.Status = LoadOperationStatus.Done;
					return null;
				}
				AGATAudioFile agataudioFile;
				try
				{
					agataudioFile = AGATAudioFile.OpenAudioFileAtPath(this._paths.Dequeue());
				}
				catch (Exception)
				{
					base.FailReason = LoadOperationFailReason.CannotOpenFile;
					base.Status = LoadOperationStatus.Failed;
					return null;
				}
				GATData[] array;
				using (agataudioFile)
				{
					int channels = agataudioFile.Channels;
					base.CurrentFileName = agataudioFile.FileName;
					if (!this._forceMono && channels > 1)
					{
						array = new GATData[channels];
					}
					else
					{
						array = new GATData[1];
					}
					int i = 0;
					while (i < array.Length)
					{
						if (this._allocationMode == GATDataAllocationMode.Fixed)
						{
							try
							{
								array[i] = GATManager.GetFixedDataContainer(agataudioFile.NumFrames, agataudioFile.FileName);
								goto IL_0101;
							}
							catch (Exception)
							{
								this.ReleaseContainers(array);
								base.Status = LoadOperationStatus.Failed;
								base.FailReason = LoadOperationFailReason.OutOfPreAllocatedMemory;
								return null;
							}
							goto IL_00B7;
						}
						goto IL_00B7;
						IL_0101:
						i++;
						continue;
						IL_00B7:
						if (this._allocationMode == GATDataAllocationMode.Managed)
						{
							try
							{
								array[i] = GATManager.GetDataContainer(agataudioFile.NumFrames);
								goto IL_0101;
							}
							catch (Exception)
							{
								this.ReleaseContainers(array);
								base.Status = LoadOperationStatus.Failed;
								base.FailReason = LoadOperationFailReason.NoLargeEnoughChunkInAllocator;
								return null;
							}
						}
						array[i] = new GATData(new float[agataudioFile.NumFrames]);
						goto IL_0101;
					}
					int j = 0;
					if (channels > 1)
					{
						int num = deInterleaveBuffer.Length / channels;
						while (!worker.CancellationPending)
						{
							int num2 = agataudioFile.ReadNextChunk(deInterleaveBuffer, 0, num);
							if (this._forceMono)
							{
								int num3 = num2 * channels;
								for (i = 0; i < num3; i += channels)
								{
									deInterleaveBuffer[i] += deInterleaveBuffer[i + 1];
								}
								array[0].CopyFromInterlaced(deInterleaveBuffer, num2, j, 0, channels);
							}
							else
							{
								for (i = 0; i < channels; i++)
								{
									array[i].CopyFromInterlaced(deInterleaveBuffer, num2, j, i, channels);
								}
							}
							j += num2;
							if (this._reportsProgress)
							{
								worker.ReportProgress(0, new GATAudioLoader.ProgressInfo((float)j / (float)agataudioFile.NumFrames, agataudioFile.FileName));
							}
							if (num2 < num)
							{
								return array;
							}
						}
						this.ReleaseContainers(array);
						return null;
					}
					while (j < agataudioFile.NumFrames)
					{
						if (worker.CancellationPending)
						{
							this.ReleaseContainers(array);
							return null;
						}
						int num4 = agataudioFile.NumFrames - j;
						int num = ((num4 < 16384) ? num4 : 16384);
						int num2 = agataudioFile.ReadNextChunk(array[0].ParentArray, array[0].MemOffset + j, num);
						j += num2;
						if (this._reportsProgress)
						{
							worker.ReportProgress(0, new GATAudioLoader.ProgressInfo((float)j / (float)agataudioFile.NumFrames, agataudioFile.FileName));
						}
					}
				}
				return array;
			}

			// Token: 0x06002C16 RID: 11286 RVA: 0x00105004 File Offset: 0x00103204
			private void ReleaseContainers(GATData[] containers)
			{
				if (containers != null)
				{
					for (int i = 0; i < containers.Length; i++)
					{
						if (containers[i] != null)
						{
							containers[i].Release();
						}
					}
				}
			}

			// Token: 0x04001DC2 RID: 7618
			private Queue<string> _paths;

			// Token: 0x04001DC3 RID: 7619
			private GATDataAllocationMode _allocationMode;

			// Token: 0x04001DC4 RID: 7620
			private bool _forceMono;

			// Token: 0x04001DC5 RID: 7621
			private bool _reportsProgress;
		}
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

namespace AMDaemon
{
	public static class Backup
	{
		// NVRAM FS

		private class Record : IDisposable
		{
			public object Data { get; private set; }

			public IntPtr Buffer { get; private set; }

			public byte[] Raw { get; private set; }

			private GCHandle PinnedBuffer;

			public int Size;

			public bool IsSaveRequested;

			public Record(BackupRecord src)
			{
				Size = Marshal.SizeOf(src.Data);
				Data = src.Data;
				Raw = new byte[Size];
				PinnedBuffer = GCHandle.Alloc(Raw, GCHandleType.Pinned);
				Buffer = PinnedBuffer.AddrOfPinnedObject();
				IsSaveRequested = false;
				Marshal.StructureToPtr(Data, Buffer, fDeleteOld: false);
			}

			~Record()
			{
				Dispose();
			}

			public void SyncToBuffer()
			{
				if (Buffer != IntPtr.Zero)
				{
					Marshal.StructureToPtr(Data, Buffer, fDeleteOld: false);
				}
			}

			public void SyncToData()
			{
				if (Buffer != IntPtr.Zero)
				{
					Marshal.PtrToStructure(Buffer, Data);
				}
			}

			public void Dispose()
			{
				if (Buffer != IntPtr.Zero)
				{
					PinnedBuffer.Free();
					Buffer = IntPtr.Zero;
				}
			}
		}

		public static readonly int MaxRecordCount = 64;

		public static bool IsAsync = false;

		public static bool IsBusy = false;

		private static string GameId;

		private static Record[] Records { get; set; }

		public static RequestState LastSetupState { get; private set; }

		public static bool IsSetupSucceeded { get; private set; }

		public static int RecordCount => Records == null ? 0 : Records.Length;

		public static RequestState LastSaveState { get; private set; }

		static Backup()
		{
			Core.PreExecute += OnPreExecute;
			Core.PostExecute += OnPostExecute;
			IsSetupSucceeded = false;
		}

		public static bool SetupRecords(IEnumerable<BackupRecord> records, string gameId = null)
		{
			if (records == null)
			{
				throw new ArgumentNullException("records");
			}
			if (gameId == null)
			{
				gameId = System.GameId;
			}
			GameId = gameId;
			Record[] array = records.Select((BackupRecord r) => new Record(r)).ToArray();
			try
			{
				// Load from storage
				try
				{
					Stream f = BackupStorage.OpenReadStream(gameId);
					foreach (Record r in array)
					{
							f.Read(r.Raw, 0, r.Size);
					}
				}
				catch (Exception)
				{
					// ignore
				}

				var oldrecs = Records;
				Records = array;
				array = oldrecs;
				LastSetupState = RequestState.ReplaceOrCreate(LastSetupState, 3);
				for (int i = 0; i < Records.Length; i++)
				{
					Records[i].SyncToData();
				}
				IsSetupSucceeded = true;
			} catch (Exception e)
			{
				UDebug.WriteLine("Failed to read NVRAM: " + e);
			} finally
			{
				BackupStorage.CloseReadStream();
				if (array != null)
				{
					for (int i = 0; i < array.Length; i++)
					{
						array[i].Dispose();
					}
				}
			}
			return true;
		}

		public static BackupRecordStatus GetRecordStatus(int recordIndex)
		{
			if (recordIndex >= RecordCount)
				return BackupRecordStatus.InvalidCall;
			return BackupRecordStatus.Valid;
		}

		public static BackupRecordStatus GetRecordStatusByData(object data)
		{
			IEnumerable<int> source = FindRecordIndicesByData(data);
			if (source.Take(2).Count() != 1)
			{
				return BackupRecordStatus.InvalidCall;
			}
			return BackupRecordStatus.Valid;
		}

		public static bool SaveRecord(int recordIndex)
		{
			if (Records == null)
			{
				return false;
			}
			LastSaveState = RequestState.ReplaceOrCreate(LastSaveState, 0);
			Records[recordIndex].IsSaveRequested = true;
			return true;
		}

		public static bool SaveRecordByData(object data)
		{
			IEnumerable<int> enumerable = FindRecordIndicesByData(data);
			if (!enumerable.Any())
			{
				return false;
			}
			bool flag = true;
			foreach (int item in enumerable)
			{
				flag |= SaveRecord(item);
			}
			return flag;
		}

		public static bool SaveAllRecords()
		{
			if (Records == null)
			{
				return false;
			}

			LastSaveState = RequestState.ReplaceOrCreate(LastSaveState, 0);
			Record[] records = Records;
			for (int i = 0; i < records.Length; i++)
			{
				records[i].IsSaveRequested = true;
			}
			return true;
		}

		public static bool ExecuteSave()
		{
			// OnPreExecute();
			if (Records == null) {
				return false;
			}

			bool saveRequested = false;
			for (int i = 0; i < Records.Length; i++)
			{
				if (Records[i].IsSaveRequested)
				{
					saveRequested = true;
					Records[i].IsSaveRequested = false;
				}
			}
			if (saveRequested)
			{
				// Flush to storage
				try
				{
					Stream f = BackupStorage.OpenWriteStream(GameId);
					foreach (Record r in Records)
					{
						f.Write(r.Raw, 0, r.Size);
					}
				} catch (Exception e) {
					UDebug.WriteLine("Failed to write NVRAM: " + e);
				} finally
				{
					BackupStorage.CloseWriteStream();
				}
			}

			// OnPostExecute();
			return true;
		}

		private static void OnPreExecute()
		{
			if (Records == null)
			{
				return;
			}
			Record[] records = Records;
			foreach (Record record in records)
			{
				if (record.IsSaveRequested)
				{
					record.SyncToBuffer();
				}
			}
		}

		private static void OnPostExecute()
		{ }

		private static IEnumerable<int> FindRecordIndicesByData(object data)
		{
			if (Records == null)
			{
				yield break;
			}
			int ri = 0;
			while (ri < Records.Length)
			{
				if (Records[ri].Data == data)
				{
					yield return ri;
				}
				int num = ri + 1;
				ri = num;
			}
		}
	}
}

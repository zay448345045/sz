using System.Collections.Generic;
using ZXing.Common;

namespace ZXing.OneD
{
	public sealed class MultiFormatUPCEANReader : OneDReader
	{
		private readonly UPCEANReader[] readers;

		public MultiFormatUPCEANReader(IDictionary<DecodeHintType, object> hints)
		{
			IList<BarcodeFormat> list = ((hints == null || !hints.ContainsKey(DecodeHintType.POSSIBLE_FORMATS)) ? null : ((IList<BarcodeFormat>)hints[DecodeHintType.POSSIBLE_FORMATS]));
			List<UPCEANReader> list2 = new List<UPCEANReader>();
			if (list != null)
			{
				if (list.Contains(BarcodeFormat.EAN_13) || list.Contains(BarcodeFormat.All_1D))
				{
					list2.Add(new EAN13Reader());
				}
				else if (list.Contains(BarcodeFormat.UPC_A) || list.Contains(BarcodeFormat.All_1D))
				{
					list2.Add(new UPCAReader());
				}
				if (list.Contains(BarcodeFormat.EAN_8) || list.Contains(BarcodeFormat.All_1D))
				{
					list2.Add(new EAN8Reader());
				}
				if (list.Contains(BarcodeFormat.UPC_E) || list.Contains(BarcodeFormat.All_1D))
				{
					list2.Add(new UPCEReader());
				}
			}
			if (list2.Count == 0)
			{
				list2.Add(new EAN13Reader());
				list2.Add(new EAN8Reader());
				list2.Add(new UPCEReader());
			}
			readers = list2.ToArray();
		}

		public override Result decodeRow(int rowNumber, BitArray row, IDictionary<DecodeHintType, object> hints)
		{
			int[] array = UPCEANReader.findStartGuardPattern(row);
			if (array == null)
			{
				return null;
			}
			UPCEANReader[] array2 = readers;
			foreach (UPCEANReader uPCEANReader in array2)
			{
				Result result = uPCEANReader.decodeRow(rowNumber, row, array, hints);
				if (result != null)
				{
					bool flag = result.BarcodeFormat == BarcodeFormat.EAN_13 && result.Text[0] == '0';
					IList<BarcodeFormat> list = ((hints == null || !hints.ContainsKey(DecodeHintType.POSSIBLE_FORMATS)) ? null : ((IList<BarcodeFormat>)hints[DecodeHintType.POSSIBLE_FORMATS]));
					bool flag2 = list == null || list.Contains(BarcodeFormat.UPC_A) || list.Contains(BarcodeFormat.All_1D);
					if (flag && flag2)
					{
						Result result2 = new Result(result.Text.Substring(1), result.RawBytes, result.ResultPoints, BarcodeFormat.UPC_A);
						result2.putAllMetadata(result.ResultMetadata);
						return result2;
					}
					return result;
				}
			}
			return null;
		}

		public override void reset()
		{
			UPCEANReader[] array = readers;
			foreach (Reader reader in array)
			{
				reader.reset();
			}
		}
	}
}

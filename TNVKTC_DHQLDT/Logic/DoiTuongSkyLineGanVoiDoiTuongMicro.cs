using System;
using System.Collections;

namespace TNVKTC_DHQLDT
{
	public class DoiTuongSkyLineGanVoiDoiTuongMicro
	{
		public string IdSkyLine { get; set; }

		public ArrayList IdMicroStation { get; set; }

		public DoiTuongSkyLineGanVoiDoiTuongMicro()
		{
			this.IdMicroStation = new ArrayList();
		}

		public void DatMaDoiTuongTrongSkyLine(string MaDoiTuong)
		{
			this.IdSkyLine = MaDoiTuong;
		}

		public void ThemMaDoituongTrongMicroStation(int MaDoiTuong)
		{
			this.IdMicroStation.Add(MaDoiTuong);
		}
	}
}

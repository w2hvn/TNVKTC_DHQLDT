using System;
using System.Collections;

namespace TNVKTC_DHQLDT
{
	// Token: 0x02000007 RID: 7
	public class DoiTuongSkyLineGanVoiDoiTuongMicro
	{
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x00016AEC File Offset: 0x00014CEC
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x000020C6 File Offset: 0x000002C6
		public string IdSkyLine { get; set; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x00016B04 File Offset: 0x00014D04
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x000020CF File Offset: 0x000002CF
		public ArrayList IdMicroStation { get; set; }

		// Token: 0x060000A5 RID: 165 RVA: 0x000020D8 File Offset: 0x000002D8
		public DoiTuongSkyLineGanVoiDoiTuongMicro()
		{
			this.IdMicroStation = new ArrayList();
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x000020EF File Offset: 0x000002EF
		public void DatMaDoiTuongTrongSkyLine(string MaDoiTuong)
		{
			this.IdSkyLine = MaDoiTuong;
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x000020FA File Offset: 0x000002FA
		public void ThemMaDoituongTrongMicroStation(int MaDoiTuong)
		{
			this.IdMicroStation.Add(MaDoiTuong);
		}
	}
}

using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace TNVKTC_DHQLDT
{
	// Token: 0x02000016 RID: 22
	public partial class FrmDSDoiTuongAn : Form
	{
		// Token: 0x06000136 RID: 310 RVA: 0x00025324 File Offset: 0x00023524
		public FrmDSDoiTuongAn()
		{
			this.InitializeComponent();
			base.FormClosed += this.FrmDSDoiTuongAn_FormClosed;
			this.dgr_DS.CellContentClick += this.dgr_DS_CellContentClick;
			this.dgr_DS.CellContentDoubleClick += this.dgr_DS_CellContentDoubleClick;
		}

		// Token: 0x06000137 RID: 311 RVA: 0x000253C8 File Offset: 0x000235C8
		private void dgr_DS_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.ColumnIndex < 2 && e.RowIndex >= 0 && e.RowIndex < this.ArrId.Count)
			{
				this.idObjectSelect = DefineObject.dlgConvert.IdGetNode(this.dgr_DS.Rows[e.RowIndex].Cells[0].Value.ToString());
				if (this.idObjectSelect != null && this.idObjectSelect != "")
				{
					this.t_NhapNhay = new Timer();
					this.t_NhapNhay.Interval = 600;
					this.t_NhapNhay.Tick += this.t_NhapNhay_Tick;
					this.t_NhapNhay.Enabled = true;
					this.t_NhapNhay.Start();
					this.hide = true;
					this.count = 0;
				}
			}
		}

		// Token: 0x06000138 RID: 312 RVA: 0x000254C8 File Offset: 0x000236C8
		private void t_NhapNhay_Tick(object sender, EventArgs e)
		{
			try
			{
				if (this.count > 4)
				{
					this.t_NhapNhay.Enabled = false;
					this.t_NhapNhay.Stop();
					this.hide = false;
					DefineObject.dlgConvert.AnHienDoiTuong(this.idObjectSelect, true);
				}
				if (this.idObjectSelect != null && this.idObjectSelect != "")
				{
					if (this.hide)
					{
						DefineObject.dlgConvert.AnHienDoiTuong(this.idObjectSelect, false);
						this.hide = false;
					}
					else
					{
						DefineObject.dlgConvert.AnHienDoiTuong(this.idObjectSelect, true);
						this.hide = true;
						this.count++;
					}
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x06000139 RID: 313 RVA: 0x000255AC File Offset: 0x000237AC
		private void dgr_DS_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			try
			{
				if (this.dgr_DS.Columns[e.ColumnIndex].Name.Trim() == "Huy")
				{
					this.ArrId.Remove(Convert.ToInt32(this.dgr_DS.Rows[e.RowIndex].Cells[0].Value.ToString()));
					this.dgr_DS.Rows.RemoveAt(e.RowIndex);
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00002294 File Offset: 0x00000494
		private void FrmDSDoiTuongAn_FormClosed(object sender, FormClosedEventArgs e)
		{
			this.isShow = false;
		}

		// Token: 0x0600013B RID: 315 RVA: 0x0000229E File Offset: 0x0000049E
		private void FrmDSDoiTuongAn_Load(object sender, EventArgs e)
		{
			this.isShow = true;
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00025660 File Offset: 0x00023860
		public void InsertObject(string Id, string Name)
		{
			try
			{
				bool flag = false;
				for (int i = 0; i < this.dgr_DS.Rows.Count - 1; i++)
				{
					if (this.dgr_DS.Rows[i].Cells[0].Value.ToString() == Id)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					this.dgr_DS.Rows.Add(new object[]
					{
						Id,
						Name,
						"Hủy"
					});
					this.ArrId.Add(Id);
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00025724 File Offset: 0x00023924
		private void button1_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.dgr_DS.Rows.Count > 1)
				{
					ArrayList arrayList = new ArrayList();
					for (int i = 0; i < this.dgr_DS.Rows.Count - 1; i++)
					{
						arrayList.Add(this.dgr_DS.Rows[i].Cells[0].Value.ToString());
					}
					if (this.state == 3)
					{
						DefineObject.dlgHieuUng.TaoHieuUngNhapNhay(arrayList);
					}
					else if (this.state == 1)
					{
						DefineObject.dlgHieuUng.TaoHieuUngAnDoiTuong(arrayList);
					}
					else if (this.state == 2)
					{
						DefineObject.dlgHieuUng.TaoHieuUngHienDoiTuong(arrayList);
					}
					this.DestroyHandle();
				}
			}
			catch (Exception ex) { Console.WriteLine(ex.Message); }
		}

		// Token: 0x040000D5 RID: 213
		public bool isShow = false;

		// Token: 0x040000D6 RID: 214
		public ArrayList ArrId = new ArrayList();

		// Token: 0x040000D7 RID: 215
		public int state = 0;

		// Token: 0x040000D8 RID: 216
		private int count = 0;

		// Token: 0x040000D9 RID: 217
		private Timer t_NhapNhay = new Timer();

		// Token: 0x040000DA RID: 218
		private bool hide = false;

		// Token: 0x040000DB RID: 219
		private string idObjectSelect = "";
	}
}

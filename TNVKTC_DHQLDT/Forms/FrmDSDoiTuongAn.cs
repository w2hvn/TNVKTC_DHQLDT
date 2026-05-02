using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace TNVKTC_DHQLDT
{
	public partial class FrmDSDoiTuongAn : Form
	{
		public FrmDSDoiTuongAn()
		{
			this.InitializeComponent();
			base.FormClosed += this.FrmDSDoiTuongAn_FormClosed;
			this.dgr_DS.CellContentClick += this.dgr_DS_CellContentClick;
			this.dgr_DS.CellContentDoubleClick += this.dgr_DS_CellContentDoubleClick;
		}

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

		private void FrmDSDoiTuongAn_FormClosed(object sender, FormClosedEventArgs e)
		{
			this.isShow = false;
		}

		private void FrmDSDoiTuongAn_Load(object sender, EventArgs e)
		{
			this.isShow = true;
		}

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

		public bool isShow = false;

		public ArrayList ArrId = new ArrayList();

		public int state = 0;

		private int count = 0;

		private Timer t_NhapNhay = new Timer();

		private bool hide = false;

		private string idObjectSelect = "";
	}
}

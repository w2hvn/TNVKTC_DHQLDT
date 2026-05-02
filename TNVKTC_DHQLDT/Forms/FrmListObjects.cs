using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using StaticObjects;

namespace TNVKTC_DHQLDT
{
	public partial class FrmListObjects : Form
	{
		public void CreateDnamicToolbar()
		{
			try
			{
				this.mainToolBar = new ToolBar();
				this.mainToolBar.Appearance = ToolBarAppearance.Normal;
				this.mainToolBar.BorderStyle = BorderStyle.Fixed3D;
				this.mainToolBar.Divider = true;
				this.mainToolBar.DropDownArrows = true;
				this.mainToolBar.ShowToolTips = true;
				this.mainToolBar.TabIndex = 0;
				this.mainToolBar.Wrappable = false;
				this.mainToolBar.ImageList = this.imageList1;
				this.mainToolBar.ButtonClick += this.mainToolBarClicked;
				this.toolBarButton1 = new ToolBarButton();
				this.toolBarButton2 = new ToolBarButton();
				this.toolBarButton1.Text = "Cut";
				this.toolBarButton2.Text = "Paste";
				this.toolBarButton1.ImageIndex = 0;
				this.toolBarButton2.ImageIndex = 1;
				this.mainToolBar.Buttons.Add(this.toolBarButton1);
				this.mainToolBar.Buttons.Add(this.toolBarButton2);
				base.Controls.Add(this.mainToolBar);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Khởi tạo Tool bar gặp sự cố", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		private void mainToolBarClicked(object sender, ToolBarButtonClickEventArgs e)
		{
			try
			{
				switch (this.mainToolBar.Buttons.IndexOf(e.Button))
				{
				case 0:
					this.CutNodes();
					break;
				case 1:
					this.PasteNodes();
					break;
				case 4:
					this.DestroyHandle();
					break;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Khởi tạo Tool bar gặp sự cố", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		public FrmListObjects()
		{
			this.InitializeComponent();
			this.CreateDnamicToolbar();
		}

		private void FrmListObjects_Load(object sender, EventArgs e)
		{
			base.Left = Screen.PrimaryScreen.Bounds.Width - base.Width;
			base.Top = 0;
			this.toolBarButton1.Enabled = false;
			this.toolBarButton2.Enabled = false;
			this.LoadObject();
		}

		public void CutNodes()
		{
			try
			{
				if (this.tv_ListObjects.SelectedNodes != null && this.tv_ListObjects.SelectedNodes.Count > 0)
				{
					this.NodeCut = new ArrayList();
					for (int i = 0; i < this.tv_ListObjects.SelectedNodes.Count; i++)
					{
						TreeNode treeNode = this.tv_ListObjects.SelectedNodes[i];
						treeNode.StateImageKey = "Cut";
						this.NodeCut.Add(treeNode);
						this.GetNodes(this.tv_ListObjects.SelectedNodes[i], ref this.NodeCut);
					}
					for (int i = 0; i < this.tv_ListObjects.SelectedNodes.Count; i++)
					{
						this.tv_ListObjects.SelectedNodes[i].Remove();
					}
					this.tv_ListObjects.Refresh();
					this.EditAllElement(this.tv_ListObjects);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function CutNodes is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		public void PasteNodes()
		{
			try
			{
				if (this.tv_ListObjects.SelectedNodes != null && this.tv_ListObjects.SelectedNodes.Count > 0)
				{
					if (this.tv_ListObjects.SelectedNodes.Count > 1)
					{
						MessageBox.Show("Chọn quá nhiều nút để dán", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
					else if (this.NodeCut != null && this.NodeCut.Count > 0)
					{
						int num = 0;
						while (this.NodeCut.Count > 0)
						{
							if (((TreeNode)this.NodeCut[num]).StateImageKey == "Cut")
							{
								((TreeNode)this.NodeCut[num]).StateImageKey = "";
								TreeNode treeNode = new TreeNode();
								treeNode.Tag = this.tv_ListObjects.SelectedNode.Name;
								treeNode.Text = ((TreeNode)this.NodeCut[num]).Text;
								treeNode.Name = ((TreeNode)this.NodeCut[num]).Name;
								treeNode.StateImageKey = "";
								if (!((TreeNode)this.NodeCut[num]).Checked)
								{
									treeNode.Checked = false;
								}
								else
								{
									treeNode.Checked = true;
								}
								this.tv_ListObjects.SelectedNode.Nodes.Add(treeNode);
								this.NodeCut.RemoveAt(num);
								num = 0;
							}
							else
							{
								TreeNode[] array = this.tv_ListObjects.Nodes.Find(((TreeNode)this.NodeCut[num]).Tag.ToString(), true);
								if (array.Length > 0)
								{
									for (int i = 0; i < array.Length; i++)
									{
										TreeNode treeNode = new TreeNode();
										treeNode.Tag = ((TreeNode)this.NodeCut[num]).Tag;
										treeNode.Text = ((TreeNode)this.NodeCut[num]).Text;
										treeNode.Name = ((TreeNode)this.NodeCut[num]).Name;
										if (!((TreeNode)this.NodeCut[0]).Checked)
										{
											treeNode.Checked = false;
										}
										else
										{
											treeNode.Checked = true;
										}
										array[i].Nodes.Add(treeNode);
									}
									this.NodeCut.RemoveAt(num);
									num = 0;
								}
								else if (num + 1 < this.NodeCut.Count)
								{
									num++;
								}
							}
						}
						this.EditAllElement(this.tv_ListObjects);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function PasteNode is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		private void GetNodes(TreeNode Node, ref ArrayList ListNode)
		{
			try
			{
				if (ListNode == null)
				{
					ListNode = new ArrayList();
				}
				if (Node != null)
				{
					for (int i = 0; i < Node.GetNodeCount(true); i++)
					{
						TreeNode treeNode = Node.Nodes[i];
						ListNode.Add(treeNode);
						this.GetNodes(treeNode, ref ListNode);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function GetNode is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		public ArrayList GetAllNode(TreeView tv_Elem)
		{
			ArrayList result;
			try
			{
				if (tv_Elem.Nodes.Count <= 0)
				{
					result = null;
				}
				else
				{
					ArrayList arrayList = new ArrayList();
					for (int i = 0; i < tv_Elem.Nodes.Count; i++)
					{
						TreeNode treeNode = tv_Elem.Nodes[i];
						arrayList.Add(treeNode);
						this.GetNodes(treeNode, ref arrayList);
					}
					result = arrayList;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function GetAllNode is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				result = null;
			}
			return result;
		}

		public bool EditAllElement(TreeView tv_Elem)
		{
			bool result;
			try
			{
				ArrayList arrayList = new ArrayList();
				arrayList = this.GetAllNode(tv_Elem);
				SaveAsEventsHandlerQLDT saveAsEventsHandlerQLDT = new SaveAsEventsHandlerQLDT();
				string path = saveAsEventsHandlerQLDT.RemoveExternFile( StaticObjects.DefineObject.MicroApp.ActiveDesignFile.FullName) + ".dat";
				if (arrayList.Count <= 0)
				{
					File.Delete(path);
				}
				using (FileStream fileStream = new FileStream(path, FileMode.OpenOrCreate, FileAccess.Write))
				{
					using (StreamWriter streamWriter = new StreamWriter(fileStream))
					{
						for (int i = 0; i < arrayList.Count; i++)
						{
							if (((TreeNode)arrayList[i]).Checked)
							{
								streamWriter.WriteLine(string.Concat(new object[]
								{
									((TreeNode)arrayList[i]).Name,
									"./.",
									((TreeNode)arrayList[i]).Text,
									"./.",
									((TreeNode)arrayList[i]).Tag,
									"./.1"
								}));
							}
							else
							{
								streamWriter.WriteLine(string.Concat(new object[]
								{
									((TreeNode)arrayList[i]).Name,
									"./.",
									((TreeNode)arrayList[i]).Text,
									"./.",
									((TreeNode)arrayList[i]).Tag,
									"./.0"
								}));
							}
						}
						streamWriter.Close();
					}
				}
				result = true;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function EditAllElement is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				result = false;
			}
			return result;
		}

		public bool EditElement(string IdNode, string NodeName, string IdParent, string Checked)
		{
			bool result;
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				SaveAsEventsHandlerQLDT saveAsEventsHandlerQLDT = new SaveAsEventsHandlerQLDT();
				string path = saveAsEventsHandlerQLDT.RemoveExternFile( StaticObjects.DefineObject.MicroApp.ActiveDesignFile.FullName) + ".dat";
				string[] array = File.ReadAllLines(path);
				using (FileStream fileStream = new FileStream(path, FileMode.OpenOrCreate, FileAccess.Write))
				{
					using (StreamWriter streamWriter = new StreamWriter(fileStream))
					{
						foreach (string text in array)
						{
							if (text.Contains(IdNode + "./."))
							{
								streamWriter.WriteLine(string.Concat(new string[]
								{
									IdNode,
									"./.",
									NodeName,
									"./.",
									IdParent,
									"./.",
									Checked
								}));
							}
							else
							{
								streamWriter.WriteLine(text);
							}
						}
						streamWriter.Close();
					}
				}
				result = true;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function EditElement is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				result = false;
			}
			return result;
		}

		public bool SaveElement(string IdNode, string NodeName, string IdParent, string Checked)
		{
			bool result;
			try
			{
				SaveAsEventsHandlerQLDT saveAsEventsHandlerQLDT = new SaveAsEventsHandlerQLDT();
				string path = saveAsEventsHandlerQLDT.RemoveExternFile( StaticObjects.DefineObject.MicroApp.ActiveDesignFile.FullName) + ".dat";
				using (FileStream fileStream = new FileStream(path, FileMode.Append, FileAccess.Write))
				{
					using (StreamWriter streamWriter = new StreamWriter(fileStream))
					{
						streamWriter.WriteLine(string.Concat(new string[]
						{
							IdNode,
							"./.",
							NodeName,
							"./.",
							IdParent,
							"./.",
							Checked
						}));
						streamWriter.Close();
					}
				}
				result = true;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function SaveElement is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				result = false;
			}
			return result;
		}

		public void LoadObject()
		{
			try
			{
				SaveAsEventsHandlerQLDT saveAsEventsHandlerQLDT = new SaveAsEventsHandlerQLDT();
				string path = saveAsEventsHandlerQLDT.RemoveExternFile( StaticObjects.DefineObject.MicroApp.ActiveDesignFile.FullName) + ".dat";
				if (File.Exists(path))
				{
					string[] array = File.ReadAllLines(path);
					if (array.Length > 0)
					{
						string[] separator = new string[]
						{
							"./."
						};
						for (int i = 0; i < array.Length; i++)
						{
							string[] array2 = array[i].Split(separator, StringSplitOptions.None);
							if (array2.Length == 4)
							{
								string name = array2[0];
								string text = array2[1];
								string text2 = array2[2];
								string a = array2[3];
								if (text2.Trim() == "" || text2.Trim() == "0")
								{
									TreeNode treeNode = new TreeNode();
									treeNode.Tag = text2;
									treeNode.Text = text;
									treeNode.Name = name;
									if (a == "0")
									{
										treeNode.Checked = false;
									}
									else if (a == "1")
									{
										treeNode.Checked = true;
									}
									this.tv_ListObjects.Nodes.Add(treeNode);
								}
								else
								{
									TreeNode[] array3 = this.tv_ListObjects.Nodes.Find(text2, true);
									if (array3.Length > 0)
									{
										for (int j = 0; j < array3.Length; j++)
										{
											TreeNode treeNode = new TreeNode();
											treeNode.Tag = text2;
											treeNode.Text = text;
											treeNode.Name = name;
											if (a == "0")
											{
												treeNode.Checked = false;
											}
											else if (a == "1")
											{
												treeNode.Checked = true;
											}
											array3[j].Nodes.Add(treeNode);
										}
									}
									else
									{
										TreeNode treeNode = new TreeNode();
										treeNode.Tag = text2;
										treeNode.Text = text;
										treeNode.Name = name;
										if (a == "0")
										{
											treeNode.Checked = false;
										}
										else if (a == "1")
										{
											treeNode.Checked = true;
										}
										this.tv_ListObjects.Nodes.Add(treeNode);
									}
								}
							}
						}
						ArrayList allNode = this.GetAllNode(this.tv_ListObjects);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function LoadObject is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		public void SaveObjets()
		{
		}

		private void t_Save_Tick(object sender, EventArgs e)
		{
			this.SaveObjets();
		}

		private void mnu_AddGroupElem_Click(object sender, EventArgs e)
		{
			try
			{
				TreeNode selectedNode = this.tv_ListObjects.SelectedNode;
				if (selectedNode != null)
				{
					TreeNode treeNode = new TreeNode();
					treeNode.Name = DateTime.Now.Ticks.ToString();
					treeNode.Text = "NewGroup";
					treeNode.Tag = selectedNode.Name;
					treeNode.Checked = true;
					selectedNode.Nodes.Add(treeNode);
					this.SaveElement(treeNode.Name, treeNode.Text, selectedNode.Name, "1");
				}
				else
				{
					TreeNode treeNode = new TreeNode();
					treeNode.Name = DateTime.Now.Ticks.ToString();
					treeNode.Text = "NewGroup";
					treeNode.Tag = "0";
					treeNode.Checked = true;
					this.tv_ListObjects.Nodes.Add(treeNode);
					this.SaveElement(treeNode.Name, treeNode.Text, "0", "1");
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xảy ra sự cố: " + ex.Message, "Function mnu_AddGroupElemt is error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		private void mnu_SaveObjects_Click(object sender, EventArgs e)
		{
			this.EditAllElement(this.tv_ListObjects);
		}

		private void tv_ListObjects_AfterSelect(object sender, TreeViewEventArgs e)
		{
		}

		private void tv_ListObjects_AfterLabelEdit(object sender, NodeLabelEditEventArgs e)
		{
			if (e.Node.Checked)
			{
				this.EditElement(e.Node.Name, e.Node.Text, e.Node.Tag.ToString(), "1");
			}
			else
			{
				this.EditElement(e.Node.Name, e.Node.Text, e.Node.Tag.ToString(), "1");
			}
		}

		private void CheckAllChildNodes(TreeNode treeNode, bool nodeChecked)
		{
			foreach (object obj in treeNode.Nodes)
			{
				TreeNode treeNode2 = (TreeNode)obj;
				treeNode2.Checked = nodeChecked;
				if (treeNode2.Nodes.Count > 0)
				{
					this.CheckAllChildNodes(treeNode2, nodeChecked);
				}
			}
		}

		private void tv_ListObjects_AfterCheck(object sender, TreeViewEventArgs e)
		{
			if (e.Action != TreeViewAction.Unknown)
			{
				if (e.Node.Nodes.Count > 0)
				{
					this.CheckAllChildNodes(e.Node, e.Node.Checked);
					this.EditAllElement(this.tv_ListObjects);
				}
			}
		}

		private void tv_ListObjects_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
		{
		}

		private void tv_ListObjects_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
		{
			if (e.Button == MouseButtons.Right)
			{
				this.tv_ListObjects.SelectedNode = e.Node;
				this.toolBarButton1.Enabled = true;
				if (this.NodeCut != null && this.NodeCut.Count > 0)
				{
					this.toolBarButton2.Enabled = true;
				}
				else
				{
					this.toolBarButton2.Enabled = false;
				}
			}
		}

		private void tv_ListObjects_MouseClick(object sender, MouseEventArgs e)
		{
		}

		private void tv_ListObjects_MouseDoubleClick(object sender, MouseEventArgs e)
		{
		}

		private void tv_ListObjects_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Right)
			{
				this.tv_ListObjects.SelectedNode = null;
				this.toolBarButton1.Enabled = false;
				this.toolBarButton2.Enabled = false;
			}
			else if (this.tv_ListObjects.SelectedNodes.Count > 0)
			{
				this.toolBarButton1.Enabled = true;
				if (this.NodeCut != null && this.NodeCut.Count > 0)
				{
					this.toolBarButton2.Enabled = true;
				}
				else
				{
					this.toolBarButton2.Enabled = false;
				}
			}
		}

		private void tv_ListObjects_DragOver(object sender, DragEventArgs e)
		{
		}

		private void tv_ListObjects_DragDrop(object sender, DragEventArgs e)
		{
		}

		private void t_CutNode_Click(object sender, EventArgs e)
		{
		}

		private void t_Paste_Click(object sender, EventArgs e)
		{
		}

		private void FrmListObjects_FormClosed(object sender, FormClosedEventArgs e)
		{
		}

		private void FrmListObjects_FormClosing(object sender, FormClosingEventArgs e)
		{
			e.Cancel = true;
			this.isShow = 1;
			base.Hide();
		}

		protected ToolBar mainToolBar;

		public int isShow = 0;

		private ArrayList NodeCut = null;

		private ToolBarButton toolBarButton1;

		private ToolBarButton toolBarButton2;
	}
}

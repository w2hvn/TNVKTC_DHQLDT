using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace TNVKTC_DHQLDT
{
	// Token: 0x02000031 RID: 49
	public class MultiSelectTreeview : TreeView
	{
		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000352 RID: 850 RVA: 0x00042940 File Offset: 0x00040B40
		// (set) Token: 0x06000353 RID: 851 RVA: 0x00042958 File Offset: 0x00040B58
		public List<TreeNode> SelectedNodes
		{
			get
			{
				return this.m_SelectedNodes;
			}
			set
			{
				this.ClearSelectedNodes();
				if (value != null)
				{
					foreach (TreeNode node in value)
					{
						this.ToggleNode(node, true);
					}
				}
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000354 RID: 852 RVA: 0x000429C4 File Offset: 0x00040BC4
		// (set) Token: 0x06000355 RID: 853 RVA: 0x000429DC File Offset: 0x00040BDC
		public new TreeNode SelectedNode
		{
			get
			{
				return this.m_SelectedNode;
			}
			set
			{
				this.ClearSelectedNodes();
				if (value != null)
				{
					this.SelectNode(value);
				}
			}
		}

		// Token: 0x06000356 RID: 854 RVA: 0x000028FA File Offset: 0x00000AFA
		public MultiSelectTreeview()
		{
			this.m_SelectedNodes = new List<TreeNode>();
			base.SelectedNode = null;
		}

		// Token: 0x06000357 RID: 855 RVA: 0x00042A04 File Offset: 0x00040C04
		protected override void OnGotFocus(EventArgs e)
		{
			try
			{
				if (this.m_SelectedNode == null && base.TopNode != null)
				{
					this.ToggleNode(base.TopNode, true);
				}
				base.OnGotFocus(e);
			}
			catch (Exception ex)
			{
				this.HandleException(ex);
			}
		}

		// Token: 0x06000358 RID: 856 RVA: 0x00042A68 File Offset: 0x00040C68
		protected override void OnMouseDown(MouseEventArgs e)
		{
			try
			{
				base.SelectedNode = null;
				TreeNode nodeAt = base.GetNodeAt(e.Location);
				if (nodeAt != null)
				{
					int x = nodeAt.Bounds.X;
					int num = nodeAt.Bounds.Right + 10;
					if (e.Location.X > x && e.Location.X < num)
					{
						if (Control.ModifierKeys != Keys.None || !this.m_SelectedNodes.Contains(nodeAt))
						{
							this.SelectNode(nodeAt);
						}
					}
				}
				base.OnMouseDown(e);
			}
			catch (Exception ex)
			{
				this.HandleException(ex);
			}
		}

		// Token: 0x06000359 RID: 857 RVA: 0x00042B48 File Offset: 0x00040D48
		protected override void OnMouseUp(MouseEventArgs e)
		{
			try
			{
				TreeNode nodeAt = base.GetNodeAt(e.Location);
				if (nodeAt != null)
				{
					if (Control.ModifierKeys == Keys.None && this.m_SelectedNodes.Contains(nodeAt))
					{
						int x = nodeAt.Bounds.X;
						int num = nodeAt.Bounds.Right + 10;
						if (e.Location.X > x && e.Location.X < num)
						{
							this.SelectNode(nodeAt);
						}
					}
				}
				base.OnMouseUp(e);
			}
			catch (Exception ex)
			{
				this.HandleException(ex);
			}
		}

		// Token: 0x0600035A RID: 858 RVA: 0x00042C1C File Offset: 0x00040E1C
		protected override void OnItemDrag(ItemDragEventArgs e)
		{
			try
			{
				TreeNode treeNode = e.Item as TreeNode;
				if (treeNode != null)
				{
					if (!this.m_SelectedNodes.Contains(treeNode))
					{
						this.SelectSingleNode(treeNode);
						this.ToggleNode(treeNode, true);
					}
				}
				base.OnItemDrag(e);
			}
			catch (Exception ex)
			{
				this.HandleException(ex);
			}
		}

		// Token: 0x0600035B RID: 859 RVA: 0x00042C90 File Offset: 0x00040E90
		protected override void OnBeforeSelect(TreeViewCancelEventArgs e)
		{
			try
			{
				base.SelectedNode = null;
				e.Cancel = true;
				base.OnBeforeSelect(e);
			}
			catch (Exception ex)
			{
				this.HandleException(ex);
			}
		}

		// Token: 0x0600035C RID: 860 RVA: 0x00042CD8 File Offset: 0x00040ED8
		protected override void OnAfterSelect(TreeViewEventArgs e)
		{
			try
			{
				base.OnAfterSelect(e);
				base.SelectedNode = null;
			}
			catch (Exception ex)
			{
				this.HandleException(ex);
			}
		}

		// Token: 0x0600035D RID: 861 RVA: 0x00042D18 File Offset: 0x00040F18
		protected override void OnKeyDown(KeyEventArgs e)
		{
			base.OnKeyDown(e);
			if (e.KeyCode != Keys.ShiftKey)
			{
				bool flag = Control.ModifierKeys == Keys.Shift;
				try
				{
					if (this.m_SelectedNode == null && base.TopNode != null)
					{
						this.ToggleNode(base.TopNode, true);
					}
					if (this.m_SelectedNode != null)
					{
						if (e.KeyCode == Keys.Left)
						{
							if (this.m_SelectedNode.IsExpanded && this.m_SelectedNode.Nodes.Count > 0)
							{
								this.m_SelectedNode.Collapse();
							}
							else if (this.m_SelectedNode.Parent != null)
							{
								this.SelectSingleNode(this.m_SelectedNode.Parent);
							}
						}
						else if (e.KeyCode == Keys.Right)
						{
							if (!this.m_SelectedNode.IsExpanded)
							{
								this.m_SelectedNode.Expand();
							}
							else
							{
								this.SelectSingleNode(this.m_SelectedNode.FirstNode);
							}
						}
						else if (e.KeyCode == Keys.Up)
						{
							if (this.m_SelectedNode.PrevVisibleNode != null)
							{
								this.SelectNode(this.m_SelectedNode.PrevVisibleNode);
							}
						}
						else if (e.KeyCode == Keys.Down)
						{
							if (this.m_SelectedNode.NextVisibleNode != null)
							{
								this.SelectNode(this.m_SelectedNode.NextVisibleNode);
							}
						}
						else if (e.KeyCode == Keys.Home)
						{
							if (flag)
							{
								if (this.m_SelectedNode.Parent == null)
								{
									if (base.Nodes.Count > 0)
									{
										this.SelectNode(base.Nodes[0]);
									}
								}
								else
								{
									this.SelectNode(this.m_SelectedNode.Parent.FirstNode);
								}
							}
							else if (base.Nodes.Count > 0)
							{
								this.SelectSingleNode(base.Nodes[0]);
							}
						}
						else if (e.KeyCode == Keys.End)
						{
							if (flag)
							{
								if (this.m_SelectedNode.Parent == null)
								{
									if (base.Nodes.Count > 0)
									{
										this.SelectNode(base.Nodes[base.Nodes.Count - 1]);
									}
								}
								else
								{
									this.SelectNode(this.m_SelectedNode.Parent.LastNode);
								}
							}
							else if (base.Nodes.Count > 0)
							{
								TreeNode lastNode = base.Nodes[0].LastNode;
								while (lastNode.IsExpanded && lastNode.LastNode != null)
								{
									lastNode = lastNode.LastNode;
								}
								this.SelectSingleNode(lastNode);
							}
						}
						else if (e.KeyCode == Keys.Prior)
						{
							int num = base.VisibleCount;
							TreeNode treeNode = this.m_SelectedNode;
							while (num > 0 && treeNode.PrevVisibleNode != null)
							{
								treeNode = treeNode.PrevVisibleNode;
								num--;
							}
							this.SelectSingleNode(treeNode);
						}
						else if (e.KeyCode == Keys.Next)
						{
							int num = base.VisibleCount;
							TreeNode treeNode = this.m_SelectedNode;
							while (num > 0 && treeNode.NextVisibleNode != null)
							{
								treeNode = treeNode.NextVisibleNode;
								num--;
							}
							this.SelectSingleNode(treeNode);
						}
						else
						{
							string value = ((char)e.KeyValue).ToString();
							TreeNode treeNode = this.m_SelectedNode;
							while (treeNode.NextVisibleNode != null)
							{
								treeNode = treeNode.NextVisibleNode;
								if (treeNode.Text.StartsWith(value))
								{
									this.SelectSingleNode(treeNode);
									break;
								}
							}
						}
					}
				}
				catch (Exception ex)
				{
					this.HandleException(ex);
				}
				finally
				{
					base.EndUpdate();
				}
			}
		}

		// Token: 0x0600035E RID: 862 RVA: 0x000431F4 File Offset: 0x000413F4
		private void SelectNode(TreeNode node)
		{
			try
			{
				base.BeginUpdate();
				if (this.m_SelectedNode == null || Control.ModifierKeys == Keys.Control)
				{
					bool flag = this.m_SelectedNodes.Contains(node);
					this.ToggleNode(node, !flag);
				}
				else if (Control.ModifierKeys == Keys.Shift)
				{
					TreeNode treeNode = this.m_SelectedNode;
					if (treeNode.Parent == node.Parent)
					{
						if (treeNode.Index < node.Index)
						{
							while (treeNode != node)
							{
								treeNode = treeNode.NextVisibleNode;
								if (treeNode == null)
								{
									break;
								}
								this.ToggleNode(treeNode, true);
							}
						}
						else if (treeNode.Index != node.Index)
						{
							while (treeNode != node)
							{
								treeNode = treeNode.PrevVisibleNode;
								if (treeNode == null)
								{
									break;
								}
								this.ToggleNode(treeNode, true);
							}
						}
					}
					else
					{
						TreeNode treeNode2 = treeNode;
						TreeNode treeNode3 = node;
						int num = Math.Min(treeNode2.Level, treeNode3.Level);
						while (treeNode2.Level > num)
						{
							treeNode2 = treeNode2.Parent;
						}
						while (treeNode3.Level > num)
						{
							treeNode3 = treeNode3.Parent;
						}
						while (treeNode2.Parent != treeNode3.Parent)
						{
							treeNode2 = treeNode2.Parent;
							treeNode3 = treeNode3.Parent;
						}
						if (treeNode2.Index < treeNode3.Index)
						{
							while (treeNode != node)
							{
								treeNode = treeNode.NextVisibleNode;
								if (treeNode == null)
								{
									break;
								}
								this.ToggleNode(treeNode, true);
							}
						}
						else if (treeNode2.Index == treeNode3.Index)
						{
							if (treeNode.Level < node.Level)
							{
								while (treeNode != node)
								{
									treeNode = treeNode.NextVisibleNode;
									if (treeNode == null)
									{
										break;
									}
									this.ToggleNode(treeNode, true);
								}
							}
							else
							{
								while (treeNode != node)
								{
									treeNode = treeNode.PrevVisibleNode;
									if (treeNode == null)
									{
										break;
									}
									this.ToggleNode(treeNode, true);
								}
							}
						}
						else
						{
							while (treeNode != node)
							{
								treeNode = treeNode.PrevVisibleNode;
								if (treeNode == null)
								{
									break;
								}
								this.ToggleNode(treeNode, true);
							}
						}
					}
				}
				else
				{
					this.SelectSingleNode(node);
				}
				this.OnAfterSelect(new TreeViewEventArgs(this.m_SelectedNode));
			}
			finally
			{
				base.EndUpdate();
			}
		}

		// Token: 0x0600035F RID: 863 RVA: 0x0004350C File Offset: 0x0004170C
		private void ClearSelectedNodes()
		{
			try
			{
				foreach (TreeNode treeNode in this.m_SelectedNodes)
				{
					treeNode.BackColor = this.BackColor;
					treeNode.ForeColor = this.ForeColor;
				}
			}
			finally
			{
				this.m_SelectedNodes.Clear();
				this.m_SelectedNode = null;
			}
		}

		// Token: 0x06000360 RID: 864 RVA: 0x000435A4 File Offset: 0x000417A4
		private void SelectSingleNode(TreeNode node)
		{
			if (node != null)
			{
				this.ClearSelectedNodes();
				this.ToggleNode(node, true);
				node.EnsureVisible();
			}
		}

		// Token: 0x06000361 RID: 865 RVA: 0x000435D8 File Offset: 0x000417D8
		private void ToggleNode(TreeNode node, bool bSelectNode)
		{
			if (bSelectNode)
			{
				this.m_SelectedNode = node;
				if (!this.m_SelectedNodes.Contains(node))
				{
					this.m_SelectedNodes.Add(node);
				}
				node.BackColor = SystemColors.Highlight;
				node.ForeColor = SystemColors.HighlightText;
			}
			else
			{
				this.m_SelectedNodes.Remove(node);
				node.BackColor = this.BackColor;
				node.ForeColor = this.ForeColor;
			}
		}

		// Token: 0x06000362 RID: 866 RVA: 0x0000291F File Offset: 0x00000B1F
		private void HandleException(Exception ex)
		{
			MessageBox.Show(ex.Message);
		}

		// Token: 0x040002BD RID: 701
		private List<TreeNode> m_SelectedNodes = null;

		// Token: 0x040002BE RID: 702
		private TreeNode m_SelectedNode;
	}
}

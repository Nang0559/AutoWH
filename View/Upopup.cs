using DevExpress.Utils.Menu;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AutoWH.View
{
    public partial class Upopup : DevExpress.XtraEditors.XtraForm
    {
        public Upopup()
        {
            InitializeComponent();
            dateEdit1.Visible = false;

        }

        private void Upopup_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'aUTOWH2DataSet.WH_HIS' table. You can move, or remove it, as needed.
            this.wH_HISTableAdapter.Fill(this.aUTOWH2DataSet.WH_HIS);

        }

        private void gridView1_PopupMenuShowing(object sender, DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventArgs e)
        {
            GridView view = sender as GridView;
            int rowHandle = e.HitInfo.RowHandle;
            DXMenuItem item = createmenuTest(view, rowHandle);
                //item.BeginGroup = true;
                e.Menu.Items.Add(item);
            
        }

         DXMenuItem createmenuTest(GridView view,int rowHandle)
        {
            DXMenuCheckItem dXMenu = new DXMenuCheckItem("Test",true,null,new EventHandler(Test_Click));
            return dXMenu;
        }

        private void Test_Click(object sender, EventArgs e)
        {
            //popupContainerControl1.Show();
            dateEdit1.ShowPopup();
        }
    }
}
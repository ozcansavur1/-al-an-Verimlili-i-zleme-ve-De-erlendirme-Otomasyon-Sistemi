using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace calısanformu
{
    public partial class txt_izindurumu : Form
    {
        public txt_izindurumu()
        {
            InitializeComponent();
        }

        private void İzin_durumunu_görüntüleme_sayfası_Load(object sender, EventArgs e)
        {
            textBox1.Text = "Bekleniyor";
        }
        public void UpdatePermissionStatus(string status)
        {
            textBox1.Text = status;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace MatematikMacerasi
{
    public partial class SkorForm : Form
    {
        // Değişken, sınıfın içine, metotların dışına yazılır.
        private FormResizer _formResizer;

        public SkorForm()
        {
            InitializeComponent();

            // Titremeyi önle
            this.DoubleBuffered = true;

            // Boyutlandırıcıyı bu form için oluştur.
            _formResizer = new FormResizer(this);
        }

        public void SkorlariGoster(List<SkorEntry> skorlar)
        {
            lstSkorlar.Items.Clear();
            foreach (var skor in skorlar)
            {
                lstSkorlar.Items.Add(skor);
            }
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
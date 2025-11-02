using System.Windows.Forms;
using System.Drawing;

namespace MatematikMacerasi
{
    public class TransparentTextBox : TextBox
    {
        public TransparentTextBox()
        {
            // Kontrolün kendisinin arka planı çizmesini engelle
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            SetStyle(ControlStyles.Opaque, false);
            this.BackColor = Color.Transparent;
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            // Arka planı boyama, böylece arkasındaki her şey görünür olur.
            // Boş bırakarak normal boyama işlemini iptal ediyoruz.
        }
    }
}
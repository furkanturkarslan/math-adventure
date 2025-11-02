using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MatematikMacerasi
{
    public class FormResizer
    {
        private class ControlInfo
        {
            public Rectangle OriginalBounds { get; set; }
            public float OriginalFontSize { get; set; }
            public Image OriginalImage { get; set; }
            // YENİ: Resmin hangi özellikten geldiğini hatırlamak için bir bayrak.
            public bool IsBackgroundImage { get; set; }
        }

        private Form _form;
        private SizeF _originalFormSize;
        private Dictionary<Control, ControlInfo> _originalControls;

        public FormResizer(Form form)
        {
            _form = form;
            _originalControls = new Dictionary<Control, ControlInfo>();
            _form.Load += (sender, e) => CaptureOriginalSizes();
            _form.Resize += (sender, e) => ResizeControls();
        }

        private void CaptureOriginalSizes()
        {
            _originalFormSize = _form.ClientSize;
            _originalControls.Clear();
            CaptureControlSizes(_form.Controls);
        }

        private void ResizeControls()
        {
            if (_originalFormSize.Width == 0 || _originalFormSize.Height == 0) return;
            float widthRatio = _form.ClientSize.Width / _originalFormSize.Width;
            float heightRatio = _form.ClientSize.Height / _originalFormSize.Height;
            ResizeChildControls(_form.Controls, widthRatio, heightRatio);
        }

        // DÜZELTME: Kontrolün türünü kontrol eden yeni metot
        private void CaptureControlSizes(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                Image imageToStore = null;
                bool isBgImage = false;

                // Önce kontrolün türünü kontrol et
                if (control is Button button && button.Image != null)
                {
                    imageToStore = button.Image;
                    isBgImage = false;
                }
                else if (control is PictureBox pictureBox && pictureBox.Image != null)
                {
                    imageToStore = pictureBox.Image;
                    isBgImage = false;
                }
                else if (control.BackgroundImage != null) // Değilse, arka plan resmine bak
                {
                    imageToStore = control.BackgroundImage;
                    isBgImage = true;
                }

                _originalControls[control] = new ControlInfo
                {
                    OriginalBounds = control.Bounds,
                    OriginalFontSize = control.Font.Size,
                    OriginalImage = imageToStore,
                    IsBackgroundImage = isBgImage
                };

                if (control.HasChildren) { CaptureControlSizes(control.Controls); }
            }
        }

        // DÜZELTME: Resmi doğru özelliğe geri atayan yeni metot
        private void ResizeChildControls(Control.ControlCollection controls, float widthRatio, float heightRatio)
        {
            foreach (Control control in controls)
            {
                if (_originalControls.TryGetValue(control, out ControlInfo info))
                {
                    int newX = (int)(info.OriginalBounds.X * widthRatio);
                    int newY = (int)(info.OriginalBounds.Y * heightRatio);
                    int newWidth = (int)(info.OriginalBounds.Width * widthRatio);
                    int newHeight = (int)(info.OriginalBounds.Height * heightRatio);
                    control.Bounds = new Rectangle(newX, newY, newWidth, newHeight);

                    float newFontSize = info.OriginalFontSize * heightRatio;
                    if (newFontSize > 0) { control.Font = new Font(control.Font.FontFamily, newFontSize, control.Font.Style); }

                    if (info.OriginalImage != null && newWidth > 0 && newHeight > 0)
                    {
                        Image newImage = ResizeImage(info.OriginalImage, newWidth, newHeight);

                        // Resmin nereden geldiğini hatırlayarak doğru yere ata
                        if (info.IsBackgroundImage)
                        {
                            control.BackgroundImage = newImage;
                        }
                        else if (control is Button button)
                        {
                            button.Image = newImage;
                        }
                        else if (control is PictureBox pictureBox)
                        {
                            pictureBox.Image = newImage;
                        }
                    }
                }
                if (control.HasChildren) { ResizeChildControls(control.Controls, widthRatio, heightRatio); }
            }
        }

        private Image ResizeImage(Image image, int width, int height)
        {
            if (width <= 0 || height <= 0) return null;
            var destRect = new Rectangle(0, 0, width, height);
            var destImage = new Bitmap(width, height);
            destImage.SetResolution(image.HorizontalResolution, image.VerticalResolution);
            using (var graphics = Graphics.FromImage(destImage))
            {
                graphics.CompositingQuality = CompositingQuality.HighQuality;
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.SmoothingMode = SmoothingMode.HighQuality;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                using (var wrapMode = new System.Drawing.Imaging.ImageAttributes())
                {
                    wrapMode.SetWrapMode(WrapMode.TileFlipXY);
                    graphics.DrawImage(image, destRect, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, wrapMode);
                }
            }
            return destImage;
        }
    }
}
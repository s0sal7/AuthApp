using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace AuthApp
{
    public partial class CaptchaForm : Form
    {
        private Image originalImage;
        private List<Image> pieces = new List<Image>();
        private int[] pieceOrder = new int[4];
        private int? selectedIndex = null;

        public CaptchaForm()
        {
            InitializeComponent();
            LoadImageAndSplit();
            ShufflePieces();
            DisplayPieces();
        }

        private void LoadImageAndSplit()
        {
            originalImage = Properties.Resources.Captcha; // добавьте изображение в ресурсы
            int width = originalImage.Width / 2;
            int height = originalImage.Height / 2;

            for (int i = 0; i < 2; i++)
                for (int j = 0; j < 2; j++)
                {
                    Bitmap piece = new Bitmap(width, height);
                    using (Graphics g = Graphics.FromImage(piece))
                        g.DrawImage(originalImage, new Rectangle(0, 0, width, height), new Rectangle(j * width, i * height, width, height), GraphicsUnit.Pixel);
                    pieces.Add(piece);
                }
        }

        private void ShufflePieces()
        {
            for (int i = 0; i < 4; i++) pieceOrder[i] = i;
            Random rnd = new Random();
            for (int i = 0; i < 4; i++)
            {
                int j = rnd.Next(0, 4);
                int temp = pieceOrder[i];
                pieceOrder[i] = pieceOrder[j];
                pieceOrder[j] = temp;
            }
            if (IsOrderCorrect()) ShufflePieces();
        }

        private bool IsOrderCorrect()
        {
            for (int i = 0; i < 4; i++)
                if (pieceOrder[i] != i) return false;
            return true;
        }

        private void DisplayPieces()
        {
            PictureBox[] pics = { pic1, pic2, pic3, pic4 };
            for (int i = 0; i < 4; i++)
            {
                pics[i].Image = pieces[pieceOrder[i]];
                pics[i].Tag = i;
                pics[i].SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private void PictureBox_Click(object sender, EventArgs e)
        {
            PictureBox pic = sender as PictureBox;
            int index = (int)pic.Tag;

            if (selectedIndex == null)
            {
                selectedIndex = index;
                pic.BorderStyle = BorderStyle.FixedSingle;
            }
            else if (selectedIndex != index)
            {
                int first = selectedIndex.Value;
                int second = index;

                int temp = pieceOrder[first];
                pieceOrder[first] = pieceOrder[second];
                pieceOrder[second] = temp;

                PictureBox prev = GetPictureBoxByIndex(first);
                prev.BorderStyle = BorderStyle.None;
                selectedIndex = null;

                DisplayPieces();

                if (IsOrderCorrect())
                {
                    MessageBox.Show("Капча пройдена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            else
            {
                pic.BorderStyle = BorderStyle.None;
                selectedIndex = null;
            }
        }

        private PictureBox GetPictureBoxByIndex(int index)
        {
            PictureBox[] pics = { pic1, pic2, pic3, pic4 };
            return pics[index];
        }

        private void CaptchaForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.DialogResult != DialogResult.OK)
                this.DialogResult = DialogResult.Cancel;
        }
    }
}
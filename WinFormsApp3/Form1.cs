using System;
using System.Windows.Forms;

namespace ImageFileCheck
{
    public partial class Form1 : Form
    {
        private ImageValidator validator = new ImageValidator();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFile = new OpenFileDialog())
            {
                openFile.Title = "Виберіть фото";
                openFile.Filter = "Зображення (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";

                if (openFile.ShowDialog() == DialogResult.OK)
                {
                    string filePath = openFile.FileName;
                    string error = validator.ValidateImage(filePath);
                    if (error != null)
                    {
                        MessageBox.Show(error, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    pbImage.Image = validator.LoadImage(filePath);
                }
            }
        }
    }
}

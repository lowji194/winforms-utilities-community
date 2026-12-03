using System.Drawing.Imaging;
using System.Drawing.Text;

namespace Text_Form_Image
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                BoxTxt.Enabled = false;
                Filetxt.Enabled = false;
                LoadFonts();
                UpdatePreviewPictureBox();
            }
            catch { }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            InsertTextIntoImage();
        }
        private void LoadFonts()
        {
            try
            {
                // Xóa các mục đã có trong combobox
                BoxFont.Items.Clear();

                // Lấy danh sách các font chữ có sẵn trong máy
                InstalledFontCollection installedFonts = new InstalledFontCollection();
                foreach (FontFamily fontFamily in installedFonts.Families)
                {
                    // Thêm tên font chữ vào combobox
                    BoxFont.Items.Add(fontFamily.Name);
                }
                // Set font mặc định là "Times New Roman"
                string defaultFont = "Times New Roman";
                if (BoxFont.Items.Contains(defaultFont))
                {
                    BoxFont.SelectedItem = defaultFont;
                }
            }
            catch (Exception ex)
            {
                string log = $"{DateTime.Now.ToString()}: {ex.Message}\n{ex.StackTrace}\n\n";
                File.AppendAllText("log.txt", log);
            }

        }

        private string[] GetImageFiles(string directoryPath)
        {
            // Lấy danh sách tất cả các file hình ảnh trong thư mục
            string[] imageFiles = Directory.GetFiles(directoryPath, "*.*", SearchOption.AllDirectories)
                                          .Where(file => file.ToLower().EndsWith(".jpg") || file.ToLower().EndsWith(".png"))
                                          .ToArray();

            return imageFiles;
        }

        private async void InsertTextIntoImage()
        {
            try
            {
                // Đường dẫn thư mục chứa hình ảnh
                string importDirectory = ImportDir.Text;

                // Lấy danh sách tất cả các file hình ảnh trong thư mục
                string[] imageFiles = GetImageFiles(importDirectory);

                // Kiểm tra xem có file hình ảnh trong thư mục hay không
                if (imageFiles != null && imageFiles.Length > 0)
                {

                    // Vòng lặp để chèn chữ vào từng hình ảnh
                    foreach (string imagePath in imageFiles)
                    {
                        string text = string.Empty;

                        if (ImToBox.Checked)
                        {
                            text = BoxTxt.Text;
                        }
                        else if (ImToFile.Checked)
                        {
                            string[] filesTxtLines = File.ReadAllLines(Filetxt.Text);
                            if (filesTxtLines.Length > 0)
                            {
                                Random random = new Random();
                                text = filesTxtLines[random.Next(0, filesTxtLines.Length)];
                                text = text.Replace("\\n", "\n");
                            }
                        }

                        // Đọc ảnh từ đường dẫn
                        Image image = Image.FromFile(imagePath);

                        int imageWidth = image.Width;
                        int imageHeight = image.Height;

                        // Tính toán vị trí (x, y) dựa trên tỉ lệ phần trăm
                        int x = (int)(imageWidth * ((int)NumX.Value / 100f));
                        int y = (int)(imageHeight * ((int)NumY.Value / 100f));

                        // Chuỗi chữ cần in
                        // Tính toán kích thước font dựa trên tỉ lệ phần trăm
                        float fontSizePercentage = (float)FontSize.Value / 100f;
                        int fontSize = (int)(Math.Min(imageWidth, imageHeight) * fontSizePercentage);

                        // Tạo font với kích thước đã tính toán
                        Font font = new Font(BoxFont.SelectedItem.ToString(), fontSize);
                        Brush brush = new SolidBrush(button2.ForeColor);

                        // Thêm chữ lên ảnh
                        AddTextToImage(image, text, font, brush, x, y);

                        // Lưu ảnh đã in chữ vào thư mục "output" với cùng tên file
                        string outputFileName = Path.GetFileName(imagePath);
                        string outputImagePath = Path.Combine(OutputDir.Text, outputFileName);
                        image.Save(outputImagePath, ImageFormat.Png);

                        // Cập nhật lại ảnh trong PictureBox
                        pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                        pictureBox1.Image = image;

                        await Task.Delay(1);
                    }

                    // Hiển thị thông báo khi hoàn thành chèn chữ vào tất cả các hình ảnh
                    MessageBox.Show("Đã chèn chữ vào tất cả các hình ảnh thành công.");
                }
                else if (imageFiles.Length == 0)
                {
                    MessageBox.Show("Không tìm thấy file hình ảnh trong thư mục.");
                    return;
                }
            }
            catch (Exception ex)
            {
                string log = $"{DateTime.Now.ToString()}: {ex.Message}\n{ex.StackTrace}\n\n";
                File.AppendAllText("log.txt", log);
            }

        }

        private void AddTextToImage(Image image, string text, Font font, Brush brush, int x, int y)
        {
            try
            {
                // Tạo đối tượng Graphics từ ảnh
                using (Graphics graphics = Graphics.FromImage(image))
                {
                    // Đo độ dài và chiều cao của chữ
                    SizeF textSize = graphics.MeasureString(text, font);

                    float textX;
                    float textY;

                    // Kiểm tra nếu độ dài chữ vượt quá kích thước của ảnh theo chiều ngang
                    if (textSize.Width > image.Width - x)
                    {
                        // Căn lề phải bằng cách tính lại vị trí x
                        x = image.Width - (int)textSize.Width;
                        textX = x;
                    }
                    else
                    {
                        textX = x - (textSize.Width / 2);
                    }

                    // Kiểm tra nếu chiều cao chữ vượt quá kích thước của ảnh theo chiều dọc
                    if (textSize.Height > image.Height - y)
                    {
                        // Căn lề dưới bằng cách tính lại vị trí y
                        y = image.Height - (int)textSize.Height;
                        textY = y;
                    }
                    else
                    {
                        textY = y - (textSize.Height / 2);
                    }
                    // Tạo StringFormat và thiết lập căn giữa dòng văn bản
                    StringFormat stringFormat = new StringFormat();
                    stringFormat.Alignment = StringAlignment.Center;
                    stringFormat.LineAlignment = StringAlignment.Center;

                    // Vẽ chữ lên ảnh
                    graphics.DrawString(text, font, brush, new RectangleF(textX, textY, textSize.Width, textSize.Height), stringFormat);
                }



            }
            catch (Exception ex)
            {
                string log = $"{DateTime.Now.ToString()}: {ex.Message}\n{ex.StackTrace}\n\n";
                File.AppendAllText("log.txt", log);
            }
        }

        private void UpdatePreviewPictureBox()
        {
            try
            {
                string text = string.Empty;

                if (ImToBox.Checked)
                {
                    text = BoxTxt.Text;
                }
                else if (ImToFile.Checked)
                {
                    string[] filesTxtLines = File.ReadAllLines(Filetxt.Text);
                    if (filesTxtLines.Length > 0)
                    {
                        Random random = new Random();
                        text = filesTxtLines[random.Next(0, filesTxtLines.Length)];
                        text = text.Replace("\\n", "\n");
                    }
                }
                // Đường dẫn thư mục chứa hình ảnh
                string importDirectory = ImportDir.Text;
                // Lấy danh sách tất cả các file hình ảnh trong thư mục
                string[] imageFiles = GetImageFiles(importDirectory);
                int previewWidth = 0;
                int previewHeight = 0;
                int x = 0;
                int y = 0;

                if (pictureBox1.Image == null)
                {
                    previewWidth = pictureBox1.Width;
                    previewHeight = pictureBox1.Height;

                    x = (int)(previewWidth * ((int)NumX.Value / 100f));
                    y = (int)(previewHeight * ((int)NumY.Value / 100f));
                    // Tạo ảnh đơn màu
                    Image blankImage = CreateBlankImage(previewWidth, previewHeight, Color.White);

                    // Hiển thị ảnh trong PictureBox
                    pictureBox1.Image = blankImage;
                }

                // Kiểm tra xem có file hình ảnh trong thư mục hay không
                else if (imageFiles != null && imageFiles.Length > 0)
                {
                    // Tiếp tục với xử lý các file hình ảnh...
                    // Lấy ảnh từ danh sách các file hình ảnh
                    Image image = Image.FromFile(imageFiles[0]);
                    previewWidth = image.Width;
                    previewHeight = image.Height;

                    x = (int)(previewWidth * ((int)NumX.Value / 100f));
                    y = (int)(previewHeight * ((int)NumY.Value / 100f));
                    // Chuỗi chữ cần in

                    // Tính toán kích thước font dựa trên tỉ lệ phần trăm
                    float fontSizePercentage = (float)FontSize.Value / 100f;
                    int fontSize = (int)(Math.Min(previewWidth, previewHeight) * fontSizePercentage);

                    // Tạo font với kích thước đã tính toán
                    Font font = new Font(BoxFont.SelectedItem.ToString(), fontSize);
                    Brush brush = new SolidBrush(button2.ForeColor);

                    // Thêm chữ lên ảnh
                    AddTextToImage(image, text, font, brush, x, y);

                    // Cập nhật lại ảnh trong PictureBox
                    pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                    pictureBox1.Image = image;

                }
                else
                {
                    MessageBox.Show("Không tìm thấy file hình ảnh trong thư mục.");
                    return;
                }
            }
            catch (Exception ex)
            {
                string log = $"{DateTime.Now.ToString()}: {ex.Message}\n{ex.StackTrace}\n\n";
                File.AppendAllText("log.txt", log);
            }
        }


        private Image CreateBlankImage(int width, int height, Color color)
        {

            Bitmap bitmap = new Bitmap(width, height);

            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                graphics.Clear(color);
            }

            return bitmap;
        }

        private void NumX_ValueChanged(object sender, EventArgs e)
        {
            UpdatePreviewPictureBox();
        }

        private void NumY_ValueChanged(object sender, EventArgs e)
        {
            UpdatePreviewPictureBox();
        }

        private void ImToBox_CheckedChanged(object sender, EventArgs e)
        {
            if (ImToBox.Checked)
            {
                Filetxt.Enabled = false;
                BoxTxt.Enabled = true;
            }
            else
            {
                Filetxt.Enabled = true;
            }
        }

        private void ImToFile_CheckedChanged(object sender, EventArgs e)
        {
            if (ImToFile.Checked)
            {
                BoxTxt.Enabled = false;
                Filetxt.Enabled = true;
            }
            else
            {
                BoxTxt.Enabled = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (ColorDialog colorDialog = new ColorDialog())
            {
                colorDialog.AllowFullOpen = true;
                // Hiển thị cửa sổ ColorDialog
                DialogResult result = colorDialog.ShowDialog();

                if (result == DialogResult.OK)
                {
                    // Lấy màu được chọn từ ColorDialog
                    button2.ForeColor = colorDialog.Color;
                }
            }
        }

        private void FontSize_ValueChanged(object sender, EventArgs e)
        {
            UpdatePreviewPictureBox();
        }

        private void BoxFont_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdatePreviewPictureBox();
        }

        private void BoxTxt_TextChanged(object sender, EventArgs e)
        {
            UpdatePreviewPictureBox();
        }
    }
}
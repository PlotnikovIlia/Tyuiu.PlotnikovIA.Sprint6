namespace Tyuiu.PlotnikovIA.Sprint6.Task7.V25
{
    partial class FormAbout
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAbout));
            pictureBoxYa_PIA = new PictureBox();
            textBoxAbout_PIA = new TextBox();
            buttonClose_PIA = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxYa_PIA).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxYa_PIA
            // 
            // ВНИМАНИЕ: Убедись, что в ресурсах проекта есть картинка с именем "Ya" (твоё фото). 
            // Если она называется иначе, поменяй Properties.Resources.Ya на нужное имя.
            pictureBoxYa_PIA.Image = Properties.Resources.Ya;
            pictureBoxYa_PIA.Location = new Point(12, 12);
            pictureBoxYa_PIA.Name = "pictureBoxYa_PIA";
            pictureBoxYa_PIA.Size = new Size(563, 653);
            pictureBoxYa_PIA.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxYa_PIA.TabIndex = 0;
            pictureBoxYa_PIA.TabStop = false;
            // 
            // textBoxAbout_PIA
            // 
            textBoxAbout_PIA.Font = new Font("Segoe UI", 16F);
            textBoxAbout_PIA.Location = new Point(581, 12);
            textBoxAbout_PIA.Multiline = true;
            textBoxAbout_PIA.Name = "textBoxAbout_PIA";
            textBoxAbout_PIA.ReadOnly = true;
            textBoxAbout_PIA.Size = new Size(379, 624);
            textBoxAbout_PIA.TabIndex = 1;
            textBoxAbout_PIA.TabStop = false;
            textBoxAbout_PIA.Text = "Разработчик: Плотников И.А.\r\nГруппа: НТм-25-1\r\n\r\nПрограмма разработана в рамках изучения языка C#\r\n\r\nТема: Создание Windows-приложений\r\nЗадание: Task7, Вариант 25\r\n\r\nВнутреннее имя: Tyuiu.PlotnikovIA.Sprint6.Task7.V25";
            // 
            // buttonClose_PIA
            // 
            buttonClose_PIA.Location = new Point(885, 642);
            buttonClose_PIA.Name = "buttonClose_PIA";
            buttonClose_PIA.Size = new Size(75, 23);
            buttonClose_PIA.TabIndex = 2;
            buttonClose_PIA.Text = "Ок";
            buttonClose_PIA.UseVisualStyleBackColor = true;
            buttonClose_PIA.Click += ClickClose;
            // 
            // FormAbout
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(972, 679);
            Controls.Add(buttonClose_PIA);
            Controls.Add(textBoxAbout_PIA);
            Controls.Add(pictureBoxYa_PIA);
            Name = "FormAbout";
            Text = "О программе";
            ((System.ComponentModel.ISupportInitialize)pictureBoxYa_PIA).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBoxYa_PIA;
        private TextBox textBoxAbout_PIA;
        private Button buttonClose_PIA;
    }
}
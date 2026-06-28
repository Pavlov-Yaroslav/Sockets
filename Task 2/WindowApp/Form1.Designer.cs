namespace WindowApp
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.TempetureGraph = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.PressureGraph = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.ipEntry = new System.Windows.Forms.TextBox();
            this.portEntry = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.ConnectToServer = new System.Windows.Forms.Button();
            this.Btn_Disconnect = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.TempetureGraph)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PressureGraph)).BeginInit();
            this.SuspendLayout();
            // 
            // TempetureGraph
            // 
            chartArea1.Name = "ChartArea1";
            this.TempetureGraph.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.TempetureGraph.Legends.Add(legend1);
            this.TempetureGraph.Location = new System.Drawing.Point(29, 50);
            this.TempetureGraph.Name = "TempetureGraph";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.TempetureGraph.Series.Add(series1);
            this.TempetureGraph.Size = new System.Drawing.Size(1034, 304);
            this.TempetureGraph.TabIndex = 2;
            this.TempetureGraph.Text = "TempetureGraph";
            // 
            // PressureGraph
            // 
            chartArea2.Name = "ChartArea1";
            this.PressureGraph.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.PressureGraph.Legends.Add(legend2);
            this.PressureGraph.Location = new System.Drawing.Point(29, 401);
            this.PressureGraph.Name = "PressureGraph";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.PressureGraph.Series.Add(series2);
            this.PressureGraph.Size = new System.Drawing.Size(1034, 304);
            this.PressureGraph.TabIndex = 3;
            this.PressureGraph.Text = "PressureGraph";
            // 
            // ipEntry
            // 
            this.ipEntry.Location = new System.Drawing.Point(1158, 268);
            this.ipEntry.Name = "ipEntry";
            this.ipEntry.Size = new System.Drawing.Size(97, 20);
            this.ipEntry.TabIndex = 4;
            this.ipEntry.Text = "127.0.0.1";
            this.ipEntry.TextChanged += new System.EventHandler(this.ipEntry_TextChanged);
            // 
            // portEntry
            // 
            this.portEntry.Location = new System.Drawing.Point(1147, 309);
            this.portEntry.Name = "portEntry";
            this.portEntry.Size = new System.Drawing.Size(68, 20);
            this.portEntry.TabIndex = 5;
            this.portEntry.Text = "4444";
            this.portEntry.TextChanged += new System.EventHandler(this.portEntry_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(1099, 271);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "IP-адрес:";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(1106, 312);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Порт:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // ConnectToServer
            // 
            this.ConnectToServer.Location = new System.Drawing.Point(1092, 100);
            this.ConnectToServer.Name = "ConnectToServer";
            this.ConnectToServer.Size = new System.Drawing.Size(163, 46);
            this.ConnectToServer.TabIndex = 8;
            this.ConnectToServer.Text = "Подключиться к серверу";
            this.ConnectToServer.UseVisualStyleBackColor = true;
            this.ConnectToServer.Click += new System.EventHandler(this.ConnectToServer_Click);
            // 
            // Btn_Disconnect
            // 
            this.Btn_Disconnect.Enabled = false;
            this.Btn_Disconnect.Location = new System.Drawing.Point(1092, 174);
            this.Btn_Disconnect.Name = "Btn_Disconnect";
            this.Btn_Disconnect.Size = new System.Drawing.Size(163, 46);
            this.Btn_Disconnect.TabIndex = 9;
            this.Btn_Disconnect.Text = "Отключиться";
            this.Btn_Disconnect.UseVisualStyleBackColor = true;
            this.Btn_Disconnect.Click += new System.EventHandler(this.Btn_Disconnect_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1301, 730);
            this.Controls.Add(this.Btn_Disconnect);
            this.Controls.Add(this.ConnectToServer);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.portEntry);
            this.Controls.Add(this.ipEntry);
            this.Controls.Add(this.PressureGraph);
            this.Controls.Add(this.TempetureGraph);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.TempetureGraph)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PressureGraph)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataVisualization.Charting.Chart TempetureGraph;
        private System.Windows.Forms.DataVisualization.Charting.Chart PressureGraph;
        private System.Windows.Forms.TextBox ipEntry;
        private System.Windows.Forms.TextBox portEntry;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button ConnectToServer;
        private System.Windows.Forms.Button Btn_Disconnect;
    }
}


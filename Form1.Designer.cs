namespace OneLife_West_Inventory_Manager
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            SearchItem_txb = new TextBox();
            Inventory_dgv = new DataGridView();
            SaveItem_btn = new Button();
            DeleteButton_btn = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)Inventory_dgv).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // SearchItem_txb
            // 
            SearchItem_txb.Anchor = AnchorStyles.Left;
            SearchItem_txb.Cursor = Cursors.IBeam;
            SearchItem_txb.Location = new Point(203, 132);
            SearchItem_txb.Name = "SearchItem_txb";
            SearchItem_txb.PlaceholderText = "Search Items";
            SearchItem_txb.Size = new Size(478, 23);
            SearchItem_txb.TabIndex = 0;
            SearchItem_txb.TextChanged += SearchItem_txb_TextChanged;
            // 
            // Inventory_dgv
            // 
            Inventory_dgv.Anchor = AnchorStyles.Left;
            Inventory_dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Inventory_dgv.Location = new Point(203, 171);
            Inventory_dgv.Name = "Inventory_dgv";
            Inventory_dgv.Size = new Size(766, 321);
            Inventory_dgv.TabIndex = 1;
            // 
            // SaveItem_btn
            // 
            SaveItem_btn.Anchor = AnchorStyles.Left;
            SaveItem_btn.Cursor = Cursors.Hand;
            SaveItem_btn.Location = new Point(203, 513);
            SaveItem_btn.Name = "SaveItem_btn";
            SaveItem_btn.Size = new Size(75, 23);
            SaveItem_btn.TabIndex = 2;
            SaveItem_btn.Text = "Save Item";
            SaveItem_btn.UseVisualStyleBackColor = true;
            SaveItem_btn.Click += SaveItem_btn_Click;
            // 
            // DeleteButton_btn
            // 
            DeleteButton_btn.Anchor = AnchorStyles.Left;
            DeleteButton_btn.Cursor = Cursors.Hand;
            DeleteButton_btn.Location = new Point(302, 513);
            DeleteButton_btn.Name = "DeleteButton_btn";
            DeleteButton_btn.Size = new Size(75, 23);
            DeleteButton_btn.TabIndex = 3;
            DeleteButton_btn.Text = "Delete Item";
            DeleteButton_btn.UseVisualStyleBackColor = true;
            DeleteButton_btn.Click += DeleteButton_btn_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(186, 99);
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1091, 675);
            Controls.Add(pictureBox1);
            Controls.Add(DeleteButton_btn);
            Controls.Add(SaveItem_btn);
            Controls.Add(Inventory_dgv);
            Controls.Add(SearchItem_txb);
            Name = "Form1";
            Text = "Inventory Manager";
            Load += Form1_Load;
            KeyDown += Inventory_dgv_KeyDown;
            ((System.ComponentModel.ISupportInitialize)Inventory_dgv).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox SearchItem_txb;
        private DataGridView Inventory_dgv;
        private Button SaveItem_btn;
        private Button DeleteButton_btn;
        private PictureBox pictureBox1;
    }
}

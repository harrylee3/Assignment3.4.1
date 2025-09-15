namespace Assignment3._4._1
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
            dataGridView1 = new DataGridView();
            coffeeCalorieTextBox = new TextBox();
            coffeeNameTextBox = new TextBox();
            coffeePriceTextBox = new TextBox();
            sizeComboBox = new ComboBox();
            grindComboBox = new ComboBox();
            addCoffeeButton = new Button();
            deleteCoffeeButton = new Button();
            coffeeNameLabel = new Label();
            coffeePriceLabel = new Label();
            coffeeCalorieLabel = new Label();
            coffeeSizeLabel = new Label();
            grindTypeLabel = new Label();
            resultLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 82;
            dataGridView1.Size = new Size(914, 1200);
            dataGridView1.TabIndex = 0;
            // 
            // coffeeCalorieTextBox
            // 
            coffeeCalorieTextBox.Location = new Point(932, 412);
            coffeeCalorieTextBox.Name = "coffeeCalorieTextBox";
            coffeeCalorieTextBox.Size = new Size(456, 39);
            coffeeCalorieTextBox.TabIndex = 1;
            // 
            // coffeeNameTextBox
            // 
            coffeeNameTextBox.Location = new Point(932, 109);
            coffeeNameTextBox.Name = "coffeeNameTextBox";
            coffeeNameTextBox.Size = new Size(456, 39);
            coffeeNameTextBox.TabIndex = 2;
            // 
            // coffeePriceTextBox
            // 
            coffeePriceTextBox.Location = new Point(932, 255);
            coffeePriceTextBox.Name = "coffeePriceTextBox";
            coffeePriceTextBox.Size = new Size(456, 39);
            coffeePriceTextBox.TabIndex = 3;
            // 
            // sizeComboBox
            // 
            sizeComboBox.FormattingEnabled = true;
            sizeComboBox.Location = new Point(932, 539);
            sizeComboBox.Name = "sizeComboBox";
            sizeComboBox.Size = new Size(242, 40);
            sizeComboBox.TabIndex = 4;
            // 
            // grindComboBox
            // 
            grindComboBox.FormattingEnabled = true;
            grindComboBox.Location = new Point(932, 680);
            grindComboBox.Name = "grindComboBox";
            grindComboBox.Size = new Size(242, 40);
            grindComboBox.TabIndex = 5;
            // 
            // addCoffeeButton
            // 
            addCoffeeButton.Location = new Point(1212, 539);
            addCoffeeButton.Name = "addCoffeeButton";
            addCoffeeButton.Size = new Size(150, 46);
            addCoffeeButton.TabIndex = 6;
            addCoffeeButton.Text = "Add";
            addCoffeeButton.UseVisualStyleBackColor = true;
            addCoffeeButton.Click += addCoffeeButton_Click;
            // 
            // deleteCoffeeButton
            // 
            deleteCoffeeButton.Location = new Point(1212, 680);
            deleteCoffeeButton.Name = "deleteCoffeeButton";
            deleteCoffeeButton.Size = new Size(150, 46);
            deleteCoffeeButton.TabIndex = 7;
            deleteCoffeeButton.Text = "Delete";
            deleteCoffeeButton.UseVisualStyleBackColor = true;
            deleteCoffeeButton.Click += deleteCoffeeButton_Click;
            // 
            // coffeeNameLabel
            // 
            coffeeNameLabel.AutoSize = true;
            coffeeNameLabel.Location = new Point(1095, 52);
            coffeeNameLabel.Name = "coffeeNameLabel";
            coffeeNameLabel.Size = new Size(156, 32);
            coffeeNameLabel.TabIndex = 8;
            coffeeNameLabel.Text = "Coffee Name";
            // 
            // coffeePriceLabel
            // 
            coffeePriceLabel.AutoSize = true;
            coffeePriceLabel.Location = new Point(1135, 204);
            coffeePriceLabel.Name = "coffeePriceLabel";
            coffeePriceLabel.Size = new Size(65, 32);
            coffeePriceLabel.TabIndex = 9;
            coffeePriceLabel.Text = "Price";
            // 
            // coffeeCalorieLabel
            // 
            coffeeCalorieLabel.AutoSize = true;
            coffeeCalorieLabel.Location = new Point(1120, 354);
            coffeeCalorieLabel.Name = "coffeeCalorieLabel";
            coffeeCalorieLabel.Size = new Size(98, 32);
            coffeeCalorieLabel.TabIndex = 10;
            coffeeCalorieLabel.Text = "Calories";
            // 
            // coffeeSizeLabel
            // 
            coffeeSizeLabel.AutoSize = true;
            coffeeSizeLabel.Location = new Point(1027, 486);
            coffeeSizeLabel.Name = "coffeeSizeLabel";
            coffeeSizeLabel.Size = new Size(52, 38);
            coffeeSizeLabel.TabIndex = 11;
            coffeeSizeLabel.Text = "Size";
            coffeeSizeLabel.UseCompatibleTextRendering = true;
            // 
            // grindTypeLabel
            // 
            grindTypeLabel.AutoSize = true;
            grindTypeLabel.Location = new Point(987, 628);
            grindTypeLabel.Name = "grindTypeLabel";
            grindTypeLabel.Size = new Size(130, 32);
            grindTypeLabel.TabIndex = 12;
            grindTypeLabel.Text = "Grind Type";
            grindTypeLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // resultLabel
            // 
            resultLabel.AutoSize = true;
            resultLabel.Location = new Point(974, 794);
            resultLabel.Name = "resultLabel";
            resultLabel.Size = new Size(0, 32);
            resultLabel.TabIndex = 13;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1391, 1224);
            Controls.Add(resultLabel);
            Controls.Add(grindTypeLabel);
            Controls.Add(coffeeSizeLabel);
            Controls.Add(coffeeCalorieLabel);
            Controls.Add(coffeePriceLabel);
            Controls.Add(coffeeNameLabel);
            Controls.Add(deleteCoffeeButton);
            Controls.Add(addCoffeeButton);
            Controls.Add(grindComboBox);
            Controls.Add(sizeComboBox);
            Controls.Add(coffeePriceTextBox);
            Controls.Add(coffeeNameTextBox);
            Controls.Add(coffeeCalorieTextBox);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private TextBox coffeeCalorieTextBox;
        private TextBox coffeeNameTextBox;
        private TextBox coffeePriceTextBox;
        private ComboBox sizeComboBox;
        private ComboBox grindComboBox;
        private Button addCoffeeButton;
        private Button deleteCoffeeButton;
        private Label coffeeNameLabel;
        private Label coffeePriceLabel;
        private Label coffeeCalorieLabel;
        private Label coffeeSizeLabel;
        private Label grindTypeLabel;
        private Label resultLabel;
    }
}

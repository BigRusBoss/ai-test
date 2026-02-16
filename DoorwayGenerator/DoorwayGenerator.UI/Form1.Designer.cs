namespace DoorwayGenerator.UI
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        private void Dispose(bool disposing)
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
            this.tabControl1 = new TabControl();
            this.tabPageTemplate = new TabPage();
            this.groupBoxTemplate = new GroupBox();
            this.lblTemplateInfo = new Label();
            this.txtTemplatePath = new TextBox();
            this.btnLoadTemplate = new Button();
            this.lstMacros = new ListBox();
            this.label1 = new Label();
            this.tabPageContent = new TabPage();
            this.groupBoxContent = new GroupBox();
            this.txtContent = new TextBox();
            this.txtDescription = new TextBox();
            this.label7 = new Label();
            this.txtLocation = new TextBox();
            this.label6 = new Label();
            this.txtCategory = new TextBox();
            this.label5 = new Label();
            this.txtUrl = new TextBox();
            this.label4 = new Label();
            this.txtTitle = new TextBox();
            this.label3 = new Label();
            this.label2 = new Label();
            this.tabPageKeywords = new TabPage();
            this.groupBoxKeywords = new GroupBox();
            this.lstKeywords = new ListBox();
            this.btnAddKeyword = new Button();
            this.btnRemoveKeyword = new Button();
            this.txtNewKeyword = new TextBox();
            this.tabPageGeneration = new TabPage();
            this.groupBoxGeneration = new GroupBox();
            this.btnGenerate = new Button();
            this.tabControl1.SuspendLayout();
            this.tabPageTemplate.SuspendLayout();
            this.groupBoxTemplate.SuspendLayout();
            this.tabPageContent.SuspendLayout();
            this.groupBoxContent.SuspendLayout();
            this.tabPageKeywords.SuspendLayout();
            this.groupBoxKeywords.SuspendLayout();
            this.tabPageGeneration.SuspendLayout();
            this.groupBoxGeneration.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPageTemplate);
            this.tabControl1.Controls.Add(this.tabPageContent);
            this.tabControl1.Controls.Add(this.tabPageKeywords);
            this.tabControl1.Controls.Add(this.tabPageGeneration);
            this.tabControl1.Dock = DockStyle.Fill;
            this.tabControl1.Location = new Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new Size(800, 450);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPageTemplate
            // 
            this.tabPageTemplate.Controls.Add(this.groupBoxTemplate);
            this.tabPageTemplate.Location = new Point(4, 24);
            this.tabPageTemplate.Name = "tabPageTemplate";
            this.tabPageTemplate.Padding = new Padding(3);
            this.tabPageTemplate.Size = new Size(792, 422);
            this.tabPageTemplate.TabIndex = 0;
            this.tabPageTemplate.Text = "Template";
            this.tabPageTemplate.UseVisualStyleBackColor = true;
            // 
            // groupBoxTemplate
            // 
            this.groupBoxTemplate.Controls.Add(this.lblTemplateInfo);
            this.groupBoxTemplate.Controls.Add(this.txtTemplatePath);
            this.groupBoxTemplate.Controls.Add(this.btnLoadTemplate);
            this.groupBoxTemplate.Controls.Add(this.lstMacros);
            this.groupBoxTemplate.Controls.Add(this.label1);
            this.groupBoxTemplate.Dock = DockStyle.Fill;
            this.groupBoxTemplate.Location = new Point(3, 3);
            this.groupBoxTemplate.Name = "groupBoxTemplate";
            this.groupBoxTemplate.Size = new Size(786, 416);
            this.groupBoxTemplate.TabIndex = 0;
            this.groupBoxTemplate.TabStop = false;
            this.groupBoxTemplate.Text = "Template Settings";
            // 
            // lblTemplateInfo
            // 
            this.lblTemplateInfo.AutoSize = true;
            this.lblTemplateInfo.Location = new Point(16, 28);
            this.lblTemplateInfo.Name = "lblTemplateInfo";
            this.lblTemplateInfo.Size = new Size(0, 15);
            this.lblTemplateInfo.TabIndex = 4;
            // 
            // txtTemplatePath
            // 
            this.txtTemplatePath.Location = new Point(16, 46);
            this.txtTemplatePath.Name = "txtTemplatePath";
            this.txtTemplatePath.ReadOnly = true;
            this.txtTemplatePath.Size = new Size(400, 23);
            this.txtTemplatePath.TabIndex = 3;
            // 
            // btnLoadTemplate
            // 
            this.btnLoadTemplate.Location = new Point(422, 45);
            this.btnLoadTemplate.Name = "btnLoadTemplate";
            this.btnLoadTemplate.Size = new Size(75, 23);
            this.btnLoadTemplate.TabIndex = 2;
            this.btnLoadTemplate.Text = "Load";
            this.btnLoadTemplate.UseVisualStyleBackColor = true;
            // 
            // lstMacros
            // 
            this.lstMacros.FormattingEnabled = true;
            this.lstMacros.ItemHeight = 15;
            this.lstMacros.Location = new Point(16, 90);
            this.lstMacros.Name = "lstMacros";
            this.lstMacros.Size = new Size(300, 289);
            this.lstMacros.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new Point(16, 72);
            this.label1.Name = "label1";
            this.label1.Size = new Size(48, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Macros:";
            // 
            // tabPageContent
            // 
            this.tabPageContent.Controls.Add(this.groupBoxContent);
            this.tabPageContent.Location = new Point(4, 24);
            this.tabPageContent.Name = "tabPageContent";
            this.tabPageContent.Padding = new Padding(3);
            this.tabPageContent.Size = new Size(792, 422);
            this.tabPageContent.TabIndex = 1;
            this.tabPageContent.Text = "Content";
            this.tabPageContent.UseVisualStyleBackColor = true;
            // 
            // groupBoxContent
            // 
            this.groupBoxContent.Controls.Add(this.txtContent);
            this.groupBoxContent.Controls.Add(this.txtDescription);
            this.groupBoxContent.Controls.Add(this.label7);
            this.groupBoxContent.Controls.Add(this.txtLocation);
            this.groupBoxContent.Controls.Add(this.label6);
            this.groupBoxContent.Controls.Add(this.txtCategory);
            this.groupBoxContent.Controls.Add(this.label5);
            this.groupBoxContent.Controls.Add(this.txtUrl);
            this.groupBoxContent.Controls.Add(this.label4);
            this.groupBoxContent.Controls.Add(this.txtTitle);
            this.groupBoxContent.Controls.Add(this.label3);
            this.groupBoxContent.Controls.Add(this.label2);
            this.groupBoxContent.Dock = DockStyle.Fill;
            this.groupBoxContent.Location = new Point(3, 3);
            this.groupBoxContent.Name = "groupBoxContent";
            this.groupBoxContent.Size = new Size(786, 416);
            this.groupBoxContent.TabIndex = 0;
            this.groupBoxContent.TabStop = false;
            this.groupBoxContent.Text = "Content Settings";
            // 
            // txtContent
            // 
            this.txtContent.Location = new Point(16, 220);
            this.txtContent.Multiline = true;
            this.txtContent.Name = "txtContent";
            this.txtContent.ScrollBars = ScrollBars.Vertical;
            this.txtContent.Size = new Size(400, 150);
            this.txtContent.TabIndex = 11;
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new Point(16, 176);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new Size(400, 23);
            this.txtDescription.TabIndex = 10;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new Point(16, 202);
            this.label7.Name = "label7";
            this.label7.Size = new Size(59, 15);
            this.label7.TabIndex = 9;
            this.label7.Text = "Content:";
            // 
            // txtLocation
            // 
            this.txtLocation.Location = new Point(16, 134);
            this.txtLocation.Name = "txtLocation";
            this.txtLocation.Size = new Size(400, 23);
            this.txtLocation.TabIndex = 8;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new Point(16, 116);
            this.label6.Name = "label6";
            this.label6.Size = new Size(62, 15);
            this.label6.TabIndex = 7;
            this.label6.Text = "Location:";
            // 
            // txtCategory
            // 
            this.txtCategory.Location = new Point(16, 90);
            this.txtCategory.Name = "txtCategory";
            this.txtCategory.Size = new Size(400, 23);
            this.txtCategory.TabIndex = 6;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new Point(16, 72);
            this.label5.Name = "label5";
            this.label5.Size = new Size(62, 15);
            this.label5.TabIndex = 5;
            this.label5.Text = "Category:";
            // 
            // txtUrl
            // 
            this.txtUrl.Location = new Point(16, 46);
            this.txtUrl.Name = "txtUrl";
            this.txtUrl.Size = new Size(400, 23);
            this.txtUrl.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new Point(16, 28);
            this.label4.Name = "label4";
            this.label4.Size = new Size(32, 15);
            this.label4.TabIndex = 3;
            this.label4.Text = "URL:";
            // 
            // txtTitle
            // 
            this.txtTitle.Location = new Point(16, 386);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new Size(400, 23);
            this.txtTitle.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new Point(16, 368);
            this.label3.Name = "label3";
            this.label3.Size = new Size(35, 15);
            this.label3.TabIndex = 1;
            this.label3.Text = "Title:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new Point(16, 158);
            this.label2.Name = "label2";
            this.label2.Size = new Size(72, 15);
            this.label2.TabIndex = 0;
            this.label2.Text = "Description:";
            // 
            // tabPageKeywords
            // 
            this.tabPageKeywords.Controls.Add(this.groupBoxKeywords);
            this.tabPageKeywords.Location = new Point(4, 24);
            this.tabPageKeywords.Name = "tabPageKeywords";
            this.tabPageKeywords.Size = new Size(792, 422);
            this.tabPageKeywords.TabIndex = 2;
            this.tabPageKeywords.Text = "Keywords";
            this.tabPageKeywords.UseVisualStyleBackColor = true;
            // 
            // groupBoxKeywords
            // 
            this.groupBoxKeywords.Controls.Add(this.lstKeywords);
            this.groupBoxKeywords.Controls.Add(this.btnAddKeyword);
            this.groupBoxKeywords.Controls.Add(this.btnRemoveKeyword);
            this.groupBoxKeywords.Controls.Add(this.txtNewKeyword);
            this.groupBoxKeywords.Dock = DockStyle.Fill;
            this.groupBoxKeywords.Location = new Point(0, 0);
            this.groupBoxKeywords.Name = "groupBoxKeywords";
            this.groupBoxKeywords.Size = new Size(792, 422);
            this.groupBoxKeywords.TabIndex = 0;
            this.groupBoxKeywords.TabStop = false;
            this.groupBoxKeywords.Text = "Keywords";
            // 
            // lstKeywords
            // 
            this.lstKeywords.FormattingEnabled = true;
            this.lstKeywords.ItemHeight = 15;
            this.lstKeywords.Location = new Point(16, 22);
            this.lstKeywords.Name = "lstKeywords";
            this.lstKeywords.Size = new Size(300, 334);
            this.lstKeywords.TabIndex = 3;
            // 
            // btnAddKeyword
            // 
            this.btnAddKeyword.Location = new Point(322, 22);
            this.btnAddKeyword.Name = "btnAddKeyword";
            this.btnAddKeyword.Size = new Size(75, 23);
            this.btnAddKeyword.TabIndex = 2;
            this.btnAddKeyword.Text = "Add";
            this.btnAddKeyword.UseVisualStyleBackColor = true;
            // 
            // btnRemoveKeyword
            // 
            this.btnRemoveKeyword.Location = new Point(322, 51);
            this.btnRemoveKeyword.Name = "btnRemoveKeyword";
            this.btnRemoveKeyword.Size = new Size(75, 23);
            this.btnRemoveKeyword.TabIndex = 1;
            this.btnRemoveKeyword.Text = "Remove";
            this.btnRemoveKeyword.UseVisualStyleBackColor = true;
            // 
            // txtNewKeyword
            // 
            this.txtNewKeyword.Location = new Point(403, 23);
            this.txtNewKeyword.Name = "txtNewKeyword";
            this.txtNewKeyword.Size = new Size(200, 23);
            this.txtNewKeyword.TabIndex = 0;
            // 
            // tabPageGeneration
            // 
            this.tabPageGeneration.Controls.Add(this.groupBoxGeneration);
            this.tabPageGeneration.Location = new Point(4, 24);
            this.tabPageGeneration.Name = "tabPageGeneration";
            this.tabPageGeneration.Size = new Size(792, 422);
            this.tabPageGeneration.TabIndex = 3;
            this.tabPageGeneration.Text = "Generation";
            this.tabPageGeneration.UseVisualStyleBackColor = true;
            // 
            // groupBoxGeneration
            // 
            this.groupBoxGeneration.Controls.Add(this.btnGenerate);
            this.groupBoxGeneration.Dock = DockStyle.Fill;
            this.groupBoxGeneration.Location = new Point(0, 0);
            this.groupBoxGeneration.Name = "groupBoxGeneration";
            this.groupBoxGeneration.Size = new Size(792, 422);
            this.groupBoxGeneration.TabIndex = 0;
            this.groupBoxGeneration.TabStop = false;
            this.groupBoxGeneration.Text = "Generate Doorway Pages";
            // 
            // btnGenerate
            // 
            this.btnGenerate.Location = new Point(16, 22);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new Size(100, 30);
            this.btnGenerate.TabIndex = 0;
            this.btnGenerate.Text = "Generate";
            this.btnGenerate.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(800, 450);
            this.Controls.Add(this.tabControl1);
            this.Name = "MainForm";
            this.Text = "Doorway Page Generator";
            this.tabControl1.ResumeLayout(false);
            this.tabPageTemplate.ResumeLayout(false);
            this.groupBoxTemplate.ResumeLayout(false);
            this.groupBoxTemplate.PerformLayout();
            this.tabPageContent.ResumeLayout(false);
            this.groupBoxContent.ResumeLayout(false);
            this.groupBoxContent.PerformLayout();
            this.tabPageKeywords.ResumeLayout(false);
            this.groupBoxKeywords.ResumeLayout(false);
            this.groupBoxKeywords.PerformLayout();
            this.tabPageGeneration.ResumeLayout(false);
            this.groupBoxGeneration.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPageTemplate;
        private TabPage tabPageContent;
        private TabPage tabPageKeywords;
        private TabPage tabPageGeneration;
        private GroupBox groupBoxTemplate;
        private Label lblTemplateInfo;
        private TextBox txtTemplatePath;
        private Button btnLoadTemplate;
        private ListBox lstMacros;
        private Label label1;
        private GroupBox groupBoxContent;
        private TextBox txtContent;
        private TextBox txtDescription;
        private Label label7;
        private TextBox txtLocation;
        private Label label6;
        private TextBox txtCategory;
        private Label label5;
        private TextBox txtUrl;
        private Label label4;
        private TextBox txtTitle;
        private Label label3;
        private Label label2;
        private GroupBox groupBoxKeywords;
        private ListBox lstKeywords;
        private Button btnAddKeyword;
        private Button btnRemoveKeyword;
        private TextBox txtNewKeyword;
        private GroupBox groupBoxGeneration;
        private Button btnGenerate;
    }
}
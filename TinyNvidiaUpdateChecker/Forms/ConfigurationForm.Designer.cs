using System.Windows.Forms;

namespace TinyNvidiaUpdateChecker.Forms
{
    partial class ConfigurationForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConfigurationForm));
            groupBox1 = new GroupBox();
            experimentalCheckBox = new CheckBox();
            autorunCheckBox = new CheckBox();
            minimalCheckBox = new CheckBox();
            updateCheckBox = new CheckBox();
            cancelButton = new Button();
            saveButton = new Button();
            headerLabel = new Label();
            toolTip1 = new ToolTip(components);
            driverBranchGroupBox = new GroupBox();
            nfbRadioButton = new RadioButton();
            betaRadioButton = new RadioButton();
            whqlRadioButton = new RadioButton();
            multiGpuGroupBox = new GroupBox();
            resetGpuButton = new Button();
            groupBox2 = new GroupBox();
            sdRadioButton = new RadioButton();
            grdRadioButton = new RadioButton();
            linkLabel1 = new LinkLabel();
            groupBox1.SuspendLayout();
            driverBranchGroupBox.SuspendLayout();
            multiGpuGroupBox.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(experimentalCheckBox);
            groupBox1.Controls.Add(autorunCheckBox);
            groupBox1.Controls.Add(minimalCheckBox);
            groupBox1.Controls.Add(updateCheckBox);
            groupBox1.Location = new System.Drawing.Point(12, 32);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new System.Drawing.Size(215, 115);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "General";
            // 
            // experimentalCheckBox
            // 
            experimentalCheckBox.AutoSize = true;
            experimentalCheckBox.Location = new System.Drawing.Point(12, 90);
            experimentalCheckBox.Margin = new Padding(3, 2, 3, 2);
            experimentalCheckBox.Name = "experimentalCheckBox";
            experimentalCheckBox.Size = new System.Drawing.Size(174, 19);
            experimentalCheckBox.TabIndex = 4;
            experimentalCheckBox.Text = "Use experimental data repo?";
            toolTip1.SetToolTip(experimentalCheckBox, resources.GetString("experimentalCheckBox.ToolTip"));
            experimentalCheckBox.UseVisualStyleBackColor = true;
            experimentalCheckBox.CheckedChanged += experimentalCheckBox_CheckedChanged;
            // 
            // autorunCheckBox
            // 
            autorunCheckBox.AutoSize = true;
            autorunCheckBox.Location = new System.Drawing.Point(12, 67);
            autorunCheckBox.Margin = new Padding(3, 2, 3, 2);
            autorunCheckBox.Name = "autorunCheckBox";
            autorunCheckBox.Size = new System.Drawing.Size(162, 19);
            autorunCheckBox.TabIndex = 3;
            autorunCheckBox.Text = "Enable autorun on logon?";
            toolTip1.SetToolTip(autorunCheckBox, resources.GetString("autorunCheckBox.ToolTip"));
            autorunCheckBox.UseVisualStyleBackColor = true;
            autorunCheckBox.CheckedChanged += autorunCheckBox_CheckedChanged;
            // 
            // minimalCheckBox
            // 
            minimalCheckBox.AutoSize = true;
            minimalCheckBox.Location = new System.Drawing.Point(12, 44);
            minimalCheckBox.Margin = new Padding(3, 2, 3, 2);
            minimalCheckBox.Name = "minimalCheckBox";
            minimalCheckBox.Size = new System.Drawing.Size(147, 19);
            minimalCheckBox.TabIndex = 2;
            minimalCheckBox.Text = "Enable minimal install?";
            minimalCheckBox.UseVisualStyleBackColor = true;
            // 
            // updateCheckBox
            // 
            updateCheckBox.AutoSize = true;
            updateCheckBox.Location = new System.Drawing.Point(12, 21);
            updateCheckBox.Margin = new Padding(3, 2, 3, 2);
            updateCheckBox.Name = "updateCheckBox";
            updateCheckBox.Size = new System.Drawing.Size(184, 19);
            updateCheckBox.TabIndex = 1;
            updateCheckBox.Text = "Check for updates on startup?";
            toolTip1.SetToolTip(updateCheckBox, "Check client updates on every TNUC run?");
            updateCheckBox.UseVisualStyleBackColor = true;
            // 
            // cancelButton
            // 
            cancelButton.Location = new System.Drawing.Point(172, 389);
            cancelButton.Margin = new Padding(3, 2, 3, 2);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new System.Drawing.Size(55, 22);
            cancelButton.TabIndex = 12;
            cancelButton.Text = "Cancel";
            cancelButton.UseVisualStyleBackColor = true;
            cancelButton.Click += cancelButton_Click;
            // 
            // saveButton
            // 
            saveButton.Location = new System.Drawing.Point(84, 389);
            saveButton.Margin = new Padding(3, 2, 3, 2);
            saveButton.Name = "saveButton";
            saveButton.Size = new System.Drawing.Size(82, 22);
            saveButton.TabIndex = 11;
            saveButton.Text = "Save";
            saveButton.UseVisualStyleBackColor = true;
            saveButton.Click += saveButton_Click;
            // 
            // headerLabel
            // 
            headerLabel.AutoSize = true;
            headerLabel.Location = new System.Drawing.Point(10, 7);
            headerLabel.Name = "headerLabel";
            headerLabel.Size = new System.Drawing.Size(115, 15);
            headerLabel.TabIndex = 0;
            headerLabel.Text = "Configuration Menu";
            // 
            // driverBranchGroupBox
            // 
            driverBranchGroupBox.Controls.Add(nfbRadioButton);
            driverBranchGroupBox.Controls.Add(betaRadioButton);
            driverBranchGroupBox.Controls.Add(whqlRadioButton);
            driverBranchGroupBox.Location = new System.Drawing.Point(12, 220);
            driverBranchGroupBox.Margin = new Padding(3, 2, 3, 2);
            driverBranchGroupBox.Name = "driverBranchGroupBox";
            driverBranchGroupBox.Padding = new Padding(3, 2, 3, 2);
            driverBranchGroupBox.Size = new System.Drawing.Size(215, 91);
            driverBranchGroupBox.TabIndex = 9;
            driverBranchGroupBox.TabStop = false;
            driverBranchGroupBox.Text = "Driver Branch (advanced)";
            toolTip1.SetToolTip(driverBranchGroupBox, "If you don't know what to choose, don't change this setting");
            // 
            // nfbRadioButton
            // 
            nfbRadioButton.AutoSize = true;
            nfbRadioButton.Location = new System.Drawing.Point(9, 62);
            nfbRadioButton.Margin = new Padding(3, 2, 3, 2);
            nfbRadioButton.Name = "nfbRadioButton";
            nfbRadioButton.Size = new System.Drawing.Size(131, 19);
            nfbRadioButton.TabIndex = 9;
            nfbRadioButton.TabStop = true;
            nfbRadioButton.Tag = "nfb";
            nfbRadioButton.Text = "New Feature Branch";
            nfbRadioButton.UseVisualStyleBackColor = true;
            // 
            // betaRadioButton
            // 
            betaRadioButton.AutoSize = true;
            betaRadioButton.Enabled = false;
            betaRadioButton.Location = new System.Drawing.Point(9, 39);
            betaRadioButton.Margin = new Padding(3, 2, 3, 2);
            betaRadioButton.Name = "betaRadioButton";
            betaRadioButton.Size = new System.Drawing.Size(126, 19);
            betaRadioButton.TabIndex = 8;
            betaRadioButton.TabStop = true;
            betaRadioButton.Tag = "beta";
            betaRadioButton.Text = "Beta (not available)";
            betaRadioButton.UseVisualStyleBackColor = true;
            // 
            // whqlRadioButton
            // 
            whqlRadioButton.AutoSize = true;
            whqlRadioButton.Location = new System.Drawing.Point(9, 17);
            whqlRadioButton.Margin = new Padding(3, 2, 3, 2);
            whqlRadioButton.Name = "whqlRadioButton";
            whqlRadioButton.Size = new System.Drawing.Size(108, 19);
            whqlRadioButton.TabIndex = 7;
            whqlRadioButton.TabStop = true;
            whqlRadioButton.Tag = "whql";
            whqlRadioButton.Text = "WHQL (default)";
            whqlRadioButton.UseVisualStyleBackColor = true;
            // 
            // multiGpuGroupBox
            // 
            multiGpuGroupBox.Controls.Add(resetGpuButton);
            multiGpuGroupBox.Enabled = false;
            multiGpuGroupBox.Location = new System.Drawing.Point(12, 315);
            multiGpuGroupBox.Margin = new Padding(3, 2, 3, 2);
            multiGpuGroupBox.Name = "multiGpuGroupBox";
            multiGpuGroupBox.Padding = new Padding(3, 2, 3, 2);
            multiGpuGroupBox.Size = new System.Drawing.Size(215, 70);
            multiGpuGroupBox.TabIndex = 9;
            multiGpuGroupBox.TabStop = false;
            multiGpuGroupBox.Text = "Multi GPU Setup";
            // 
            // resetGpuButton
            // 
            resetGpuButton.Location = new System.Drawing.Point(10, 20);
            resetGpuButton.Margin = new Padding(3, 2, 3, 2);
            resetGpuButton.Name = "resetGpuButton";
            resetGpuButton.Size = new System.Drawing.Size(122, 38);
            resetGpuButton.TabIndex = 10;
            resetGpuButton.Text = "Reset GPU choice\r\n(requires restart)";
            resetGpuButton.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(sdRadioButton);
            groupBox2.Controls.Add(grdRadioButton);
            groupBox2.Location = new System.Drawing.Point(12, 151);
            groupBox2.Margin = new Padding(3, 2, 3, 2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 2, 3, 2);
            groupBox2.Size = new System.Drawing.Size(215, 65);
            groupBox2.TabIndex = 6;
            groupBox2.TabStop = false;
            groupBox2.Text = "Driver Type";
            // 
            // sdRadioButton
            // 
            sdRadioButton.AutoSize = true;
            sdRadioButton.Location = new System.Drawing.Point(9, 40);
            sdRadioButton.Margin = new Padding(3, 2, 3, 2);
            sdRadioButton.Name = "sdRadioButton";
            sdRadioButton.Size = new System.Drawing.Size(93, 19);
            sdRadioButton.TabIndex = 8;
            sdRadioButton.TabStop = true;
            sdRadioButton.Text = "Studio Driver";
            sdRadioButton.UseVisualStyleBackColor = true;
            // 
            // grdRadioButton
            // 
            grdRadioButton.AutoSize = true;
            grdRadioButton.Location = new System.Drawing.Point(9, 18);
            grdRadioButton.Margin = new Padding(3, 2, 3, 2);
            grdRadioButton.Name = "grdRadioButton";
            grdRadioButton.Size = new System.Drawing.Size(173, 19);
            grdRadioButton.TabIndex = 7;
            grdRadioButton.TabStop = true;
            grdRadioButton.Text = "Game Ready Driver (default)";
            grdRadioButton.UseVisualStyleBackColor = true;
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.Location = new System.Drawing.Point(12, 393);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new System.Drawing.Size(30, 15);
            linkLabel1.TabIndex = 13;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Wiki";
            // 
            // ConfigurationForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(236, 420);
            Controls.Add(linkLabel1);
            Controls.Add(driverBranchGroupBox);
            Controls.Add(multiGpuGroupBox);
            Controls.Add(groupBox2);
            Controls.Add(headerLabel);
            Controls.Add(saveButton);
            Controls.Add(cancelButton);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.None;
            Icon = System.Drawing.Icon.ExtractAssociatedIcon(System.Windows.Forms.Application.Execut‌​ablePath);
            Margin = new Padding(3, 2, 3, 2);
            Name = "ConfigurationForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Configuration Menu";
            Load += ConfigurationForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            driverBranchGroupBox.ResumeLayout(false);
            driverBranchGroupBox.PerformLayout();
            multiGpuGroupBox.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox minimalCheckBox;
        private System.Windows.Forms.CheckBox updateCheckBox;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Label headerLabel;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.CheckBox autorunCheckBox;
        private System.Windows.Forms.CheckBox experimentalCheckBox;
        private System.Windows.Forms.GroupBox multiGpuGroupBox;
        private System.Windows.Forms.Button resetGpuButton;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton sdRadioButton;
        private System.Windows.Forms.RadioButton grdRadioButton;
        private System.Windows.Forms.GroupBox driverBranchGroupBox;
        private System.Windows.Forms.RadioButton nfbRadioButton;
        private System.Windows.Forms.RadioButton betaRadioButton;
        private System.Windows.Forms.RadioButton whqlRadioButton;
        private System.Windows.Forms.LinkLabel linkLabel1;
    }
}
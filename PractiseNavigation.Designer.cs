namespace Weather
{
    partial class PractiseNavigation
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Telerik.WinControls.UI.CartesianArea cartesianArea1 = new Telerik.WinControls.UI.CartesianArea();
            radNavigationView1 = new Telerik.WinControls.UI.RadNavigationView();
            radChartView1 = new Telerik.WinControls.UI.RadChartView();
            radPanel1 = new Telerik.WinControls.UI.RadPanel();
            ((System.ComponentModel.ISupportInitialize)radNavigationView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)radChartView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)radPanel1).BeginInit();
            radPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // radNavigationView1
            // 
            radNavigationView1.Dock = System.Windows.Forms.DockStyle.Fill;
            radNavigationView1.HeaderHeight = 30;
            radNavigationView1.Location = new System.Drawing.Point(0, 0);
            radNavigationView1.Name = "radNavigationView1";
            radNavigationView1.Size = new System.Drawing.Size(771, 432);
            radNavigationView1.TabIndex = 1;
            // 
            // radChartView1
            // 
            radChartView1.AreaDesign = cartesianArea1;
            radChartView1.Dock = System.Windows.Forms.DockStyle.Fill;
            radChartView1.Location = new System.Drawing.Point(0, 0);
            radChartView1.Name = "radChartView1";
            radChartView1.ShowGrid = false;
            radChartView1.Size = new System.Drawing.Size(200, 432);
            radChartView1.TabIndex = 0;
            // 
            // radPanel1
            // 
            radPanel1.Controls.Add(radChartView1);
            radPanel1.Dock = System.Windows.Forms.DockStyle.Right;
            radPanel1.Location = new System.Drawing.Point(771, 0);
            radPanel1.Name = "radPanel1";
            radPanel1.Size = new System.Drawing.Size(200, 432);
            radPanel1.TabIndex = 0;
            // 
            // PractiseNavigation
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            Controls.Add(radNavigationView1);
            Controls.Add(radPanel1);
            Name = "PractiseNavigation";
            Size = new System.Drawing.Size(971, 432);
            ((System.ComponentModel.ISupportInitialize)radNavigationView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)radChartView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)radPanel1).EndInit();
            radPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Telerik.WinControls.UI.RadPanel radPanel1;
        private Telerik.WinControls.UI.RadChartView radChartView1;
        private Telerik.WinControls.UI.RadNavigationView radNavigationView1;
    }
}

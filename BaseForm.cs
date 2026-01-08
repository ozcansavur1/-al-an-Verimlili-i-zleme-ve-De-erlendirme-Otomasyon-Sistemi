using System;
using System.Drawing;
using System.Resources;
using System.Windows.Forms;

public class BaseForm : Form
{
   
    

    public BaseForm()
    {
        // Initialize base form elements
        InitializeBaseForm();
    }

    public void InitializeBaseForm()
    {
        
        
    }
    
    

    


    

    

    public void CustomizeTrackBar(TrackBar trackBar)
    {
        trackBar.Size = new Size(270, 45);
        trackBar.TickStyle = TickStyle.Both;
        trackBar.TickFrequency = 10;
        trackBar.Scroll += (sender, e) => Console.WriteLine($"TrackBar Değeri: {trackBar.Value}");
        trackBar.BackColor = Color.White;
    }

    

    

    

    private void BaseForm_Load(object sender, EventArgs e)
    {
    }

    private void InitializeComponent()
    {
            this.SuspendLayout();
            // 
            // BaseForm
            // 
            this.ClientSize = new System.Drawing.Size(282, 253);
            this.Name = "BaseForm";
            this.Load += new System.EventHandler(this.BaseForm_Load_1);
            this.ResumeLayout(false);

    }

    private void BaseForm_Load_1(object sender, EventArgs e)
    {

    }
}

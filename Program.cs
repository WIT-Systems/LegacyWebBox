using System;
using System.Windows.Forms;
using Microsoft.VisualBasic;

public class Program {
    [STAThread]
    public static void Main() {
        string ipAddress = Interaction.InputBox(
            "Enter the IP address or URL of the legacy device:", 
            "LegacyWebBox Connection", 
            ""
        );

        if (string.IsNullOrWhiteSpace(ipAddress)) {
            return;
        }

        if (!ipAddress.StartsWith("http://", StringComparison.OrdinalIgnoreCase) && 
            !ipAddress.StartsWith("https://", StringComparison.OrdinalIgnoreCase)) {
            ipAddress = "http://" + ipAddress;
        }

        Form f = new Form { 
            Text = "LegacyWebBox - " + ipAddress, 
            Width = 1200, 
            Height = 800,
            StartPosition = FormStartPosition.CenterScreen
        };
        
        WebBrowser wb = new WebBrowser { Dock = DockStyle.Fill };
        f.Controls.Add(wb);
        
        try {
            wb.Url = new Uri(ipAddress);
            Application.Run(f);
        }
        catch (Exception ex) {
            MessageBox.Show("Invalid URL format: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
using System;
using System.IO.Ports;
using System.Windows.Forms;

namespace ESP32SerialMonitor
{
    public partial class Form1 : Form
    {
        private SerialPort serialPort = new SerialPort();

        public Form1()
        {
            InitializeComponent();
            // Fill COM ports in combo box
            comboPorts.Items.AddRange(SerialPort.GetPortNames());
            if (comboPorts.Items.Count > 0)
                comboPorts.SelectedIndex = 0;

            serialPort.BaudRate = 115200;
            serialPort.DataReceived += SerialPort_DataReceived;
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                if (!serialPort.IsOpen)
                {
                    serialPort.PortName = comboPorts.SelectedItem.ToString();
                    serialPort.Open();
                    txtLog.AppendText("Connected to " + serialPort.PortName + "\r\n");
                    btnConnect.Text = "Disconnect";
                }
                else
                {
                    serialPort.Close();
                    txtLog.AppendText("Disconnected\r\n");
                    btnConnect.Text = "Connect";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            if (serialPort.IsOpen)
            {
                serialPort.WriteLine(txtSend.Text);
                txtLog.AppendText("TX: " + txtSend.Text + "\r\n");
                txtSend.Clear();
            }
        }

        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            string data = serialPort.ReadExisting();
            this.Invoke(new MethodInvoker(delegate
            {
                txtLog.AppendText("RX: " + data + "\r\n");
            }));
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Tracing;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace lm352
{
    public partial class Form1 : Form
    {
        private System.Windows.Forms.Timer timeNow = new System.Windows.Forms.Timer();
        SerialPort serialPort10;
        private bool isConnected = false;

        public Form1()
        {


            InitializeComponent();
            LoadAvailablePorts();
            LoadBaudRates();
            LoadParity();
            Databits();
            LoadStopBits();

            timeNow.Interval = 1000; // 1 giây
            timeNow.Tick += Timer1;
            timeNow.Start();

        }




        private void LoadAvailablePorts()
        {
            string[] ports = SerialPort.GetPortNames();
            comboBox2.Items.Clear();
            comboBox2.Items.AddRange(ports);

            if (ports.Length > 0)
                comboBox2.SelectedIndex = 0;
        }
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }


        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (isConnected)
                {
                    
                    DisconnectSerial();
                    return;
                }

                string portName = comboBox2.Text;

                if (string.IsNullOrEmpty(portName))
                {
                    richTextBox1.AppendText("Bạn chưa chọn cổng COM.\n");

                    return;
                }
                int baudRate = int.Parse(comboBox1.SelectedItem.ToString());
                string parityString = comboBox3.SelectedItem.ToString();
                Parity parity = (Parity)Enum.Parse(typeof(Parity), parityString);

                int databits = int.Parse(comboBox4.SelectedItem.ToString());
                string stopBitsString = comboBox5.SelectedItem.ToString();
                StopBits stopBits = (StopBits)Enum.Parse(typeof(StopBits), stopBitsString);
                serialPort10 = new SerialPort(portName, baudRate, parity, databits, stopBits);
                serialPort10.ReadTimeout = 1000;
                serialPort10.WriteTimeout = 1000;
                serialPort10.DataReceived += SerialPort10_DataReceived;

                serialPort10.Open();
                Thread.Sleep(100);
                serialPort10.WriteLine("1"); // Gửi "1" khi kết nối // Turn LED ON
                isConnected = true;
                button1.Text = "Disconnect";
                button1.BackColor = Color.Red;
                button1.ForeColor = Color.White;

                richTextBox1.AppendText("Đã kết nối " + portName + "\r\n");
            }
            catch (UnauthorizedAccessException)
            {
                richTextBox1.AppendText("Cổng COM đã được sử dụng bởi ứng dụng khác.\n");
            }
            catch (Exception ex)
            {
                richTextBox1.AppendText("Lỗi khi kết nối COM: " + ex.Message + "\r\n");
            }
        }

        private void DisconnectSerial()
        {
            try
            {
                if (serialPort10?.IsOpen == true)
                {
                    serialPort10.WriteLine("0"); // Gửi 0 trước khi đóng
                    serialPort10.Close();        // Sau đó mới đóng
                }

                {
                    if (serialPort10?.IsOpen == true)
                    {
                        serialPort10.Close();
                    }


                    isConnected = false;
                    button1.Text = "Connect";

                    button1.BackColor = Color.Lime;
                    button1.ForeColor = Color.Black;
                    richTextBox1.AppendText("Đã ngắt kết nối.\n");


                }
            }
            catch (Exception ex)
            {

            }
        }
        private void SerialPort10_DataReceived(object sender, SerialDataReceivedEventArgs e)
        
          
        {
            try
            {
                
                string data = serialPort10.ReadLine();
                this.Invoke(new Action(() =>
                {
                    label16.Text = data;
                    richTextBox1.AppendText(data + "\n" );


                }));
             
            }
            catch (Exception) { }
        }




        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void LoadBaudRates()
        {
            int[] baudRates = { 9600, 19200, 38400, 57600, 115200 };
            comboBox1.Items.Clear();
            foreach (int rate in baudRates)
            {
                comboBox1.Items.Add(rate);
            }
            comboBox1.SelectedIndex = 0;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
        private void LoadParity()
        {
            comboBox3.Items.Clear();
            foreach (string p in Enum.GetNames(typeof(Parity)))
            {
                comboBox3.Items.Add(p);
            }
            comboBox3.SelectedIndex = 0;
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void Databits()
        {
            int[] databits = { 5, 6, 7, 8, 9, 10, 11 };
            comboBox4.Items.Clear();
            foreach (int d in databits)
            {
                comboBox4.Items.Add(d);
            }
            comboBox4.SelectedIndex = 3;

        }
        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
        private void LoadStopBits()
        {
            comboBox5.Items.Clear();
            foreach (string s in Enum.GetNames(typeof(StopBits)))
            {
                comboBox5.Items.Add(s);
            }
            comboBox5.SelectedIndex = 1; // 1 Stop bit thường là lựa chọn mặc định
        }

        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void label8_Click_1(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void Timer1(object sender, EventArgs e)
        {
            label15.Text = DateTime.Now.ToString("HH:mm:ss");

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter_1(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoadAvailablePorts();
        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void textBoxSend_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                buttonSend.PerformClick();
                e.SuppressKeyPress = true; // Không kêu tiếng "bíp"
            }
        }
        private void buttonSend_Click(object sender, EventArgs e)
        {
            if (serialPort10?.IsOpen == true)
            {
                string messageToSend = textBoxSend.Text.Trim();

                try
                {
                    serialPort10.WriteLine(messageToSend);
                    richTextBox1.AppendText("Đã gửi: " + messageToSend + "\n");
                    textBoxSend.Clear(); // Xoá sau khi gửi
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi gửi dữ liệu: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Chưa kết nối cổng COM.");
            }
        }

    }
}
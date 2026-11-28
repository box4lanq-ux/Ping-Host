using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Text;
using System.Windows.Forms;

namespace PingHost
{
    public partial class Form1 : Form
    {
        private bool _started;
        

        public Form1()
        {
            InitializeComponent();

            this.Load += new EventHandler(Form1_Load);
        }

        void Form1_Load(object sender, EventArgs e)
        {
            this.Name = "Ping";
            this.Text = this.Name;

            HostsList.Items.Add("77.88.999.100");
            HostsList.Items.Add("192.168.101.1");
            

            ShowMessWhenMinCheckBox.Checked = true;

            numericUpDownInterval.Value = 30;
            
            numericUpDownInterval.ValueChanged += new EventHandler(numericUpDownInterval_ValueChanged);
            this.CancelButton = buttonClose;
            buttonStartPause.Click += new EventHandler(buttonStartPause_Click);
            buttonForce.Click += new EventHandler(buttonForce_Click);
            buttonClose.Click += new EventHandler(buttonClose_Click);

            this.SizeChanged += new EventHandler(Form1_SizeChanged);

            notifyIcon1 = new NotifyIcon(this.components);
            notifyIcon1.Icon = this.Icon;
            notifyIcon1.Visible = true;
            notifyIcon1.Text = this.Text;
            notifyIcon1.BalloonTipClicked += new EventHandler(_notifyIcon_BalloonTipClicked);
            notifyIcon1.DoubleClick += new EventHandler(notifyIcon1_DoubleClick);
        }

        void numericUpDownInterval_ValueChanged(object sender, EventArgs e)
        {
            nextPing = DateTime.Now.AddMinutes(Convert.ToInt32(numericUpDownInterval.Value));
            LabelNextSetValue();
        }


        void LabelNextSetValue()
        {
            labelNext.Text = string.Format(_textNextPing, nextPing.ToString());
            if (_started)
            {
                labelNext.Font=new Font(labelNext.Font.FontFamily, labelNext.Font.Size, FontStyle.Bold);
                labelNext.ForeColor = Color.Black;
            }
            else
            {
                labelNext.Font = new Font(labelNext.Font.FontFamily, labelNext.Font.Size, FontStyle.Regular);
                labelNext.ForeColor = Color.Gray;
            }
        }
        void notifyIcon1_DoubleClick(object sender, EventArgs e)
        {
            this.Visible = true;
            this.WindowState = FormWindowState.Normal;
        }

        void Form1_SizeChanged(object sender, EventArgs e)
        {
            
            this.Visible = this.WindowState != System.Windows.Forms.FormWindowState.Minimized;
            
        }  

        

        void buttonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool _isForce = false;
        void buttonForce_Click(object sender, EventArgs e)
        {
            _isForce = true;
            TestConnection();
            _isForce = false;
        }

        

        void buttonStartPause_Click(object sender, EventArgs e)
        {
            if(!_started)
            {
                Start();
            } 
            else
            {
                Pause();
            }
        }

        private Timer _timer1 = new Timer();
        void Start()
        {
            _isReachable = false;
            _started = true;
            TestConnection();
            if(_isReachable)
            {
                Pause();
                return;
            }
            
            labelStatus.Text = "Started";
            buttonStartPause.Text = "Pause";
            this.Refresh();

            _timer1=new Timer();
            _timer1.Interval = Convert.ToInt32(numericUpDownInterval.Value) * 60 * 1000;
            _timer1.Start();
            _timer1.Tick += new EventHandler(_timer1_Tick);

        }

        private bool _isReachable = false;
        void _timer1_Tick(object sender, EventArgs e)
        {
            TestConnection();
        }

        private void TestConnection()
        {
            labelLast.Text = string.Format(_textLastPing, DateTime.Now.ToString());
            if(IsAllReachable())
            {
                _isReachable = true;
                _started = false;
                Pause();
                labelNext.Text = string.Format(_textNextPing, "");
                
                return;
            }
            if (!_isForce)
            {
                nextPing = DateTime.Now.AddMinutes(Convert.ToInt32(numericUpDownInterval.Value));
                
                LabelNextSetValue();
            }
        }

        private DateTime? nextPing;
        private string _textLastPing = "Last ping: {0}";
        private string _textNextPing = "Next ping: {0}";

        
        void Pause()
        {
            _started = false;
            labelStatus.Text = "Paused";
            buttonStartPause.Text = "Start";
            _timer1.Stop();
            labelNext.Text = string.Format(_textNextPing, "");
            this.Refresh();

        }

        bool IsAllReachable()
        {
            if (HostsList.CheckedIndices.Count == 0)
            {
                MessageBox.Show("Select at least one site");
                return false;
            }
            foreach (int indexChecked in HostsList.CheckedIndices)
            {
                if (!IsReachable(HostsList.Items[indexChecked].ToString())) 
                    continue;

                HostsList.SetItemChecked(indexChecked, false);

                ShowNotification(HostsList.Items[indexChecked].ToString());
                if (this.WindowState == FormWindowState.Normal || ShowMessWhenMinCheckBox.Checked)
                {
                    MessageBox.Show(string.Format("{0} is reachable", HostsList.Items[indexChecked]));
                }
                

            }


            return (HostsList.CheckedIndices.Count == 0);
        }

       
        private void ShowNotification(string address)
        {

            notifyIcon1.BalloonTipText = 
                string.Format("{0} is reachable", address);
            notifyIcon1.ShowBalloonTip(1000 * 60);
        }

        void _notifyIcon_BalloonTipClicked(object sender, EventArgs e)
        {
            
        }

        bool IsReachable(string addres)
        {

            bool ok = false;
            string hostname;

            int portno = 3389;

            // set address
            int pos = addres.IndexOf(":");
            if (pos == -1)
            {
                hostname = addres;
            }
            else
            {
                hostname = addres.Substring(0,pos);
                portno = Int32.Parse(addres.Substring(pos+1));
            }

           

            try
            {
                IPAddress ipa = (IPAddress)Dns.GetHostAddresses(hostname)[0];
                System.Net.Sockets.Socket sock = new System.Net.Sockets.Socket(System.Net.Sockets.AddressFamily.InterNetwork, System.Net.Sockets.SocketType.Stream, System.Net.Sockets.ProtocolType.Tcp);
                sock.Connect(ipa, portno);
                ok = (sock.Connected);  // Port is in use and connection is successful
                   
                sock.Close();

            }
            catch (System.Net.Sockets.SocketException ex)
            {
                //if (ex.ErrorCode == 10061)  // Port is unused and could not establish connection 
                //    MessageBox.Show("Port is Open!");
                //else
                //    MessageBox.Show(ex.Message);
                ok = false;
            }
            return ok;
        }
    }
}

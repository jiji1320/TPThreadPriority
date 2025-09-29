using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TPThreadPriority
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void RunThread_Click(object sender, EventArgs e)
        {
            Thread threadA = new Thread(MyThreadClass.Thread1);
            Thread threadB = new Thread(MyThreadClass.Thread2);
            Thread threadC = new Thread(MyThreadClass.Thread1);
            Thread threadD = new Thread(MyThreadClass.Thread2);

            threadA.Name = "Thread A";
            threadA.Priority = ThreadPriority.Highest;
            threadA.Start();
            threadA.Join();

            threadB.Name = "Thread B";
            threadB.Priority = ThreadPriority.Lowest;
            threadB.Start();
            threadB.Join();

            threadC.Name = "Thread C";
            threadC.Priority = ThreadPriority.Normal;

            threadC.Start();
            threadC.Join();

            threadD.Name = "Thread D";
            threadD.Priority = ThreadPriority.BelowNormal;
            threadD.Start();
            threadD.Join();
           
            UpdateStatusLabel.Text=("-End of Thread-"); 
        }
        

}
    }

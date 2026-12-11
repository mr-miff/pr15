using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace TimeLord_Gareev.Pages
{
    /// <summary>
    /// Логика взаимодействия для Stopwatch.xaml
    /// </summary>
    public partial class Stopwatch : Page
    {
        public DispatcherTimer dispatcherTimer = new DispatcherTimer();
        public float full_second = 0;
        public bool start_stopwath = false;
        public Stopwatch()
        {
            InitializeComponent();

            dispatcherTimer.Tick += TimerSecond;
            dispatcherTimer.Interval = new TimeSpan(0, 0, 1);
        }

        private void TimerSecond(object sender, EventArgs e)
        {
            full_second++;
            float hourt = (int)(full_second / 60 / 60);
            float minuts = (int)(full_second / 60) - (hourt * 60);
            float seconds = full_second - (hourt * 60 * 60) - (minuts * 60);

            string s_seconds = seconds.ToString();
            if(seconds < 10)
            {
                s_seconds = "0" + seconds;
            }
            string s_minuts = minuts.ToString();
            if (seconds < 10)
            {
                s_minuts = "0" + minuts;
            }
            string s_hourt = hourt.ToString();
            if (seconds < 10)
            {
                s_hourt = "0" + hourt;
            }
            time.Content = s_hourt + ":" + s_minuts + ":" + s_seconds;
        }
        private void StartStopwath(object sender, EventArgs e)
        {
            if(start_stopwath == false)
            {
                full_second = 0;
                dispatcherTimer.Start();
                start_stopwath = true;
                start.Content = "Stop"
            }
            else
            {
                dispatcherTimer.Stop();
                start_stopwath = false;
                start.Content = "Go"
            }
        }
    }
}

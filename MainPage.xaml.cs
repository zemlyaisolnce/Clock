using System.Diagnostics;

namespace ClockLab;

public partial class MainPage : ContentPage
{
    Stopwatch stopwatch = new Stopwatch();

    public MainPage()
    {
        InitializeComponent();

        // секундомер обновляется 10 раз в секунду 
        Dispatcher.StartTimer(TimeSpan.FromMilliseconds(100), () =>
        {
            StopwatchDisplay.Text = stopwatch.Elapsed.ToString(@"mm\:ss\.f");
            return true;
        });
    }

    void StartStopClicked(object sender, EventArgs e)
    {
        if (stopwatch.IsRunning)
        {
            stopwatch.Stop();
            StartStopButton.Text = "Старт";
        }
        else
        {
            stopwatch.Start();
            StartStopButton.Text = "Стоп";
        }
    }

    void ResetClicked(object sender, EventArgs e)
    {
        stopwatch.Reset();
        StartStopButton.Text = "Старт";
    }
}
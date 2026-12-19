using static System.Net.Mime.MediaTypeNames;

namespace ClockLab;

// компонент часов
public class ClockView : DotView
{
    public ClockView()
    {
        Dispatcher.StartTimer(TimeSpan.FromMilliseconds(200), () =>
        {
            Text = DateTime.Now.ToString("HH:mm:ss");
            return true;
        });
    }
}

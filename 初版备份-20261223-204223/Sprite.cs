using System;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;

class Sprite
{
    [STAThread]
    public static void Main()
    {
        new Application().Run(CreateWindow());
    }

    public static Window CreateWindow()
    {
        // 界面已经打包到 exe 里，单独复制 exe 也可以运行。
        Window win;
        using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Window.xaml"))
            win = (Window)XamlReader.Load(stream);

        var buddy = (Canvas)win.FindName("Buddy");
        var eyes = (UIElement)win.FindName("Eyes");
        var arm = (RotateTransform)((UIElement)win.FindName("Arm")).RenderTransform;
        var status = (TextBlock)win.FindName("Status");
        var bob = new TranslateTransform();
        buddy.RenderTransform = bob;
        var clock = System.Diagnostics.Stopwatch.StartNew();
        double waveUntil = 1.5;
        // 每隔约 33 毫秒改变一次姿势，就有了呼吸、眨眼和挥手。
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(33) };
        timer.Tick += delegate {
            double t = clock.Elapsed.TotalSeconds;
            bob.Y = 2 * Math.Sin(t * 3);
            eyes.Opacity = t % 3.6 > 3.45 ? 0 : 1;
            arm.Angle = 8 + 24 * Math.Sin(t * 11) * Math.Min(1, Math.Max(0, (waveUntil - t) * 4));
            status.Text = t < waveUntil ? "小零在挥手" : "小零在听";
        };
        timer.Start();
        win.Closed += delegate { timer.Stop(); };

        var input = (TextBox)win.FindName("Input");
        var hint = (TextBlock)win.FindName("Hint");
        var history = (StackPanel)win.FindName("History");
        var scroll = (ScrollViewer)win.FindName("Scroll");
        var send = (Button)win.FindName("Send");
        input.TextChanged += delegate { hint.Visibility = input.Text.Length == 0 ? Visibility.Visible : Visibility.Hidden; };
        win.Loaded += delegate { input.Focus(); };
        AddMessage(history, false, "我是小零！试试发「挥手」。");

        Action submit = delegate {
            string message = input.Text.Trim();
            input.Clear();
            input.Focus();
            if (message.Length == 0) return;

            AddMessage(history, true, message);
            string reply = Chat.Reply(message);
            AddMessage(history, false, reply);
            waveUntil = clock.Elapsed.TotalSeconds + 1.6;
            scroll.ScrollToEnd();
            Chat.Speak(reply);
        };
        send.Click += delegate { submit(); };
        input.KeyDown += (sender, e) => {
            if (e.Key == System.Windows.Input.Key.Enter) {
                e.Handled = true;
                submit();
            }
        };
        return win;
    }

    static void AddMessage(StackPanel history, bool mine, string text)
    {
        var bubble = new Border {
            Background = new SolidColorBrush(mine ? Color.FromRgb(57,65,119) : Color.FromRgb(30,42,64)),
            HorizontalAlignment = mine ? HorizontalAlignment.Right : HorizontalAlignment.Left,
            CornerRadius = new CornerRadius(12), Padding = new Thickness(13,9,13,10),
            Margin = new Thickness(0,0,0,8), MaxWidth = 258
        };
        var lines = new StackPanel();
        lines.Children.Add(new TextBlock { Text = mine ? "我" : "小零", FontSize = 12,
            Foreground = mine ? Brushes.Lavender : Brushes.Aquamarine, Margin = new Thickness(0,0,0,4) });
        lines.Children.Add(new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap });
        bubble.Child = lines;
        history.Children.Add(bubble);
        if (history.Children.Count > 101) history.Children.RemoveAt(0);
    }
}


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
        AddMessage(history, false, "我是琉璃！试试发「挥手」。");

        // 设置开关及三个气泡共用一个选项面板。
        Func<string,Button> button = name => (Button)win.FindName(name);
        var menu = (FrameworkElement)win.FindName("Menu");
        var options = (Border)win.FindName("Options");
        var choices = (ComboBox)win.FindName("Choices");
        var note = (TextBlock)win.FindName("Note");
        var sound = (StackPanel)win.FindName("SoundControls");
        var volume = (Slider)win.FindName("Volume");
        var read = (CheckBox)win.FindName("ReadAloud");
        var starPin = (UIElement)win.FindName("StarPin");
        int page = -1;
        int[] selected = {0,0,0};
        var voices = Chat.Voices();
        string[][] lists = {
            new [] {"琉璃 · 经典", "琉璃 · 星饰"},
            new [] {"模拟回复 · 标准", "模拟回复 · 简短"},
            voices
        };
        string[] notes = {"选择后立刻换装。", "当前使用离线模拟回复，Ollama 尚未接入。", "试听会使用 Windows 系统语音。"};
        Action hide = delegate { options.Visibility = Visibility.Collapsed; scroll.Visibility = Visibility.Visible; input.Focus(); };
        Action<int> show = index => {
            page = -1;
            choices.ItemsSource = lists[index];
            choices.SelectedIndex = lists[index].Length == 0 ? -1 : selected[index];
            page = index;
            ((TextBlock)win.FindName("Heading")).Text = new[]{"角色模型","对话模型","调试声音"}[page];
            note.Text = notes[index];
            sound.Visibility = index == 2 ? Visibility.Visible : Visibility.Collapsed;
            if (index == 2 && voices.Length == 0) note.Text = "没有可用的系统语音。";
            scroll.Visibility = Visibility.Hidden; options.Visibility = Visibility.Visible;
        };
        choices.SelectionChanged += delegate {
            if (page < 0 || choices.SelectedIndex < 0) return;
            selected[page] = choices.SelectedIndex;
            starPin.Visibility = selected[0] == 1 ? Visibility.Visible : Visibility.Collapsed;
        };
        button("Settings").Click += delegate {
            hide();
            menu.Visibility = menu.IsVisible ? Visibility.Collapsed : Visibility.Visible;
            button("Settings").Content = menu.Visibility == Visibility.Visible ? "收起 ▴" : "⚙ 设置";
            scroll.ScrollToEnd();
        };
        button("Avatar").Click += delegate { show(0); };
        button("Model").Click += delegate { show(1); };
        button("Audio").Click += delegate { show(2); };
        button("Done").Click += delegate { hide(); };
        button("Minimize").Click += delegate { win.WindowState = WindowState.Minimized; };
        button("CloseBtn").Click += delegate { win.Close(); };
        ((Canvas)win.FindName("Stage")).MouseLeftButtonDown += delegate { win.DragMove(); };
        button("Play").IsEnabled = read.IsEnabled = voices.Length > 0;
        Action<string> speak = text => {
            if (voices.Length > 0 && !Chat.Speak(text, voices[selected[2]], (int)volume.Value))
                note.Text = "无法播放，请检查语音和音频设备。";
        };
        button("Play").Click += delegate { speak("你好，我是琉璃。"); };
        win.Closed += delegate { Chat.Close(); };
        win.PreviewKeyDown += (sender,e) => {
            if (e.Key == System.Windows.Input.Key.Escape && !choices.IsDropDownOpen) {
                if (options.IsVisible) hide(); else menu.Visibility = Visibility.Collapsed;
                if (!menu.IsVisible) button("Settings").Content = "⚙ 设置";
            }
        };
        Action submit = delegate {
            string message = input.Text.Trim();
            input.Clear();
            input.Focus();
            if (message.Length == 0) return;

            hide(); AddMessage(history, true, message);
            string reply = Chat.Reply(message, selected[1] == 1);
            AddMessage(history, false, reply);
            waveUntil = clock.Elapsed.TotalSeconds + 1.6;
            scroll.ScrollToEnd();
            if (read.IsChecked == true) speak(reply);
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
            Background = new SolidColorBrush(mine ? Color.FromArgb(155,11,73,157) : Color.FromArgb(146,5,35,73)),
            BorderBrush = new SolidColorBrush(mine ? Color.FromRgb(65,157,255) : Color.FromRgb(121,207,255)),
            BorderThickness = new Thickness(1.5),
            HorizontalAlignment = mine ? HorizontalAlignment.Right : HorizontalAlignment.Left,
            CornerRadius = new CornerRadius(12), Padding = new Thickness(13,9,13,10),
            Margin = new Thickness(0,0,0,8), MaxWidth = 258
        };
        var lines = new StackPanel();
        lines.Children.Add(new TextBlock { Text = mine ? "我" : "琉璃", FontSize = 12,
            Foreground = mine ? Brushes.White : Brushes.LightCyan, Margin = new Thickness(0,0,0,4) });
        lines.Children.Add(new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap });
        lines.Effect = new System.Windows.Media.Effects.DropShadowEffect { Color = Colors.MidnightBlue, BlurRadius = 3, ShadowDepth = 1 }; bubble.Child = lines;
        history.Children.Add(bubble);
        if (history.Children.Count > 101) history.Children.RemoveAt(0);
    }
}





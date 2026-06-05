using System;
using System.Windows;
using System.Windows.Media.Animation;
using System.Windows.Media;

namespace SlackOff;

public partial class UpdateWindowWin7
{
    public UpdateWindowWin7(double totalMinutes, bool lockInput)
        : base(totalMinutes, lockInput, 1200)
    {
        InitializeComponent();
    }

    protected override void OnVisualsStarted()
    {
        var anim = new DoubleAnimation
        {
            From = -70,
            To = 560,
            Duration = TimeSpan.FromSeconds(3.5),
            RepeatBehavior = RepeatBehavior.Forever
        };
        GlowTransform.BeginAnimation(TranslateTransform.XProperty, anim);
    }

    protected override void UpdateUi()
    {
        double pct = _engine.CurrentProgress / 100.0;
        ProgressFill.Width = 560.0 * pct;

        if (_engine.Phase == UpdatePhase.Restarting)
        {
            StatusText.Visibility = Visibility.Collapsed;
            RestartText.Visibility = Visibility.Visible;
            UpdateCount.Visibility = Visibility.Collapsed;
            Footer.Text = "正在重新启动...";
        }
        else
        {
            StatusText.Visibility = Visibility.Visible;
            RestartText.Visibility = Visibility.Collapsed;
            UpdateCount.Visibility = Visibility.Visible;
            StatusText.Text = _engine.StatusText;
            UpdateCount.Text = $"正在安装更新 {_engine.CurrentUpdateNumber} / {_engine.TotalUpdates} ...";
            Footer.Text = "请不要关闭计算机的电源";
        }
    }
}

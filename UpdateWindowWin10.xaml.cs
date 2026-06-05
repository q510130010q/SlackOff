using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace SlackOff;

public partial class UpdateWindowWin10
{
    private const int DotCount = 8;
    private const double DotSize = 8;
    private const double OrbitRadius = 26;
    private readonly Ellipse[] _dots = new Ellipse[DotCount];
    private int _dotIndex;

    public UpdateWindowWin10(double totalMinutes, bool lockInput)
        : base(totalMinutes, lockInput, 280)
    {
        InitializeComponent();
        CreateDots();
    }
    double offset;
    private void CreateDots()
    {
        double cx = DotsCanvas.Width / 2.0;
        double cy = DotsCanvas.Height / 2.0;
        double half = DotSize / 2.0;
        for (int i = 0; i < DotCount; i++)
        {
            double angle = i * 2 * Math.PI / DotCount - Math.PI / 2 ;
            double x = cx + OrbitRadius * Math.Cos(angle) - half;
            double y = cy + OrbitRadius * Math.Sin(angle) - half;

            var dot = new Ellipse
            {
                Width = DotSize,
                Height = DotSize,
                Fill = Brushes.White,
                Opacity = 0.12
            };
            Canvas.SetLeft(dot, x);
            Canvas.SetTop(dot, y);
            DotsCanvas.Children.Add(dot);
            _dots[i] = dot;
        }
    }

    protected override void OnVisualsStarted()
    {
    }

    protected override void UpdateUi()
    {
        int progress = (int)Math.Round(_engine.CurrentProgress);

        if (_engine.Phase == UpdatePhase.Restarting)
        {
            StatusText.Visibility = Visibility.Collapsed;
            RestartText.Visibility = Visibility.Visible;
            PercentText.Visibility = Visibility.Collapsed;
        }
        else
        {
            StatusText.Visibility = Visibility.Visible;
            RestartText.Visibility = Visibility.Collapsed;
            PercentText.Visibility = Visibility.Visible;
            PercentText.Text = $"已完成 {progress}%";
        }

        AnimateDots();
    }

    private void AnimateDots()
    {
        _dotIndex = (_dotIndex + 1) % DotCount;

        for (int i = 0; i < DotCount; i++)
        {
            int dist = (_dotIndex - i + DotCount) % DotCount;
            _dots[i].Opacity = dist switch
            {
                0 => 1.0,
                1 => 0.5,
                2 => 0.25,
                _ => 0.12
            };
        }
    }
}

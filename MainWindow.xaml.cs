using System.Windows;
using System.Windows.Controls;

namespace SlackOff;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        StartButton.Click += StartButton_Click;
    }

    private void StartButton_Click(object sender, RoutedEventArgs e)
    {
        bool isWin7 = Win7Radio.IsChecked == true;
        double totalMinutes = 120;

        if (DurationCombo.SelectedItem is ComboBoxItem item && item.Tag is string tag)
        {
            totalMinutes = double.Parse(tag);
        }

        bool lockInput = LockInputCheckBox.IsChecked == true;

        Window updateWindow;
        if (isWin7)
        {
            updateWindow = new UpdateWindowWin7(totalMinutes, lockInput);
        }
        else
        {
            updateWindow = new UpdateWindowWin10(totalMinutes, lockInput);
        }

        updateWindow.Closed += (_, _) =>
        {
            Show();
            Activate();
        };
        updateWindow.Show();
        Hide();
    }
}

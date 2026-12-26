using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DataKanaEwa.Services;

namespace DataKanaEwa;

public sealed class PackageWindow : Window
{
    private readonly PackageTracker _tracker;
    private readonly TextBox _allowanceInput = new();
    private readonly TextBox _validityInput = new();
    private readonly TextBlock _expiryPreview = new();
    private readonly TextBlock _statusText = new();
    private readonly TextBlock _usedText = new();
    private readonly TextBlock _remainingText = new();
    private readonly TextBlock _daysLeftText = new();
    private readonly TextBlock _expiryText = new();
    private readonly ProgressBar _usageBar = new();

    private static readonly Brush TextBrush = Brush("#E6E8EF");
    private static readonly Brush MutedBrush = Brush("#8A90A2");
    private static readonly Brush GreenBrush = Brush("#3DDC97");
    private static readonly Brush BlueBrush = Brush("#4F8CFF");
    private static readonly Brush RedBrush = Brush("#FF6B8B");
    private static readonly Brush AmberBrush = Brush("#FFB454");

    public PackageWindow(PackageTracker tracker)
    {
        _tracker = tracker;
        Title = "Data Kadayoo • Package Tracker";
        Width = 510;
        Height = 690;
        MinWidth = 470;
        MinHeight = 620;
        Background = Brush("#0F1117");
        Foreground = TextBrush;
        FontFamily = new FontFamily("Segoe UI");
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        ResizeMode = ResizeMode.CanResize;

        BuildInterface();
        RenderStatus();
    }

    private void BuildInterface()
    {
        var scroll = new ScrollViewer
        {
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
        };
        var root = new StackPanel { Margin = new Thickness(22) };
        scroll.Content = root;
        Content = scroll;

        root.Children.Add(new TextBlock
        {
            Text = "📦  Data Package Tracker",
            FontSize = 23,
            FontWeight = FontWeights.Bold,
            Foreground = TextBrush,
            Margin = new Thickness(0, 0, 0, 4)
        });
        root.Children.Add(new TextBlock
        {
            Text = "Set your package allowance and track the remaining data.",
            FontSize = 12,
            Foreground = MutedBrush,
            Margin = new Thickness(0, 0, 0, 16)
        });

        var setup = Card();
        setup.Children.Add(SectionTitle("PACKAGE SETUP"));
        setup.Children.Add(InputRow("Data allowance (GB)", _allowanceInput, "10"));
        setup.Children.Add(InputRow("Validity (days)", _validityInput, "30"));
        _allowanceInput.Text = _tracker.Current?.AllowanceGb.ToString("0.##", CultureInfo.InvariantCulture) ?? "10";
        _validityInput.Text = (_tracker.Current?.ValidityDays ?? 30).ToString(CultureInfo.InvariantCulture);
        _allowanceInput.TextChanged += (_, _) => UpdateExpiryPreview();
        _validityInput.TextChanged += (_, _) => UpdateExpiryPreview();

        _expiryPreview.Foreground = MutedBrush;
        _expiryPreview.FontSize = 11;
        _expiryPreview.Margin = new Thickness(0, 7, 0, 12);
        setup.Children.Add(_expiryPreview);

        var startButton = ActionButton("▶  Start Counting", BlueBrush);
        startButton.Margin = new Thickness(0, 2, 0, 0);
        startButton.Click += StartCounting_Click;
        setup.Children.Add(startButton);
        root.Children.Add(setup);

        var status = Card();
        status.Margin = new Thickness(0, 0, 0, 12);
        status.Children.Add(SectionTitle("CURRENT PACKAGE"));

        var header = new DockPanel { LastChildFill = false, Margin = new Thickness(0, 2, 0, 12) };
        _statusText.FontSize = 13;
        _statusText.FontWeight = FontWeights.Bold;
        _statusText.Text = "NOT STARTED";
        DockPanel.SetDock(_statusText, Dock.Left);
        header.Children.Add(_statusText);
        status.Children.Add(header);

        _usageBar.Height = 10;
        _usageBar.Minimum = 0;
        _usageBar.Maximum = 100;
        _usageBar.Background = Brush("#252A36");
        _usageBar.Foreground = BlueBrush;
        _usageBar.BorderThickness = new Thickness(0);
        _usageBar.Margin = new Thickness(0, 0, 0, 13);
        status.Children.Add(_usageBar);

        _usedText.FontSize = 12;
        _remainingText.FontSize = 12;
        _daysLeftText.FontSize = 12;
        _expiryText.FontSize = 12;
        status.Children.Add(StatRow("Used", _usedText));
        status.Children.Add(StatRow("Remaining", _remainingText));
        status.Children.Add(StatRow("Validity left", _daysLeftText));
        status.Children.Add(StatRow("Expires", _expiryText));
        root.Children.Add(status);

        var note = new TextBlock
        {
            Text = "Counts combined download + upload traffic while Data Kadayoo is running, including in the system tray. It cannot count while the app is fully exited or the PC is off. Your carrier's official balance may differ.",
            Foreground = MutedBrush,
            FontSize = 11,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(2, 0, 2, 14)
        };
        root.Children.Add(note);

        var close = ActionButton("Close", Brush("#252A36"));
        close.Click += (_, _) => Close();
        root.Children.Add(close);
    }

    private void StartCounting_Click(object sender, RoutedEventArgs e)
    {
        if (!decimal.TryParse(_allowanceInput.Text.Trim(), NumberStyles.Number,
                CultureInfo.CurrentCulture, out var allowance) &&
            !decimal.TryParse(_allowanceInput.Text.Trim(), NumberStyles.Number,
                CultureInfo.InvariantCulture, out allowance))
        {
            MessageBox.Show(this, "Enter a valid data allowance in GB.", "Invalid allowance",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!int.TryParse(_validityInput.Text.Trim(), NumberStyles.Integer,
                CultureInfo.CurrentCulture, out var days) || days is < 1 or > 365)
        {
            MessageBox.Show(this, "Enter a validity between 1 and 365 days.", "Invalid validity",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (allowance <= 0 || allowance > 8_000_000m)
        {
            MessageBox.Show(this, "The data allowance must be greater than 0 and no more than 8,000,000 GB.",
                "Invalid allowance", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (_tracker.Current is not null)
        {
            var confirm = MessageBox.Show(this,
                "Starting a new package will reset the current package's used-data counter. Continue?",
                "Start a new package", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirm != MessageBoxResult.Yes) return;
        }

        _tracker.Start(allowance, days);
        RenderStatus();
    }

    public void RefreshStatus() => RenderStatus();

    private void RenderStatus()
    {
        var plan = _tracker.Current;
        if (plan is null)
        {
            _statusText.Text = "NOT STARTED";
            _statusText.Foreground = MutedBrush;
            _usageBar.Value = 0;
            _usedText.Text = "—";
            _remainingText.Text = "—";
            _daysLeftText.Text = "—";
            _expiryText.Text = "—";
            UpdateExpiryPreview();
            return;
        }

        var now = DateTimeOffset.Now;
        var percent = plan.AllowanceBytes <= 0
            ? 0
            : Math.Clamp(plan.UsedBytes * 100.0 / plan.AllowanceBytes, 0, 100);
        var remaining = Math.Max(0, plan.AllowanceBytes - Math.Min(plan.AllowanceBytes, plan.UsedBytes));
        var daysLeft = Math.Max(0, (int)Math.Ceiling((plan.ExpiresAt - now).TotalDays));

        if (now >= plan.ExpiresAt)
        {
            _statusText.Text = "EXPIRED";
            _statusText.Foreground = RedBrush;
        }
        else if (plan.UsedBytes >= plan.AllowanceBytes)
        {
            _statusText.Text = "DATA EXHAUSTED";
            _statusText.Foreground = AmberBrush;
        }
        else
        {
            _statusText.Text = "ACTIVE";
            _statusText.Foreground = GreenBrush;
        }

        _usageBar.Value = percent;
        _usedText.Text = $"{ByteFormat.Size(plan.UsedBytes)} / {ByteFormat.Size(plan.AllowanceBytes)} ({percent:0.#}%)";
        _remainingText.Text = ByteFormat.Size(remaining);
        _daysLeftText.Text = $"{daysLeft} day(s)";
        _expiryText.Text = plan.ExpiresAt.ToLocalTime().ToString("dd MMM yyyy, hh:mm tt");
        UpdateExpiryPreview();
    }

    private void UpdateExpiryPreview()
    {
        if (!int.TryParse(_validityInput.Text.Trim(), NumberStyles.Integer,
                CultureInfo.CurrentCulture, out var days) || days is < 1 or > 365)
        {
            _expiryPreview.Text = "Expiry preview: enter 1–365 days.";
            return;
        }

        var expiry = DateTimeOffset.Now.AddDays(days);
        _expiryPreview.Text = $"Estimated expiry: {expiry.ToLocalTime():dd MMM yyyy, hh:mm tt}";
    }

    private static StackPanel Card()
    {
        var panel = new StackPanel();
        var border = new Border
        {
            Background = Brush("#181B24"),
            CornerRadius = new CornerRadius(12),
            Padding = new Thickness(16),
            Margin = new Thickness(0, 0, 0, 12),
            Child = panel
        };
        // Parent the border through a lightweight wrapper so the caller can keep a StackPanel API.
        var wrapper = new StackPanel();
        wrapper.Children.Add(border);
        return new StackPanel
        {
            Children = { border }
        };
    }

    private static TextBlock SectionTitle(string text) => new()
    {
        Text = text,
        Foreground = MutedBrush,
        FontSize = 10,
        FontWeight = FontWeights.SemiBold,
        Margin = new Thickness(0, 0, 0, 12)
    };

    private static StackPanel InputRow(string label, TextBox input, string placeholder)
    {
        var row = new StackPanel { Margin = new Thickness(0, 0, 0, 10) };
        row.Children.Add(new TextBlock
        {
            Text = label,
            Foreground = TextBrush,
            FontSize = 12,
            Margin = new Thickness(0, 0, 0, 5)
        });
        input.Text = placeholder;
        input.Height = 38;
        input.Padding = new Thickness(10, 6, 10, 6);
        input.FontSize = 14;
        input.Foreground = TextBrush;
        input.Background = Brush("#0F1117");
        input.BorderBrush = Brush("#2A2F3D");
        row.Children.Add(input);
        return row;
    }

    private static StackPanel StatRow(string label, TextBlock value)
    {
        var row = new DockPanel { LastChildFill = false, Margin = new Thickness(0, 4, 0, 4) };
        var title = new TextBlock { Text = label, Foreground = MutedBrush, FontSize = 12 };
        DockPanel.SetDock(title, Dock.Left);
        row.Children.Add(title);
        value.TextAlignment = TextAlignment.Right;
        value.FontWeight = FontWeights.SemiBold;
        DockPanel.SetDock(value, Dock.Right);
        row.Children.Add(value);
        return new StackPanel { Children = { row } };
    }

    private static Button ActionButton(string text, Brush background)
    {
        return new Button
        {
            Content = text,
            Background = background,
            Foreground = Brushes.White,
            BorderBrush = background,
            BorderThickness = new Thickness(0),
            Padding = new Thickness(14, 10, 14, 10),
            FontSize = 13,
            FontWeight = FontWeights.SemiBold,
            Cursor = System.Windows.Input.Cursors.Hand,
            Margin = new Thickness(0, 0, 0, 2)
        };
    }

    private static SolidColorBrush Brush(string color) => new((Color)ColorConverter.ConvertFromString(color));
}

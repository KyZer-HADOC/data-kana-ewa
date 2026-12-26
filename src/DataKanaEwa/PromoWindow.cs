using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace DataKanaEwa;

public sealed class PromoWindow : Window
{
    private const string PromoCode = "DKada-3276";
    private const int Gems = 220;
    private const string ShopUrl = "https://kyzerhadoc.netlify.app/shop.html";

    public PromoWindow()
    {
        Title = "Data Kadayoo • Promo Rewards";
        Width = 430;
        Height = 400;
        ResizeMode = ResizeMode.NoResize;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = Brush("#0F1117");
        Foreground = Brushes.White;
        FontFamily = new FontFamily("Segoe UI");

        var root = new StackPanel { Margin = new Thickness(22) };
        Content = root;

        root.Children.Add(new TextBlock
        {
            Text = "💎  DATA KADAYOO PROMO",
            FontSize = 21,
            FontWeight = FontWeights.Bold,
            Foreground = Brushes.White,
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 18, 0, 7)
        });
        root.Children.Add(new TextBlock
        {
            Text = "Your app reward is ready to redeem.",
            FontSize = 12,
            Foreground = Brush("#8A90A2"),
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 0, 0, 17)
        });

        var codeCard = Card();
        codeCard.Children.Add(Title("PROMO CODE"));
        codeCard.Children.Add(new TextBlock
        {
            Text = PromoCode,
            FontSize = 25,
            FontWeight = FontWeights.Bold,
            Foreground = Brush("#78A7FF"),
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 2, 0, 8)
        });
        root.Children.Add(codeCard);

        var rewardCard = Card();
        rewardCard.Margin = new Thickness(0, 0, 0, 14);
        rewardCard.Children.Add(new TextBlock
        {
            Text = $"+{Gems} GEMS",
            FontSize = 25,
            FontWeight = FontWeights.Bold,
            Foreground = Brush("#3DDC97"),
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 9, 0, 2)
        });
        root.Children.Add(rewardCard);

        root.Children.Add(new TextBlock
        {
            Text = "Sign in to your KyZer account on the shop page, then redeem this code to claim your Gems.",
            FontSize = 11,
            Foreground = Brush("#8A90A2"),
            TextWrapping = TextWrapping.Wrap,
            TextAlignment = TextAlignment.Center,
            Margin = new Thickness(12, 0, 12, 16)
        });

        var buttons = new Grid();
        buttons.ColumnDefinitions.Add(new ColumnDefinition());
        buttons.ColumnDefinitions.Add(new ColumnDefinition());
        var copy = ActionButton("Copy Code", Brush("#252A36"));
        copy.Margin = new Thickness(0, 0, 5, 0);
        copy.Click += (_, _) =>
        {
            try
            {
                Clipboard.SetText(PromoCode);
                copy.Content = "✓ Code Copied";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Copy failed", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        };
        var redeem = ActionButton("Redeem Gems ↗", Brush("#4F8CFF"));
        redeem.Margin = new Thickness(5, 0, 0, 0);
        redeem.Click += (_, _) =>
        {
            try
            {
                Process.Start(new ProcessStartInfo(ShopUrl) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Could not open shop", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        };
        Grid.SetColumn(redeem, 1);
        buttons.Children.Add(copy);
        buttons.Children.Add(redeem);
        root.Children.Add(buttons);
    }

    private static StackPanel Card()
    {
        var panel = new StackPanel();
        var border = new Border
        {
            Background = Brush("#181B24"),
            CornerRadius = new CornerRadius(12),
            Padding = new Thickness(14),
            Margin = new Thickness(0, 0, 0, 12),
            Child = panel
        };
        return new StackPanel { Children = { border } };
    }

    private static TextBlock Title(string text) => new()
    {
        Text = text,
        FontSize = 10,
        FontWeight = FontWeights.SemiBold,
        Foreground = Brush("#8A90A2"),
        HorizontalAlignment = HorizontalAlignment.Center,
        Margin = new Thickness(0, 3, 0, 1)
    };

    private static Button ActionButton(string text, Brush background) => new()
    {
        Content = text,
        Background = background,
        Foreground = Brushes.White,
        BorderBrush = background,
        BorderThickness = new Thickness(0),
        Padding = new Thickness(12, 11, 12, 11),
        FontSize = 12,
        FontWeight = FontWeights.SemiBold,
        Cursor = System.Windows.Input.Cursors.Hand
    };

    private static SolidColorBrush Brush(string color) => new((Color)ColorConverter.ConvertFromString(color));
}

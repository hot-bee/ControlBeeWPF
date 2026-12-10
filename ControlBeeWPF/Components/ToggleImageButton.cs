using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Button = System.Windows.Controls.Button;
using Image = System.Windows.Controls.Image;

namespace ControlBeeWPF.Components;

public class ToggleImageButton : Button, INotifyPropertyChanged
{
    private readonly DockPanel _offContent;
    private readonly DockPanel _onContent;
    private readonly WrapPanel _offWords = CreateWordPanel();
    private readonly WrapPanel _onWords = CreateWordPanel();
    private string _text = "";
    private bool _isChecked;

    public string Text
    {
        get => _text;
        set
        {
            _text = value;
            FillWords(_offWords, value);
            FillWords(_onWords, value);
            AutomationProperties.SetName(this, value);
        }
    }

    public ToggleImageButton(BitmapImage offImage, BitmapImage onImage, string text)
    {
        _offContent = new DockPanel();
        _offContent.Children.Add(
            new Image
            {
                Source = offImage,
                Width = 16,
                Height = 16,
            }
        );
        _offContent.Children.Add(_offWords);

        _onContent = new DockPanel();
        _onContent.Children.Add(
            new Image
            {
                Source = onImage,
                Width = 16,
                Height = 16,
            }
        );
        _onContent.Children.Add(_onWords);

        Text = text;
        Content = _offContent;
    }

    private static WrapPanel CreateWordPanel() =>
        new() { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(5, 0, 0, 0) };

    // WPF breaks Hangul between any two syllables; one TextBlock per word breaks only at spaces.
    private static void FillWords(WrapPanel panel, string text)
    {
        panel.Children.Clear();
        foreach (var word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            panel.Children.Add(new TextBlock { Text = word, Margin = new Thickness(0, 0, 4, 0) });
    }

    public bool IsChecked
    {
        get => _isChecked;
        set
        {
            if (SetField(ref _isChecked, value))
                Content = _isChecked ? _onContent : _offContent;
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected override void OnClick()
    {
        base.OnClick();
        IsChecked = !IsChecked;
    }

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}

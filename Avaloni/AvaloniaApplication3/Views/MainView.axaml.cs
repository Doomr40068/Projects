using Avalonia.Controls;
using LibVLCSharp.Shared;
using System;
using System.Threading.Tasks;

namespace AvaloniaApplication3.Views;

public partial class MainView : UserControl
{
/*    private LibVLC MainLibVLC { get; set; } = null!;
    private MediaPlayer MainMediaPlayer { get; set; } = null!;
    private Media _media;*/

    public MainView()
    {
        InitializeComponent();
    }

/*    private async Task LoadMusicAsync()
    {
        try
        {

            Core.Initialize();

            MainLibVLC = new LibVLC();
            MainMediaPlayer = new MediaPlayer(MainLibVLC);

            _media = new Media(MainLibVLC, new Uri("https://www.dropbox.com/scl/fi/8d85ytj95gvz582rrmiz6/EverLove.mp3?rlkey=zwmapb6m04ncq6defcix3vpaa&st=4jusnu4t&dl=1"));

            MainMediaPlayer.Media = _media;
            MainMediaPlayer.Volume = 40;
            MainMediaPlayer.Play();

            await Task.Delay(1000);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка воспроизведения: {ex.Message}");
        }
    }

    public void StopMusic()
    {
        MainMediaPlayer.Pause();
    }

    public void StartMusic()
    {
        MainMediaPlayer.Play();
    }

    public void Dispose()
    {
        MainMediaPlayer?.Stop();
        _media?.Dispose();
        MainMediaPlayer?.Dispose();
        MainLibVLC?.Dispose();
    }*/
}
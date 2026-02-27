using Avalonia.Media.Imaging;
using ReactiveUI.Fody.Helpers;
using ReactiveUI;
using System.Collections.Generic;
using System.Windows.Input;
using System;
using Avalonia;
using LibVLCSharp.Shared;
using Avalonia.Platform;
using AvaloniaApplication3.Views;
using System.Diagnostics;
using System.Threading.Tasks;

namespace AvaloniaApplication3.ViewModels;

public class MainViewModel : ViewModelBase
{
    private LibVLC MainLibVLC { get; set; } = null!;
    private MediaPlayer MainMediaPlayer { get; set; } = null!;
    private Media _media;
    private MediaPlayer SubMediaPlayer { get; set; } = null!;

    [Reactive] public string TextButton { get; set; } = "Начать игру";

    [Reactive]
    public bool DontEven { get; set; }
    [Reactive]
    public bool EvenNum { get; set; }
    public List<Bitmap> Images { get; } = new List<Bitmap>();
    [Reactive]
    public Bitmap? Smeshariki { get; set; }
    [Reactive] public Bitmap TestImage { get; set; }

    public MainViewModel()
    {
        LoadMusicAsync();

        Core.Initialize();
        MainLibVLC = new LibVLC();
        MainMediaPlayer = new MediaPlayer(MainLibVLC);
        SubMediaPlayer = new MediaPlayer(MainLibVLC);

        var res = Application.Current.Resources;
        var img = res.TryGetValue("Music", out var BackImg1);
        int count = 0;

        Media media1 = new Media(MainLibVLC, new Uri("https://www.dropbox.com/scl/fi/z8h34f0e57dkrq3ab3g8y/Win.mp3?rlkey=anin0lmjj370ikmbj8fdhbdy2&st=pgklo2bj&dl=1"));
        Media media2 = new Media(MainLibVLC, new Uri("https://www.dropbox.com/scl/fi/b6hjyuf3hg3lb57o6bh7x/lose2-1.mp3?rlkey=jfrbpz76vkucuico58lqcqguq&st=mgu8hqa8&dl=1"));

        TestImage = BackImg1 as Bitmap;
        Random rnd = new Random();
        MainView da = new MainView();
        LoadImages();

        if (Images.Count == 0)
        {
            Debug.WriteLine("Не было загружено ни одного изображения!");
        }
        Smeshariki = Images[rnd.Next(0, Images.Count)];
        text = "Давай сыграем в игру чёт нечёт";

        StartGame = ReactiveCommand.Create(() =>
        {
            if (Images.Count > 0)
            {
                Smeshariki = Images[rnd.Next(0, Images.Count)];
            }
            DontEven = true;
            EvenNum = true;
            number = rnd.Next(1, 101);
            text = "Ура, я загадал отгадай чётное или не чётное!";
            MainMediaPlayer.Play();
        });

        even = ReactiveCommand.Create(() =>
        {
            MainMediaPlayer.Stop();
            if (number % 2 == 0)
            {
              
                SubMediaPlayer.Volume = 80;
                SubMediaPlayer.Pause();
                SubMediaPlayer.Media = media1;
                SubMediaPlayer.Play();
                text = $"Ты угадал моё число {number}";
                DontEven = false;
            }
            else
            {
                SubMediaPlayer.Volume = 80;
                SubMediaPlayer.Pause();
                SubMediaPlayer.Media = media2;
                SubMediaPlayer.Play();
                text = $"Ты не угадал моё число {number}";
                DontEven = false;
            }
            TextButton = "Ещё раз";
        });

        odd = ReactiveCommand.Create(() =>
        {
            MainMediaPlayer.Stop();
            if (number % 2 != 0)
            {
                SubMediaPlayer.Volume = 80;
                SubMediaPlayer.Pause();
                SubMediaPlayer.Media = media1;
                SubMediaPlayer.Play();
                text = $"Ты угадал моё число {number}";
                EvenNum = false;
            }
            else
            {
                SubMediaPlayer.Volume = 80;
                SubMediaPlayer.Pause();
                SubMediaPlayer.Media = media2;
                SubMediaPlayer.Play();
                text = $"Ты не угадал моё число {number}";
                EvenNum = false;
            }
            TextButton = "Ещё раз";
        });
    }

    private void LoadImages()
    {
        var uris = new[]
        {
            "avares://AvaloniaApplication3/Assets/crosh.png",
            "avares://AvaloniaApplication3/Assets/Ezhize.png",
            "avares://AvaloniaApplication3/Assets/Kopatich.png",
            "avares://AvaloniaApplication3/Assets/pin.png",
            "avares://AvaloniaApplication3/Assets/Sovunia.png",
            "avares://AvaloniaApplication3/Assets/Svinia.png"
        };

        foreach (var uri in uris)
        {
            try
            {
                var bitmap = new Bitmap(AssetLoader.Open(new Uri(uri)));
                Images.Add(bitmap);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Не удалось загрузить изображение: {uri}, ошибка: {ex.Message}");
            }
        }
    }

    [Reactive]
    public ICommand StartGame { get; set; } = null!;

    [Reactive]
    public ICommand even { get; set; } = null!;

    [Reactive]
    public ICommand odd { get; set; } = null!;

    [Reactive]
    public string text { get; set; } = string.Empty;

    public int number { get; set; }
    public void Dispose()
    {
        if (MainMediaPlayer != null)
        {
            MainMediaPlayer?.Stop();
            _media?.Dispose();
            MainMediaPlayer?.Dispose();
            MainLibVLC?.Dispose();
        }
    }
    private async Task LoadMusicAsync()
    {
        try
        {
            Core.Initialize();

            MainLibVLC = new LibVLC();
            MainMediaPlayer = new MediaPlayer(MainLibVLC);

            _media = new Media(MainLibVLC, new Uri("https://www.dropbox.com/scl/fi/k3tcbtu6kndyx59gjsh7n/Home.mp3?rlkey=bdcbpokf6dsek4nbup7mo8ex0&st=jmvgo69w&dl=1"), ":input-repeat=65535");

            MainMediaPlayer.Media = _media;
            MainMediaPlayer.Volume = 80;


            MainMediaPlayer.EndReached += OnMediaEnded;

            MainMediaPlayer.Play();
            await Task.Delay(1000);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка воспроизведения: {ex.Message}");
        }
    }
    private void OnMediaEnded(object sender, EventArgs e)
    {
        MainMediaPlayer.Stop();
        MainMediaPlayer.Play();
    }
}

using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using AvaloniaApplication1.Views;
using LibVLCSharp.Shared;
using MsBox.Avalonia;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;
using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Input;

namespace AvaloniaApplication1.ViewModels;

public class MainViewModel : ViewModelBase
{

    [Reactive]
    public int Hours { get; set; } = DateTime.Now.Hour;
    [Reactive]
    public int Minutes { get; set; } = DateTime.Now.Minute;
    [Reactive]
    public int Seconds { get; set; } = DateTime.Now.Second;
    [Reactive]
    public ICommand Exit { get; set; } 

    public TimeSpan TimePickerHour { get; set;}
    public int TimePickerMinute { get; set;}
    private LibVLC MainLibVLC { get; set; } = null!;
    private MediaPlayer MainMediaPlayer { get; set; } = null!;
    
    public Media media;
    public MainViewModel()
    {

        Exit = ReactiveCommand.Create(() =>
        {
            Environment.Exit(0);
        });
        int ticks = 0;
        var TimerSecond = new DispatcherTimer();
        TimerSecond.Interval = TimeSpan.FromSeconds(1);
        TimerSecond.Tick += (sender, e) =>
        {
            Hours = DateTime.Now.Hour;
            Minutes = DateTime.Now.Minute;
            Seconds = DateTime.Now.Second;
            if (TimePickerHour.Hours == Hours && TimePickerHour.Minutes == Minutes && TimePickerHour.Seconds == Seconds)
            {
                Debug.WriteLine("LOX its not work");
                var box = MessageBoxManager.GetMessageBoxStandard("Проснись пж йоу", "WAKE UP");
                var result = box.ShowAsync();
                LoadMusicAsync();
            }
        };
        TimerSecond.Start();

    }
    private async Task LoadMusicAsync()
    {
        try
        {
            Core.Initialize();

            MainLibVLC = new LibVLC();
            MainMediaPlayer = new MediaPlayer(MainLibVLC);

            media = new Media(MainLibVLC, new Uri("https://www.dropbox.com/scl/fi/ir37wj18kq7d5w5dgau22/Alarm.mp3?rlkey=jsceykkkt7d4pyjqosoa3kdsm&st=wjyomhcc&dl=1"));
            Debug.WriteLine("Workd");
            MainMediaPlayer.Media = media;
            MainMediaPlayer.Play();

            await Task.Delay(1000);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка воспроизведения: {ex.Message}");
        }
    }

}

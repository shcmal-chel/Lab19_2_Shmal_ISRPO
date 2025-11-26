using ReactiveUI;

namespace Lab_19_2.ViewModels;

public class MainViewModel : ViewModelBase
{
    public int _counter;
    public int Counter
    {
        get => _counter;
        set => this.RaiseAndSetIfChanged(ref _counter, value);
    }
}

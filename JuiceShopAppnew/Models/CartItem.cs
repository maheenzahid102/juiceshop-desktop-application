using System.ComponentModel;

public class CartItem : INotifyPropertyChanged
{
    private int quantity;

    public string Name { get; set; }
    public decimal Price { get; set; }

    public int Quantity
    {
        get => quantity;
        set
        {
            quantity = value;
            OnPropertyChanged(nameof(Quantity));
            OnPropertyChanged(nameof(Total));
            OnPropertyChanged(nameof(Display));
        }
    }

    public decimal Total => Price * Quantity;

    public string Display => $"{Name} - Qty: {Quantity} - Total: {Total}";

    public event PropertyChangedEventHandler PropertyChanged;

    protected void OnPropertyChanged(string name)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
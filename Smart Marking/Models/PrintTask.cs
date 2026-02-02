using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Smart_Marking
{
    public class PrintTask : INotifyPropertyChanged
    {
        public string Name { get; set; }
        public DateTime ExpiryDate { get; set; }

        public DateTime StartDate { get; set; }
        public string ExpiryString => ExpiryDate.ToString("dd.MM HH:mm");

        private int _quantity;
        public int Quantity
        {
            get => _quantity;
            set
            {
                _quantity = value;
                OnPropertyChanged(); // Это заставит цифру в чеке обновиться
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
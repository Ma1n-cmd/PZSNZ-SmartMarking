using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Runtime.CompilerServices;

namespace Smart_Marking
{
    public partial class Product : INotifyPropertyChanged
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int ShelfLifeHours { get; set; }
        public string Category { get; set; }

        private int _quantityToPrepare;
        public int QuantityToPrepare
        {
            get => _quantityToPrepare;
            set
            {
                _quantityToPrepare = value;
                OnPropertyChanged();
            }
        }

        public Product() { }

        public Product(string name, int shelfLifeHours, string category)
        {
            Name = name;
            ShelfLifeHours = shelfLifeHours;
            Category = category;
            QuantityToPrepare = 0;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        public string DisplayExpiryDate
        {
            get
            {
                DateTime now = DateTime.Now;
                DateTime startPoint = (now.Hour < 11) ? now : now.Date.AddDays(1).AddHours(11);
                return startPoint.AddHours(ShelfLifeHours).ToString("dd.MM HH:mm");
            }
        }
    }
}

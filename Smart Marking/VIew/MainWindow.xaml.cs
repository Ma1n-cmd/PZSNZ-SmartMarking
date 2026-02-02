using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Serialization;

namespace Smart_Marking
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            try
            {
                InitializeComponent();

                this.DataContext = new Smart_Marking.ViewModel.MainViewModel();
            }
            catch (Exception ex)
            {
                Exception realError = ex;
                while (realError.InnerException != null) realError = realError.InnerException;

                MessageBox.Show($"Корень ошибки: {realError.Message}\n\nСтек вызова: {realError.StackTrace}");
            }
        }

    }
}
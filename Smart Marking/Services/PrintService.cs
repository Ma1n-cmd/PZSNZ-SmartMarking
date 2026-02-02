using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using Smart_Marking.Models;

namespace Smart_Marking.Services
{
    public class PrintService
    {
        public void Print(IEnumerable<PrintTask> tasks, DataTemplate template)
        {
            PrintDialog pd = new PrintDialog();
            if(pd.ShowDialog() == true)
            {
                foreach(var task in tasks)
                {
                    for(int i = 0; i < task.Quantity; i++) {
                        var visual = new ContentControl
                        {
                            Content = task,
                            ContentTemplate = template
                        };
                        visual.Measure(new Size(220, 150));
                        visual.Arrange(new Rect(new Point(0, 0), visual.DesiredSize));
                        visual.UpdateLayout();
                        pd.PrintVisual(visual, "Маркировка");
                    }
                }
            }
        }
    }
}

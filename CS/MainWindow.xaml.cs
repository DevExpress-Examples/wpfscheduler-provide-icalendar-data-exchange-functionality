using DevExpress.Xpf.Scheduling.iCalendar;
using Microsoft.Win32;
using System.IO;
using System.Windows;

namespace WpfApplication1 {
    public partial class MainWindow : Window {
        public MainWindow() {
            InitializeComponent();
        }
        #region #Import_Button
        private void Import_Button_Click(object sender, RoutedEventArgs e) {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "iCalendar files (*.ics)|*.ics";
            dialog.FilterIndex = 1;
            if (dialog.ShowDialog() != true)
                return;

            using (Stream stream = dialog.OpenFile()) {
                ImportAppointments(stream);
            }
        }
        #endregion #Import_Button

        #region #Import_Drop
        private void schedulerControl1_PreviewDragOver(object sender, DragEventArgs e) {
            if (!e.Data.GetDataPresent(DataFormats.FileDrop))
                return;
            // The Scheduler rejects unknown data formats. Handle the preview event to accept files.
            e.Effects = DragDropEffects.Copy;
            e.Handled = true;
        }
        private void schedulerControl1_Drop(object sender, DragEventArgs e) {
            string[] fileNames = e.Data.GetData(DataFormats.FileDrop) as string[];
            if (fileNames == null || fileNames.Length == 0)
                return;

            foreach (string fileName in fileNames) {
                if (File.Exists(fileName)) {
                    using (Stream stream = File.OpenRead(fileName)) {
                        ImportAppointments(stream);
                    }
                }
            }
        }
        #endregion #Import_Drop

        #region #Import
        private void ImportAppointments(Stream stream) {
            if (stream == null)
                return;
            ICalendarImporter importer = new ICalendarImporter(schedulerControl1);
            importer.Import(stream);
        }
        #endregion #Import

        #region #Export
        private void Export_Button_Click(object sender, RoutedEventArgs e) {
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "iCalendar files (*.ics)|*.ics";
            dialog.FilterIndex = 1;
            if (dialog.ShowDialog() == true) {
                using (Stream stream = dialog.OpenFile()) {
                    ExportAppointments(stream);
                }
            }
        }
        void ExportAppointments(Stream stream) {
            if (stream == null)
                return;
            ICalendarExporter exporter = new ICalendarExporter(schedulerControl1);
            exporter.ProductIdentifier = "-//Developer Express Inc.//DXScheduler iCalendarExchange Example//EN";
            exporter.Export(stream);
        }
        #endregion #Export

    }
}

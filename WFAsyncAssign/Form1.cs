namespace WFAsyncAssign
{
    public partial class Form1 : Form
    {
        /*
Задание 3 Оконное приложение позволяет  выбрать директорию и асинхронно (async) выдать в листбокс (через контекст синхронізації) инфу о файлах созданных в этом году, форма не блокируется
Вызовите этот асинхронный метод с continuation -----  MessageBox  файлы определены
 */
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSelectFolder_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    string selectedPath = dialog.SelectedPath;
                    listBoxFiles.Items.Clear();

                    ProcessDirectoryAsync(selectedPath);
                }
            }//
        }
        private Task ProcessDirectoryAsync(string path)
        {
            var uiContext = SynchronizationContext.Current;

            Task processingTask = Task.Run(() =>
            {
                string[] files = Directory.GetFiles(path);
                int currentYear = DateTime.Now.Year;

                foreach (var file in files)
                {
                    FileInfo fi = new FileInfo(file);

                    if (fi.CreationTime.Year == currentYear)
                    {
                        Thread.Sleep(50);

                        uiContext.Post(state =>
                        {
                            string fileName = (string)state;
                            listBoxFiles.Items.Add(fileName);
                        }, fi.Name);
                    }
                }
            });

            processingTask.ContinueWith(t =>
            {
                if (t.IsFaulted)
                {
                    MessageBox.Show("Произошла ошибка: " + t.Exception.InnerException.Message);
                }
                else
                {
                    MessageBox.Show("Файлы все найднены. Файлы с этого года будут выписаны в список");
                }
            }, TaskScheduler.FromCurrentSynchronizationContext());

            return processingTask;
        }

    }
}

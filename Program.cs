using System;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using Tesseract;

class Program
{
    private static NotifyIcon trayIcon;
    private static CancellationTokenSource cancellationTokenSource;
    private static bool isMonitoringEnabled = false;
    private static string language = "eng+rus";

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        // Создаем скрытую форму
        Form hiddenForm = new Form
        {
            WindowState = FormWindowState.Minimized, 
            ShowInTaskbar = false 
        };

        Icon appIcon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);

   
        trayIcon = new NotifyIcon
        {
            Icon = appIcon, 
            Visible = true,
            Text = "Screen to Text"
        };

        ContextMenuStrip trayMenu = new ContextMenuStrip();
        trayMenu.Items.Add("Открыть папку", null, OpenFolder);
        trayMenu.Items.Add("Просмотреть код", null, OnViewCodeClick);
        trayMenu.Items.Add("Выход", null, OnExitClick);
        trayMenu.Items.Add("En/Ru", null, LanguageChange);

        ToolStripMenuItem toggleMonitoringMenuItem = new ToolStripMenuItem("Включить мониторинг", null, ToggleMonitoring);
        trayMenu.Items.Insert(2, toggleMonitoringMenuItem); 

        trayIcon.ContextMenuStrip = trayMenu;

        hiddenForm.Load += (s, e) =>
        {
           
        };
        StartClipboardMonitoring();

        Application.Run(hiddenForm); 
    }

    private static void OpenFolder(object sender, EventArgs e)
    {
        string programDirectory = AppDomain.CurrentDomain.BaseDirectory;

        Process.Start(new ProcessStartInfo
        {
            FileName = programDirectory,
            UseShellExecute = true, 
            Verb = "open"
        });
    }

    private static void OnViewCodeClick(object sender, EventArgs e)
    {
        string exeDirectory = AppDomain.CurrentDomain.BaseDirectory;
        string filePath = Path.Combine(exeDirectory, "ConsoleApp.lnk");

        if (File.Exists(filePath))
        {
            Process.Start(filePath);
        }
        else
        {
            MessageBox.Show("Файл не найден: " + filePath);
        }
    }

    private static void LanguageChange(object sender, EventArgs e)
    {
        if (language == "eng+rus")
        {
            language = "eng";
            ((ToolStripMenuItem)sender).Text = "En";
            return;
        }

        if (language == "eng")
        {
            language = "rus";
            ((ToolStripMenuItem)sender).Text = "Ru";
            return;
        }

        if (language == "rus")
        {
            language = "eng+rus";
            ((ToolStripMenuItem)sender).Text = "En/Ru";
            return;
        }
    }

    private static void OnExitClick(object sender, EventArgs e)
    {
        if (cancellationTokenSource != null)
        {
            cancellationTokenSource.Cancel();
        }

        trayIcon.Visible = false;
        Application.Exit();
    }

    private static void ToggleMonitoring(object sender, EventArgs e)
    {
        if (isMonitoringEnabled)
        {
            if (cancellationTokenSource != null)
            {
                cancellationTokenSource.Cancel();
            }

            ((ToolStripMenuItem)sender).Text = "Включить мониторинг";
            isMonitoringEnabled = false;
        }
        else
        {
            cancellationTokenSource = new CancellationTokenSource();
            ((ToolStripMenuItem)sender).Text = "Выключить мониторинг";
            isMonitoringEnabled = true;
        }
    }

    private static async Task StartClipboardMonitoring()
    {
        Image previousImage = null;

        while (true)
        {
            try
            {
                if (isMonitoringEnabled)
                {
                    Console.WriteLine("Ожидание изменения изображения...");

                    Image currentImage = Clipboard.GetImage();
                    if (currentImage != null)
                    {
                        if (!AreImagesEqual(previousImage, currentImage))
                        {
                            Console.WriteLine("Изображение изменилось.");

                            ProcessImage(currentImage);

                            previousImage = currentImage;
                        }
                    }
                }

                await Task.Delay(1000);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

        }
    }

    private static void ProcessImage(Image image)
    {
        string exeDirectory = AppDomain.CurrentDomain.BaseDirectory;
        string tessDataPath = Path.Combine(exeDirectory, "tessdata");

        using (var engine = new TesseractEngine(tessDataPath, language, EngineMode.Default))
        {
            using (var pix = ImageToPix(image))
            {
                using (var page = engine.Process(pix))
                {
                    string recognizedText = page.GetText().Trim();
                    if (!string.IsNullOrEmpty(recognizedText))
                    {
                        Clipboard.SetText(recognizedText);
                        Console.WriteLine("Текст скопирован в буфер обмена.");
                    }
                }
            }
        }
    }

    private static Pix ImageToPix(Image image)
    {
        using (var ms = new MemoryStream())
        {
            image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
            byte[] imageBytes = ms.ToArray();
            return Pix.LoadFromMemory(imageBytes);
        }
    }

    private static bool AreImagesEqual(Image img1, Image img2)
    {
        if (img1 == null || img2 == null)
            return false;

        using (var ms1 = new MemoryStream())
        using (var ms2 = new MemoryStream())
        {
            img1.Save(ms1, System.Drawing.Imaging.ImageFormat.Png);
            img2.Save(ms2, System.Drawing.Imaging.ImageFormat.Png);

            byte[] bytes1 = ms1.ToArray();
            byte[] bytes2 = ms2.ToArray();

            if (bytes1.Length != bytes2.Length)
                return false;

            for (int i = 0; i < bytes1.Length; i++)
                if (bytes1[i] != bytes2[i])
                    return false;

            return true;
        }
    }
}
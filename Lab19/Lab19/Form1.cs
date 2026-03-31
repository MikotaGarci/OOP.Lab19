using System;
using System.Drawing;
using System.Management;
using System.Windows.Forms;

namespace Lab19
{
    public partial class Form1 : Form
    {
        ComboBox cmbCategory;
        Button btnGetInfo;
        RichTextBox rtbOutput;

        public Form1()
        {
            this.Text = "Інформація про систему (WMI)";
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            InitUI();
        }

        private void InitUI()
        {
            Label lbl = new Label() { Text = "Оберіть компонент:", Left = 10, Top = 15, Width = 150 };

            cmbCategory = new ComboBox() { Left = 160, Top = 12, Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
            // Всі компоненти
            cmbCategory.Items.AddRange(new string[] {
                "Процесор (CPU)",
                "Відеокарта (GPU)",
                "Жорсткі диски",
                "Материнська плата",
                "BIOS",
                "Мережеві адаптери",
                "Оперативна пам'ять (RAM)"
            });
            cmbCategory.SelectedIndex = 0;

            btnGetInfo = new Button() { Text = "Отримати інформацію", Left = 420, Top = 10, Width = 150, BackColor = Color.LightGreen };
            btnGetInfo.Click += BtnGetInfo_Click;

            rtbOutput = new RichTextBox() { Left = 10, Top = 50, Width = 560, Height = 400, ReadOnly = true, Font = new Font("Consolas", 10) };

            this.Controls.AddRange(new Control[] { lbl, cmbCategory, btnGetInfo, rtbOutput });
        }

        private void BtnGetInfo_Click(object sender, EventArgs e)
        {
            rtbOutput.Clear();
            string category = cmbCategory.SelectedItem.ToString();

            // Виклик відповідних класів WMI залежно від вибору
            switch (category)
            {
                case "Процесор (CPU)":
                    GetWmiInfo("Win32_Processor", new string[] { "Name", "Manufacturer", "Description", "NumberOfCores" });
                    break;
                case "Відеокарта (GPU)":
                    GetWmiInfo("Win32_VideoController", new string[] { "Name", "VideoProcessor", "DriverVersion", "AdapterRAM" });
                    break;
                case "Жорсткі диски":
                    GetWmiInfo("Win32_DiskDrive", new string[] { "Model", "Size", "InterfaceType" });
                    break;
                case "Материнська плата":
                    GetWmiInfo("Win32_BaseBoard", new string[] { "Product", "Manufacturer", "SerialNumber" });
                    break;
                case "BIOS":
                    GetWmiInfo("Win32_BIOS", new string[] { "Manufacturer", "Name", "Version" });
                    break;
                case "Мережеві адаптери":
                    GetWmiInfo("Win32_NetworkAdapter", new string[] { "Name", "MACAddress", "AdapterType" }, "WHERE PhysicalAdapter=True");
                    break;
                case "Оперативна пам'ять (RAM)":
                    GetWmiInfo("Win32_PhysicalMemory", new string[] { "Manufacturer", "Capacity", "Speed" });
                    break;
            }
        }

        // Для отримання даних з WMI
        private void GetWmiInfo(string wmiClass, string[] properties, string condition = "")
        {
            try
            {
                string query = $"SELECT * FROM {wmiClass} {condition}";
                ManagementObjectSearcher searcher = new ManagementObjectSearcher(query);

                int count = 1;
                foreach (ManagementObject obj in searcher.Get())
                {
                    rtbOutput.AppendText($"--- Елемент {count} ({wmiClass}) ---\n");
                    foreach (string prop in properties)
                    {
                        try
                        {
                            string value = obj[prop]?.ToString() ?? "Невідомо";

                            // Перевід байтів у Гігабайти
                            if ((prop == "Size" || prop == "Capacity" || prop == "AdapterRAM") && long.TryParse(value, out long bytes))
                            {
                                value = $"{bytes / (1024 * 1024 * 1024)} ГБ ({bytes} байт)";
                            }

                            rtbOutput.AppendText($"{prop}: {value}\n");
                        }
                        catch { }
                    }
                    rtbOutput.AppendText("\n");
                    count++;
                }
                if (count == 1) rtbOutput.AppendText("Інформацію не знайдено.\n");
            }
            catch (Exception ex)
            {
                rtbOutput.AppendText($"Помилка WMI: {ex.Message}\n\n Переконайтеся, що ви встановили пакет System.Management через NuGet!");
            }
        }
    }
}
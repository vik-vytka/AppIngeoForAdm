using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Ingeo;
using IngeoUtils.VisibleSet;
using InScripting;
using System.IO;
using System.Xml.Serialization;
using IngeoUtils.VisibleArea;
using IngeoUtils.IngeoConvert;

namespace AppIngeoForAdm.VisibleSet
{
    public partial class VisibleSetForm : Form
    {
        [DllImport("user32.dll")]
        private static extern IntPtr SetParent(IntPtr ChildHandle, IntPtr ParentHandle);
        private IIngeoTaskPanel FTaskPanel = null;
        private IIngeoApplication app;
        private string currentDir;
        private List<config> configXML; //источник данных для комбобокса с xml
        private IngeoUtils.VisibleSet.VisibleSet visibleSet;
        private string baseVisibleSet; //путь к базовому xml с наборами видимости
        private string configVisiblePath;
        private Dictionary<string, string> dictDataSetSourse; //источник данных для комбобокса с проектами
        private Project currentProject;

        public VisibleSetForm()
        {
            IngeoApp ingeoApp = IngeoApp.getInstance();
            app = ingeoApp.app;
            ShowInTaskbar = false;
            InitializeComponent();
            FTaskPanel = app.MainWindow.CreateTaskPanel("TaskPanel", "Модули МКУ Архитектура");

            SetParent(Handle, new IntPtr(FTaskPanel.WindowHandle));
            WindowState = FormWindowState.Maximized;
            FTaskPanel.Activate();
            currentDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Integro", "Ingeo", "UserSetVisibleData");
            if (!Directory.Exists(currentDir))
            {
                Directory.CreateDirectory(currentDir);
                Message($"Для хранения пользовательских наборов видимости была создана папка {currentDir}");
            }
            configXML = new List<config>();
            baseVisibleSet = Path.Combine(currentDir, "SetVisible.xml");
            configVisiblePath = Path.Combine(currentDir, "configSetVisible.xml");
            CreateBaseVisibleSet();
            LoadConfig();
            currentProject = new Project();
            UpdateBoxXML();
        }

        //Закрыть форму
        private void button1_Click(object sender, EventArgs e)
        {
            Marshal.ReleaseComObject(FTaskPanel);
            this.Close();
        }

        //загружаем ссылки на файлы хранения наборов видимости в список configXML
        private void LoadConfig()
        {
            if (File.Exists(configVisiblePath))
            {
                CleareConfigVisible();
                using (FileStream fs = new FileStream(configVisiblePath, FileMode.Open))
                {
                    XmlSerializer formater = new XmlSerializer(typeof(List<config>));
                    configXML = (List<config>)formater.Deserialize(fs);
                    if (configXML.Count() == 0)
                    {
                        config config = new config(0, baseVisibleSet, "по умолчанию");
                        configXML.Add(config);
                    }
                }
            }
            else
            {
                using (FileStream fs = new FileStream(configVisiblePath, FileMode.Create))
                {
                    config config = new config(0, baseVisibleSet, "по умолчанию");
                    configXML.Add(config);
                }
            }            
            SaveConfig();
        }

        //Очищает configFile от несуществующих xml
        private void CleareConfigVisible()
        {
            using (FileStream fs = new FileStream(configVisiblePath, FileMode.Open))
            {
                XmlSerializer formater = new XmlSerializer(typeof(List<config>));
                configXML = (List<config>)formater.Deserialize(fs);
                List<config> listXML = new List<config>();
                int count = 0;
                foreach (config config in configXML)
                {
                    if (File.Exists(config.path))
                    {
                        config.id = count;
                        listXML.Add(config);
                    }
                    else
                    {
                        DialogResult result = MessageBox.Show(
                            $"Файл {config.name} не найден. Удалить из списка?",
                            "Сообщение",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question,
                            MessageBoxDefaultButton.Button1);
                        if (result == DialogResult.Yes)
                        {
                            count--;
                        }
                        else
                        {
                            config.id = count;
                            listXML.Add(config);
                        }
                    }
                    count++;
                }
                configXML = listXML;
            }
            SaveConfig();
        }

        //сохраняем изменения в файле config
        private void SaveConfig()
        {
            File.Copy(configVisiblePath, configVisiblePath + "c", true);
            XmlSerializer formater = new XmlSerializer(typeof(List<config>));
            using (FileStream fs = new FileStream(configVisiblePath, FileMode.Create))
            {
                formater.Serialize(fs, configXML);
            }
        }

        //Создаем/открываем новый файл набора видимости, добавляем в список и конфиг
        private void button2_Click(object sender, EventArgs e)
        {
            string pathXML = textBox1.Text;
            if (!pathXML.EndsWith(".xml"))
            {
                pathXML += ".xml";
            }
            FileInfo fi = new FileInfo(pathXML);
            string nameXML = fi.Name.Substring(0, fi.Name.Length - 4);

            if (!configXML.Exists(c => c.path == pathXML))
            {
                //если файл существует добавляем в config и список configXML, обновляем комбобокс, иначе создаем новый xml
                if (File.Exists(pathXML))
                {
                    configXML.Add(new config { id = configXML.Count, path = pathXML, name = nameXML });
                    SaveConfig();
                    UpdateBoxXML(configXML.Count() - 1);
                }
                else
                {
                    if (fi.Directory.Exists)
                    {
                        IngeoUtils.VisibleSet.VisibleSet.CreateXML(pathXML);
                        configXML.Add(new config { id = configXML.Count, path = pathXML, name = nameXML });
                        SaveConfig();
                        UpdateBoxXML(configXML.Count() - 1);
                    }
                    else
                    {
                        MessageBox.Show("Папка для хранения набора видимости не найдена");
                    }
                }
            }
        }

        //удаляем файл набора видимости из списка и конфига
        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Вы уверены в том что хотите удалить XML хранилище",
                "Предупреждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);
            if (result == DialogResult.Yes)
            {
                config config = (config)comboBox1.SelectedItem;
                configXML.Remove(config);
                SaveConfig();
                UpdateBoxXML();
            }
        }

        //создаем базовый xml с наборами видимости
        private void CreateBaseVisibleSet()
        {            
            if (!File.Exists(baseVisibleSet))
            {
                IngeoUtils.VisibleSet.VisibleSet.CreateXML(baseVisibleSet);
            }
        }

        //Заполняем комбобокс с xml
        private void UpdateBoxXML(int index = 0)
        {
            BindingSource source = new BindingSource(configXML, null);
            comboBox1.DataSource = source;
            comboBox1.DisplayMember = "name";
            comboBox1.ValueMember = "id";
            comboBox1.SelectedItem = comboBox1.Items[index];
        }

        //заполняем комбобокс с проектами и проверяем доступ к кнопкам редактирования наборов видимости
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateComboboxVisibleSet();
        }

        //обновляем комбобокс с проектами
        private void UpdateComboboxVisibleSet()
        {
            dictDataSetSourse = new Dictionary<string, string>();
            config config = (config)comboBox1.SelectedItem;
            visibleSet = new IngeoUtils.VisibleSet.VisibleSet(app, config.path);
            visibleSet.alert += Message;
            if (File.Exists(config.path))
            {
                UpdateBoxProjects();
            }
            else
            {
                MessageBox.Show($"Файл {config.name} не найден ({config.path})");
            }
        }

        //Если включен xml по умолчанию, то кнопки редактирования набора видимости доступны
        private void OnOffButtons()
        {
            button4.ForeColor = SystemColors.ControlText;
            bool flag = comboBox1.SelectedIndex == 0 ? true : false;
            button5.Enabled = flag ? true : false;
            button6.Enabled = flag ? true : false;
            button7.Enabled = flag ? true : false;
            button8.Enabled = flag ? true : false;
            button28.Enabled = flag ? true : false;
            button4.Enabled = true;

            KeyValuePair<string, string> proj = (KeyValuePair<string, string>)comboBox2.SelectedItem;
            if(proj.Value == "Пустой проект")
            {
                button4.Enabled = false;
                if (comboBox1.SelectedIndex == 0)
                {
                    button5.Enabled = false;
                    button6.Enabled = true;
                    button7.Enabled = false;
                    button8.Enabled = false;
                    button28.Enabled = false;
                }
            }
        }

        //Заполняем комбобокс с проектами
        private void UpdateBoxProjects()
        {
            visibleSet.OpenXML(); //загружаем xml с наборами видимости
            dictDataSetSourse.Clear();
            if (visibleSet.projects.Count() == 0)
            {
                dictDataSetSourse.Add(string.Empty, "Пустой проект");
            }
            else
            {
                foreach (XMLProject project in visibleSet.projects)
                {
                    dictDataSetSourse.Add(project.guid, project.name);
                }
            }
            BindingSource source = new BindingSource(dictDataSetSourse, null);

            comboBox2.DataSource = source;
            comboBox2.DisplayMember = "Value";
            comboBox2.ValueMember = "Key";
            comboBox2.SelectedItem = comboBox2.Items[0];
            OnOffButtons();
        }


        //добавляем набор видимости в xml
        private void button6_Click(object sender, EventArgs e)
        {            
            string guid, name;
            guid = Guid.NewGuid().ToString();
            name = comboBox2.Text;
            if (name == "Пустой проект")
            {
                MessageBox.Show("Выберите другое название");
            }
            else
            {
                visibleSet.AddVisibleSet(name, guid, false); //сохраняем новый набор видимости в xml
                UpdateBoxProjects();
                comboBox2.SelectedItem = comboBox2.Items[dictDataSetSourse.Count - 1];
            }
        }

        //удаляем набор видимости из xml
        private void button5_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Вы уверены в том что хотите удалить набор видимости",
                "Предупреждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);
            if (result == DialogResult.Yes)
            {
                visibleSet.RemoveVisibleSet(currentProject.guid);
                UpdateBoxProjects();
                OnOffButtons();
            }
        }

        //сохраняем набор видимости в xml
        private void button8_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Вы уверены в том что хотите сохранить набор видимости",
                "Предупреждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);
            if (result == DialogResult.Yes)
            {
                int currentIndex = currentProject.index;
                visibleSet.SaveVisibleSet(currentProject.name, currentProject.guid, false);
                UpdateBoxProjects();
                comboBox2.SelectedItem = comboBox2.Items[currentIndex];
            }
        }

        //переименовываем набор видимости в xml
        private void button7_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Вы уверены в том что хотите переименовать набор видимости",
                "Предупреждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);
            if (result == DialogResult.Yes)
            {
                string name;
                name = comboBox2.Text;
                if (name == "Пустой проект")
                {
                    MessageBox.Show("Выберите другое название");
                }
                else
                {
                    int currentIndex = currentProject.index;
                    visibleSet.RenameVisibleSet(name, currentProject.guid);
                    UpdateBoxProjects();
                    comboBox2.SelectedItem = comboBox2.Items[currentIndex];
                }
            }
        }

        //открываем проект
        private void button4_Click(object sender, EventArgs e)
        {
            KeyValuePair<string, string> proj = (KeyValuePair<string, string>)comboBox2.SelectedItem;
            textBox6.Clear();
            try
            {
                visibleSet.LoadProject(proj.Key);
                Message("Проект загружен");
                button4.ForeColor = Color.ForestGreen;
            }
            catch
            {
                Message("Ошибка загрузки проекта");
            }
        }

        //устанавливает видимость кнопок управления наборов видимости
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            currentProject.index = comboBox2.SelectedIndex;
            currentProject.guid = ((KeyValuePair<string, string>)comboBox2.SelectedItem).Key;
            currentProject.name = ((KeyValuePair<string, string>)comboBox2.SelectedItem).Value;
            OnOffButtons();
        }

        //выключить все карты
        private void button11_Click(object sender, EventArgs e)
        {
            foreach(IIngeoMapView mapView in app.ActiveProjectView.MapViews)
            {
                mapView.Visible = false;
            }
        }

        //включить все слои активной карты вместе со стилями
        private void button9_Click(object sender, EventArgs e)
        {
            foreach (IIngeoLayerView layerView in app.ActiveProjectView.ActiveMapView.LayerViews)
            {
                layerView.Visible = true;
                foreach (IIngeoStyleView styleView in layerView.StyleViews)
                {
                    styleView.Visible = true;
                }
            }
        }

        //выключить все слои активной карты
        private void button10_Click(object sender, EventArgs e)
        {
            foreach (IIngeoLayerView layerView in app.ActiveProjectView.ActiveMapView.LayerViews)
            {
                layerView.Visible = false;
            }
        }

        //включить все стили активного слоя
        private void button14_Click(object sender, EventArgs e)
        {
            foreach (IIngeoStyleView styleView in app.ActiveProjectView.ActiveLayerView.StyleViews)
            {
                styleView.Visible = true;
            }
        }

        //выключить все стили активного слоя
        private void button13_Click(object sender, EventArgs e)
        {
            foreach (IIngeoStyleView styleView in app.ActiveProjectView.ActiveLayerView.StyleViews)
            {
                styleView.Visible = false;
            }
        }

        private void VisibleSetForm_Load(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(button11, "Выключить все карты");
            toolTip1.SetToolTip(button9, "Включить все слои и стили");
            toolTip1.SetToolTip(button10, "Выключить все слои");
            toolTip1.SetToolTip(button14, "Включить все стили");
            toolTip1.SetToolTip(button13, "Выключить все стили");

            toolTip1.SetToolTip(button6, "Добавить новый набор видимости в xml");
            toolTip1.SetToolTip(button5, "Удалить набор видимости из xml");
            toolTip1.SetToolTip(button8, "Сохранить изменения в наборе видимости");
            toolTip1.SetToolTip(button7, "Переименовать набор видимости");
            toolTip1.SetToolTip(button4, "Загрузить набор видимости");

            toolTip1.SetToolTip(button2, "Добавить файл наборов видимости");
            toolTip1.SetToolTip(button3, "Удалить файл наборов видимости");

            toolTip1.SetToolTip(button12, "Поднять карту на одну позицию вверх");
            toolTip1.SetToolTip(button15, "Поднять карту на одну позицию вниз");
            toolTip1.SetToolTip(button17, "Поднять карту вверх");
            toolTip1.SetToolTip(button16, "Поднять карту вниз");
            toolTip1.SetToolTip(button19, "Поднять видимые карты вверх");
        }

        //поднять карту вверх
        private void button12_Click(object sender, EventArgs e)
        {
            if (app.ActiveProjectView.ActiveMapView.Index > 0)
            {
                app.ActiveProjectView.ActiveMapView.Index--;
            }
        }

        //опустить карту вниз
        private void button15_Click(object sender, EventArgs e)
        {
            if (app.ActiveProjectView.ActiveMapView.Index < app.ActiveProjectView.MapViews.Count - 1)
            {
                app.ActiveProjectView.ActiveMapView.Index++;
            }
        }

        //поднять карту на самый верх
        private void button17_Click(object sender, EventArgs e)
        {
            app.ActiveProjectView.ActiveMapView.Index = 0;
        }

        //опустить карту на самый низ
        private void button16_Click(object sender, EventArgs e)
        {
            app.ActiveProjectView.ActiveMapView.Index = app.ActiveProjectView.MapViews.Count - 1;
        }

        //поднять все видимые карты на самый вверх
        private void button19_Click(object sender, EventArgs e)
        {
            int index = 0;
            foreach(IIngeoMapView mapView in app.ActiveProjectView.MapViews)
            {
                if (mapView.Visible)
                {
                    mapView.Index = index++;
                }
            }
        }

        //Сохраняем xml хранилище в zip архив
        private void button20_Click(object sender, EventArgs e)
        {
            visibleSet.SaveArhchiv();
        }

        private bool CkeckVisibleMap(IIngeoMapView mapView)
        {
            bool result = true;
            foreach(IIngeoLayerView layerView in mapView.LayerViews)
            {
                if (!layerView.Visible)
                {
                    result = false;
                    break;
                }
                else
                {
                    if (!CkeckVisibleLayer(layerView))
                    {
                        result = false;
                        break;
                    }
                }
            }
            return result;
        }

        private bool CkeckVisibleLayer(IIngeoLayerView layerView)
        {
            bool result = true;
            foreach(IIngeoStyleView styleView in layerView.StyleViews)
            {
                if (!styleView.Visible)
                {
                    result = false;
                    break;
                }
            }
            return result;
        }

        //проверяем набор видимости pvc на наличие карт, слое, стилей
        private void button23_Click(object sender, EventArgs e)
        {
            string setPath = textBox2.Text;
            FileInfo fi = new FileInfo(setPath);
            string nameDir = fi.DirectoryName + "\\";
            string nameFile = fi.Name.Substring(0, fi.Name.Length - 4);
            SetVisiblePVC set = new SetVisiblePVC(app);
            textBox6.Clear();
            set.alert += Message;
            set.CheckPVC(setPath, checkBox2.Checked);
            MessageBox.Show("Готово");            
        }

        //открываем набор видимости pvc
        private void button24_Click(object sender, EventArgs e)
        {
            string setPath = textBox2.Text;
            SetVisiblePVC set = new SetVisiblePVC(app);
            textBox6.Clear();
            set.alert += Message;
            set.OpenPVC(setPath, checkBox2.Checked);
            MessageBox.Show("Готово");
        }

        private void CleareVisibleSet()
        {
            //очистить область видимости
            VisibleArea.Clear(app);
            VisibleArea.ClipOff(app);
        }

        //перестраивает набор видимости. Заменяет ID старых карт, на ID новых по списку из файла
        //структура файла: ID старой карты TAB ID новой карты. Названия слоев, стилей должны совпадать
        private void button28_Click(object sender, EventArgs e)
        {
            if (textBox4.Text != "")
            {
                string path = textBox4.Text;
                CopiedXMLProject copiedProj = new CopiedXMLProject();
                using(StreamReader sr = new StreamReader(path))
                {
                    string line;
                    while((line = sr.ReadLine()) != null)
                    {
                        string[] id = line.Split(new char[] { '\t' });
                        IIngeoVectorMap oldMap = (IIngeoVectorMap)app.ActiveDb.MapFromID(id[0]);
                        IIngeoVectorMap newMap = (IIngeoVectorMap)app.ActiveDb.MapFromID(id[1]);
                        CopiedXMLMap copiedMap = new CopiedXMLMap(oldMap.ID, newMap.ID);
                        foreach(IIngeoLayer oldLayer in oldMap.Layers)
                        {
                            foreach(IIngeoLayer newLayer in newMap.Layers)
                            {
                                if(oldLayer.Name == newLayer.Name)
                                {
                                    CopiedXMLLayer copiedLayer = new CopiedXMLLayer(oldLayer.ID, newLayer.ID);
                                    foreach(IIngeoStyle oldStyle in oldLayer.Styles)
                                    {
                                        foreach(IIngeoStyle newStyle in newLayer.Styles)
                                        {
                                            if(oldStyle.Name == newStyle.Name)
                                            {
                                                copiedLayer.styles.Add(oldStyle.ID, newStyle.ID);
                                            }
                                        }
                                    }
                                    copiedMap.layers.Add(copiedLayer);
                                }
                            }
                        }
                        copiedProj.maps.Add(copiedMap);
                    }
                }
                string guid = Guid.NewGuid().ToString();
                visibleSet.CreateRebuildXML(copiedProj, $"{path.Substring(0, path.Length - 4)}.xml");
                textBox6.Text = $"Набор видимости XML пересохранен: {path.Substring(0, path.Length - 4)}.xml";
            }
        }
       
        //Сортировка карт в проекте по алфавиту и обратно
        private void button31_Click(object sender, EventArgs e)
        {
            List<string> mapIDs = new List<string>();
            Dictionary<string, string> maps = new Dictionary<string, string>();
            foreach(IIngeoMapView mapView in app.ActiveProjectView.MapViews)
            {
                maps.Add(mapView.Map.ID, mapView.Map.Name);
            }
            Dictionary<string, string>.ValueCollection mapValues = maps.Values;
            List<string> mapNames = mapValues.ToList();
            mapNames.Sort();
            foreach(string name in mapNames)
            {
                KeyValuePair<string, string> keyValue =  maps.First(m => m.Value == name);
                mapIDs.Add(keyValue.Key);
                maps.Remove(keyValue.Key);
            }
            for (int i = 0; i < mapIDs.Count; i++)
            {
                IIngeoMapView mapView = app.ActiveProjectView.FindMapView(mapIDs[i]);
                mapView.Index = i;
            }
        }

        //выводить сообщение
        private void Message(string mes)
        {
            textBox6.Text += mes + "\r\n";
        }

        // копируем в буфер обмена guid
        private void button26_Click(object sender, EventArgs e)
        {
            textBox6.Clear();
            FindID.IDFacade ids = new FindID.IDFacade();
            ids.alert += Message;
            ids.CopyGUID();
        }

        // получаем информацию об объекте по ид
        private void button25_Click(object sender, EventArgs e)
        {
            textBox6.Clear();
            FindID.IDFacade ids = new FindID.IDFacade();
            ids.alert += Message;
            string id = Clipboard.GetText();
            ids.GetInfoObj(id);
        }

        // ставим в центр карты объект с указанным ид
        private void button22_Click(object sender, EventArgs e)
        {
            textBox6.Clear();
            FindID.IDFacade ids = new FindID.IDFacade();
            ids.alert += Message;
            string id = Clipboard.GetText();
            ids.FindObj(id);
        }

        // копируем в буфер обмена id
        private void button18_Click(object sender, EventArgs e)
        {
            textBox6.Clear();
            FindID.IDFacade ids = new FindID.IDFacade();
            ids.alert += Message;
            ids.CopyID();
        }
    }

    [Serializable]
    // класс для хранения информации о xml файле с наборами видимости
    public class config
    {
        public int id { get; set; } //порядковый номер 
        public string path { get; set; } //путь к xml файлу
        public string name { get; set; } //имя xml файла для отображения в форме

        public config() { }

        public config(int id, string path, string name)
        {
            this.id = id;
            this.path = path;
            this.name = name;
        }
    }
}

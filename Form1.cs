using System;
using System.Drawing;
using System.IO;
using System.Security.AccessControl;
using System.Windows.Forms;

namespace FileExplorer
{
    public partial class Form1 : Form
    {
        private TreeView treeViewDrives;
        private ListView listViewFiles;
        private TextBox txtPath;
        private ComboBox cmbFileFilter;
        private ComboBox cmbFolderFilter;
        private PictureBox pictureBoxPreview;
        private RichTextBox richTextBoxPreview;
        private PropertyGrid propertyGridInfo;
        private TabControl tabControl1;

        public Form1()
        {
            this.Text = "Провідник файлової системи";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            CreateControls();
            LoadDrives();
        }

        private void CreateControls()
        {
            Panel topPanel = new Panel() { Dock = DockStyle.Top, Height = 40 };
            Label lblPath = new Label() { Text = "Шлях:", Location = new Point(10, 10), Size = new Size(50, 25) };
            txtPath = new TextBox() { Location = new Point(60, 8), Size = new Size(600, 25), ReadOnly = true };
            topPanel.Controls.Add(lblPath);
            topPanel.Controls.Add(txtPath);
            this.Controls.Add(topPanel);

            Panel leftPanel = new Panel() { Dock = DockStyle.Left, Width = 300 };
            Label lblDrives = new Label() { Text = "Диски та папки:", Location = new Point(10, 10), Size = new Size(150, 25) };
            treeViewDrives = new TreeView() { Location = new Point(10, 40), Size = new Size(280, 500) };
            treeViewDrives.AfterSelect += TreeViewDrives_AfterSelect;
            leftPanel.Controls.Add(lblDrives);
            leftPanel.Controls.Add(treeViewDrives);
            this.Controls.Add(leftPanel);

            Panel centerPanel = new Panel() { Dock = DockStyle.Fill };
            
            Label lblFileFilter = new Label() { Text = "Фільтр файлів:", Location = new Point(10, 10), Size = new Size(80, 25) };
            cmbFileFilter = new ComboBox() { Location = new Point(100, 8), Size = new Size(150, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbFileFilter.Items.AddRange(new object[] { "*.*", "*.txt", "*.jpg;*.png;*.bmp", "*.exe", "*.pdf", "*.docx" });
            cmbFileFilter.SelectedIndex = 0;
            cmbFileFilter.SelectedIndexChanged += CmbFileFilter_SelectedIndexChanged;
            
            Label lblFolderFilter = new Label() { Text = "Фільтр папок:", Location = new Point(280, 10), Size = new Size(80, 25) };
            cmbFolderFilter = new ComboBox() { Location = new Point(370, 8), Size = new Size(150, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbFolderFilter.Items.AddRange(new object[] { "*", "System*", "Program*", "Windows*", "Users*" });
            cmbFolderFilter.SelectedIndex = 0;
            cmbFolderFilter.SelectedIndexChanged += CmbFolderFilter_SelectedIndexChanged;
            
            Button btnBack = new Button() { Text = "← Назад", Location = new Point(550, 6), Size = new Size(80, 30) };
            btnBack.Click += BtnBack_Click;
            
            listViewFiles = new ListView() { Location = new Point(10, 50), Size = new Size(620, 300), View = View.Details, FullRowSelect = true };
            listViewFiles.Columns.Add("Ім'я", 200);
            listViewFiles.Columns.Add("Розмір", 100);
            listViewFiles.Columns.Add("Дата зміни", 150);
            listViewFiles.Columns.Add("Тип", 150);
            listViewFiles.DoubleClick += ListViewFiles_DoubleClick;
            listViewFiles.SelectedIndexChanged += ListViewFiles_SelectedIndexChanged;
            
            tabControl1 = new TabControl() { Location = new Point(10, 360), Size = new Size(620, 280) };
            
            TabPage tabImage = new TabPage() { Text = "Графічний перегляд" };
            pictureBoxPreview = new PictureBox() { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom };
            tabImage.Controls.Add(pictureBoxPreview);
            
            TabPage tabText = new TabPage() { Text = "Текстовий перегляд" };
            richTextBoxPreview = new RichTextBox() { Dock = DockStyle.Fill, ReadOnly = true };
            tabText.Controls.Add(richTextBoxPreview);
            
            TabPage tabProperties = new TabPage() { Text = "Властивості" };
            propertyGridInfo = new PropertyGrid() { Dock = DockStyle.Fill };
            tabProperties.Controls.Add(propertyGridInfo);
            
            tabControl1.TabPages.Add(tabImage);
            tabControl1.TabPages.Add(tabText);
            tabControl1.TabPages.Add(tabProperties);
            
            centerPanel.Controls.Add(lblFileFilter);
            centerPanel.Controls.Add(cmbFileFilter);
            centerPanel.Controls.Add(lblFolderFilter);
            centerPanel.Controls.Add(cmbFolderFilter);
            centerPanel.Controls.Add(btnBack);
            centerPanel.Controls.Add(listViewFiles);
            centerPanel.Controls.Add(tabControl1);
            
            this.Controls.Add(centerPanel);
        }

        private void LoadDrives()
        {
            treeViewDrives.Nodes.Clear();
            DriveInfo[] drives = DriveInfo.GetDrives();
            foreach (DriveInfo drive in drives)
            {
                TreeNode node = new TreeNode(drive.Name);
                node.Tag = drive.Name;
                node.Nodes.Add("dummy");
                treeViewDrives.Nodes.Add(node);
            }
        }

        private void TreeViewDrives_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Nodes.Count == 1 && e.Node.Nodes[0].Text == "dummy")
            {
                e.Node.Nodes.Clear();
                string path = e.Node.Tag.ToString();
                LoadDirectories(e.Node, path);
            }
            LoadFilesAndFolders(e.Node.Tag.ToString());
        }

        private void LoadDirectories(TreeNode parentNode, string path)
        {
            try
            {
                string[] dirs = Directory.GetDirectories(path);
                string filter = cmbFolderFilter.SelectedItem?.ToString() ?? "*";
                foreach (string dir in dirs)
                {
                    string dirName = Path.GetFileName(dir);
                    if (MatchFolderFilter(dirName, filter))
                    {
                        TreeNode node = new TreeNode(dirName);
                        node.Tag = dir;
                        node.Nodes.Add("dummy");
                        parentNode.Nodes.Add(node);
                    }
                }
            }
            catch { }
        }

        private bool MatchFolderFilter(string name, string filter)
        {
            if (filter == "*") return true;
            string filterLower = filter.ToLower().Replace("*", "");
            return name.ToLower().Contains(filterLower);
        }

        private void LoadFilesAndFolders(string path)
        {
            txtPath.Text = path;
            listViewFiles.Items.Clear();
            try
            {
                string[] dirs = Directory.GetDirectories(path);
                string folderFilter = cmbFolderFilter.SelectedItem?.ToString() ?? "*";
                foreach (string dir in dirs)
                {
                    string dirName = Path.GetFileName(dir);
                    if (MatchFolderFilter(dirName, folderFilter))
                    {
                        ListViewItem item = new ListViewItem(dirName);
                        item.Tag = dir;
                        item.SubItems.Add("");
                        item.SubItems.Add(Directory.GetLastWriteTime(dir).ToString());
                        item.SubItems.Add("Папка");
                        listViewFiles.Items.Add(item);
                    }
                }
                
                string[] files = Directory.GetFiles(path);
                string fileFilter = cmbFileFilter.SelectedItem?.ToString() ?? "*.*";
                string[] filterPatterns = fileFilter.Split(';');
                foreach (string file in files)
                {
                    string fileName = Path.GetFileName(file);
                    bool match = false;
                    foreach (string pattern in filterPatterns)
                    {
                        if (MatchFileFilter(fileName, pattern))
                        {
                            match = true;
                            break;
                        }
                    }
                    if (match)
                    {
                        FileInfo fi = new FileInfo(file);
                        ListViewItem item = new ListViewItem(fileName);
                        item.Tag = file;
                        item.SubItems.Add(FormatSize(fi.Length));
                        item.SubItems.Add(fi.LastWriteTime.ToString());
                        item.SubItems.Add("Файл");
                        listViewFiles.Items.Add(item);
                    }
                }
            }
            catch { }
        }

        private bool MatchFileFilter(string name, string filter)
        {
            if (filter == "*.*") return true;
            string filterLower = filter.ToLower().Replace("*", "");
            return name.ToLower().EndsWith(filterLower);
        }

        private string FormatSize(long bytes)
        {
            if (bytes < 1024) return $"{bytes} Б";
            if (bytes < 1024 * 1024) return $"{bytes / 1024} КБ";
            if (bytes < 1024 * 1024 * 1024) return $"{bytes / (1024 * 1024)} МБ";
            return $"{bytes / (1024 * 1024 * 1024)} ГБ";
        }

        private void ListViewFiles_DoubleClick(object sender, EventArgs e)
        {
            if (listViewFiles.SelectedItems.Count > 0)
            {
                string path = listViewFiles.SelectedItems[0].Tag.ToString();
                if (Directory.Exists(path))
                {
                    LoadFilesAndFolders(path);
                    TreeNode selectedNode = FindTreeNode(path);
                    if (selectedNode != null)
                        treeViewDrives.SelectedNode = selectedNode;
                }
                else if (File.Exists(path))
                {
                    System.Diagnostics.Process.Start(path);
                }
            }
        }

        private TreeNode FindTreeNode(string path)
        {
            foreach (TreeNode node in treeViewDrives.Nodes)
            {
                TreeNode result = FindTreeNodeRecursive(node, path);
                if (result != null) return result;
            }
            return null;
        }

        private TreeNode FindTreeNodeRecursive(TreeNode node, string path)
        {
            if (node.Tag?.ToString() == path) return node;
            foreach (TreeNode child in node.Nodes)
            {
                TreeNode result = FindTreeNodeRecursive(child, path);
                if (result != null) return result;
            }
            return null;
        }

        private void ListViewFiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listViewFiles.SelectedItems.Count > 0)
            {
                string path = listViewFiles.SelectedItems[0].Tag.ToString();
                ShowProperties(path);
                PreviewFile(path);
            }
        }

        private void ShowProperties(string path)
        {
            try
            {
                if (Directory.Exists(path))
                {
                    DirectoryInfo di = new DirectoryInfo(path);
                    propertyGridInfo.SelectedObject = new DirectoryProperties(di);
                    try
                    {
                        DirectorySecurity security = di.GetAccessControl();
                        string securityInfo = "Атрибути безпеки:\n";
                        foreach (FileSystemAccessRule rule in security.GetAccessRules(true, true, typeof(System.Security.Principal.NTAccount)))
                        {
                            securityInfo += $"{rule.IdentityReference}: {rule.FileSystemRights}\n";
                        }
                        richTextBoxPreview.Text = securityInfo;
                    }
                    catch { richTextBoxPreview.Text = "Немає доступу до атрибутів безпеки"; }
                }
                else if (File.Exists(path))
                {
                    FileInfo fi = new FileInfo(path);
                    propertyGridInfo.SelectedObject = new FileProperties(fi);
                }
            }
            catch { }
        }

        private void PreviewFile(string path)
        {
            try
            {
                string ext = Path.GetExtension(path).ToLower();
                if (ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".bmp" || ext == ".gif")
                {
                    pictureBoxPreview.Image = Image.FromFile(path);
                    richTextBoxPreview.Text = "";
                }
                else if (ext == ".txt" || ext == ".cs" || ext == ".xml" || ext == ".json" || ext == ".html" || ext == ".css")
                {
                    pictureBoxPreview.Image = null;
                    richTextBoxPreview.Text = File.ReadAllText(path);
                }
                else
                {
                    pictureBoxPreview.Image = null;
                    richTextBoxPreview.Text = "Не можна переглянути цей тип файлу";
                }
            }
            catch
            {
                pictureBoxPreview.Image = null;
                richTextBoxPreview.Text = "Помилка відкриття файлу";
            }
        }

        private void CmbFileFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtPath.Text))
                LoadFilesAndFolders(txtPath.Text);
        }

        private void CmbFolderFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtPath.Text))
                LoadFilesAndFolders(txtPath.Text);
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            string currentPath = txtPath.Text;
            try
            {
                string parentPath = Directory.GetParent(currentPath)?.FullName;
                if (!string.IsNullOrEmpty(parentPath))
                {
                    LoadFilesAndFolders(parentPath);
                    TreeNode selectedNode = FindTreeNode(parentPath);
                    if (selectedNode != null)
                        treeViewDrives.SelectedNode = selectedNode;
                }
            }
            catch { }
        }

        private class DirectoryProperties
        {
            private DirectoryInfo _di;
            public DirectoryProperties(DirectoryInfo di) { _di = di; }
            public string Назва => _di.Name;
            public string Повний_шлях => _di.FullName;
            public string Батьківський_каталог => _di.Parent?.FullName ?? "-";
            public string Створено => _di.CreationTime.ToString();
            public string Остання_зміна => _di.LastWriteTime.ToString();
            public string Останній_доступ => _di.LastAccessTime.ToString();
            public string Атрибути => _di.Attributes.ToString();
        }

        private class FileProperties
        {
            private FileInfo _fi;
            public FileProperties(FileInfo fi) { _fi = fi; }
            public string Назва => _fi.Name;
            public string Повний_шлях => _fi.FullName;
            public string Розмір => FormatSize(_fi.Length);
            public string Розширення => _fi.Extension;
            public string Створено => _fi.CreationTime.ToString();
            public string Остання_зміна => _fi.LastWriteTime.ToString();
            public string Останній_доступ => _fi.LastAccessTime.ToString();
            public string Атрибути => _fi.Attributes.ToString();
            
            private string FormatSize(long bytes)
            {
                if (bytes < 1024) return $"{bytes} Б";
                if (bytes < 1024 * 1024) return $"{bytes / 1024} КБ";
                if (bytes < 1024 * 1024 * 1024) return $"{bytes / (1024 * 1024)} МБ";
                return $"{bytes / (1024 * 1024 * 1024)} ГБ";
            }
        }
    }
}

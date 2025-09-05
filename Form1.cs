using System;
using System.DirectoryServices;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using CefSharp;
using CefSharp.WinForms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace cooool_browser_last_attempt_
{
    public struct Bookmark
    {
        public string name;
        public string url;

        public Bookmark(string name1, string url1)
        {
            name = name1;
            url = url1;
        }
    } 

    public partial class Form1 : Form
    {
        int i = 0;
        private Stack<string> stack1;
        private Stack<string> stack2;
        public List<Bookmark> listb;

        public Form1()
        {
            InitializeComponent();
            stack1 = new Stack<string>();
            stack2 = new Stack<string>();
            listb = new List<Bookmark>();
            toolStripComboBox1.Text = "google.com";
            ChromiumWebBrowser wb = new ChromiumWebBrowser(toolStripComboBox1.Text);
            wb.Parent = tabControl1.SelectedTab;
            wb.Dock = DockStyle.Fill;
            //tabControl1.SelectTab(i);
            //tabControl1.SelectedTab.Controls.Add(wb);
            i++;
            wb.TitleChanged += wb_TitleChanged;
            //wb.AddressChanged += wb_AddressChanged;
            using (BinaryReader reader = new BinaryReader(File.Open("Bookmarks.bin", FileMode.OpenOrCreate)))
            {
                while (reader.PeekChar() > -1)
                {
                    string name = reader.ReadString();
                    string url = reader.ReadString();
                    Bookmark b = new Bookmark(name, url);
                    listb.Add(b);
                }
            }
            using (BinaryReader reader = new BinaryReader(File.Open("History.bin", FileMode.OpenOrCreate)))
            {
                while (reader.PeekChar() > -1)
                {
                    stack1.Push(reader.ReadString());
                }
            }
            foreach (string s in stack1)
            {
                toolStripComboBox1.Items.Add(s);
            }
            if (stack1.Count == 0)
            {
                î÷èñòèòüÈñòîğèşToolStripMenuItem.Enabled = false;
            }
            if(listb.Count == 0)
            {
                óäàëèòüÇàêëàäêóToolStripMenuItem.Enabled = false;
                ïîñìîòğåòüÇàêëàäêèToolStripMenuItem.Enabled = false;
            }
            if(listb.Count == 10)
            {
                äîáàâèòüÇàêëàäêóToolStripMenuItem.Enabled= false;
            }
        }

        //private void wb_AddressChanged(object sender, AddressChangedEventArgs e)
        //{
        //    this.Invoke(new MethodInvoker(() => { toolStripComboBox1.Text = e.Address; }));
        //}

        private void wb_TitleChanged(object sender, TitleChangedEventArgs e)
        {
            this.Invoke(new MethodInvoker(() => { tabControl1.SelectedTab.Text = e.Title; }));
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            ChromiumWebBrowser wb = tabControl1.SelectedTab.Controls[0] as ChromiumWebBrowser;
            if (wb != null)
            {
                if (wb.CanGoBack) { wb.Back(); }
            }
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            ChromiumWebBrowser wb = tabControl1.SelectedTab.Controls[0] as ChromiumWebBrowser;
            if (wb != null)
            {
                if (wb.CanGoForward) { wb.Forward(); }
            }
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            ChromiumWebBrowser wb = tabControl1.SelectedTab.Controls[0] as ChromiumWebBrowser;
            if (wb != null)
            {
                wb.Refresh();
            }
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            ChromiumWebBrowser wb = new ChromiumWebBrowser("google.com");
            wb.Dock = DockStyle.Fill;
            TabPage t = new TabPage("Íîâàÿ âêëàäêà");
            tabControl1.Controls.Add(t);
            tabControl1.SelectTab(tabControl1.TabCount - 1);
            wb.Parent = t;
            toolStripComboBox1.Text = "google.com";
            wb.TitleChanged += wb_TitleChanged;
            //wb.AddressChanged += wb_AddressChanged;
            //tabControl1.TabPages.Add(t);
            //tabControl1.SelectTab(i);
            //tabControl1.SelectedTab.Controls.Add(wb);
            //i++;
        }

        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            if (tabControl1.TabPages.Count > 1)
            {
                tabControl1.TabPages.RemoveAt(tabControl1.SelectedIndex);
                tabControl1.SelectTab(tabControl1.TabPages.Count - 1);
                i--;
            }
            else
            {
                Application.Exit();
            }
        }

        private void add()
        {
            ChromiumWebBrowser wb = tabControl1.SelectedTab.Controls[0] as ChromiumWebBrowser;
            if (wb != null)
            {
                wb.Load(toolStripComboBox1.Text);
                if (stack1.Count > 9)
                {
                    for (int j = 0; j < 10; j++)
                    {
                        stack2.Push(stack1.Pop());
                    }
                    stack2.Pop();
                    for (int j = 0; j < 9; j++)
                    {
                        stack1.Push(stack2.Pop());
                    }
                }
                stack1.Push(toolStripComboBox1.Text);
                toolStripComboBox1.Items.Clear();
                foreach (string s in stack1)
                {
                    toolStripComboBox1.Items.Add(s);
                }
                
            }
        }

        private void toolStripComboBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                add();
            }
        }

        private void toolStripComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            add();
        }

        private void î÷èñòèòüÈñòîğèşToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int s = stack1.Count;
            for(int k = 0; k < s; k++)
            {
                stack1.Pop();
            }
            toolStripComboBox1.Items.Clear();
        }

        private void äîáàâèòüÇàêëàäêóToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (listb.Count >= 3)
            {
                Form3 f = new Form3();
                f.Show();
            }
            else
            {
                Form2 form2 = new Form2(this);
                form2.Show();
            }
        }

        private void ïîñìîòğåòüÇàêëàäêèToolStripMenuItem_MouseEnter(object sender, EventArgs e)
        {
            ïîñìîòğåòüÇàêëàäêèToolStripMenuItem.DropDownItems.Clear();
            foreach (Bookmark b in listb)
            {
                ïîñìîòğåòüÇàêëàäêèToolStripMenuItem.DropDownItems.Add(b.name);
            }
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            using(BinaryWriter writer = new BinaryWriter(File.Open("Bookmarks.bin", FileMode.Create)))
            {
                foreach(Bookmark b in listb)
                {
                    writer.Write(b.name);
                    writer.Write(b.url);
                }
            }
            using (BinaryWriter writer = new BinaryWriter(File.Open("History.bin", FileMode.Create)))
            {
                int count = stack1.Count;
                for(int y = 0; y < count; y++)
                {
                    stack2.Push(stack1.Pop());
                }
                foreach (string s in stack2)
                {
                    writer.Write(s);
                }
            }
        }

        private void ïîñìîòğåòüÇàêëàäêèToolStripMenuItem_DropDownItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            foreach(Bookmark b in listb)
            {
                if(b.name == e.ClickedItem.Text)
                {
                    ChromiumWebBrowser wb = tabControl1.SelectedTab.Controls[0] as ChromiumWebBrowser;
                    wb.Load(b.url);
                    toolStripComboBox1.Text = b.url;
                }
            }
        }

        private void óäàëèòüÇàêëàäêóToolStripMenuItem_DropDownItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            for (int i = 0; i < listb.Count; i++)
            {
                if (e.ClickedItem.Text == listb[i].name)
                {
                    listb.RemoveAt(i);
                }
            }
        }

        private void óäàëèòüÇàêëàäêóToolStripMenuItem_MouseEnter(object sender, EventArgs e)
        {
            óäàëèòüÇàêëàäêóToolStripMenuItem.DropDownItems.Clear();
            foreach (Bookmark b in listb)
            {
                óäàëèòüÇàêëàäêóToolStripMenuItem.DropDownItems.Add(b.name);
            }
        }

        private void toolStripDropDownButton1_MouseEnter(object sender, EventArgs e)
        {
            if (stack1.Count == 0)
            {
                î÷èñòèòüÈñòîğèşToolStripMenuItem.Enabled = false;
            }
            else { î÷èñòèòüÈñòîğèşToolStripMenuItem.Enabled = true; }
            if (listb.Count == 0)
            {
                óäàëèòüÇàêëàäêóToolStripMenuItem.Enabled = false;
                ïîñìîòğåòüÇàêëàäêèToolStripMenuItem.Enabled = false;
            }
            else 
            {
                óäàëèòüÇàêëàäêóToolStripMenuItem.Enabled = true; 
                ïîñìîòğåòüÇàêëàäêèToolStripMenuItem.Enabled= true;
            }
            if (listb.Count == 10)
            {
                äîáàâèòüÇàêëàäêóToolStripMenuItem.Enabled = false;
            }
            else { äîáàâèòüÇàêëàäêóToolStripMenuItem.Enabled = true; }
        }
    }
}
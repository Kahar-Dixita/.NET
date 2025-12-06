using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace notepad_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            richTextBox1.ReadOnly = false;  // Allow typing
            richTextBox1.Enabled = true;
            richTextBox1.ContextMenuStrip = contextMenuStrip1;
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog note = new OpenFileDialog();
            note.Title = "Open";
            note.Filter = "Text Document(*.txt)|*.txt|All Files(*.*)|*.*";
            if (note.ShowDialog() == DialogResult.OK)
                richTextBox1.LoadFile(note.FileName, RichTextBoxStreamType.PlainText);
            this.Text = note.FileName;
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog note = new SaveFileDialog();
            note.Title = "Save";
            note.Filter = "Text Document(*.txt)|*.txt|All Files(*.*)|*.*";
            if (note.ShowDialog() == DialogResult.OK)
                richTextBox1.SaveFile(note.FileName, RichTextBoxStreamType.PlainText);
            this.Text = note.FileName;
        }

        private void quitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Application.Exit();
            Close();
        }

        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Cut();
        }

        private void undoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Undo();
        }

        private void redoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Redo();

        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Copy();
        }

        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Paste();
        }

        private void selectAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectAll();
        }

        private void dateTimeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Text = DateTime.Now.ToString();
        }

        private void fontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fn = new FontDialog();
            if (fn.ShowDialog() == DialogResult.OK)
                richTextBox1.Font = fn.Font;
        }

        private void colorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ColorDialog fn = new ColorDialog();
            if (fn.ShowDialog() == DialogResult.OK)
                richTextBox1.ForeColor = fn.Color;
        }

        private void printToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PrintDialog fn = new PrintDialog();
            fn.ShowDialog();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("It is reserves page...");
        }

        private void copyToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectedText != "")
            {
                Clipboard.SetText(richTextBox1.SelectedText);
            }
        }

        private void pasteToolStripMenuItem1_Click(object sender, EventArgs e)
        {

         

        }
        private void openToolStripButton_Click(object sender, EventArgs e)
        {
            OpenFileDialog note = new OpenFileDialog();
            note.Title = "Open";
            note.Filter = "Text Document(*.txt)|*.txt|All Files(*.*)|*.*";
            if (note.ShowDialog() == DialogResult.OK)
                richTextBox1.LoadFile(note.FileName, RichTextBoxStreamType.PlainText);
            this.Text = note.FileName;
        }

        private void cutToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectedText != "")
            {
                Clipboard.SetText(richTextBox1.SelectedText);
                richTextBox1.SelectedText = ""; // Remove selected text
            }
        }
        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

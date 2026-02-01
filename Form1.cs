namespace Assignment_3_Simple_Text_Editor
{
    public partial class FormNotepadWho : Form
    {
        public FormNotepadWho()
        {
            InitializeComponent();
        }

        private void btnOpenFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();

            //this allows for user to open existing files on device 
            if (dialog.ShowDialog() == DialogResult.OK && dialog.FileName.Contains(".txt"))
            {
                txtFileName.Text = dialog.FileName;

                string open = File.ReadAllText(dialog.FileName);
                txtMain.Text = open;
            }
            else
            {
                //this is to tell the user that on .txt file types are allowed, any other file type will not be able to open
                MessageBox.Show("Not a Text File. Try Again");
            }
        }

        private void btnSaveFile_Click(object sender, EventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog();

            //this allows the user to save their work to the device in use 
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                string name = dialog.FileName + ".txt";
                File.WriteAllText(name, txtMain.Text); 
            }
        }
    }
}

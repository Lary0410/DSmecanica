namespace MecanicaSistema_LRM
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }
        private void btnLogar_Click(object sender, EventArgs e)
        {
            if (txtlogin.Text == "jailson" && txtsenha.Text == "mendes")
            {
                telainicial menu = new telainicial();
                this.Hide();
                menu.ShowDialog(); 
            }
        }


    }
}

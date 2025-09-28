using Lab1.Model;
using NLog;

namespace Lab1
{
    public partial class LoginForm : Form
    {
        private readonly Service.AuthSC _authService = new Service.AuthSC();
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();
        public LoginForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string login = Login.Text;
            string password = textBox2.Text;
            Logger.Info($"Спроба входу користувача з логіном: {login}");
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Будь ласка, введіть логін та пароль.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            User authentificatedUser = _authService.Authenticate(login, password);  
            if (authentificatedUser != null)
            {
                MessageBox.Show($"Вхід успішний! Ласкаво просимо, {authentificatedUser.UserName} ({authentificatedUser.Role})", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Тут можна додати логіку переходу до іншої форми залежно від ролі користувача
                switch (authentificatedUser.Role)
                {
                    case UserRole.Admin:
                        AdminForm adminForm = new AdminForm();
                        adminForm.Show();
                        this.Hide();
                        Logger.Info($"Адмін {login} увійшов як {authentificatedUser.Role}");
                        break;
                    case UserRole.Doctor:
                        DoctorForm doctorForm = new DoctorForm();
                        doctorForm.Show();
                        this.Hide();
                        Logger.Info($"Лікар {login} увійшов як {authentificatedUser.Role}");
                        break;
                    case UserRole.Labour:
                        LabourForm labourForm = new LabourForm();
                        labourForm.Show();
                        this.Hide();
                        Logger.Info($"Працівник {login} увійшов як {authentificatedUser.Role}");
                        break;
                    case UserRole.User:
                        UserForm userForm = new UserForm();
                        userForm.Show();
                        this.Hide();
                        Logger.Info($"Користувач {login} увійшов як {authentificatedUser.Role}");
                        break;
                    default:
                        MessageBox.Show("Невідома роль користувача.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                }
            }
            else
            {
                MessageBox.Show("Невірний логін або пароль.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

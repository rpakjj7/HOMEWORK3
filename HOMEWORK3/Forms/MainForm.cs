using HOMEWORK3.Interfaces;
using HOMEWORK3.Services;

namespace HOMEWORK3
{
    public partial class MainForm : Form
    {
        private readonly EmailService _emailService;
        private readonly SmsService _smsService;
        private readonly PushNotificationService _pushService;
        private readonly UiLogger _logger;

        public MainForm(EmailService emailService, SmsService smsService, PushNotificationService pushService, UiLogger logger)
        {
            InitializeComponent();

            _emailService = emailService;
            _smsService = smsService;
            _pushService = pushService;
            _logger = logger;

            _logger.SetRichTextBoxOutput(richtxtBoxForLogs);


            cmbBox.Items.Add(_emailService.Name);
            cmbBox.Items.Add(_smsService.Name);
            cmbBox.Items.Add(_pushService.Name);

            _logger.LogInfo("System", "Приложение запущено. Доступные каналы: Email, SMS, Push");

        }

        private void btnOfSendMessage_Click(object sender, EventArgs e)
        {
            var message = txtBoxForMessage.Text;
            var selectedTypeName = cmbBox.SelectedItem!.ToString();



            INotificationService selectedService = selectedTypeName switch
            {
                "Email" => _emailService,
                "Sms" => _smsService,
                "Push" => _pushService
            };

            try
            {
                _logger.LogInfo(selectedTypeName, $"Начало отправки: \"{message}\"");
                selectedService.SendMessage(message);
                _logger.LogSuccess(selectedTypeName, $"Успешно отправлено: \"{message}\"");
            }
            catch (Exception ex)
            {
                _logger.LogError(selectedTypeName, $"Ошибка отправки: {ex.Message}", ex);
                MessageBox.Show($"Ошибка отправки:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void IsTextChanged(object sender, EventArgs e)
        {
            btnOfSendMessage.Enabled = !string.IsNullOrWhiteSpace(btnOfSendMessage.Text) &&
                                       !string.IsNullOrWhiteSpace(cmbBox.Text);
        }

        private void txtBoxForMessage_KeyPress(object sender, KeyPressEventArgs e)
        {
            var text = txtBoxForMessage.Text.ToLower();
            if (text == "vin" || text == "пасхалко")
                SetCoolBackground();
            else
                ResetBackground();
        }

        private void ResetBackground()
        {
            this.BackgroundImage = null;
            this.BackColor = SystemColors.Control;
        }

        private void SetCoolBackground()
        {
            Image bgImage = Properties.Resources.vin;

            if (bgImage == null)
            {
                MessageBox.Show("Ресурс не найден!");
                return;
            }

            this.BackgroundImage = bgImage;
            this.BackgroundImageLayout = ImageLayout.Zoom;
            this.DoubleBuffered = true;

        }
    }
}
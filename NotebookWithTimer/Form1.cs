using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace NotebookWithTimer
{
    public partial class Form1 : Form
    {
        // Элементы управления
        private Panel pnlHeader;
        private Label lblTitle;
        private Button btnClose;
        private TextBox txtNoteTitle;
        private TextBox txtNoteContent;
        private Button btnSaveNote;
        private ListBox lstNotes;
        private Button btnDeleteNote;
        private NumericUpDown numHours;
        private NumericUpDown numMinutes;
        private Button btnSetReminder;
        private ListBox lstReminders;
        private Button btnDeleteReminder;
        private Label lblTimer;
        private Button btnStartTimer;
        private Button btnStopTimer;
        private System.Windows.Forms.Timer timer;
        private System.Windows.Forms.Timer reminderTimer;

        // Данные
        private List<Note> notes = new List<Note>();
        private List<Reminder> reminders = new List<Reminder>();
        private DateTime timerEndTime;

        public Form1()
        {
            InitializeComponents();
            SetupTimers();
        }

        private void InitializeComponents()
        {
            // Настройка основной формы
            this.Text = "Записная книжка с таймером";
            this.Size = new Size(900, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.White;

            CreateHeader();
            CreateNoteSection();
            CreateReminderSection();
            CreateTimerSection();
        }

        private void CreateHeader()
        {
            pnlHeader = new Panel();
            pnlHeader.BackColor = Color.FromArgb(44, 62, 80);
            pnlHeader.Size = new Size(900, 50);
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.MouseDown += PnlHeader_MouseDown;

            lblTitle = new Label();
            lblTitle.Text = " ЗАПИСНАЯ КНИЖКА";
            lblTitle.Font = new Font("Arial", 12, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 15);
            lblTitle.AutoSize = true;

            btnClose = new Button();
            btnClose.Text = "X";
            btnClose.Size = new Size(40, 30);
            btnClose.Location = new Point(850, 10);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.ForeColor = Color.White;
            btnClose.BackColor = Color.Transparent;
            btnClose.Click += BtnClose_Click;

            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(btnClose);
            this.Controls.Add(pnlHeader);
        }

        private void CreateNoteSection()
        {
            // Заголовок заметки
            txtNoteTitle = new TextBox();
            txtNoteTitle.Location = new Point(20, 70);
            txtNoteTitle.Size = new Size(300, 20);
            txtNoteTitle.PlaceholderText = "Заголовок заметки";

            // Содержание заметки
            txtNoteContent = new TextBox();
            txtNoteContent.Location = new Point(20, 100);
            txtNoteContent.Size = new Size(300, 150);
            txtNoteContent.Multiline = true;
            txtNoteContent.PlaceholderText = "Содержание заметки";

            // Кнопка сохранения
            btnSaveNote = new Button();
            btnSaveNote.Text = " Сохранить заметку";
            btnSaveNote.Location = new Point(20, 260);
            btnSaveNote.Size = new Size(300, 35);
            btnSaveNote.BackColor = Color.FromArgb(46, 204, 113);
            btnSaveNote.ForeColor = Color.White;
            btnSaveNote.FlatStyle = FlatStyle.Flat;
            btnSaveNote.Click += BtnSaveNote_Click;

            // Список заметок
            lstNotes = new ListBox();
            lstNotes.Location = new Point(20, 310);
            lstNotes.Size = new Size(300, 180);
            lstNotes.SelectedIndexChanged += LstNotes_SelectedIndexChanged;

            // Кнопка удаления заметки
            btnDeleteNote = new Button();
            btnDeleteNote.Text = " Удалить заметку";
            btnDeleteNote.Location = new Point(20, 500);
            btnDeleteNote.Size = new Size(300, 35);
            btnDeleteNote.BackColor = Color.FromArgb(231, 76, 60);
            btnDeleteNote.ForeColor = Color.White;
            btnDeleteNote.FlatStyle = FlatStyle.Flat;
            btnDeleteNote.Click += BtnDeleteNote_Click;

            this.Controls.AddRange(new Control[] {
                txtNoteTitle, txtNoteContent, btnSaveNote, lstNotes, btnDeleteNote
            });
        }

        private void CreateReminderSection()
        {
            // Метки для времени
            Label lblHours = new Label();
            lblHours.Text = "Часы:";
            lblHours.Location = new Point(350, 72);
            lblHours.AutoSize = true;

            Label lblMinutes = new Label();
            lblMinutes.Text = "Минуты:";
            lblMinutes.Location = new Point(420, 72);
            lblMinutes.AutoSize = true;

            // Числовые поля для времени
            numHours = new NumericUpDown();
            numHours.Location = new Point(350, 90);
            numHours.Size = new Size(60, 20);
            numHours.Minimum = 0;
            numHours.Maximum = 23;
            numHours.Value = 1;

            numMinutes = new NumericUpDown();
            numMinutes.Location = new Point(420, 90);
            numMinutes.Size = new Size(60, 20);
            numMinutes.Minimum = 0;
            numMinutes.Maximum = 59;

            // Кнопка установки напоминания
            btnSetReminder = new Button();
            btnSetReminder.Text = " Установить напоминание";
            btnSetReminder.Location = new Point(490, 85);
            btnSetReminder.Size = new Size(200, 35);
            btnSetReminder.BackColor = Color.FromArgb(241, 196, 15);
            btnSetReminder.ForeColor = Color.White;
            btnSetReminder.FlatStyle = FlatStyle.Flat;
            btnSetReminder.Click += BtnSetReminder_Click;

            // Список напоминаний
            lstReminders = new ListBox();
            lstReminders.Location = new Point(350, 130);
            lstReminders.Size = new Size(340, 180);

            // Кнопка удаления напоминания
            btnDeleteReminder = new Button();
            btnDeleteReminder.Text = " Удалить напоминание";
            btnDeleteReminder.Location = new Point(350, 320);
            btnDeleteReminder.Size = new Size(340, 35);
            btnDeleteReminder.BackColor = Color.FromArgb(231, 76, 60);
            btnDeleteReminder.ForeColor = Color.White;
            btnDeleteReminder.FlatStyle = FlatStyle.Flat;
            btnDeleteReminder.Click += BtnDeleteReminder_Click;

            this.Controls.AddRange(new Control[] {
                lblHours, lblMinutes, numHours, numMinutes, btnSetReminder,
                lstReminders, btnDeleteReminder
            });
        }

        private void CreateTimerSection()
        {
            // Таймер
            lblTimer = new Label();
            lblTimer.Text = "00:00:00";
            lblTimer.Font = new Font("Arial", 20, FontStyle.Bold);
            lblTimer.Location = new Point(350, 370);
            lblTimer.AutoSize = true;

            // Кнопки таймера
            btnStartTimer = new Button();
            btnStartTimer.Text = " Старт таймера";
            btnStartTimer.Location = new Point(350, 420);
            btnStartTimer.Size = new Size(165, 35);
            btnStartTimer.BackColor = Color.FromArgb(46, 204, 113);
            btnStartTimer.ForeColor = Color.White;
            btnStartTimer.FlatStyle = FlatStyle.Flat;
            btnStartTimer.Click += BtnStartTimer_Click;

            btnStopTimer = new Button();
            btnStopTimer.Text = " Стоп таймера";
            btnStopTimer.Location = new Point(525, 420);
            btnStopTimer.Size = new Size(165, 35);
            btnStopTimer.BackColor = Color.FromArgb(231, 76, 60);
            btnStopTimer.ForeColor = Color.White;
            btnStopTimer.FlatStyle = FlatStyle.Flat;
            btnStopTimer.Click += BtnStopTimer_Click;
            btnStopTimer.Enabled = false;

            this.Controls.AddRange(new Control[] {
                lblTimer, btnStartTimer, btnStopTimer
            });
        }

        private void SetupTimers()
        {
            // Таймер для обратного отсчета
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 1000;
            timer.Tick += Timer_Tick;

            // Таймер для проверки напоминаний
            reminderTimer = new System.Windows.Forms.Timer();
            reminderTimer.Interval = 1000;
            reminderTimer.Tick += ReminderTimer_Tick;
            reminderTimer.Start();
        }

        // ========== ОБРАБОТЧИКИ СОБЫТИЙ ==========

        private void BtnClose_Click(object sender, EventArgs e) => this.Close();

        private void BtnSaveNote_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNoteTitle.Text))
            {
                MessageBox.Show("Введите заголовок заметки!", "Внимание");
                return;
            }

            Note newNote = new Note(txtNoteTitle.Text, txtNoteContent.Text);
            notes.Add(newNote);
            UpdateNotesList();

            txtNoteTitle.Clear();
            txtNoteContent.Clear();
            MessageBox.Show("Заметка сохранена!", "Успех");
        }

        private void LstNotes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstNotes.SelectedIndex >= 0)
            {
                Note selectedNote = notes[lstNotes.SelectedIndex];
                txtNoteTitle.Text = selectedNote.Title;
                txtNoteContent.Text = selectedNote.Content;
            }
        }

        private void BtnDeleteNote_Click(object sender, EventArgs e)
        {
            if (lstNotes.SelectedIndex >= 0)
            {
                notes.RemoveAt(lstNotes.SelectedIndex);
                UpdateNotesList();
                txtNoteTitle.Clear();
                txtNoteContent.Clear();
            }
            else
            {
                MessageBox.Show("Выберите заметку для удаления!", "Внимание");
            }
        }

        private void BtnSetReminder_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNoteContent.Text))
            {
                MessageBox.Show("Сначала создайте заметку!", "Внимание");
                return;
            }

            int hours = (int)numHours.Value;
            int minutes = (int)numMinutes.Value;
            TimeSpan timeSpan = new TimeSpan(hours, minutes, 0);
            DateTime reminderTime = DateTime.Now.Add(timeSpan);

            Reminder newReminder = new Reminder(txtNoteContent.Text, reminderTime);
            reminders.Add(newReminder);
            UpdateRemindersList();

            MessageBox.Show($"Напоминание установлено на {reminderTime:HH:mm}", "Успех");
        }

        private void BtnDeleteReminder_Click(object sender, EventArgs e)
        {
            if (lstReminders.SelectedIndex >= 0)
            {
                reminders.RemoveAt(lstReminders.SelectedIndex);
                UpdateRemindersList();
            }
            else
            {
                MessageBox.Show("Выберите напоминание для удаления!", "Внимание");
            }
        }

        private void BtnStartTimer_Click(object sender, EventArgs e)
        {
            int hours = (int)numHours.Value;
            int minutes = (int)numMinutes.Value;
            TimeSpan duration = new TimeSpan(hours, minutes, 0);

            timerEndTime = DateTime.Now.Add(duration);
            timer.Start();

            btnStartTimer.Enabled = false;
            btnStopTimer.Enabled = true;
        }

        private void BtnStopTimer_Click(object sender, EventArgs e)
        {
            timer.Stop();
            lblTimer.Text = "00:00:00";
            btnStartTimer.Enabled = true;
            btnStopTimer.Enabled = false;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            TimeSpan timeLeft = timerEndTime - DateTime.Now;

            if (timeLeft.TotalSeconds <= 0)
            {
                timer.Stop();
                lblTimer.Text = "00:00:00";
                btnStartTimer.Enabled = true;
                btnStopTimer.Enabled = false;
                MessageBox.Show(" Время вышло!", "Таймер");
            }
            else
            {
                lblTimer.Text = string.Format("{0:00}:{1:00}:{2:00}",
                    timeLeft.Hours, timeLeft.Minutes, timeLeft.Seconds);
            }
        }

        private void ReminderTimer_Tick(object sender, EventArgs e)
        {
            CheckReminders();
        }

        private void CheckReminders()
        {
            foreach (Reminder reminder in reminders)
            {
                if (reminder.ShouldTrigger())
                {
                    reminder.IsTriggered = true;
                    ShowReminderAlert(reminder.Message);
                }
            }

            reminders.RemoveAll(r => r.IsTriggered);
            UpdateRemindersList();
        }

        private void ShowReminderAlert(string message)
        {
            MessageBox.Show($" НАПОМИНАНИЕ!\n\n{message}", "Напоминание",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ========== ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ ==========

        private void UpdateNotesList()
        {
            lstNotes.Items.Clear();
            foreach (Note note in notes)
            {
                lstNotes.Items.Add(note.ToString());
            }
        }

        private void UpdateRemindersList()
        {
            lstReminders.Items.Clear();
            foreach (Reminder reminder in reminders)
            {
                lstReminders.Items.Add($"{reminder.ReminderTime:HH:mm} - {reminder.Message}");
            }
        }

        // Перетаскивание формы без рамки
        private void PnlHeader_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, 0xA1, 0x2, 0);
            }
        }

        [DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();
    }
}
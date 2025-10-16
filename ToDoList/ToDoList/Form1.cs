using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace ToDoList
{
    public partial class ToDoList : Form
    {
        // Инициализируем переменные
        DataTable todoList = new DataTable();
        bool isEditing = false;
        private string saveFilePath = "tasks.txt";

        public ToDoList()
        {
            InitializeComponent();
        }

        
        private void Form1_Load(object sender, EventArgs e)
        {
         
            todoList.Columns.Add("Заголовок");
            todoList.Columns.Add("Описание");
            todoList.Columns.Add("Дата добавления");
            todoList.Columns.Add("Состояние");

            // Привязываем таблицу к DataGridView
            toDoListView.DataSource = todoList;

            LoadTasks();
        }
        
        private void newButton_Click(object sender, EventArgs e)
        {
            titleTextbox.Text = "";
            descriptionTextbox.Text = "";
        }
        private void editButton_Click(object sender, EventArgs e)
        {
            isEditing = true;

            if (toDoListView.CurrentCell != null)
            {
                int rowIndex = toDoListView.CurrentCell.RowIndex;
                titleTextbox.Text = todoList.Rows[rowIndex]["Заголовок"].ToString();
                descriptionTextbox.Text = todoList.Rows[rowIndex]["Описание"].ToString();
            }
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            if (toDoListView.CurrentCell != null)
            {
                todoList.Rows[toDoListView.CurrentCell.RowIndex].Delete();
            }
            else
            {
                MessageBox.Show("Необзодимо выбрать задачу ее удаления");
            }
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            if (isEditing)
            {
                int rowIndex = toDoListView.CurrentCell.RowIndex;
                todoList.Rows[rowIndex]["Заголовок"] = titleTextbox.Text;
                todoList.Rows[rowIndex]["Описание"] = descriptionTextbox.Text;
            }
            else
            {
                todoList.Rows.Add(titleTextbox.Text, descriptionTextbox.Text,
                    DateTime.Now.ToString("dd.MM.yyyy HH:mm"), "Активна");
            }

            // Очищаем поля
            titleTextbox.Text = "";
            descriptionTextbox.Text = "";
            isEditing = false;
        }

        private void completeButton_Click(object sender, EventArgs e)
        {
            if (toDoListView.CurrentCell != null)
            {
                int rowIndex = toDoListView.CurrentCell.RowIndex;
                todoList.Rows[rowIndex]["Состояние"] = "Завершена";
                toDoListView.Rows[rowIndex].DefaultCellStyle.BackColor = Color.LightGray;
            }
            else
            {
                MessageBox.Show("Необходимо выбрать задачу для завершения");
            }
        }

        // Сохранение в текстовый файл 
        private void SaveTasks()
        {
            using (StreamWriter writer = new StreamWriter(saveFilePath))
            {
                foreach (DataRow row in todoList.Rows)
                {
                    string title = row["Заголовок"].ToString();
                    string desc = row["Описание"].ToString();
                    string date = row["Дата добавления"].ToString();
                    string status = row["Состояние"].ToString();

                    writer.WriteLine($"{title}|{desc}|{date}|{status}");
                }
            }
        }

        //Загрузка из текстового файла
        private void LoadTasks()
        {
            if (File.Exists(saveFilePath))
            {
                todoList.Clear();

                string[] lines = File.ReadAllLines(saveFilePath);
                foreach (string line in lines)
                {
                    string[] parts = line.Split('|');
                    if (parts.Length == 4)
                    {
                        todoList.Rows.Add(parts[0], parts[1], parts[2], parts[3]);
                    }
                }

                toDoListView.DataSource = todoList;
            }
        }

        // Сохранение при закрытии программы 
        private void ToDoList_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveTasks();
        }
    }
}


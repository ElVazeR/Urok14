using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace Homework19
{
    public partial class Form1 : Form
    {
        private BookSerializer bookSerializer;
        private const string filename = "library.xml";

        public Form1()
        {
            InitializeComponent();
            bookSerializer = new BookSerializer(filename);
            LoadBooks();
        }

        private void LoadBooks()
        {
            bookSerializer.LoadBooks();
            if (bookSerializer.Status == "ok")
            {
                RefreshBookList();
                lblStatus.Text = "Загружено книг: " + bookSerializer.Books.Count;
            }
            else
            {
                MessageBox.Show("Ошибка загрузки: " + bookSerializer.Status);
            }
        }

        private void RefreshBookList()
        {
            lstBooks.Items.Clear();
            foreach (var book in bookSerializer.Books)
            {
                lstBooks.Items.Add(book.ToString());
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                bookSerializer.AddBook(
                    txtTitle.Text,
                    txtAuthor.Text,
                    (int)numYear.Value,
                    txtGenre.Text
                );

                if (bookSerializer.Status == "ok")
                {
                    RefreshBookList();
                    ClearInputFields();
                    lblStatus.Text = "Книга добавлена успешно";
                }
                else
                {
                    MessageBox.Show("Ошибка: " + bookSerializer.Status);
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (lstBooks.SelectedIndex >= 0 && ValidateInput())
            {
                int selectedId = GetSelectedBookId();
                if (selectedId > 0)
                {
                    bookSerializer.UpdateBook(
                        selectedId,
                        txtTitle.Text,
                        txtAuthor.Text,
                        (int)numYear.Value,
                        txtGenre.Text,
                        chkAvailable.Checked
                    );

                    if (bookSerializer.Status == "ok")
                    {
                        RefreshBookList();
                        lblStatus.Text = "Книга обновлена успешно";
                    }
                    else
                    {
                        MessageBox.Show("Ошибка: " + bookSerializer.Status);
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lstBooks.SelectedIndex >= 0)
            {
                int selectedId = GetSelectedBookId();
                if (selectedId > 0)
                {
                    var result = MessageBox.Show("Вы уверены, что хотите удалить эту книгу?",
                        "Подтверждение удаления", MessageBoxButtons.YesNo);

                    if (result == DialogResult.Yes)
                    {
                        bookSerializer.DeleteBook(selectedId);
                        if (bookSerializer.Status == "ok")
                        {
                            RefreshBookList();
                            ClearInputFields();
                            lblStatus.Text = "Книга удалена успешно";
                        }
                        else
                        {
                            MessageBox.Show("Ошибка: " + bookSerializer.Status);
                        }
                    }
                }
            }
        }

        private void btnToggleStatus_Click(object sender, EventArgs e)
        {
            if (lstBooks.SelectedIndex >= 0)
            {
                int selectedId = GetSelectedBookId();
                if (selectedId > 0)
                {
                    bookSerializer.ToggleBookAvailability(selectedId);
                    if (bookSerializer.Status == "ok")
                    {
                        RefreshBookList();
                        LoadSelectedBookDetails();
                        lblStatus.Text = "Статус книги изменен";
                    }
                    else
                    {
                        MessageBox.Show("Ошибка: " + bookSerializer.Status);
                    }
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();
            if (!string.IsNullOrEmpty(searchText))
            {
                var foundBooks = bookSerializer.FindBooksByTitle(searchText);
                lstBooks.Items.Clear();
                foreach (var book in foundBooks)
                {
                    lstBooks.Items.Add(book.ToString());
                }
                lblStatus.Text = $"Найдено книг: {foundBooks.Count}";
            }
            else
            {
                RefreshBookList();
            }
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            RefreshBookList();
            lblStatus.Text = "Все книги";
        }

        private void lstBooks_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSelectedBookDetails();
        }

        private void LoadSelectedBookDetails()
        {
            if (lstBooks.SelectedIndex >= 0)
            {
                int selectedId = GetSelectedBookId();
                Book selectedBook = bookSerializer.FindBookById(selectedId);

                if (selectedBook != null)
                {
                    txtTitle.Text = selectedBook.Title;
                    txtAuthor.Text = selectedBook.Author;
                    numYear.Value = selectedBook.Year;
                    txtGenre.Text = selectedBook.Genre;
                    chkAvailable.Checked = selectedBook.IsAvailable;
                }
            }
        }

        private int GetSelectedBookId()
        {
            if (lstBooks.SelectedIndex >= 0)
            {
                string selectedItem = lstBooks.SelectedItem.ToString();
                if (selectedItem.Contains(':'))
                {
                    return int.Parse(selectedItem.Split(':')[0]);
                }
            }
            return -1;
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название книги");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show("Введите автора книги");
                return false;
            }
            return true;
        }

        private void ClearInputFields()
        {
            txtTitle.Clear();
            txtAuthor.Clear();
            numYear.Value = DateTime.Now.Year;
            txtGenre.Clear();
            chkAvailable.Checked = true;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadBooks();
        }
    }
}
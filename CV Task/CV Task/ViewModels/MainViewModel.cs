using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CV_Task.Data;
using CV_Task.Models;
using CV_Task.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace CV_Task.ViewModels
{
    // PARTIAL "pozwala" wykorzystać część klasy ObservableObject (wykorzystanie przy ObservableProperty)
    public partial class MainViewModel : ObservableObject
    {
        private readonly AppDbContext _context;
        private readonly DataImportService _importService;
        private List<DocumentModel> _allDocuments = new();

        // Automat z Toolkita zamieni to w tle na właściwość 'public ObservableCollection<DocumentModel> Documents'
        [ObservableProperty]
        private ObservableCollection<DocumentModel> _documents;

        [ObservableProperty]
        private DocumentModel _selectedDocument;

        [ObservableProperty]
        private string _searchText;

        public MainViewModel()
        {
            _context = new AppDbContext();
            // Automatyczna budowa tabeli z plików Migrations (JEŚLI BRAKUJE ICH W BUILD FOLDERZE>>\bin\Debug\net8.0-windows)
            _context.Database.Migrate();
            _importService = new DataImportService(_context);
            LoadData();
        }


        private void LoadData()
        {
            _allDocuments = _context.Documents.Include(d => d.Items).ToList();

            // Na start wyświetlamy wszystko
            Documents = new ObservableCollection<DocumentModel>(_allDocuments);
        }

        [RelayCommand]
        private void ImportData()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Pliki CSV (*.csv)|*.csv";

            if (openFileDialog.ShowDialog() == true)
            {
                string docsPath = openFileDialog.FileName;
                string itemsPath = docsPath.Replace("Documents", "DocumentItems");

                _importService.ImportFromCSV(docsPath, itemsPath);
                LoadData();
            }
        }
        partial void OnSearchTextChanged(string value)
        {
            // Jeśli pole wyszukiwania jest puste (lub whiteSpace) pokaż wszystkie dokumenty
            if (string.IsNullOrWhiteSpace(value))
            {
                Documents = new ObservableCollection<DocumentModel>(_allDocuments);
            }
            else
            {
                // W przeciwnym razie przefiltruj listę
                var filtered = _allDocuments.Where(d =>
                    (d.Type != null && d.Type.Contains(value, StringComparison.OrdinalIgnoreCase)) ||
                    (d.LastName != null && d.LastName.Contains(value, StringComparison.OrdinalIgnoreCase)) ||
                    (d.City != null && d.City.Contains(value, StringComparison.OrdinalIgnoreCase))
                ).ToList();

                //Wyświetl przefiltorwaną liste
                Documents = new ObservableCollection<DocumentModel>(filtered);
            }
        }
    }
}